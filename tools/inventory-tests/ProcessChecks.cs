using System;
using System.IO;
using System.Threading;
using System.Diagnostics;
using OmniPos.Models;
using System.Globalization;
using System.Data;

namespace InventoryChecks
{
    internal static class ProcessChecks
    {
        public static void ConcurrentRace()
        {
            string dir = Path.Combine(Ctx.WorkDir, "race-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            string go = Path.Combine(dir, "go");
            string r1 = Path.Combine(dir, "ready-1");
            string r2 = Path.Combine(dir, "ready-2");
            string o1 = Path.Combine(dir, "result-1");
            string o2 = Path.Combine(dir, "result-2");
            Process p1 = StartWorker(dir, r1, go, o1);
            Process p2 = StartWorker(dir, r2, go, o2);
            try
            {
                WaitFile(r1, 15000);
                WaitFile(r2, 15000);
                File.WriteAllText(go, "go");
                Check.Benar(p1.WaitForExit(30000), "race child 1 timeout");
                Check.Benar(p2.WaitForExit(30000), "race child 2 timeout");
                Check.Sama(0, p1.ExitCode, "race child 1 process exit");
                Check.Sama(0, p2.ExitCode, "race child 2 process exit");

                string a = File.ReadAllText(o1).Trim();
                string b = File.ReadAllText(o2).Trim();
                int successes = (a.StartsWith("OK|", StringComparison.Ordinal) ? 1 : 0) +
                    (b.StartsWith("OK|", StringComparison.Ordinal) ? 1 : 0);
                int rejected = (a.StartsWith("FAIL|", StringComparison.Ordinal) ? 1 : 0) +
                    (b.StartsWith("FAIL|", StringComparison.Ordinal) ? 1 : 0);
                Check.Sama(1, successes, "tepat satu transfer balapan berhasil");
                Check.Sama(1, rejected, "tepat satu transfer balapan ditolak");
                Check.Sama(3m, Db.SaldoProduk(1), "saldo asal setelah dua proses meminta 7 dari 10");
                Check.Sama(4m, Db.SaldoProduk(10), "saldo tujuan belum diterima");
                Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM stock_transfers"), "satu header balapan");
                Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM stock_movements WHERE sumber='transfer_out'"), "satu ledger keluar balapan");
                Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM stock_transfer_details"), "satu detail balapan");
            }
            finally
            {
                try { if (!p1.HasExited) p1.Kill(); } catch { }
                try { if (!p2.HasExited) p2.Kill(); } catch { }
                p1.Dispose();
                p2.Dispose();
                try { Directory.Delete(dir, true); } catch { }
            }
        }

        public static void ConcurrentSendNumbers()
        {
            string[] results = RunPair("send-number", "send-number", 0);
            Check.Benar(results[0].StartsWith("OK|", StringComparison.Ordinal), "kirim cukup stok pertama: " + results[0]);
            Check.Benar(results[1].StartsWith("OK|", StringComparison.Ordinal), "kirim cukup stok kedua: " + results[1]);
            Check.Sama(4m, Db.SaldoProduk(1), "dua kirim qty3 dari stok10");
            Check.Sama(4m, Db.SaldoProduk(10), "nomor paralel belum menerima tujuan");
            Check.Sama(2, Db.Jumlah("SELECT COUNT(*) FROM stock_transfers WHERE status='pending'"), "dua header pending");
            Check.Sama(2, Db.Jumlah("SELECT COUNT(*) FROM stock_transfer_details WHERE qty=3 AND item_id=1 AND tujuan_product_id=10"), "dua detail kirim");
            Check.Sama(2, Db.Jumlah("SELECT COUNT(*) FROM stock_movements WHERE sumber='transfer_out' AND qty=3"), "dua ledger kirim");
            DataTable headers = Db.Tabel("SELECT id,nomor_transfer FROM stock_transfers ORDER BY nomor_transfer");
            Check.Sama(2, headers.Rows.Count, "dua nomor tersimpan");
            string first = Convert.ToString(headers.Rows[0]["nomor_transfer"]);
            string second = Convert.ToString(headers.Rows[1]["nomor_transfer"]);
            Check.Benar(first.StartsWith("TRF-01-", StringComparison.Ordinal) && first.EndsWith("-0001", StringComparison.Ordinal), "nomor awal format tanggal dan urutan");
            Check.Sama(first.Substring(0, first.Length - 4) + "0002", second, "nomor kedua unik dan berurutan");
            for (int i = 0; i < results.Length; i++)
            {
                string[] fields = results[i].Split('|');
                Check.Sama(3, fields.Length, "hasil worker menyertakan id dan nomor");
                int id = int.Parse(fields[1], CultureInfo.InvariantCulture);
                Check.Sama(fields[2], Db.Teks("SELECT nomor_transfer FROM stock_transfers WHERE id=@id", Db.P("@id", id)), "nomor hasil sama dengan header commit");
                Check.Sama(1, Db.JumlahLedgerRef("transfer_out", id), "ledger per header paralel");
            }
            Check.Benar(results[0].Split('|')[1] != results[1].Split('|')[1], "id hasil kirim berbeda");
        }

        public static void DoubleReceiveRace()
        {
            int id = PendingTransfer();
            AssertOneWinner(RunPair("receive", "receive", id));
            Check.Sama("completed", Db.StatusTransfer(id), "race dua penerima completed");
            Check.Sama(7m, Db.SaldoProduk(1), "asal tidak dipulihkan dua penerima");
            Check.Sama(7m, Db.SaldoProduk(10), "tujuan bertambah hanya sekali");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_in", id), "satu ledger penerimaan race");
            Check.Sama(0, Db.JumlahLedgerRef("transfer_cancel", id), "tidak ada pembatalan");
            AssertTerminalLedger("transfer_in", 2, 10, id, 4m, 7m);
        }

        public static void ReceiveCancelRace()
        {
            int id = PendingTransfer();
            AssertOneWinner(RunPair("receive", "cancel", id));
            string status = Db.StatusTransfer(id);
            Check.Benar(status == "completed" || status == "cancelled", "race harus terminal");
            bool received = status == "completed";
            Check.Sama(received ? 7m : 10m, Db.SaldoProduk(1), "asal sesuai pemenang finalisasi");
            Check.Sama(received ? 7m : 4m, Db.SaldoProduk(10), "tujuan sesuai pemenang finalisasi");
            Check.Sama(received ? 1 : 0, Db.JumlahLedgerRef("transfer_in", id), "ledger terima sesuai status");
            Check.Sama(received ? 0 : 1, Db.JumlahLedgerRef("transfer_cancel", id), "ledger batal sesuai status");
            Check.Sama(1, Db.JumlahLedgerRef("transfer_out", id), "ledger asal tetap satu");
            AssertTerminalLedger(received ? "transfer_in" : "transfer_cancel", received ? 2 : 1,
                received ? 10 : 1, id, received ? 4m : 7m, received ? 7m : 10m);
        }

        private static int PendingTransfer()
        {
            HasilInventaris h = Api.Service().KirimTransfer(Api.Bm1(), Api.Mode(1), Api.TransferSatuProduk(3m));
            Check.Benar(h.Berhasil && h.TransferId.HasValue, "fixture pending race: " + h.Pesan);
            return h.TransferId.Value;
        }

        private static void AssertOneWinner(string[] results)
        {
            int success = 0;
            int rejected = 0;
            foreach (string result in results)
            {
                if (result.StartsWith("OK|", StringComparison.Ordinal)) success++;
                else if (result.StartsWith("FAIL|", StringComparison.Ordinal)) rejected++;
                else throw new InvalidOperationException("hasil race tidak valid: " + result);
            }
            Check.Sama(1, success, "tepat satu finalisasi berhasil");
            Check.Sama(1, rejected, "tepat satu finalisasi ditolak");
        }

        private static void AssertTerminalLedger(string source, int branch, int item, int id, decimal before, decimal after)
        {
            DataRow row = Db.Ledger(source, branch, "product", item);
            Check.Sama(id, Convert.ToInt32(row["ref_id"]), "referensi terminal race");
            Check.Sama(3m, Convert.ToDecimal(row["qty"]), "qty terminal race");
            Check.Sama(before, Convert.ToDecimal(row["stok_sebelum"]), "snapshot sebelum race");
            Check.Sama(after, Convert.ToDecimal(row["stok_sesudah"]), "snapshot sesudah race");
            Check.Sama("in", Convert.ToString(row["arah"]), "arah terminal race");
        }

        private static string[] RunPair(string mode1, string mode2, int id)
        {
            string dir = Path.Combine(Ctx.WorkDir, "race-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            string go = Path.Combine(dir, "go");
            string r1 = Path.Combine(dir, "ready-1");
            string r2 = Path.Combine(dir, "ready-2");
            string o1 = Path.Combine(dir, "result-1");
            string o2 = Path.Combine(dir, "result-2");
            Process p1 = null;
            Process p2 = null;
            try
            {
                p1 = StartModeWorker(dir, mode1, r1, go, o1, id);
                p2 = StartModeWorker(dir, mode2, r2, go, o2, id);
                WaitFile(r1, 15000);
                WaitFile(r2, 15000);
                File.WriteAllText(go, "go");
                Check.Benar(p1.WaitForExit(30000), "worker pertama timeout");
                Check.Benar(p2.WaitForExit(30000), "worker kedua timeout");
                Check.Sama(0, p1.ExitCode, "exit worker pertama");
                Check.Sama(0, p2.ExitCode, "exit worker kedua");
                return new[] { File.ReadAllText(o1).Trim(), File.ReadAllText(o2).Trim() };
            }
            finally
            {
                StopWorker(p1);
                StopWorker(p2);
                try { Directory.Delete(dir, true); } catch { }
            }
        }

        private static void StopWorker(Process p)
        {
            if (p == null) return;
            try { if (!p.HasExited) { p.Kill(); p.WaitForExit(5000); } }
            finally { p.Dispose(); }
        }

        private static Process StartModeWorker(string dir, string mode, string ready, string go, string result, int id)
        {
            string arguments = "--worker " + mode + " " + Proc.Quote(ready) + " " + Proc.Quote(go) + " " + Proc.Quote(result);
            if (mode == "receive" || mode == "cancel") arguments += " " + id.ToString(CultureInfo.InvariantCulture);
            return Proc.Start(Ctx.ExePath, arguments, dir);
        }

        public static int RunWorker(string[] args)
        {
            if (args.Length < 5) return 2;
            string mode = args[1];
            bool finalize = mode == "receive" || mode == "cancel";
            if (finalize ? args.Length != 6 : args.Length != 5 || (mode != "race" && mode != "send-number")) return 2;
            string ready = args[2];
            string go = args[3];
            string result = args[4];
            try
            {
                File.WriteAllText(ready, "ready");
                DateTime deadline = DateTime.UtcNow.AddSeconds(20);
                while (!File.Exists(go) && DateTime.UtcNow < deadline) Thread.Sleep(10);
                if (!File.Exists(go)) throw new TimeoutException("barrier file tidak dibuat");
                HasilInventaris h;
                if (finalize)
                {
                    int id = int.Parse(args[5], CultureInfo.InvariantCulture);
                    h = mode == "receive" ? Api.Service().TerimaTransfer(Api.Bm2(), 2, id)
                        : Api.Service().BatalkanTransfer(Api.Bm1(), 1, id);
                }
                else
                {
                    User bm = Api.Bm1();
                    h = Api.Service().KirimTransfer(bm, Api.Mode(bm.BranchId),
                        Api.TransferSatuProduk(mode == "race" ? 7m : 3m));
                }
                if (h.Berhasil && h.TransferId.HasValue)
                {
                    File.WriteAllText(result, "OK|" + h.TransferId.Value + "|" + h.NomorDokumen);
                }
                else
                {
                    File.WriteAllText(result, "FAIL|" + h.Pesan);
                }
                return 0;
            }
            catch (Exception ex)
            {
                File.WriteAllText(result, "ERROR|" + ex);
                return 1;
            }
        }

        private static Process StartWorker(string work, string ready, string go, string result)
        {
            string arguments = "--worker race " + Proc.Quote(ready) + " " + Proc.Quote(go) + " " + Proc.Quote(result);
            return Proc.Start(Ctx.ExePath, arguments, work);
        }

        private static void WaitFile(string path, int milliseconds)
        {
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(milliseconds);
            while (!File.Exists(path) && DateTime.UtcNow < deadline) Thread.Sleep(20);
            Check.Benar(File.Exists(path), "worker tidak siap: " + path);
        }
    }
}