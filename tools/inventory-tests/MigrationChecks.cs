using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

namespace InventoryChecks
{
    internal static class MigrationChecks
    {
        private const string SourcesV1 = "enum('sale','restock','opname','transfer_in','transfer_out','void')";
        private const string SourcesT22 = "enum('sale','restock','opname','transfer_in','transfer_out','void','transfer_cancel')";

        public static void FreshPlanApplyRerun()
        {
            MakeLegacyWithPendingProduct();
            string csv = Csv("1,10");
            string backup = Path.Combine(Ctx.WorkDir, "migration-backup-confirmation.txt");
            File.WriteAllText(backup, "fixture backup confirmation");
            string plan = RunMigration(csv, false, null);
            MustExit(plan, 0, "plan migrasi valid");
            Check.Sama(0, ColumnExists("tujuan_product_id"), "plan tidak boleh mengubah skema");

            string apply = RunMigration(csv, true, backup);
            MustExit(apply, 0, "apply migrasi");
            Check.Sama(1, ColumnExists("tujuan_product_id"), "apply menambahkan kolom tujuan");
            Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='stock_transfer_details' AND COLUMN_NAME='tujuan_product_id' AND REFERENCED_TABLE_NAME='products'"),
                "apply menambahkan foreign key target");
            Check.Sama(10, Db.Bulat("SELECT tujuan_product_id FROM stock_transfer_details WHERE id=1"),
                "mapping produk cabang tujuan tersimpan");
            string rerun = RunMigration(null, false, null);
            MustExit(rerun, 0, "rerun tanpa CSV setelah mapping lengkap");
        }

        public static void PreservesTables()
        {
            Db.LoadV1();
            Dictionary<string, string> before = Snapshot();
            string result = RunMigration(null, false, null);
            MustExit(result, 0, "plan SELECT-only pada database v1");
            Dictionary<string, string> after = Snapshot();
            Check.Sama(before.Count, after.Count, "jumlah tabel sebelum/sesudah plan");
            foreach (KeyValuePair<string, string> row in before)
            {
                Check.Benar(after.ContainsKey(row.Key), "tabel hilang setelah plan: " + row.Key);
                Check.Sama(row.Value, after[row.Key], "checksum plan untuk tabel " + row.Key);
            }
        }

        public static void RejectsPartialSchema()
        {
            Db.LoadT22();
            Fixture.ResetT22();
            Db.Exec("ALTER TABLE stock_transfer_details DROP FOREIGN KEY fk_std_tujuan_product");
            string result = RunMigration(null, false, null);
            MustExit(result, 1, "skema parsial kolom tanpa FK harus ditolak");
        }

        public static void RejectsInvalidMappings()
        {
            MakeLegacyWithPendingProduct();
            MustRejectCsv("1,20", "mapping produk dari cabang yang salah");
            MustRejectCsv("1,33", "mapping target bukan retail");
            MustRejectCsv("1,0", "target mapping nol");
            string malformed = Csv("abc,10");
            MustExit(RunMigration(malformed, false, null), 1, "CSV dengan ID nonnumerik");
            string extra = Csv("1,10\n999,10");
            MustExit(RunMigration(extra, false, null), 1, "CSV dengan detail tambahan");
        }

        public static void RejectsExistingWrongTargets()
        {
            AssertPopulatedTargetRejected(20, true, "target produk cabang lain");
            AssertPopulatedTargetRejected(33, false, "target non-retail");
        }

        public static void AcceptsInactiveLegitimateTarget()
        {
            MakeCurrentWithPendingTarget(34);
            string result = RunMigration(null, false, null);
            MustExit(result, 0, "target retail cabang benar yang sudah nonaktif tetap diterima");
            Check.Sama(34, Db.Bulat("SELECT tujuan_product_id FROM stock_transfer_details WHERE id=1"),
                "target nonaktif yang ada tidak berubah");
        }

        public static void InactiveExistingTargetApplyIsValid()
        {
            MakeCurrentWithPendingTarget(34);
            Dictionary<string, string> before = Snapshot();
            string backup = BackupFile();
            MustExit(RunMigration(null, true, backup), 0, "target existing nonaktif tetap sah saat apply tanpa CSV");
            MustExit(RunMigration(Csv("1,34"), true, backup), 0, "CSV identik menerima target existing nonaktif");
            AssertT22Shape();
            Check.Sama(34, Db.Bulat("SELECT tujuan_product_id FROM stock_transfer_details WHERE id=1"), "target nonaktif tidak diganti");
            CompareSnapshots(before, Snapshot(), "apply target existing nonaktif no-op");
        }

        public static void PureV1ApplyPreservesHistory()
        {
            MakePureV1History();
            Dictionary<string, string> before = Snapshot();
            string csv = Csv("2,10\n4,11");
            MustExit(RunMigration(csv, false, null), 0, "plan pure-v1 dengan mapping lengkap");
            AssertV1Shape();
            CompareSnapshots(before, Snapshot(), "plan pure-v1");

            MustExit(RunMigration(csv, true, BackupFile()), 0, "apply pure-v1 dengan histori completed dan ledger");
            AssertT22Shape();
            Check.Sama(10, Db.Bulat("SELECT tujuan_product_id FROM stock_transfer_details WHERE id=2"), "mapping pending produk pertama");
            Check.Sama(11, Db.Bulat("SELECT tujuan_product_id FROM stock_transfer_details WHERE id=4"), "mapping pending produk kedua");
            Check.Sama(2, Db.Jumlah("SELECT COUNT(*) FROM stock_transfer_details WHERE id IN (1,3) AND tujuan_product_id IS NULL"),
                "histori completed dan bahan tidak diberi mapping rekaan");
            Check.Sama("completed", Db.StatusTransfer(1), "status histori completed tetap");
            Check.Sama("pending", Db.StatusTransfer(2), "status pending tetap");
            Check.Sama(6, Db.Jumlah("SELECT COUNT(*) FROM stock_movements"), "keenam ledger v1 tetap ada");
            CompareSnapshots(before, Snapshot(), "apply pure-v1: semua 16 tabel kecuali kolom mapping baru");
        }

        public static void NoCsvBlocksBeforeDdl()
        {
            MakePureV1History();
            Dictionary<string, string> before = Snapshot();
            string plan = RunMigration(null, false, null);
            MustExit(plan, 1, "pending produk tanpa CSV menolak plan");
            Check.Mengandung(plan, "preflight mapping", "penolakan plan berasal dari mapping");
            AssertV1Shape();

            string apply = RunMigration(null, true, BackupFile());
            MustExit(apply, 1, "pending produk tanpa CSV menolak apply sebelum DDL");
            Check.Mengandung(apply, "preflight mapping", "apply berhenti pada preflight mapping");
            AssertV1Shape();
            CompareSnapshots(before, Snapshot(), "penolakan tanpa CSV tidak menulis data");
        }

        public static void PureV1MappingRejections()
        {
            MakePureV1History();
            Dictionary<string, string> before = Snapshot();
            MustExit(RunMigration(Csv("2,10\n4,11"), false, null), 0, "kontrol mapping dua produk sah");

            AssertMappingRejected("2,10\n2,10\n4,11", "duplikat", "detail CSV ganda");
            AssertMappingRejected("2,10", "belum dipetakan", "satu pending produk tidak dipetakan");
            AssertMappingRejected("2,10\n4,11\n999,10", "bukan pending product", "detail tambahan tidak ada");
            AssertMappingRejected("2,10\n4,11\n1,10", "bukan pending product", "histori completed bukan target CSV");
            AssertMappingRejected("2,10\n4,11\n3,10", "bukan pending product", "bahan bukan target CSV");
            AssertMappingRejected("2,1\n4,11", "retail aktif di cabang tujuan", "target cabang asal");
            AssertMappingRejected("2,20\n4,11", "retail aktif di cabang tujuan", "target cabang ketiga");
            AssertMappingRejected("2,31\n4,11", "retail aktif di cabang tujuan", "target FNB di tujuan");
            AssertMappingRejected("2,33\n4,11", "retail aktif di cabang tujuan", "target jasa di tujuan");
            AssertMappingRejected("2,34\n4,11", "retail aktif di cabang tujuan", "mapping baru ke retail nonaktif");
            AssertMappingRejected("2,999999\n4,11", "produk tujuan tidak ada", "target produk tidak ada");
            AssertMappingRejected("2,0\n4,11", "integer > 0", "target nol");
            AssertMappingRejected("2,-1\n4,11", "integer > 0", "target negatif");
            AssertMappingRejected("abc,10\n4,11", "integer > 0", "ID nonnumerik");
            CompareSnapshots(before, Snapshot(), "penolakan CSV pure-v1");
        }

        public static void PendingMaterialWithoutCsv()
        {
            Db.LoadV1();
            Fixture.ResetT22();
            Db.Exec("INSERT INTO stock_transfers (id,nomor_transfer,dari_branch_id,ke_branch_id,user_id,tanggal,status) " +
                "VALUES (1,'MIG-BAHAN',1,2,2,'2026-01-03 10:00:00','pending')");
            Db.Exec("INSERT INTO stock_transfer_details (id,transfer_id,tipe_item,item_id,qty) VALUES (1,1,'material',1,0.35)");
            Dictionary<string, string> before = Snapshot();
            MustExit(RunMigration(null, false, null), 0, "plan pending bahan tidak perlu CSV");
            AssertV1Shape();
            MustExit(RunMigration(null, true, BackupFile()), 0, "apply pending bahan tanpa CSV");
            AssertT22Shape();
            Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM stock_transfer_details WHERE id=1 AND tujuan_product_id IS NULL"), "target bahan tetap NULL");
            CompareSnapshots(before, Snapshot(), "apply bahan tanpa CSV");
        }

        public static void RerunApplyIsIdempotent()
        {
            MakePureV1History();
            string csv = Csv("2,10\n4,11");
            string backup = BackupFile();
            MustExit(RunMigration(csv, true, backup), 0, "apply awal untuk rerun");
            Dictionary<string, string> before = Snapshot();
            MustExit(RunMigration(null, true, backup), 0, "apply ulang tanpa CSV");
            MustExit(RunMigration(csv, true, backup), 0, "apply ulang dengan CSV identik");
            CompareSnapshots(before, Snapshot(), "rerun tidak menambah header/detail/ledger atau mengubah saldo");
            string conflict = RunMigration(Csv("2,11\n4,11"), true, backup);
            MustExit(conflict, 1, "target existing tidak boleh ditimpa");
            Check.Mengandung(conflict, "target existing berbeda", "penolakan konflik target");
            AssertT22Shape();
            Check.Sama(10, Db.Bulat("SELECT tujuan_product_id FROM stock_transfer_details WHERE id=2"), "target pertama tetap");
            Check.Sama(11, Db.Bulat("SELECT tujuan_product_id FROM stock_transfer_details WHERE id=4"), "target kedua tetap");
            Check.Sama(2, Db.Jumlah("SELECT COUNT(*) FROM stock_transfer_details WHERE id IN (1,3) AND tujuan_product_id IS NULL"), "target historis/bahan tetap NULL");
            CompareSnapshots(before, Snapshot(), "penolakan rerun konflik");
        }

        public static void RejectsWrongTypeAndEnum()
        {
            Db.LoadV1();
            Fixture.ResetT22();
            Db.Exec("ALTER TABLE stock_transfer_details ADD COLUMN tujuan_product_id VARCHAR(10) NULL AFTER item_id");
            string wrongType = RunMigration(null, true, BackupFile());
            MustExit(wrongType, 1, "kolom target bertipe salah");
            Check.Mengandung(wrongType, "Tipe stock_transfer_details.tujuan_product_id", "tipe salah didiagnosis");
            Check.Sama("varchar(10)", Db.Teks("SELECT COLUMN_TYPE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='stock_transfer_details' AND COLUMN_NAME='tujuan_product_id'"), "tipe asing tidak diperbaiki diam-diam");
            Check.Sama(SourcesV1, SourceType(), "enum belum diubah setelah struktur ditolak");

            Db.LoadV1();
            Fixture.ResetT22();
            const string foreignEnum = "enum('sale','restock','opname','transfer_in','transfer_out','void','settlement')";
            Db.Exec("ALTER TABLE stock_movements MODIFY COLUMN sumber " + foreignEnum + " NOT NULL");
            string result = RunMigration(null, true, BackupFile());
            MustExit(result, 1, "enum sumber asing");
            Check.Mengandung(result, "Tipe stock_movements.sumber", "enum asing didiagnosis");
            Check.Sama(0, ColumnExists("tujuan_product_id"), "enum asing ditolak sebelum ADD COLUMN");
            Check.Sama(foreignEnum, SourceType(), "enum asing tidak boleh dikurangi");

            Db.LoadT22();
            Fixture.ResetT22();
            Db.Exec("ALTER TABLE stock_movements MODIFY COLUMN sumber ENUM('sale','restock','opname','transfer_in','transfer_out','transfer_cancel','void') NOT NULL");
            MustExit(RunMigration(null, false, null), 1, "transfer_cancel bukan nilai enum terakhir ditolak");

            Db.LoadT22();
            Fixture.ResetT22();
            Db.Exec("ALTER TABLE stock_transfer_details DROP FOREIGN KEY fk_std_tujuan_product");
            Db.Exec("ALTER TABLE stock_transfer_details ADD CONSTRAINT fk_std_tujuan_product FOREIGN KEY (tujuan_product_id) REFERENCES products(id) ON DELETE CASCADE");
            MustExit(RunMigration(null, false, null), 1, "FK target dengan delete rule selain RESTRICT ditolak");
        }

        public static void ForeignKeyRejectsInvalidTarget()
        {
            MakePureV1History();
            MustExit(RunMigration(Csv("2,10\n4,11"), true, BackupFile()), 0, "apply sebelum uji FK nyata");
            AssertT22Shape();
            Dictionary<string, string> before = Snapshot();
            MySqlException insert = Check.Lempar<MySqlException>(() =>
                Db.Exec("INSERT INTO stock_transfer_details (transfer_id,tipe_item,item_id,tujuan_product_id,qty) VALUES (2,'product',1,999999,1.00)"),
                "FK menolak target tidak ada");
            Check.Sama(1452, insert.Number, "kegagalan berasal dari FK child bukan SQL lain");
            MySqlException update = Check.Lempar<MySqlException>(() =>
                Db.Exec("UPDATE stock_transfer_details SET tujuan_product_id=999999 WHERE id=2"), "FK menolak update target yatim");
            Check.Sama(1452, update.Number, "kode FK update");
            MySqlException delete = Check.Lempar<MySqlException>(() => Db.Exec("DELETE FROM products WHERE id=10"),
                "ON DELETE RESTRICT mempertahankan produk target");
            Check.Sama(1451, delete.Number, "kode FK parent RESTRICT");
            Check.Sama(10, Db.Bulat("SELECT tujuan_product_id FROM stock_transfer_details WHERE id=2"), "mapping tetap setelah FK menolak");
            CompareSnapshots(before, Snapshot(), "semua write yang ditolak FK");
        }

        public static void RestrictedUserAlterFails()
        {
            MakePureV1History();
            Dictionary<string, string> before = Snapshot();
            string user = "t22_noalter_" + Guid.NewGuid().ToString("N").Substring(0, 12);
            string password = Guid.NewGuid().ToString("N");
            string account = "'" + user + "'@'%'";
            string config = Path.Combine(Path.GetDirectoryName(Ctx.ConfigPath), "migration-noalter-" + Guid.NewGuid().ToString("N") + ".config");
            MySqlConnectionStringBuilder rootBuilder = new MySqlConnectionStringBuilder(Ctx.ServerConnectionString);
            // run.ps1 initializes only its own TEMP server with an empty root password.
            rootBuilder.UserID = "root";
            rootBuilder.Password = "";
            using (MySqlConnection root = new MySqlConnection(rootBuilder.ConnectionString))
            {
                root.Open();
                using (MySqlCommand create = new MySqlCommand("CREATE USER " + account + " IDENTIFIED BY '" + password + "'", root))
                    create.ExecuteNonQuery();
                try
                {
                    using (MySqlCommand grant = new MySqlCommand("GRANT SELECT, INSERT, UPDATE, DELETE ON `db_uas_pos`.* TO " + account, root))
                        grant.ExecuteNonQuery();
                    MySqlConnectionStringBuilder restricted = new MySqlConnectionStringBuilder(Ctx.ConnectionString);
                    restricted.UserID = user;
                    restricted.Password = password;
                    File.WriteAllText(config, "<configuration><connectionStrings><add name=\"OmniPosDb\" connectionString=\"" +
                        System.Security.SecurityElement.Escape(restricted.ConnectionString) + "\" /></connectionStrings></configuration>", new UTF8Encoding(false));
                    MustExit(RunMigration(Csv("2,10\n4,11"), false, null, config), 0, "akun terbatas lolos preflight read/mapping");
                    string output = RunMigration(Csv("2,10\n4,11"), true, BackupFile(), config);
                    MustExit(output, 1, "akun tanpa ALTER harus gagal apply");
                    Check.Mengandung(output, "GAGAL [DDL column/FK]", "kegagalan mencapai ALTER nyata bukan config/preflight");
                    Check.Benar(output.IndexOf("Migration T-22 selesai", StringComparison.Ordinal) < 0, "gagal ALTER tidak boleh diklaim sukses");
                    AssertV1Shape();
                    CompareSnapshots(before, Snapshot(), "ALTER ditolak tidak mengubah data");
                }
                finally
                {
                    try
                    {
                        using (MySqlCommand drop = new MySqlCommand("DROP USER " + account, root)) drop.ExecuteNonQuery();
                    }
                    finally { if (File.Exists(config)) File.Delete(config); }
                }
            }
        }

        private static void MakePureV1History()
        {
            Db.LoadV1();
            Fixture.ResetT22();
            AssertV1Shape();
            Db.Batch(@"
INSERT INTO shifts (id,branch_id,user_id,waktu_buka,waktu_tutup,modal_awal,uang_sistem,uang_fisik,selisih,status)
VALUES (1,1,3,'2026-01-02 08:00:00','2026-01-02 18:00:00',100.00,200.00,199.00,-1.00,'closed');
INSERT INTO transactions (id,nomor_nota,branch_id,user_id,customer_id,shift_id,waktu,subtotal,diskon,pajak,total_akhir,uang_bayar,kembalian,tipe_bayar,status,label_meja_pelanggan)
VALUES (1,'NOTA-HIST',1,3,1,1,'2026-01-02 09:00:00',4000.00,0.00,400.00,4400.00,5000.00,600.00,'cash','paid','Meja 1');
INSERT INTO transaction_details (id,transaction_id,product_id,qty,harga_satuan,hpp_satuan,subtotal)
VALUES (1,1,1,1.00,4000.00,1234.56,4000.00);
INSERT INTO service_jobs (id,transaction_id,branch_id,nomor_antrean,status,teknisi_user_id,tanggal_masuk,tanggal_selesai,catatan)
VALUES (1,1,1,'HIST-01','selesai',2,'2026-01-02 09:00:00','2026-01-02 09:30:00','Catatan lama  ');
INSERT INTO stock_transfers (id,nomor_transfer,dari_branch_id,ke_branch_id,user_id,tanggal,status) VALUES
(1,'MIG-HIST',1,2,2,'2026-01-02 10:00:00','completed'),
(2,'MIG-PENDING',1,2,2,'2026-01-03 10:00:00','pending');
INSERT INTO stock_transfer_details (id,transfer_id,tipe_item,item_id,qty) VALUES
(1,1,'product',1,3.00),(2,2,'product',1,1.00),(3,2,'material',1,0.35),(4,2,'product',2,2.00);
INSERT INTO stock_movements (id,branch_id,tipe_item,item_id,arah,qty,stok_sebelum,stok_sesudah,sumber,ref_id,nomor_dokumen,keterangan,user_id,waktu) VALUES
(1,1,'product',1,'out',3.00,10.00,7.00,'transfer_out',1,'MIG-HIST','Kirim histori',2,'2026-01-02 10:00:00'),
(2,2,'product',10,'in',3.00,4.00,7.00,'transfer_in',1,'MIG-HIST','Terima histori',6,'2026-01-02 10:05:00'),
(3,1,'product',1,'out',1.00,7.00,6.00,'sale',1,'NOTA-HIST',NULL,3,'2026-01-02 11:00:00'),
(4,1,'material',1,'in',0.35,1.20,1.55,'restock',NULL,'','',2,'2026-01-02 12:00:00'),
(5,1,'material',1,'out',0.10,1.55,1.45,'opname',NULL,NULL,'Rusak  ',NULL,'2026-01-02 13:00:00'),
(6,1,'product',1,'in',1.00,6.00,7.00,'void',1,'NOTA-HIST','Void lama',3,'2026-01-02 14:00:00');
UPDATE products SET stok=7.00 WHERE id IN (1,10);
UPDATE branch_materials SET stok=1.45 WHERE branch_id=1 AND raw_material_id=1;
");
            Check.Sama(16, Db.Jumlah("SELECT COUNT(DISTINCT TABLE_NAME) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE'"), "fixture pure-v1 memiliki 16 tabel");
        }

        private static void AssertMappingRejected(string rows, string diagnostic, string reason)
        {
            string output = RunMigration(Csv(rows), true, BackupFile());
            MustExit(output, 1, reason);
            Check.Mengandung(output, "preflight mapping", reason + " ditolak pada mapping bukan struktur");
            Check.Mengandung(output, diagnostic, reason + " diagnosis");
            AssertV1Shape();
        }

        private static string BackupFile()
        {
            string path = Path.Combine(Ctx.WorkDir, "migration-backup-" + Guid.NewGuid().ToString("N") + ".txt");
            File.WriteAllText(path, "TEMP fixture backup confirmation; not a restore verification");
            return path;
        }

        private static string SourceType()
        {
            return Db.Teks("SELECT COLUMN_TYPE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='stock_movements' AND COLUMN_NAME='sumber'");
        }

        private static void AssertV1Shape()
        {
            Check.Sama(0, ColumnExists("tujuan_product_id"), "kolom target v1 belum boleh berubah");
            Check.Sama(0, Db.Jumlah("SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='stock_transfer_details' AND CONSTRAINT_NAME='fk_std_tujuan_product'"), "FK target v1 belum ada");
            Check.Sama(SourcesV1, SourceType(), "keenam sumber v1 tetap persis");
        }

        private static void AssertT22Shape()
        {
            Check.Sama(1, ColumnExists("tujuan_product_id"), "kolom target T22 ada");
            Check.Sama("YES", Db.Teks("SELECT IS_NULLABLE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='stock_transfer_details' AND COLUMN_NAME='tujuan_product_id'"), "target histori tetap nullable");
            Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE k JOIN information_schema.REFERENTIAL_CONSTRAINTS r ON r.CONSTRAINT_SCHEMA=k.CONSTRAINT_SCHEMA AND r.TABLE_NAME=k.TABLE_NAME AND r.CONSTRAINT_NAME=k.CONSTRAINT_NAME WHERE k.TABLE_SCHEMA=DATABASE() AND k.TABLE_NAME='stock_transfer_details' AND k.CONSTRAINT_NAME='fk_std_tujuan_product' AND k.COLUMN_NAME='tujuan_product_id' AND k.REFERENCED_TABLE_NAME='products' AND k.REFERENCED_COLUMN_NAME='id' AND r.DELETE_RULE='RESTRICT'"), "FK target ke products.id ON DELETE RESTRICT");
            Check.Sama(SourcesT22, SourceType(), "tujuh sumber T22 persis tanpa settlement");
        }

        private static void CompareSnapshots(Dictionary<string, string> before, Dictionary<string, string> after, string reason)
        {
            Check.Sama(before.Count, after.Count, reason + ": jumlah tabel");
            foreach (KeyValuePair<string, string> row in before)
            {
                Check.Benar(after.ContainsKey(row.Key), reason + ": tabel hilang " + row.Key);
                Check.Sama(row.Value, after[row.Key], reason + ": fingerprint/count " + row.Key);
            }
        }

        private static void AssertPopulatedTargetRejected(int target, bool includeCsv, string description)
        {
            MakeCurrentWithPendingTarget(target);
            MustExit(RunMigration(null, false, null), 1, description + " tanpa CSV");
            if (includeCsv)
            {
                string csv = Csv("1," + target);
                MustExit(RunMigration(csv, false, null), 1, description + " dengan CSV cocok");
            }
            else
            {
                string csv = Csv("1," + target);
                MustExit(RunMigration(csv, false, null), 1, description + " dengan CSV cocok");
            }
        }

        private static void MakeLegacyWithPendingProduct()
        {
            Db.LoadV1();
            Fixture.ResetT22();
            Db.Exec("INSERT INTO stock_transfers (id,nomor_transfer,dari_branch_id,ke_branch_id,user_id,tanggal,status) " +
                "VALUES (1,'MIG-UJI-1',1,2,2,NOW(),'pending')");
            Db.Exec("INSERT INTO stock_transfer_details (id,transfer_id,tipe_item,item_id,qty) " +
                "VALUES (1,1,'product',1,1.00)");
        }

        private static void MakeCurrentWithPendingTarget(int target)
        {
            Db.LoadT22();
            Fixture.ResetT22();
            Db.Exec("INSERT INTO stock_transfers (id,nomor_transfer,dari_branch_id,ke_branch_id,user_id,tanggal,status) " +
                "VALUES (1,'MIG-UJI-1',1,2,2,NOW(),'pending')");
            Db.Exec("INSERT INTO stock_transfer_details (id,transfer_id,tipe_item,item_id,tujuan_product_id,qty) " +
                "VALUES (1,1,'product',1,@target,1.00)", Db.P("@target", target));
        }

        private static void MustRejectCsv(string row, string reason)
        {
            MustExit(RunMigration(Csv(row), false, null), 1, reason);
        }

        private static string Csv(string row)
        {
            string path = Path.Combine(Ctx.WorkDir, "mapping-" + Guid.NewGuid().ToString("N") + ".csv");
            File.WriteAllText(path, "detail_id,tujuan_product_id\r\n" + row + "\r\n", new UTF8Encoding(false));
            return path;
        }

        private static string RunMigration(string csv, bool apply, string backup, string config = null)
        {
            string powershell = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),
                "WindowsPowerShell", "v1.0", "powershell.exe");
            if (!File.Exists(powershell)) powershell = "powershell.exe";
            StringBuilder a = new StringBuilder("-NoProfile -ExecutionPolicy Bypass -File ");
            a.Append(Proc.Quote(Ctx.MigrationScript));
            a.Append(" -ConfigPath ").Append(Proc.Quote(config ?? Ctx.ConfigPath));
            if (!string.IsNullOrEmpty(csv)) a.Append(" -MappingCsv ").Append(Proc.Quote(csv));
            if (apply)
            {
                a.Append(" -Apply -BackupPath ").Append(Proc.Quote(backup));
            }
            return Proc.Run(powershell, a.ToString(), Ctx.WorkDir, 30000);
        }

        private static void MustExit(string output, int expected, string reason)
        {
            string prefix = "exit=" + expected.ToString();
            Check.Benar(output.StartsWith(prefix + "\r\n", StringComparison.Ordinal) ||
                output.StartsWith(prefix + "\n", StringComparison.Ordinal), reason + " (hasil proses " + output + ")");
        }

        private static int ColumnExists(string column)
        {
            return Db.Jumlah("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='stock_transfer_details' AND COLUMN_NAME=@c",
                Db.P("@c", column));
        }

        private static Dictionary<string, string> Snapshot()
        {
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
            DataTable tables = Db.Tabel("SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_TYPE='BASE TABLE' ORDER BY TABLE_NAME");
            foreach (DataRow tableRow in tables.Rows)
            {
                string table = Convert.ToString(tableRow["TABLE_NAME"]);
                DataTable cols = Db.Tabel("SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@t ORDER BY ORDINAL_POSITION",
                    Db.P("@t", table));
                List<string> names = new List<string>();
                foreach (DataRow col in cols.Rows) names.Add(Convert.ToString(col["COLUMN_NAME"]));
                if (table == "stock_transfer_details") names.Remove("tujuan_product_id");
                result[table] = Fingerprint(table, names);
            }
            Check.Sama(16, result.Count, "migrasi harus menguji seluruh 16 tabel aplikasi");
            return result;
        }

        private static string Fingerprint(string table, List<string> columns)
        {
            StringBuilder sql = new StringBuilder("SELECT ");
            for (int i = 0; i < columns.Count; i++)
            {
                if (i != 0) sql.Append(',');
                sql.Append('`').Append(columns[i]).Append('`');
            }
            sql.Append(" FROM `").Append(table).Append("` ORDER BY id");
            long count = 0;
            using (MySqlConnection connection = Db.Open())
            using (MySqlCommand command = new MySqlCommand(sql.ToString(), connection))
            using (MySqlDataReader reader = command.ExecuteReader())
            using (SHA256 hash = SHA256.Create())
            {
                byte[] marker = new byte[1];
                while (reader.Read())
                {
                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        marker[0] = reader.IsDBNull(i) ? (byte)0 : (byte)1;
                        hash.TransformBlock(marker, 0, 1, null, 0);
                        if (marker[0] == 0) continue;
                        object value = reader.GetValue(i);
                        string text = value is DateTime
                            ? ((DateTime)value).ToString("yyyy-MM-dd HH:mm:ss.fffffff", CultureInfo.InvariantCulture)
                            : Convert.ToString(value, CultureInfo.InvariantCulture);
                        byte[] bytes = Encoding.UTF8.GetBytes(text);
                        byte[] length = BitConverter.GetBytes((long)bytes.Length);
                        hash.TransformBlock(length, 0, length.Length, null, 0);
                        hash.TransformBlock(bytes, 0, bytes.Length, null, 0);
                    }
                    count++;
                }
                hash.TransformFinalBlock(new byte[0], 0, 0);
                return count.ToString(CultureInfo.InvariantCulture) + ":" + BitConverter.ToString(hash.Hash);
            }
        }
    }
}