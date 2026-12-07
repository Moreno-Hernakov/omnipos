using System;
using System.Data;
using OmniPos.Models;
using OmniPos.Services;
using MySql.Data.MySqlClient;

namespace InventoryChecks
{
    internal static class TransferChecks
    {
        public static void SendReceive()
        {
            User asal = Api.Bm1();
            User tujuan = Api.Bm2();
            InventoryService svc = Api.Service();
            HasilInventaris kirim = svc.KirimTransfer(asal, Api.Mode(asal.BranchId),
                Api.TransferSatuProduk(3m));
            Check.Benar(kirim.Berhasil && kirim.TransferId.HasValue, "transfer gagal dikirim: " + kirim.Pesan);
            int id = kirim.TransferId.Value;
            Check.Sama(7m, Db.SaldoProduk(1), "saldo asal setelah kirim");
            Check.Sama(4m, Db.SaldoProduk(10), "saldo tujuan tetap sebelum terima");
            Check.Sama("pending", Db.StatusTransfer(id), "status setelah kirim");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_out", id), "ledger keluar transfer");
            DataRow outRow = Db.Ledger("transfer_out", 1, "product", 1);
            Check.Sama(3m, Convert.ToDecimal(outRow["qty"]), "qty transfer keluar");
            Check.Sama(id, Convert.ToInt32(outRow["ref_id"]), "referensi ledger keluar");

            HasilInventaris terima = svc.TerimaTransfer(tujuan, 2, id);
            Check.Benar(terima.Berhasil, "transfer gagal diterima: " + terima.Pesan);
            Check.Sama("completed", Db.StatusTransfer(id), "status setelah diterima");
            Check.Sama(7m, Db.SaldoProduk(10), "saldo cabang tujuan setelah diterima");
            Check.Sama(7m, Db.SaldoProduk(1), "saldo cabang asal setelah diterima");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_in", id), "ledger masuk transfer");
            DataRow inRow = Db.Ledger("transfer_in", 2, "product", 10);
            Check.Sama(4m, Convert.ToDecimal(inRow["stok_sebelum"]), "saldo awal penerimaan");
            Check.Sama(7m, Convert.ToDecimal(inRow["stok_sesudah"]), "saldo akhir penerimaan");
            Check.Sama("completed", svc.AmbilDetailTransfer(tujuan, 2, id).Status, "status API detail");
        }

        public static void CancelRestores()
        {
            User bm = Api.Bm1();
            InventoryService svc = Api.Service();
            HasilInventaris h = svc.KirimTransfer(bm, Api.Mode(bm.BranchId),
                Api.TransferSatuProduk(2m));
            Check.Benar(h.Berhasil && h.TransferId.HasValue, "transfer uji pembatalan gagal");
            int id = h.TransferId.Value;
            Check.Sama(8m, Db.SaldoProduk(1), "saldo asal sesudah dikirim");
            HasilInventaris cancel = svc.BatalkanTransfer(bm, 1, id);
            Check.Benar(cancel.Berhasil, "pembatalan transfer gagal: " + cancel.Pesan);
            Check.Sama("cancelled", Db.StatusTransfer(id), "status sesudah batal");
            Check.Sama(10m, Db.SaldoProduk(1), "saldo asal dipulihkan");
            Check.Sama(4m, Db.SaldoProduk(10), "saldo tujuan tidak berubah saat batal");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_cancel", id), "ledger pemulihan transfer");
            DataRow restore = Db.Ledger("transfer_cancel", 1, "product", 1);
            Check.Sama("in", Convert.ToString(restore["arah"]), "arah ledger pemulihan");
            Check.Sama(8m, Convert.ToDecimal(restore["stok_sebelum"]), "saldo sebelum pemulihan");
            Check.Sama(10m, Convert.ToDecimal(restore["stok_sesudah"]), "saldo sesudah pemulihan");
        }

        public static void CancelRestoresWhenDestinationInvalid()
        {
            foreach (string tujuan in new[] { "salah-cabang", "kosong", "bukan-retail", "hilang" })
            {
                Fixture.Reset();
                int id = Send(Api.TransferSatuProduk(2m));
                if (tujuan == "salah-cabang" || tujuan == "kosong")
                {
                    Db.Exec(
                        "UPDATE stock_transfer_details SET tujuan_product_id=@target WHERE transfer_id=@id",
                        Db.P("@target", tujuan == "salah-cabang" ? (object)20 : DBNull.Value),
                        Db.P("@id", id));
                }
                else if (tujuan == "bukan-retail")
                {
                    Db.Exec("UPDATE products SET tipe='service' WHERE id=10");
                }
                else
                {
                    using (MySqlConnection koneksi = Db.Open())
                    {
                        try
                        {
                            using (MySqlCommand nonaktifkan = new MySqlCommand("SET FOREIGN_KEY_CHECKS=0", koneksi))
                                nonaktifkan.ExecuteNonQuery();
                            using (MySqlCommand hapus = new MySqlCommand("DELETE FROM products WHERE id=10", koneksi))
                                hapus.ExecuteNonQuery();
                        }
                        finally
                        {
                            using (MySqlCommand aktifkan = new MySqlCommand("SET FOREIGN_KEY_CHECKS=1", koneksi))
                                aktifkan.ExecuteNonQuery();
                        }
                    }
                }

                AssertFinalRejected(id, true, "tujuan " + tujuan + " tetap ditolak saat terima");
                string detailSebelum = Db.Checksum("stock_transfer_details", "id", "transfer_id", "tipe_item", "item_id", "tujuan_product_id", "qty");
                string ledgerSebelum = Db.Checksum("stock_movements", "id", "ref_id", "qty", "stok_sebelum", "stok_sesudah");
                Check.Gagal(Api.Service().BatalkanTransfer(Api.Bm2(), 2, id).Berhasil,
                    "cabang tujuan tidak berhak membatalkan " + tujuan);
                Check.Sama(ledgerSebelum, Db.Checksum("stock_movements", "id", "ref_id", "qty", "stok_sebelum", "stok_sesudah"),
                    "penolakan hak tidak mengubah ledger");

                HasilInventaris cancel = Api.Service().BatalkanTransfer(Api.Bm1(), 1, id);

                Check.Benar(cancel.Berhasil, "cancel pending tetap pulih walau tujuan invalid: " + cancel.Pesan);
                Check.Sama("cancelled", Db.StatusTransfer(id), "transfer tujuan invalid menjadi cancelled");
                Check.Sama(10m, Db.SaldoProduk(1), "cancel pulihkan saldo asal berdasarkan ledger");
                if (tujuan == "hilang")
                    Check.Sama(0, Db.Jumlah("SELECT COUNT(*) FROM products WHERE id=10"), "cancel tidak membuat ulang target hilang");
                else
                    Check.Sama(4m, Db.SaldoProduk(10), "cancel tidak menambah produk tujuan cabang dua");
                Check.Sama(0m, Db.SaldoProduk(20), "cancel tidak menyentuh produk pada cabang lain");
                Check.Sama(1, Db.JumlahLedgerRef("transfer_cancel", id), "satu ledger pemulihan asal");
                Check.Sama(0, Db.JumlahLedgerRef("transfer_in", id), "cancel tanpa ledger penerimaan");
                AssertLedger("transfer_cancel", 1, "product", 1, id, 2m, 8m, 10m);
                Check.Sama(detailSebelum, Db.Checksum("stock_transfer_details", "id", "transfer_id", "tipe_item", "item_id", "tujuan_product_id", "qty"),
                    "cancel tidak menulis ulang pasangan detail yang salah");
                string sesudah = State();
                Check.Gagal(Api.Service().BatalkanTransfer(Api.Bm1(), 1, id).Berhasil, "cancel ulang ditolak " + tujuan);
                Check.Sama(sesudah, State(), "cancel ulang tidak menggandakan pemulihan " + tujuan);
                Console.WriteLine("CHECK cancel destination=" + tujuan + " receive=rejected origin=10 cancel-ledger=1");
            }
        }

        public static void ValidationAtomicity()
        {
            User bm = Api.Bm1();
            InventoryService svc = Api.Service();

            HasilInventaris invalidTarget = svc.KirimTransfer(bm, Api.Mode(bm.BranchId),
                Api.TransferSatuProduk(1, 2, 1, 20, 1m));
            Check.Gagal(invalidTarget.Berhasil, "produk target cabang lain harus ditolak");
            Check.Sama(10m, Db.SaldoProduk(1), "saldo asal setelah target invalid");
            Check.Sama(0, Db.Jumlah("SELECT COUNT(*) FROM stock_transfers"), "header tidak dibuat target invalid");
            Check.Sama(0, Db.Jumlah("SELECT COUNT(*) FROM stock_movements"), "ledger tidak ditulis target invalid");

            PermintaanTransfer banyak = new PermintaanTransfer();
            banyak.CabangAsalId = 1;
            banyak.CabangTujuanId = 2;
            banyak.Detail.Add(Api.Baris("product", 1, 10, 2m));
            banyak.Detail.Add(Api.Baris("material", 1, null, 2m));
            HasilInventaris kurang = svc.KirimTransfer(bm, Api.Mode(bm.BranchId), banyak);
            Check.Gagal(kurang.Berhasil, "baris yang kurang stok harus menolak seluruh transfer");
            Check.Sama(10m, Db.SaldoProduk(1), "produk tidak terpotong saat baris lain gagal");
            Check.Sama(1.20m, Db.SaldoBahan(1, 1), "bahan tidak terpotong saat baris lain gagal");
            Check.Sama(0, Db.Jumlah("SELECT COUNT(*) FROM stock_transfers"), "header tidak dibuat saat gagal");
            Check.Sama(0, Db.Jumlah("SELECT COUNT(*) FROM stock_movements"), "ledger tidak dibuat saat gagal");
        }

        public static void AggregatesMultipleSourcesToOneDestination()
        {
            PermintaanTransfer p = Api.TransferSatuProduk(2m);
            p.Detail.Add(Api.Baris("product", 2, 10, 3m));
            decimal harga = Db.Angka("SELECT harga_jual FROM products WHERE id=10");
            decimal hpp = Db.Hpp(10);
            int id = Send(p);
            Check.Sama(8m, Db.SaldoProduk(1), "sumber pertama dikurangi");
            Check.Sama(7m, Db.SaldoProduk(2), "sumber kedua dikurangi");
            Check.Sama(2, Db.JumlahLedgerRef("transfer_out", id), "ledger per sumber");
            Check.Benar(Api.Service().TerimaTransfer(Api.Bm2(), 2, id).Berhasil, "terima agregat");
            Check.Sama(9m, Db.SaldoProduk(10), "target menerima jumlah kedua sumber");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_in", id), "satu ledger target agregat");
            AssertLedger("transfer_in", 2, "product", 10, id, 5m, 4m, 9m);
            Check.Sama(harga, Db.Angka("SELECT harga_jual FROM products WHERE id=10"), "harga target tetap");
            Check.Sama(hpp, Db.Hpp(10), "HPP target tetap");
        }

        public static void NormalizesDuplicateSources()
        {
            PermintaanTransfer p = Api.TransferSatuProduk(2m);
            p.Detail.Add(Api.Baris("product", 1, 10, 3m));
            p.Detail.Add(Api.Baris("material", 1, null, 0.30m));
            p.Detail.Add(Api.Baris("material", 1, null, 0.40m));
            int id = Send(p);
            Check.Sama(2, Db.Jumlah("SELECT COUNT(*) FROM stock_transfer_details WHERE transfer_id=@id", Db.P("@id", id)), "detail sumber dinormalisasi");
            Check.Sama(5m, Db.Angka("SELECT qty FROM stock_transfer_details WHERE transfer_id=@id AND tipe_item='product'", Db.P("@id", id)), "qty produk gabungan");
            Check.Sama(0.70m, Db.Angka("SELECT qty FROM stock_transfer_details WHERE transfer_id=@id AND tipe_item='material'", Db.P("@id", id)), "qty bahan gabungan");
            Check.Sama(5m, Db.SaldoProduk(1), "produk dipotong sekali");
            Check.Sama(0.50m, Db.SaldoBahan(1, 1), "bahan dipotong sekali");
            Check.Sama(2, Db.JumlahLedgerRef("transfer_out", id), "ledger sumber dinormalisasi");
            AssertLedger("transfer_out", 1, "product", 1, id, 5m, 10m, 5m);
            AssertLedger("transfer_out", 1, "material", 1, id, 0.70m, 1.20m, 0.50m);
        }

        public static void RejectsConflictingDuplicateMapping()
        {
            PermintaanTransfer p = Api.TransferSatuProduk(1m);
            p.Detail.Add(Api.Baris("product", 1, 11, 1m));
            RejectDraft(p, "sumber sama dengan mapping berbeda");
            p = Api.TransferSatuProduk(1m);
            p.Detail[0].ProdukTujuanId = null;
            RejectDraft(p, "produk tanpa target");
            p = MaterialDraft(0.20m);
            p.Detail[0].ProdukTujuanId = 10;
            RejectDraft(p, "bahan dengan target produk");
            RejectDraft(Api.TransferSatuProduk(1, 1, 1, 2, 1m), "cabang sama");
            RejectDraft(Api.TransferSatuProduk(1, 2, 1, 34, 1m), "target nonaktif");
            RejectDraft(Api.TransferSatuProduk(1.5m), "qty retail pecahan");
            RejectDraft(MaterialDraft(0.001m), "qty bahan lebih dua desimal");
            RejectDraft(Api.TransferSatuProduk(0m), "qty nol");
            RejectDraft(Api.TransferSatuProduk(-1m), "qty negatif");
            RejectDraft(Api.TransferSatuProduk(1, 2, 1, 10, 99999999m), "qty gabungan melampaui saldo");
            p = Api.TransferSatuProduk(99999999m);
            p.Detail.Add(Api.Baris("product", 1, 10, 1m));
            RejectDraft(p, "qty duplikat melampaui batas");
        }

        public static void MaterialTargetWithoutBalance()
        {
            Check.Benar(!Db.AdaSaldoBahan(2, 1), "saldo bahan tujuan awal belum ada");
            int id = Send(MaterialDraft(0.50m));
            Check.Sama(0.70m, Db.SaldoBahan(1, 1), "bahan asal sesudah kirim");
            Check.Benar(!Db.AdaSaldoBahan(2, 1), "kirim belum membuat saldo tujuan");
            Check.Benar(Api.Service().TerimaTransfer(Api.Bm2(), 2, id).Berhasil, "terima membuat saldo bahan tujuan");
            Check.Benar(Db.AdaSaldoBahan(2, 1), "saldo bahan tujuan dibuat");
            Check.Sama(0.50m, Db.SaldoBahan(2, 1), "saldo bahan tujuan");
            Check.Sama("completed", Db.StatusTransfer(id), "status bahan diterima");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_in", id), "ledger bahan tujuan tunggal");
            AssertLedger("transfer_in", 2, "material", 1, id, 0.50m, 0m, 0.50m);
        }

        public static void FinalRepeatRejected()
        {
            int completed = Send(Api.TransferSatuProduk(3m));
            Check.Benar(Api.Service().TerimaTransfer(Api.Bm2(), 2, completed).Berhasil, "terima awal");
            string before = State();
            Check.Gagal(Api.Service().TerimaTransfer(Api.Bm2(), 2, completed).Berhasil, "terima ulang");
            Check.Gagal(Api.Service().BatalkanTransfer(Api.Bm1(), 1, completed).Berhasil, "batal setelah completed");
            Check.Sama(before, State(), "completed tidak dapat difinalisasi ulang");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_in", completed), "ledger terima tidak ganda");
            int cancelled = Send(Api.TransferSatuProduk(2m));
            Check.Benar(Api.Service().BatalkanTransfer(Api.Bm1(), 1, cancelled).Berhasil, "batal awal");
            before = State();
            Check.Gagal(Api.Service().BatalkanTransfer(Api.Bm1(), 1, cancelled).Berhasil, "batal ulang");
            Check.Gagal(Api.Service().TerimaTransfer(Api.Bm2(), 2, cancelled).Berhasil, "terima setelah cancelled");
            Check.Sama(before, State(), "cancelled tidak dapat difinalisasi ulang");
            Check.Sama(7m, Db.SaldoProduk(1), "pemulihan tidak ganda");
            Check.Sama(7m, Db.SaldoProduk(10), "penerimaan tidak ganda");
            Check.Sama("cancelled", Db.StatusTransfer(cancelled), "status batal tetap");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_cancel", cancelled), "ledger batal tunggal");
        }

        public static void OverflowReceiveCancel()
        {
            foreach (bool material in new[] { false, true })
            {
                Fixture.Reset();
                int id = Send(material ? MaterialDraft(0.50m) : Api.TransferSatuProduk(3m));
                if (material)
                    Db.Exec("INSERT INTO branch_materials(branch_id,raw_material_id,stok) VALUES(2,1,99999999.99)");
                else
                    Db.Exec("UPDATE products SET stok=99999999 WHERE id=10");
                AssertFinalRejected(id, true, "overflow tujuan " + material);
                if (material)
                    Db.Exec("UPDATE branch_materials SET stok=99999999.99 WHERE branch_id=1 AND raw_material_id=1");
                else
                    Db.Exec("UPDATE products SET stok=99999999 WHERE id=1");
                AssertFinalRejected(id, false, "overflow pemulihan " + material);
            }
        }

        public static void RejectsCorruptOriginalLedger()
        {
            string[] changes = {
                "DELETE FROM stock_movements WHERE ref_id=@id AND sumber='transfer_out'",
                "UPDATE stock_movements SET stok_sebelum=2,stok_sesudah=-1 WHERE ref_id=@id",
                "UPDATE stock_movements SET stok_sebelum=10.50,stok_sesudah=7.50 WHERE ref_id=@id",
                "UPDATE stock_movements SET stok_sesudah=6 WHERE ref_id=@id",
                "UPDATE stock_movements SET stok_sebelum=99999999.99,stok_sesudah=99999996.99 WHERE ref_id=@id",
                "UPDATE stock_movements SET branch_id=2 WHERE ref_id=@id",
                "UPDATE stock_movements SET nomor_dokumen='BUKAN-NOMOR-ASLI' WHERE ref_id=@id",
                "UPDATE stock_movements SET ref_id=NULL WHERE ref_id=@id"
            };
            foreach (string change in changes)
            {
                Fixture.Reset();
                int id = Send(Api.TransferSatuProduk(3m));
                Db.Exec(change, Db.P("@id", id));
                AssertFinalRejected(id, true, change);
                AssertFinalRejected(id, false, change);
                Check.Sama(7m, Db.SaldoProduk(1), "ledger rusak tidak memulihkan asal");
                Check.Sama(4m, Db.SaldoProduk(10), "ledger rusak tidak menambah tujuan");
            }
        }

        public static void AllowsInactiveAfterDispatch()
        {
            int receive = Send(Api.TransferSatuProduk(3m));
            int cancel = Send(Api.TransferSatuProduk(2m));
            Db.Exec("UPDATE products SET is_active=0 WHERE id IN (1,10)");
            Check.Benar(Api.Service().TerimaTransfer(Api.Bm2(), 2, receive).Berhasil, "terima produk nonaktif sesudah kirim");
            Check.Benar(Api.Service().BatalkanTransfer(Api.Bm1(), 1, cancel).Berhasil, "pulihkan produk nonaktif sesudah kirim");
            Check.Sama(7m, Db.SaldoProduk(1), "saldo asal nonaktif dipulihkan sekali");
            Check.Sama(7m, Db.SaldoProduk(10), "saldo target nonaktif diterima");
            Check.Sama("completed", Db.StatusTransfer(receive), "status terima nonaktif");
            Check.Sama("cancelled", Db.StatusTransfer(cancel), "status batal nonaktif");
            AssertLedger("transfer_in", 2, "product", 10, receive, 3m, 4m, 7m);
            AssertLedger("transfer_cancel", 1, "product", 1, cancel, 2m, 5m, 7m);
        }

        public static void CancellationUsesCurrentBalance()
        {
            int id = Send(Api.TransferSatuProduk(3m));
            User bm = Api.Bm1();
            Check.Benar(Api.Service().SimpanOpname(bm, Api.Mode(1),
                Api.Opname(1, "product", 1, 7m, 4m, "perubahan setelah kirim")).Berhasil, "opname sesudah kirim");
            Check.Benar(Api.Service().BatalkanTransfer(bm, 1, id).Berhasil, "batal memakai saldo kini");
            Check.Sama(7m, Db.SaldoProduk(1), "saldo kini ditambah qty asli, bukan ditimpa 10");
            Check.Sama(4m, Db.SaldoProduk(10), "tujuan tetap");
            Check.Sama("cancelled", Db.StatusTransfer(id), "status pemulihan");
            AssertLedger("transfer_cancel", 1, "product", 1, id, 3m, 4m, 7m);
        }

        public static void SqlRollbackAtomicity()
        {
            int receive = Send(Api.TransferSatuProduk(3m));
            int cancel = Send(Api.TransferSatuProduk(2m));
            string before = State();
            string account = Db.Teks("SELECT CURRENT_USER()");
            try
            {
                MovementInsertPrivilege(account, false);
                Check.Gagal(Api.Service().KirimTransfer(Api.Bm1(), Api.Mode(1), Api.TransferSatuProduk(1m)).Berhasil, "SQL ledger kirim harus gagal");
                Check.Sama(before, State(), "rollback kirim mencakup header/detail/saldo/ledger");
                Check.Gagal(Api.Service().TerimaTransfer(Api.Bm2(), 2, receive).Berhasil, "SQL ledger terima harus gagal");
                Check.Sama(before, State(), "rollback terima mencakup status/saldo/ledger");
                Check.Gagal(Api.Service().BatalkanTransfer(Api.Bm1(), 1, cancel).Berhasil, "SQL ledger batal harus gagal");
                Check.Sama(before, State(), "rollback batal mencakup status/saldo/ledger");
            }
            finally
            {
                MovementInsertPrivilege(account, true);
            }
            Check.Benar(Api.Service().TerimaTransfer(Api.Bm2(), 2, receive).Berhasil, "fixture terima valid setelah izin dipulihkan");
            Check.Benar(Api.Service().BatalkanTransfer(Api.Bm1(), 1, cancel).Berhasil, "fixture batal valid setelah izin dipulihkan");
            Check.Sama(7m, Db.SaldoProduk(1), "saldo setelah pemulihan izin");
            Check.Sama(7m, Db.SaldoProduk(10), "tujuan setelah pemulihan izin");
        }

        private static void MovementInsertPrivilege(string account, bool enabled)
        {
            int at = account.LastIndexOf('@');
            Check.Benar(at > 0, "akun SQL uji harus user@host");
            string quoted = "'" + account.Substring(0, at).Replace("'", "''") + "'@'" + account.Substring(at + 1).Replace("'", "''") + "'";
            string sql = enabled
                ? "GRANT INSERT ON db_uas_pos.* TO " + quoted + "; REVOKE INSERT ON db_uas_pos.stock_transfers FROM " + quoted + "; REVOKE INSERT ON db_uas_pos.stock_transfer_details FROM " + quoted
                : "GRANT INSERT ON db_uas_pos.stock_transfers TO " + quoted + "; GRANT INSERT ON db_uas_pos.stock_transfer_details TO " + quoted + "; REVOKE INSERT ON db_uas_pos.* FROM " + quoted;
            Db.BatchServer(sql);
        }

        private static int Send(PermintaanTransfer p)
        {
            HasilInventaris h = Api.Service().KirimTransfer(Api.Bm1(), Api.Mode(1), p);
            Check.Benar(h.Berhasil && h.TransferId.HasValue, "fixture transfer gagal: " + h.Pesan);
            return h.TransferId.Value;
        }

        private static PermintaanTransfer MaterialDraft(decimal qty)
        {
            PermintaanTransfer p = new PermintaanTransfer { CabangAsalId = 1, CabangTujuanId = 2 };

            p.Detail.Add(Api.Baris("material", 1, null, qty));
            return p;
        }
        public static void RejectsChangedSourceIdentity()
        {
            int id = Send(Api.TransferSatuProduk(3m));
            Db.Exec("UPDATE products SET branch_id=2 WHERE id=1");
            AssertFinalRejected(id, true, "cabang sumber berubah");
            AssertFinalRejected(id, false, "cabang sumber berubah saat batal");
            Check.Sama(7m, Db.SaldoProduk(1), "saldo tidak berubah saat identitas sumber berubah");
        }

        private static void RejectDraft(PermintaanTransfer p, string label)
        {
            string before = State();
            Check.Gagal(Api.Service().KirimTransfer(Api.Bm1(), Api.Mode(1), p).Berhasil, label);
            Check.Sama(before, State(), label + " tanpa perubahan");
        }

        private static void AssertFinalRejected(int id, bool receive, string label)
        {
            string before = State();
            HasilInventaris h = receive ? Api.Service().TerimaTransfer(Api.Bm2(), 2, id)
                : Api.Service().BatalkanTransfer(Api.Bm1(), 1, id);
            Check.Gagal(h.Berhasil, label);
            Check.Sama("pending", Db.StatusTransfer(id), label + " tetap pending");
            Check.Sama(before, State(), label + " atomik");
        }

        private static void AssertLedger(string source, int branch, string type, int item, int id, decimal qty, decimal before, decimal after)
        {
            DataRow r = Db.Ledger(source, branch, type, item);
            Check.Sama(id, Convert.ToInt32(r["ref_id"]), "referensi ledger");
            Check.Sama(qty, Convert.ToDecimal(r["qty"]), "qty ledger");
            Check.Sama(before, Convert.ToDecimal(r["stok_sebelum"]), "snapshot sebelum");
            Check.Sama(after, Convert.ToDecimal(r["stok_sesudah"]), "snapshot sesudah");
            Check.Sama(source == "transfer_out" ? "out" : "in", Convert.ToString(r["arah"]), "arah ledger");
        }

        private static string State()
        {
            return Db.Checksum("stock_transfers", "id", "nomor_transfer", "dari_branch_id", "ke_branch_id", "user_id", "tanggal", "status") +
                Db.Checksum("stock_transfer_details", "id", "transfer_id", "tipe_item", "item_id", "tujuan_product_id", "qty") +
                Db.Checksum("stock_movements", "id", "branch_id", "tipe_item", "item_id", "arah", "qty", "stok_sebelum", "stok_sesudah", "sumber", "ref_id", "nomor_dokumen", "keterangan", "user_id", "waktu") +
                Db.Checksum("products", "id", "branch_id", "stok", "harga_jual", "hpp_manual", "is_active") +
                Db.Checksum("branch_materials", "id", "branch_id", "raw_material_id", "stok");
        }
    }
}