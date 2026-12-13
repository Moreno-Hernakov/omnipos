using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using OmniPos.Controls;
using OmniPos.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace InventoryChecks
{
    internal static class RaymondChecks
    {
        private static PermintaanTransaksi Cart(int product, decimal qty, bool hold = false, int branch = 1)
        {
            PermintaanTransaksi p = new PermintaanTransaksi { BranchId = branch, IsHold = hold,
                PersenPajak = 10m, TipeBayar = "cash", UangBayar = 100000m };
            p.Items.Add(new ItemKeranjang { ProductId = product, Qty = qty, HargaSatuan = 1m });
            return p;
        }

        private static void Open(User user, int branch = 1)
        {
            HasilShift h = new ShiftService().BukaShift(user, branch, 1000m);
            Check.Benar(h.Berhasil, h.Pesan);
        }

        private static Transaksi Save(User user, PermintaanTransaksi p)
        {
            HasilTransaksi h = new TransactionService().SimpanTransaksi(user, Api.Mode(p.BranchId), p);
            Check.Benar(h.Berhasil, h.Pesan);
            return h.DataTransaksi;
        }

        public static void Payments()
        {
            User kasir = Api.Kasir(); Open(kasir);
            foreach (string method in new[] { "cash", "qris", "transfer" })
            {
                PermintaanTransaksi p = Cart(1, 2m); p.Diskon = 1000m; p.TipeBayar = method;
                Transaksi t = Save(kasir, p);
                Check.Sama(8000m, t.Subtotal, "price is loaded from DB, not caller");
                Check.Sama(700m, t.Pajak, "tax after discount");
                Check.Sama(7700m, t.TotalAkhir, "checkout total");
                Check.Sama(method == "cash" ? 92300m : 0m, t.Kembalian, "cash/noncash change");
                Check.Benar(!t.CustomerId.HasValue, "walk-in remains optional");
                Check.Sama("paid", Db.Teks("SELECT status FROM transactions WHERE id=" + t.Id), "paid persisted");
            }
            Check.Sama(4m, Db.Angka("SELECT stok FROM products WHERE id=1"), "three sales decrement once each");
            Check.Sama(3, Db.Bulat("SELECT COUNT(*) FROM stock_movements WHERE sumber='sale'"), "all sales audited");
            HasilShift close = new ShiftService().TutupShift(kasir, Db.Bulat("SELECT id FROM shifts"), 8600m);
            Check.Benar(close.Berhasil, close.Pesan);
            Check.Sama(7700m, close.DataShift.TotalTunai, "cash only in till");
            Check.Sama(15400m, close.DataShift.TotalNonTunai, "both noncash methods");
            Check.Sama(8700m, close.DataShift.UangSistem, "opening float plus cash net");
            Check.Sama(-100m, close.DataShift.Selisih, "blind close deficit");
            Check.Gagal(new ShiftService().TutupShift(kasir, close.DataShift.Id, 8600m).Berhasil, "close only once");
        }

        public static void Rollback()
        {
            User kasir = Api.Kasir(); TransactionService s = new TransactionService();
            Check.Gagal(s.SimpanTransaksi(kasir, Api.Mode(1), Cart(1, 1m)).Berhasil, "shift required");
            Open(kasir);
            PermintaanTransaksi p = Cart(1, 2m); p.Items.Add(new ItemKeranjang { ProductId = 2, Qty = 99m });
            Check.Gagal(s.SimpanTransaksi(kasir, Api.Mode(1), p).Berhasil, "late item insufficient");
            Check.Sama(10m, Db.Angka("SELECT stok FROM products WHERE id=1"), "first item rolled back");
            Check.Sama(0, Db.Bulat("SELECT COUNT(*) FROM transactions"), "header rolled back");
            Check.Sama(0, Db.Bulat("SELECT COUNT(*) FROM transaction_details"), "details rolled back");
            Check.Sama(0, Db.Bulat("SELECT COUNT(*) FROM stock_movements"), "ledger rolled back");
            Db.Exec("CREATE TRIGGER reject_sale BEFORE INSERT ON stock_movements FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='forced rollback'");
            try { Check.Gagal(s.SimpanTransaksi(kasir, Api.Mode(1), Cart(1, 1m)).Berhasil, "ledger error rejects checkout"); }
            finally { Db.Exec("DROP TRIGGER reject_sale"); }
            Check.Sama(10m, Db.Angka("SELECT stok FROM products WHERE id=1"), "ledger failure restores stock");
            Check.Sama(0, Db.Bulat("SELECT COUNT(*) FROM transactions"), "ledger failure restores header");
            p = Cart(1, 1m); p.CustomerId = 999;
            Check.Gagal(s.SimpanTransaksi(kasir, Api.Mode(1), p).Berhasil, "unknown member rejected");
            p = Cart(32, 1m);
            Check.Gagal(s.SimpanTransaksi(kasir, Api.Mode(1), p).Berhasil, "inactive product rejected");
        }

        public static void HoldVoid()
        {
            User kasir = Api.Kasir(); Open(kasir); TransactionService s = new TransactionService();
            Transaksi hold = Save(kasir, Cart(1, 2m, true));
            Check.Sama(8m, Db.Angka("SELECT stok FROM products WHERE id=1"), "hold reserves stock");
            PermintaanPelunasanHold pay = new PermintaanPelunasanHold { TransactionId = hold.Id, PersenPajak = 10m, TipeBayar = "qris" };
            Check.Benar(s.LunasiHold(kasir, Api.Mode(1), pay).Berhasil, "hold settles");
            Check.Gagal(s.LunasiHold(kasir, Api.Mode(1), pay).Berhasil, "no double settlement");
            Check.Sama(8m, Db.Angka("SELECT stok FROM products WHERE id=1"), "settlement does not decrement again");
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM stock_movements WHERE sumber='sale'"), "one sale ledger");
            Check.Gagal(s.VoidTransaksi(kasir, hold.Id).Berhasil, "cashier cannot void paid");
            Check.Benar(s.VoidTransaksi(Api.Bm1(), hold.Id).Berhasil, "manager void");
            Check.Gagal(s.VoidTransaksi(Api.Bm1(), hold.Id).Berhasil, "void once");
            Check.Sama(10m, Db.Angka("SELECT stok FROM products WHERE id=1"), "void returns original stock");
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM stock_movements WHERE sumber='void'"), "one return ledger");
        }

        public static void Bom()
        {
            Db.Exec("UPDATE branch_materials SET stok=10 WHERE id=1");
            User kasir = Api.Kasir(); Open(kasir);
            Transaksi sale = Save(kasir, Cart(30, 2m));
            Check.Sama(7.5m, Db.Angka("SELECT stok FROM branch_materials WHERE id=1"), "BOM cuts 1.25 x 2");
            Check.Sama(2.5m, sale.Details[0].HppSatuan, "HPP snapshot");
            Db.Exec("UPDATE product_recipes SET takaran=2 WHERE id=1");
            Check.Benar(new TransactionService().VoidTransaksi(Api.Bm1(), sale.Id).Berhasil, "void after recipe edit");
            Check.Sama(10m, Db.Angka("SELECT stok FROM branch_materials WHERE id=1"), "void uses original ledger not new recipe");
            Check.Sama(0m, Db.Angka("SELECT stok FROM products WHERE id=30"), "no finished-menu stock");
        }

        public static void ServiceLifecycle()
        {
            User kasir = Api.Login("kasir2", "kasir123"); Open(kasir, 2);
            Transaksi t = Save(kasir, Cart(33, 2m, true, 2));
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM service_jobs"), "one job per note, not per quantity");
            Check.Sama(0, Db.Bulat("SELECT COUNT(*) FROM stock_movements"), "service never cuts stock");
            int job = Db.Bulat("SELECT id FROM service_jobs"); ServisService s = new ServisService();
            Check.Gagal(s.UbahStatus(Api.Kasir(), job, "dikerjakan").Berhasil, "cross-branch service denied");
            Check.Gagal(s.UbahStatus(kasir, job, "diambil").Berhasil, "cannot skip lifecycle");
            Check.Benar(s.SimpanTeknisiDanCatatan(kasir, job, kasir.Id, "Catatan pengujian").Berhasil, "assign technician");
            foreach (string status in new[] { "dikerjakan", "selesai", "diambil" })
                Check.Benar(s.UbahStatus(kasir, job, status).Berhasil, "transition " + status);
            Check.Gagal(s.UbahStatus(kasir, job, "dikerjakan").Berhasil, "terminal state protected");
            Check.Gagal(s.SimpanTeknisiDanCatatan(kasir, job, null, "ubah").Berhasil, "terminal notes protected");
            Check.Benar(new TransactionService().LunasiHold(kasir, Api.Mode(2), new PermintaanPelunasanHold {
                TransactionId = t.Id, TipeBayar = "cash", UangBayar = 50000m, PersenPajak = 10m }).Berhasil, "service settlement");
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM service_jobs"), "settlement does not duplicate job");
        }

        public static void DisabledUser()
        {
            User kasir = Api.Kasir(); Open(kasir);
            Db.Exec("UPDATE users SET is_active=0 WHERE id=3");
            Check.Gagal(new TransactionService().SimpanTransaksi(kasir, Api.Mode(1), Cart(1, 1m)).Berhasil,
                "disabled user cannot checkout using stale session");
        }

        public static void StaleFlags()
        {
            User kasir = Api.Kasir(); PengaturanAplikasi stale = Api.Mode(1); Open(kasir);
            Api.SetFlag("enable_retail", "0");
            Check.Gagal(new TransactionService().SimpanTransaksi(kasir, stale, Cart(1, 1m)).Berhasil,
                "disabled retail cannot be sold from stale catalog");
        }

        public static void FractionalRetail()
        {
            User kasir = Api.Kasir(); Open(kasir);
            Check.Gagal(new TransactionService().SimpanTransaksi(kasir, Api.Mode(1), Cart(1, 1.5m)).Berhasil,
                "retail is whole units across sale and inventory");
        }

        public static void ShiftBranch()
        {
            User admin = Api.Admin(); Open(admin, 1);
            Check.Gagal(new TransactionService().SimpanTransaksi(admin, Api.Mode(2), Cart(10, 1m, false, 2)).Berhasil,
                "branch two cannot post cash to branch one shift");
        }

        public static void VoidClosedShift()
        {
            User kasir = Api.Kasir(); Open(kasir); Transaksi sale = Save(kasir, Cart(1, 1m));
            int shift = sale.ShiftId.Value;
            Check.Benar(new ShiftService().TutupShift(kasir, shift, 5400m).Berhasil, "close shift before later void");
            HasilTransaksi result = new TransactionService().VoidTransaksi(Api.Bm1(), sale.Id);
            if (result.Berhasil)
            {
                decimal cashNow = Db.Angka("SELECT COALESCE(SUM(total_akhir),0) FROM transactions WHERE shift_id=" + shift + " AND status='paid' AND tipe_bayar='cash'");
                Check.Sama(1000m + cashNow, Db.Angka("SELECT uang_sistem FROM shifts WHERE id=" + shift),
                    "later void must not silently desynchronize closed reconciliation");
            }
        }

        public static void Reprint()
        {
            User kasir = Api.Kasir(); Open(kasir); Transaksi sale = Save(kasir, Cart(1, 1m));
            StrukService s = new StrukService(); string error;
            foreach (int width in new[] { 58, 80 })
            {
                DataStruk data = s.SiapkanDataCetakUlang(kasir, sale.Id, out error);
                Check.Benar(data != null && data.IsCetakUlang, error);
                using (PrintDocument doc = new StrukPrinter().BuatDokumen(data, width))
                using (Bitmap image = new Bitmap(doc.DefaultPageSettings.PaperSize.Width, doc.DefaultPageSettings.PaperSize.Height))
                using (Graphics g = Graphics.FromImage(image))
                {
                    g.Clear(Color.White);
                    Rectangle page = new Rectangle(0, 0, image.Width, image.Height);
                    Rectangle margin = Rectangle.Inflate(page, -12, -12);
                    PrintPageEventArgs args = new PrintPageEventArgs(g, margin, page, doc.DefaultPageSettings);
                    typeof(PrintDocument).GetMethod("OnPrintPage", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(doc, new object[] { args });
                    image.Save(Path.Combine(Ctx.ArtifactDir, "receipt-" + width + ".png"));
                    Check.Benar(!args.HasMorePages, "receipt rendered on one roll page");
                }
            }
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM transactions"), "reprint never creates a note");
            Check.Sama(9m, Db.Angka("SELECT stok FROM products WHERE id=1"), "reprint never cuts stock");
        }

        public static void UiJourney()
        {
            using (DialogPlan dialogs = new DialogPlan())
            using (MainForm form = new MainForm())
            {
                form.Pengguna = Api.Kasir(); form.Show(); Ui.Pump(80);
                Ui.Klik(Ui.MenuButton(form, "shift"));
                UcShift shift = (UcShift)Ui.Wajib<Panel>(form, "panelKonten").Controls[0];
                Ui.Wajib<NumericUpDown>(shift, "numericUpDownModalAwal").Value = 1000m;
                Ui.Klik(Ui.Wajib<Button>(shift, "buttonBukaShift"));
                Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM shifts WHERE status='open'"), "shift UI persists open");
                Ui.Klik(Ui.MenuButton(form, "kasir"));
                UcKasir cashier = (UcKasir)Ui.Wajib<Panel>(form, "panelKonten").Controls[0];
                Ui.Wajib<TextBox>(cashier, "textBoxCari").Text = "RTM-UJI-1";
                DataGridView catalog = Ui.Wajib<DataGridView>(cashier, "dataGridViewKatalog");
                catalog.Rows[0].Selected = true;
                Ui.Klik(Ui.Wajib<Button>(cashier, "buttonTambahKeranjang"));
                Ui.Klik(Ui.Wajib<Button>(cashier, "buttonTambahQty"));
                Ui.Wajib<NumericUpDown>(cashier, "numericUpDownUangBayar").Value = 10000m;
                Ui.SimpanGambar(form, Path.Combine(Ctx.ArtifactDir, "raymond-cashier.png"));
                dialogs.HarapOk("Transaksi Berhasil");
                bool previewSeen = false;
                using (Timer timer = new Timer { Interval = 80 })
                {
                    timer.Tick += delegate {
                        foreach (Form open in Application.OpenForms)
                        {
                            StrukPreviewForm preview = open as StrukPreviewForm;
                            if (preview == null) continue;
                            previewSeen = true;
                            Ui.SimpanGambar(preview, Path.Combine(Ctx.ArtifactDir, "raymond-preview.png"));
                            preview.Close(); break;
                        }
                    };
                    timer.Start(); Ui.Klik(Ui.Wajib<Button>(cashier, "buttonBayar")); timer.Stop();
                }
                Check.Benar(previewSeen, "payment opens actual receipt preview");
                Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM transactions WHERE status='paid'"), "UI payment persisted");
                Check.Sama(8m, Db.Angka("SELECT stok FROM products WHERE id=1"), "UI cart quantity reaches ledger");
                Ui.Klik(Ui.MenuButton(form, "shift"));
                shift = (UcShift)Ui.Wajib<Panel>(form, "panelKonten").Controls[0];
                Ui.Klik(Ui.Wajib<Button>(shift, "buttonMulaiTutup"));
                Check.Benar(!Ui.Wajib<Label>(shift, "labelRekapSistem").Visible, "blind close hides expected amount");
                Ui.Wajib<NumericUpDown>(shift, "numericUpDownUangFisik").Value = 9800m;
                dialogs.HarapYa("Konfirmasi Tutup Shift");
                Ui.Klik(Ui.Wajib<Button>(shift, "buttonTutupHitung"));
                Check.Sama(9800m, Db.Angka("SELECT uang_sistem FROM shifts"), "UI reconciliation");
                Ui.SimpanGambar(form, Path.Combine(Ctx.ArtifactDir, "raymond-shift-close.png"));
                Check.Sama(0, dialogs.TidakDikenal.Count, "no unexpected dialogs");
            }
        }

        public static void ShiftPdf()
        {
            User kasir = Api.Kasir(); Open(kasir);
            string folder = Path.Combine(Application.StartupPath, "Laporan");
            string[] sebelum = Directory.Exists(folder) ? Directory.GetFiles(folder, "*.pdf") : new string[0];
            using (DialogPlan dialogs = new DialogPlan())
            using (Form host = new Form { Width = 1200, Height = 800 })
            using (UcShift shift = new UcShift { Dock = DockStyle.Fill })
            {
                host.Controls.Add(shift); host.Show(); shift.AturData(kasir, Api.Mode(1));
                Ui.Klik(Ui.Wajib<Button>(shift, "buttonMulaiTutup"));
                Ui.Wajib<NumericUpDown>(shift, "numericUpDownUangFisik").Value = 1000m;
                dialogs.HarapYa("Konfirmasi Tutup Shift"); Ui.Klik(Ui.Wajib<Button>(shift, "buttonTutupHitung"));
                Ui.Klik(Ui.Wajib<Button>(shift, "buttonCetakRekap"));
                Check.Sama(0, dialogs.TidakDikenal.Count, "shift PDF must export instead of showing integration placeholder");
                string[] sesudah = Directory.GetFiles(folder, "*.pdf");
                Check.Sama(sebelum.Length + 1, sesudah.Length, "shift button creates exactly one PDF");
                foreach (string path in sesudah)
                {
                    if (Array.IndexOf(sebelum, path) >= 0) continue;
                    byte[] pdf = File.ReadAllBytes(path);
                    Check.Benar(pdf.Length > 100 && System.Text.Encoding.ASCII.GetString(pdf, 0, 5) == "%PDF-", "shift export is a nonempty PDF");
                    File.Copy(path, Path.Combine(Ctx.ArtifactDir, Path.GetFileName(path)), true);
                }
            }
        }
        public static void ZeroTaxHoldUi()
        {
            User kasir = Api.Kasir(); Open(kasir);
            PermintaanTransaksi p = Cart(1, 1m, true); p.PersenPajak = 0m;
            Transaksi note = Save(kasir, p);
            using (DialogPlan dialogs = new DialogPlan())
            using (Form host = new Form { Width = 1200, Height = 800 })
            using (UcKasir cashier = new UcKasir { Dock = DockStyle.Fill })
            {
                host.Controls.Add(cashier); host.Show(); cashier.AturData(kasir, Api.Mode(1));
                using (Timer timer = new Timer { Interval = 50 })
                {
                    timer.Tick += delegate {
                        foreach (Form form in Application.OpenForms)
                        {
                            DaftarNotaForm list = form as DaftarNotaForm;
                            if (list == null) continue;
                            DataGridView grid = Ui.Wajib<DataGridView>(list, "dataGridViewNota");
                            grid.Rows[0].Selected = true;
                            timer.Stop(); Ui.Klik(Ui.Wajib<Button>(list, "buttonBukaLunasi")); break;
                        }
                    };
                    timer.Start(); Ui.Klik(Ui.Wajib<Button>(cashier, "buttonDaftarNota")); timer.Stop();
                }
                Ui.SimpanGambar(host, Path.Combine(Ctx.ArtifactDir, "raymond-zero-tax-hold.png"));
                Check.Sama(0m, Ui.Wajib<NumericUpDown>(cashier, "numericUpDownPajak").Value,
                    "reopening hold must preserve explicitly zero tax");
                Check.Sama(0, dialogs.TidakDikenal.Count, "hold dialog has no errors");
            }
        }

        public static void VoidService()
        {
            User kasir = Api.Login("kasir2", "kasir123"); Open(kasir, 2);
            Transaksi note = Save(kasir, Cart(33, 1m, true, 2));
            Check.Benar(new TransactionService().VoidTransaksi(kasir, note.Id).Berhasil, "void service hold");
            Check.Sama("batal", Db.Teks("SELECT status FROM service_jobs"), "void must cancel queued work atomically");
        }

        public static void MoneyPrecision()
        {
            User kasir = Api.Kasir(); Open(kasir);
            PermintaanTransaksi p = Cart(1, 1m); p.Diskon = 0.005m; p.PersenPajak = 0m;
            HasilTransaksi h = new TransactionService().SimpanTransaksi(kasir, Api.Mode(1), p);
            if (!h.Berhasil) return;
            Transaksi t = h.DataTransaksi;
            Check.Sama(t.Subtotal - t.Diskon + t.Pajak, t.TotalAkhir, "stored monetary columns must reconcile");
            Check.Sama(t.UangBayar - t.TotalAkhir, t.Kembalian, "stored cash change must reconcile");
        }

        public static void FractionalStockDrift()
        {
            User kasir = Api.Kasir(); Open(kasir);
            HasilTransaksi h = new TransactionService().SimpanTransaksi(kasir, Api.Mode(1), Cart(1, 1.005m));
            if (!h.Berhasil) return;
            Check.Benar(new TransactionService().VoidTransaksi(Api.Bm1(), h.DataTransaksi.Id).Berhasil, "void fractional sale");
            Check.Sama(10m, Db.Angka("SELECT stok FROM products WHERE id=1"), "sale then void must restore exact original stock");
        }

        public static void CloseDuringCheckout()
        {
            User kasir = Api.Kasir(); Open(kasir);
            int shiftId = Db.Bulat("SELECT id FROM shifts");
            HasilTransaksi sale = null;
            HasilShift close = null;
            using (MySql.Data.MySqlClient.MySqlConnection blocker = Db.Open())
            using (MySql.Data.MySqlClient.MySqlTransaction tx = blocker.BeginTransaction())
            {
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand("SELECT id FROM products WHERE id=1 FOR UPDATE", blocker, tx))
                    cmd.ExecuteScalar();
                System.Threading.Tasks.Task worker = System.Threading.Tasks.Task.Run(() => {
                    sale = new TransactionService().SimpanTransaksi(kasir, Api.Mode(1), Cart(1, 1m));
                });
                System.Threading.Tasks.Task closeWorker = null;
                try
                {
                    DateTime deadline = DateTime.UtcNow.AddSeconds(5);
                    bool waiting = false;
                    while (DateTime.UtcNow < deadline)
                    {
                        waiting = Db.Bulat("SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE ID<>CONNECTION_ID() AND INFO LIKE '%FROM products%FOR UPDATE%'") > 0;
                        if (waiting) break;
                        System.Threading.Thread.Sleep(20);
                    }
                    Check.Benar(waiting, "checkout has read open shift and is blocked at product lock");
                    closeWorker = System.Threading.Tasks.Task.Run(() => {
                        close = new ShiftService().TutupShift(Api.Bm1(), shiftId, 5400m);
                    });
                    DateTime closeDeadline = DateTime.UtcNow.AddSeconds(5);
                    bool closeWaiting = false;
                    while (DateTime.UtcNow < closeDeadline)
                    {
                        closeWaiting = Db.Bulat("SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE ID<>CONNECTION_ID() AND INFO LIKE '%FROM shifts%FOR UPDATE%'") > 0;
                        if (closeWaiting) break;
                        System.Threading.Thread.Sleep(20);
                    }
                    Check.Benar(closeWaiting, "close shift blocks waiting for active checkout shift lock");
                }
                finally { tx.Rollback(); }
                Check.Benar(worker.Wait(5000), "checkout worker finishes after product release");
                Check.Benar(closeWorker != null && closeWorker.Wait(5000), "close shift finishes after checkout commits");
            }
            Check.Benar(sale != null && sale.Berhasil, "checkout succeeded: " + (sale != null ? sale.Pesan : "null"));
            Check.Benar(close != null && close.Berhasil, "close shift succeeded: " + (close != null ? close.Pesan : "null"));
            Check.Sama(5400m, Db.Angka("SELECT uang_sistem FROM shifts WHERE id=" + shiftId),
                "committed cash cannot be omitted from its closed shift");
        }

        public static void ServiceUi()
        {
            User kasir = Api.Login("kasir2", "kasir123"); Open(kasir, 2);
            Save(kasir, Cart(33, 1m, true, 2));
            using (DialogPlan dialogs = new DialogPlan())
            using (MainForm form = new MainForm())
            {
                form.Pengguna = kasir; form.Show(); Ui.Klik(Ui.MenuButton(form, "servis"));
                UcServis service = (UcServis)Ui.Wajib<Panel>(form, "panelKonten").Controls[0];
                Ui.Wajib<DataGridView>(service, "dataGridViewAntrean").Rows[0].Selected = true;
                Ui.Klik(Ui.Wajib<Button>(service, "buttonMulaiDikerjakan"));
                Check.Sama("dikerjakan", Db.Teks("SELECT status FROM service_jobs"), "UI starts service");
                Ui.Klik(Ui.Wajib<Button>(service, "buttonSelesai"));
                Check.Sama("selesai", Db.Teks("SELECT status FROM service_jobs"), "UI completes service");
                Ui.Klik(Ui.Wajib<Button>(service, "buttonDiambil"));
                Check.Sama("diambil", Db.Teks("SELECT status FROM service_jobs"), "UI picks up service");
                Check.Benar(!Ui.Wajib<Button>(service, "buttonMulaiDikerjakan").Enabled, "terminal UI disabled");
                Ui.SimpanGambar(form, Path.Combine(Ctx.ArtifactDir, "raymond-service.png"));
                Check.Sama(0, dialogs.TidakDikenal.Count, "service UI no unexpected dialogs");
            }
        }

        public static void MultilineReceipt()
        {
            User kasir = Api.Kasir(); Open(kasir); Transaksi note = Save(kasir, Cart(1, 1m));
            DataStruk data = new StrukService().SiapkanDataStruk(note, false);
            data.AlamatToko = string.Join("\r\n", new string('A', 60).ToCharArray());
            using (PrintDocument doc = new StrukPrinter().BuatDokumen(data, 58))
            using (Bitmap image = new Bitmap(doc.DefaultPageSettings.PaperSize.Width, doc.DefaultPageSettings.PaperSize.Height))
            using (Graphics g = Graphics.FromImage(image))
            using (Font font = new Font("Consolas", 7.5F))
            {
                g.Clear(Color.White);
                Rectangle page = new Rectangle(0, 0, image.Width, image.Height);
                Rectangle margin = Rectangle.Inflate(page, -10, -12);
                PrintPageEventArgs args = new PrintPageEventArgs(g, margin, page, doc.DefaultPageSettings);
                typeof(PrintDocument).GetMethod("OnPrintPage", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(doc, new object[] { args });
                image.Save(Path.Combine(Ctx.ArtifactDir, "receipt-multiline-overflow.png"));
                Check.Benar(g.MeasureString(data.AlamatToko, font, margin.Width).Height < margin.Height,
                    "valid multiline address alone must fit before items and totals on single receipt page");
            }
        }
        public static void PostCommitFailure()
        {
            User kasir = Api.Kasir(); Open(kasir); PengaturanAplikasi mode = Api.Mode(1);
            HasilTransaksi result = null;
            using (MySql.Data.MySqlClient.MySqlConnection gate = Db.Open())
            {
                using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand("SELECT GET_LOCK('raymond_postcommit',0)", gate))
                    Check.Sama(1, Convert.ToInt32(cmd.ExecuteScalar()), "hold fault-injection barrier");
                Db.Exec("CREATE TRIGGER pause_sale BEFORE INSERT ON stock_movements FOR EACH ROW BEGIN DO GET_LOCK('raymond_postcommit',5); DO RELEASE_LOCK('raymond_postcommit'); END");
                System.Threading.Tasks.Task worker = System.Threading.Tasks.Task.Run(() => {
                    result = new TransactionService().SimpanTransaksi(kasir, mode, Cart(1, 1m));
                });
                try
                {
                    bool waiting = false; DateTime deadline = DateTime.UtcNow.AddSeconds(4);
                    while (DateTime.UtcNow < deadline)
                    {
                        waiting = Db.Bulat("SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE STATE='User lock'") > 0;
                        if (waiting) break;
                        System.Threading.Thread.Sleep(20);
                    }
                    Check.Benar(waiting, "checkout has finished reads and is paused at ledger insert");
                    Db.SetSelectPrivilege(false);
                    using (MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand("SELECT RELEASE_LOCK('raymond_postcommit')", gate))
                        cmd.ExecuteScalar();
                    Check.Benar(worker.Wait(5000), "checkout returns after committing");
                }
                finally
                {
                    Db.SetSelectPrivilege(true);
                    Db.Exec("DROP TRIGGER pause_sale");
                }
            }
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM transactions WHERE status='paid'"), "sale really committed");
            Check.Sama(9m, Db.Angka("SELECT stok FROM products WHERE id=1"), "stock really committed");
            Check.Benar(result.Berhasil, "committed sale must not be reported as failed after refresh SELECT denial: " + result.Pesan);
        }
    }
}
