using System;
using System.Data;
using System.IO;
using System.Xml;
using MySql.Data.MySqlClient;
using OmniPos.Services;
using OmniPos.Models;

namespace InventoryChecks
{
    internal static class StockChecks
    {
        public static void ProductRestock()
        {
            User bm = Api.Bm1();
            HasilInventaris h = Api.Service().SimpanStokMasuk(bm, Api.Mode(bm.BranchId),
                Api.Restock("product", 1, 3m, null, "UJI-MASUK-1", "stok uji"));
            Check.Benar(h.Berhasil, "restock produk ditolak: " + h.Pesan);
            Check.Sama(13m, Db.SaldoProduk(1), "saldo produk setelah restock");
            Check.Sama(1, Db.JumlahLedger("restock", 1, "product", 1), "jumlah ledger restock");
            DataRow row = Db.Ledger("restock", 1, "product", 1);
            Check.Sama("in", Convert.ToString(row["arah"]), "arah ledger restock");
            Check.Sama(3m, Convert.ToDecimal(row["qty"]), "qty ledger restock");
            Check.Sama(10m, Convert.ToDecimal(row["stok_sebelum"]), "saldo sebelum ledger");
            Check.Sama(13m, Convert.ToDecimal(row["stok_sesudah"]), "saldo sesudah ledger");
            Check.Sama("UJI-MASUK-1", Convert.ToString(row["nomor_dokumen"]), "nomor dokumen ledger");
            Check.Sama(bm.Id, Convert.ToInt32(row["user_id"]), "pengguna ledger");
        }

        public static void MaterialRestockHpp()
        {
            User bm = Api.Bm1();
            HasilInventaris h = Api.Service().SimpanStokMasuk(bm, Api.Mode(bm.BranchId),
                Api.Restock("material", 1, 2m, 3m, "UJI-HPP", "harga bahan"));
            Check.Benar(h.Berhasil, "restock bahan/HPP ditolak: " + h.Pesan);
            Check.Sama(3.20m, Db.SaldoBahan(1, 1), "saldo bahan");
            Check.Sama(3m, Db.HargaBahan(1), "harga bahan baru");
            Check.Sama(3.75m, Db.Hpp(30), "HPP resep cabang asal");
            Check.Sama(7.50m, Db.Hpp(31), "HPP resep cabang tujuan");
            DataRow ledger = Db.Ledger("restock", 1, "material", 1);
            Check.Sama(1.20m, Convert.ToDecimal(ledger["stok_sebelum"]), "saldo awal bahan ledger");
            Check.Sama(3.20m, Convert.ToDecimal(ledger["stok_sesudah"]), "saldo akhir bahan ledger");

            Api.SetFlag("enable_recipe_bom", "0");
            Db.Exec("UPDATE products SET hpp_manual=99.00 WHERE id IN (30,31)");
            HasilInventaris bomOff = Api.Service().SimpanStokMasuk(bm, Api.Mode(bm.BranchId),
                Api.Restock("material", 1, 1m, 4m, "UJI-HPP-OFF", "BOM mati"));
            Check.Benar(bomOff.Berhasil, "restock saat BOM off ditolak: " + bomOff.Pesan);
            Check.Sama(99m, Db.Hpp(30), "HPP produk cabang asal ketika BOM off");
            Check.Sama(99m, Db.Hpp(31), "HPP produk cabang tujuan ketika BOM off");
        }

        public static void MaterialHppRollback()
        {
            string user = "t22_nohpp";
            string dir = Path.Combine(Ctx.WorkDir, "no-hpp-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            Db.ExecServer("CREATE USER 't22_nohpp'@'%' IDENTIFIED BY 't22_nohpp'");
            try
            {
                Db.ExecServer("GRANT SELECT,INSERT,DELETE ON db_uas_pos.* TO 't22_nohpp'@'%'");
                Db.ExecServer("GRANT UPDATE ON db_uas_pos.branch_materials TO 't22_nohpp'@'%'");
                Db.ExecServer("GRANT UPDATE ON db_uas_pos.raw_materials TO 't22_nohpp'@'%'");
                foreach (string file in Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory))
                    File.Copy(file, Path.Combine(dir, Path.GetFileName(file)), true);
                string config = Path.Combine(dir, "InventoryChecks.exe.config");
                XmlDocument xml = new XmlDocument();
                xml.Load(config);
                MySqlConnectionStringBuilder cs = new MySqlConnectionStringBuilder(Ctx.ConnectionString);
                cs.UserID = user;
                cs.Password = user;
                xml.SelectSingleNode("/configuration/connectionStrings/add[@name='OmniPosDb']")
                    .Attributes["connectionString"].Value = cs.ConnectionString;
                xml.Save(config);
                string output = Proc.Run(Path.Combine(dir, "InventoryChecks.exe"), "--stock-price-worker", dir, 15000);
                Check.Benar(output.StartsWith("exit=0\r\n", StringComparison.Ordinal),
                    "restricted account must execute service and reject HPP update: " + output);
                Check.Sama(1.20m, Db.SaldoBahan(1, 1), "saldo bahan harus rollback");
                Check.Sama(2m, Db.HargaBahan(1), "harga beli harus rollback");
                Check.Sama(0m, Db.Hpp(30), "HPP produk pertama harus rollback");
                Check.Sama(0m, Db.Hpp(31), "HPP produk kedua harus rollback");
                Db.TidakAdaLedger("restock", 1, "material", 1);
            }
            finally
            {
                Db.ExecServer("DROP USER IF EXISTS 't22_nohpp'@'%'");
                Directory.Delete(dir, true);
            }
        }

        public static int RunPriceWorker()
        {
            try
            {
                User bm = Api.Bm1();
                HasilInventaris h = Api.Service().SimpanStokMasuk(bm, Api.Mode(1),
                    Api.Restock("material", 1, 0.35m, 3m, "ATOMIC-PRICE", "restricted HPP update"));
                Console.WriteLine(h.Pesan);
                return h.Berhasil ? 1 : 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
                return 2;
            }
        }

        public static void Opname()
        {
            User bm = Api.Bm1();
            HasilInventaris h = Api.Service().SimpanOpname(bm, Api.Mode(bm.BranchId),
                Api.Opname(1, "product", 1, 10m, 7m, "hasil hitung fisik"));
            Check.Benar(h.Berhasil, "opname ditolak: " + h.Pesan);
            Check.Sama(7m, Db.SaldoProduk(1), "saldo setelah opname turun");
            DataRow row = Db.Ledger("opname", 1, "product", 1);
            Check.Sama("out", Convert.ToString(row["arah"]), "arah ledger opname turun");
            Check.Sama(3m, Convert.ToDecimal(row["qty"]), "selisih opname");
            Check.Sama(10m, Convert.ToDecimal(row["stok_sebelum"]), "saldo awal opname");
            Check.Sama(7m, Convert.ToDecimal(row["stok_sesudah"]), "saldo akhir opname");

            HasilInventaris stale = Api.Service().SimpanOpname(bm, Api.Mode(bm.BranchId),
                Api.Opname(1, "product", 1, 10m, 5m, "layar usang"));
            Check.Gagal(stale.Berhasil, "opname dengan stok terlihat usang ditolak");
            Check.Sama(7m, Db.SaldoProduk(1), "stok tidak berubah setelah opname usang");
            Check.Sama(1, Db.JumlahLedger("opname", 1, "product", 1), "ledger opname usang tidak ditulis");
        }

        public static void Authorization()
        {
            InventoryService svc = Api.Service();
            User bm = Api.Bm1();
            Check.Lempar<InvalidOperationException>(
                delegate { svc.AmbilItem(bm, 2, "product"); },
                "BM tidak boleh membaca item cabang lain");
            HasilInventaris cashier = svc.SimpanStokMasuk(Api.Kasir(), Api.Mode(1),
                Api.Restock("product", 1, 1m, null, null, null));
            Check.Gagal(cashier.Berhasil, "kasir tidak boleh melakukan restock");

            Api.SetFlag("enable_retail", "0");
            HasilInventaris disabled = svc.SimpanStokMasuk(bm, Api.Mode(bm.BranchId),
                Api.Restock("product", 1, 1m, null, null, null));
            Check.Gagal(disabled.Berhasil, "flag retail mati harus menolak tulis produk");
            Check.Sama(10m, Db.SaldoProduk(1), "saldo tidak berubah saat flag retail mati");
            Check.Sama(0, Db.JumlahLedger("restock", 1, "product", 1), "tidak ada ledger saat flag mati");
        }

        public static void NumericTextPriceBoundaries()
        {
            User bm = Api.Bm1();
            InventoryService svc = Api.Service();
            foreach (decimal qty in new decimal[] { 0m, -1m, 1.5m })
            {
                Check.Gagal(svc.SimpanStokMasuk(bm, Api.Mode(1),
                    Api.Restock("product", 1, qty, null, null, null)).Berhasil, "qty retail tidak sah " + qty);
                Check.Sama(10m, Db.SaldoProduk(1), "qty retail tidak sah tidak mengubah saldo");
                Check.Sama(0, Db.JumlahLedger("restock", 1, "product", 1), "qty retail tidak sah tanpa ledger");
            }
            Check.Gagal(svc.SimpanStokMasuk(bm, Api.Mode(1),
                Api.Restock("material", 1, 0.001m, null, null, null)).Berhasil, "bahan presisi tiga desimal ditolak");
            Check.Sama(1.20m, Db.SaldoBahan(1, 1), "presisi salah tidak mengubah saldo bahan");

            HasilInventaris good = svc.SimpanStokMasuk(bm, Api.Mode(1),
                Api.Restock("material", 1, 0.35m, null, new string('D', 50), new string('K', 255)));
            Check.Benar(good.Berhasil, good.Pesan);
            Check.Sama(1.55m, Db.SaldoBahan(1, 1), "restock bahan 0.35");
            Check.Sama(2m, Db.HargaBahan(1), "harga null tidak berubah");
            DataRow ledger = Db.Ledger("restock", 1, "material", 1);
            Check.Sama(0.35m, Convert.ToDecimal(ledger["qty"]), "ledger qty bahan 0.35");
            Check.Sama(50, Convert.ToString(ledger["nomor_dokumen"]).Length, "dokumen batas 50 tersimpan");
            Check.Sama(255, Convert.ToString(ledger["keterangan"]).Length, "keterangan batas 255 tersimpan");
            Check.Benar(ledger["ref_id"] == DBNull.Value, "restock ref NULL");
            foreach (PermintaanStokMasuk invalid in new PermintaanStokMasuk[] {
                Api.Restock("product", 1, 1m, null, new string('D', 51), null),
                Api.Restock("product", 1, 1m, null, null, new string('K', 256)) })
            {
                Check.Gagal(svc.SimpanStokMasuk(bm, Api.Mode(1), invalid).Berhasil, "teks melampaui batas ditolak");
                Check.Sama(10m, Db.SaldoProduk(1), "teks salah tanpa perubahan saldo");
                Check.Sama(0, Db.JumlahLedger("restock", 1, "product", 1), "teks salah tanpa ledger");
            }
            foreach (decimal price in new decimal[] { 0m, 35.25m })
            {
                HasilInventaris h = svc.SimpanStokMasuk(bm, Api.Mode(1),
                    Api.Restock("material", 1, 0.01m, price, null, null));
                Check.Benar(h.Berhasil, h.Pesan);
                Check.Sama(price, Db.HargaBahan(1), "harga eksplisit tersimpan termasuk nol");
                Check.Sama(decimal.Round(price * 1.25m, 2, MidpointRounding.AwayFromZero), Db.Hpp(30), "HPP cabang1 rounded");
                Check.Sama(decimal.Round(price * 2.50m, 2, MidpointRounding.AwayFromZero), Db.Hpp(31), "HPP cabang2 rounded");
            }
            Db.Exec("UPDATE products SET stok=99999998 WHERE id=1");
            Check.Benar(svc.SimpanStokMasuk(bm, Api.Mode(1), Api.Restock("product", 1, 1m, null, null, null)).Berhasil,
                "batas retail tepat diterima");
            Check.Sama(99999999m, Db.SaldoProduk(1), "saldo batas retail");
            Check.Gagal(svc.SimpanStokMasuk(bm, Api.Mode(1), Api.Restock("product", 1, 1m, null, null, null)).Berhasil,
                "overflow retail ditolak");
            Check.Sama(99999999m, Db.SaldoProduk(1), "overflow retail tidak mengubah saldo");
            Db.Exec("UPDATE branch_materials SET stok=99999999.98 WHERE branch_id=1 AND raw_material_id=1");
            Check.Benar(svc.SimpanStokMasuk(bm, Api.Mode(1), Api.Restock("material", 1, 0.01m, null, null, null)).Berhasil,
                "batas bahan tepat diterima");
            Check.Gagal(svc.SimpanStokMasuk(bm, Api.Mode(1), Api.Restock("material", 1, 0.01m, null, null, null)).Berhasil,
                "overflow bahan ditolak");
            Check.Sama(99999999.99m, Db.SaldoBahan(1, 1), "saldo batas bahan");
        }

        public static void OpnameMatrixAndStaleBom()
        {
            foreach (decimal physical in new decimal[] { 8m, 12m, 0m, 10m })
            {
                Fixture.Reset();
                User bm = Api.Bm1();
                HasilInventaris h = Api.Service().SimpanOpname(bm, Api.Mode(1),
                    Api.Opname(1, "product", 1, 10m, physical, physical == 10m ? null : new string('R', 255)));
                Check.Benar(h.Berhasil, h.Pesan);
                Check.Sama(physical, Db.SaldoProduk(1), "saldo opname fisik " + physical);
                Check.Sama(physical == 10m ? 0 : 1, Db.JumlahLedger("opname", 1, "product", 1), "ledger delta opname");
                if (physical != 10m)
                {
                    DataRow row = Db.Ledger("opname", 1, "product", 1);
                    Check.Sama(Math.Abs(physical - 10m), Convert.ToDecimal(row["qty"]), "qty delta opname");
                    Check.Sama(physical > 10m ? "in" : "out", Convert.ToString(row["arah"]), "arah delta opname");
                    Check.Benar(row["ref_id"] == DBNull.Value && row["nomor_dokumen"] == DBNull.Value, "opname tanpa header/ref/dokumen");
                }
            }
            Fixture.Reset();
            User actor = Api.Bm1();
            foreach (string reason in new string[] { "   ", new string('R', 256) })
            {
                Check.Gagal(Api.Service().SimpanOpname(actor, Api.Mode(1), Api.Opname(1, "product", 1, 10m, 8m, reason)).Berhasil,
                    "alasan kosong/terlalu panjang ditolak");
                Check.Sama(10m, Db.SaldoProduk(1), "alasan tidak sah tanpa perubahan saldo");
                Check.Sama(0, Db.JumlahLedger("opname", 1, "product", 1), "alasan tidak sah tanpa ledger");
            }
            PengaturanAplikasi stale = Api.Mode(1);
            Api.SetFlag("enable_recipe_bom", "0");
            HasilInventaris rejected = Api.Service().SimpanStokMasuk(actor, stale,
                Api.Restock("material", 1, 0.35m, 3m, null, null));
            Check.Gagal(rejected.Berhasil, "mode BOM basi pada perubahan harga ditolak");
            Check.Sama(2m, Db.HargaBahan(1), "BOM basi tidak mengubah harga");
            Check.Sama(1.20m, Db.SaldoBahan(1, 1), "BOM basi tidak mengubah saldo");
            Db.TidakAdaLedger("restock", 1, "material", 1);
            Api.SetFlag("enable_recipe_bom", "1");
            HasilInventaris overflow = Api.Service().SimpanStokMasuk(actor, Api.Mode(1),
                Api.Restock("material", 1, 0.35m, 9999999999.99m, null, null));
            Check.Gagal(overflow.Berhasil, "HPP overflow ditolak atomik");
            Check.Sama(2m, Db.HargaBahan(1), "overflow HPP mengembalikan harga");
            Check.Sama(0m, Db.Hpp(30), "overflow HPP mengembalikan cache pertama");
            Check.Sama(0m, Db.Hpp(31), "overflow HPP mengembalikan cache kedua");
            Db.TidakAdaLedger("restock", 1, "material", 1);
        }
    }
}