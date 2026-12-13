using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using OmniPos.Controls;
using OmniPos.Forms;
using OmniPos.Models;
using OmniPos.Repositories;
using OmniPos.Reports;
using OmniPos.Services;

namespace InventoryChecks
{
    internal static class IntegrationChecks
    {
        private static DataOnboarding Setup(string name)
        {
            return new DataOnboarding {
                NamaUsaha = name, AlamatUsaha = "Jalan Pengujian 123", TeleponUsaha = "031123456",
                NamaCabang = "Pusat Pengujian", AlamatCabang = "Jalan Pengujian 123", TeleponCabang = "031123456",
                UsernameAdmin = name.ToLowerInvariant(), NamaLengkapAdmin = "Administrator Pengujian",
                Password = "password123", KonfirmasiPassword = "password123", EnableRetail = true,
                EnableMultiBranch = true, EnableShift = true, TaxPercentage = 10m
            };
        }

        public static void Onboarding()
        {
            OnboardingService service = new OnboardingService();
            Db.Exec("UPDATE app_config SET setting_value='0' WHERE setting_key='is_onboarded'");
            Db.Exec("CREATE TRIGGER reject_setup BEFORE UPDATE ON users FOR EACH ROW SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='test rollback'");
            try
            {
                Check.Gagal(service.Simpan(Setup("FirstSetup")).Berhasil, "failed user update rolls back setup");
                Check.Sama("OmniPOS Uji", Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='business_name'"), "config rolled back");
                Check.Sama("0", Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='is_onboarded'"), "gate remains incomplete");
                Check.Sama("admin", Db.Teks("SELECT username FROM users WHERE id=1"), "admin unchanged on rollback");
            }
            finally { Db.Exec("DROP TRIGGER reject_setup"); }
            Check.Benar(service.Simpan(Setup("FirstSetup")).Berhasil, "initial setup succeeds");
            Check.Sama("1", Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='is_onboarded'"), "setup complete");
            Check.Benar(new AuthService().Login("firstsetup", "password123").Berhasil, "new credentials authenticate");
            Check.Gagal(service.Simpan(Setup("StaleSetup")).Berhasil, "stale wizard cannot overwrite completed setup");
            Check.Sama("FirstSetup", Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='business_name'"), "winner store preserved");
            Check.Sama("firstsetup", Db.Teks("SELECT username FROM users WHERE id=1"), "winner credentials preserved");
        }

        public static void OnboardingRace()
        {
            Db.Exec("UPDATE app_config SET setting_value='0' WHERE setting_key='is_onboarded'");
            HasilOnboarding first = null, second = null;
            using (ManualResetEventSlim start = new ManualResetEventSlim(false))
            {
                Task a = Task.Run(() => { start.Wait(); first = new OnboardingService().Simpan(Setup("SetupAlpha")); });
                Task b = Task.Run(() => { start.Wait(); second = new OnboardingService().Simpan(Setup("SetupBravo")); });
                start.Set();
                Check.Benar(Task.WaitAll(new[] { a, b }, 10000), "two setup submissions finish");
            }
            Check.Sama(1, (first.Berhasil ? 1 : 0) + (second.Berhasil ? 1 : 0), "exactly one concurrent wizard wins");
            string winner = first.Berhasil ? "SetupAlpha" : "SetupBravo";
            Check.Sama(winner, Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='business_name'"), "winning store is persisted");
            Check.Sama(winner.ToLowerInvariant(), Db.Teks("SELECT username FROM users WHERE id=1"), "credentials match winner");
        }

        public static void Settings()
        {
            User admin = Api.Admin();
            PengaturanService settings = new PengaturanService();
            PengaturanToko toko = settings.AmbilProfilToko();
            toko.NamaToko = "Toko Integrasi"; toko.EnableFnb = false; toko.EnableRecipeBom = true;
            string message;
            Check.Gagal(settings.SimpanProfilToko(toko, Api.Bm1(), out message), "manager cannot edit store");
            Check.Benar(settings.SimpanProfilToko(toko, admin, out message), message);
            Check.Sama("0", Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='enable_recipe_bom'"), "FNB off disables BOM");
            CabangService branches = new CabangService();
            Cabang branch = new Cabang { NamaCabang = "Cabang Integrasi", Alamat = "Jalan Pengujian 123", NoTelp = "031123456", IsPusat = true };
            // Kontrak produksi: flag multi-cabang dibaca dari DB di dalam transaksi simpan.
            Db.Exec("UPDATE app_config SET setting_value='0' WHERE setting_key='enable_multi_branch'");
            Check.Gagal(branches.Simpan(branch, admin, true, out message), "single-branch disallows new branch");
            Check.Sama("Multi-cabang sedang dimatikan. Aktifkan dulu di menu Profil Toko.", message, "single-branch message");
            Db.Exec("UPDATE app_config SET setting_value='1' WHERE setting_key='enable_multi_branch'");
            Check.Benar(branches.Simpan(branch, admin, false, out message), message);
            Check.Sama(0, Db.Bulat("SELECT is_pusat FROM branches WHERE nama_cabang='Cabang Integrasi'"), "new branch never becomes center");
            PenggunaService users = new PenggunaService();
            User calon = new User { Username = "newcashier", NamaLengkap = "Kasir Baru", Role = "cashier", BranchId = 1, IsActive = true };
            Check.Gagal(users.Simpan(calon, "password123", "password123", Api.Bm1(), out message), "manager cannot create user");
            Check.Benar(users.Simpan(calon, "password123", "password123", admin, out message), message);
            int id = Db.Bulat("SELECT id FROM users WHERE username='newcashier'");
            string hash = Db.Teks("SELECT password_hash FROM users WHERE id=" + id);
            calon.Id = id; calon.NamaLengkap = "Kasir Diubah";
            Check.Benar(users.Simpan(calon, "", "", admin, out message), message);
            Check.Sama(hash, Db.Teks("SELECT password_hash FROM users WHERE id=" + id), "empty edit password preserves hash");
            Check.Gagal(users.Nonaktifkan(admin.Id, admin, out message), "cannot disable own admin");
            Check.Benar(users.Nonaktifkan(id, admin, out message), message);
            Check.Benar(!new AuthService().Login("newcashier", "password123").Berhasil, "disabled user cannot login");
        }

        private static void ReportFixture()
        {
            Db.Exec("INSERT INTO shifts(id,branch_id,user_id,waktu_buka,waktu_tutup,modal_awal,uang_sistem,uang_fisik,selisih,status) " +
                "VALUES(1,1,3,CURDATE(),NOW(),1000,1100,1090,-10,'closed'),(2,2,4,CURDATE(),NOW(),2000,2000,2000,0,'closed')");
            Db.Exec("INSERT INTO transactions(id,nomor_nota,branch_id,user_id,shift_id,waktu,subtotal,total_akhir,status,tipe_bayar) VALUES" +
                "(1,'INT-1',1,3,1,CURDATE(),100,100,'paid','cash')," +
                "(2,'INT-2',2,4,2,DATE_ADD(CURDATE(),INTERVAL 86399 SECOND),200,200,'paid','qris')," +
                "(3,'INT-3',1,3,1,NOW(),50,50,'hold','cash'),(4,'INT-4',1,3,1,NOW(),30,30,'void','cash')");
            Db.Exec("INSERT INTO transaction_details(transaction_id,product_id,qty,harga_satuan,hpp_satuan,subtotal) VALUES" +
                "(1,1,2,50,10,100),(2,10,4,50,10,200),(3,1,1,50,10,50),(4,1,1,30,10,30)");
            Db.Exec("INSERT INTO stock_movements(branch_id,tipe_item,item_id,arah,qty,stok_sebelum,stok_sesudah,sumber,user_id,waktu) VALUES" +
                "(1,'product',1,'in',5,10,15,'restock',1,CURDATE()),(2,'product',10,'out',2,4,2,'sale',4,NOW())");
        }

        public static void Reports()
        {
            ReportFixture();
            ReportService reports = new ReportService();
            LaporanFilter filter = new LaporanFilter { Dari = DateTime.Today, Sampai = DateTime.Today };
            LaporanHasil sales = reports.AmbilPenjualan(filter, Api.Admin());
            Check.Sama(4, sales.Data.Rows.Count, "inclusive-day sales rows");
            Check.Sama(380m, sales.Totals["total_akhir"], "sales total includes visible statuses");
            Check.Sama("Umum", sales.Data.Rows[0]["nama_pelanggan"].ToString(), "walk-in label");
            filter.BranchId = 2;
            Check.Sama(3, reports.AmbilPenjualan(filter, Api.Bm1()).Data.Rows.Count, "BM ignores another branch filter");
            filter.BranchId = null; filter.Status = "paid";
            Check.Sama(300m, reports.AmbilPenjualan(filter, Api.Admin()).Totals["total_akhir"], "paid-only sales");
            LaporanHasil profit = reports.AmbilLabaKotor(filter, Api.Admin());
            Check.Sama(300m, profit.Totals["total_omzet"], "paid-only revenue");
            Check.Sama(60m, profit.Totals["total_hpp"], "historical HPP");
            Check.Sama(240m, profit.Totals["total_laba_kotor"], "gross profit");
            LaporanHasil stock = reports.AmbilMutasiStok(filter, Api.Admin());
            Check.Sama(5m, stock.Totals["total_masuk"], "stock inbound");
            Check.Sama(2m, stock.Totals["total_keluar"], "stock outbound");
            string footer = (string)typeof(Laporan).GetMethod("BarisTotal", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new object[] { "mutasi_stok", stock });
            Check.Benar(!footer.Contains("Saldo akhir"), "mixed-item PDF has no report-wide balance");
            LaporanHasil shifts = reports.AmbilRekapShift(filter, Api.Admin());
            Check.Sama(3100m, shifts.Totals["total_uang_sistem"], "shift system total");
            Check.Sama(-10m, shifts.Totals["total_selisih"], "shift difference total");
            Check.Sama(2, reports.AmbilDashboardProdukTerlaris(filter, Api.Admin()).Count, "dashboard only paid products");
            Check.Lempar<InvalidOperationException>(() => reports.AmbilPenjualan(filter, Api.Kasir()), "cashier denied management reports");
            User noBranch = Api.Login("bmnobranch", "manager123");
            Check.Lempar<InvalidOperationException>(() => reports.AmbilPenjualan(filter, noBranch), "branchless manager cannot read all sales");
            Check.Lempar<InvalidOperationException>(() => reports.AmbilDashboardProdukTerlaris(filter, noBranch), "branchless manager cannot read all dashboard data");
            filter.Dari = DateTime.Today.AddYears(-10); filter.Sampai = filter.Dari;
            Check.Benar(reports.AmbilPenjualan(filter, Api.Admin()).Kosong, "empty period");
            TokoInfo toko = reports.AmbilIdentitasToko();
            foreach (LaporanHasil hasil in new[] { sales, profit, stock, shifts })
            {
                string path = Laporan.Cetak(hasil, toko);
                Check.Benar(new FileInfo(path).Length > 100, "PDF generated for " + hasil.Jenis);
                File.Copy(path, Path.Combine(Ctx.ArtifactDir, Path.GetFileName(path)), true);
            }
            string first = Laporan.Cetak(sales, toko);
            byte[] original = File.ReadAllBytes(first);
            string second = Laporan.Cetak(sales, toko);
            Check.Benar(first != second, "repeated PDF exports have separate paths");
            Check.Sama(Convert.ToBase64String(original), Convert.ToBase64String(File.ReadAllBytes(first)), "previous PDF preserved");
        }

        public static void UiJourney()
        {
            ReportFixture();
            using (DialogPlan dialogs = new DialogPlan())
            using (MainForm form = new MainForm())
            {
                form.Pengguna = Api.Admin(); form.Show(); Ui.Pump(100);
                foreach (string menu in new[] { "pengaturan-toko", "pengaturan-pengguna", "laporan", "dashboard", "produk", "stok-masuk" })
                {
                    Ui.Klik(Ui.MenuButton(form, menu)); Ui.Pump(100);
                    Control contents = Ui.Wajib<Panel>(form, "panelKonten");
                    Check.Benar(contents.Controls.Count == 1 && !(contents.Controls[0] is UcSegeraHadir), "real page for " + menu);
                    Ui.SimpanGambar(form, Path.Combine(Ctx.ArtifactDir, "integration-" + menu + ".png"));
                }
                Check.Sama(0, dialogs.TidakDikenal.Count, "new pages load without error dialog");
            }
            using (Form host = new Form { Width = 1200, Height = 800 })
            using (UcLaporan laporan = new UcLaporan { Dock = DockStyle.Fill })
            {
                host.Controls.Add(laporan); host.Show(); laporan.AturData(Api.Bm1(), Api.Mode(1));
                ComboBox jenis = Ui.Wajib<ComboBox>(laporan, "comboJenis");
                for (int i = 0; i < 4; i++)
                {
                    jenis.SelectedIndex = i; laporan.MuatData(); Ui.Pump(50);
                    Check.Benar(Ui.Wajib<DataGridView>(laporan, "dataGridViewLaporan").Rows.Count > 0, "BM report has own rows " + i);
                }
                Ui.SimpanGambar(host, Path.Combine(Ctx.ArtifactDir, "integration-manager-report.png"));
            }
            using (OnboardingWizardForm wizard = new OnboardingWizardForm())
            {
                wizard.Pengguna = Api.Admin(); wizard.Show(); Ui.Pump(50);
                Ui.Klik(Ui.Wajib<Button>(wizard, "buttonLanjut"));
                Check.Benar(Ui.Wajib<Label>(wizard, "labelLangkah").Text.Contains("1 dari 4"), "empty wizard cannot advance");
                Ui.Wajib<TextBox>(wizard, "textBoxNamaUsaha").Text = "Toko UI";
                Ui.Wajib<TextBox>(wizard, "textBoxAlamatUsaha").Text = "Jalan UI 123";
                Ui.Wajib<TextBox>(wizard, "textBoxTeleponUsaha").Text = "031123456";
                for (int i = 0; i < 3; i++) Ui.Klik(Ui.Wajib<Button>(wizard, "buttonLanjut"));
                Check.Sama("Toko UI", Ui.Wajib<TextBox>(wizard, "textBoxNamaCabang").Text, "wizard prefills branch once");
                Ui.SimpanGambar(wizard, Path.Combine(Ctx.ArtifactDir, "integration-onboarding.png"));
                wizard.DialogResult = DialogResult.Cancel;
            }
        }
    }
}
