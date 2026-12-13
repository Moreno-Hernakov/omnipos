using System;
using System.Diagnostics;
using System.Windows.Forms;
using OmniPos.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SistemService sistemService = new SistemService();
            string detailKoneksi;

            if (!sistemService.CekKoneksi(out detailKoneksi))
            {
                Debug.WriteLine("Cek koneksi gagal: " + detailKoneksi);
                MessageBox.Show(
                    "Tidak dapat terhubung ke database.\r\n\r\n" +
                    "1. Pastikan MySQL sudah menyala (XAMPP/Laragon: Start).\r\n" +
                    "2. Import database: powershell -ExecutionPolicy Bypass -File database\\setup.ps1\r\n" +
                    "3. Kalau MySQL memakai password atau port lain, sesuaikan src\\OmniPos\\App.config.\r\n\r\n" +
                    "Detail: " + detailKoneksi,
                    "Koneksi Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Login dan shell berulang agar tombol Keluar mengembalikan pengguna ke halaman login.
            while (true)
            {
                User pengguna;

                using (LoginForm formLogin = new LoginForm())
                {
                    if (formLogin.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }

                    pengguna = formLogin.PenggunaLogin;
                }

                // Gate onboarding: hanya Super Admin yang boleh menyiapkan toko.
                PengaturanService pengaturanService = new PengaturanService();
                bool sudahOnboarded;

                try
                {
                    sudahOnboarded = pengaturanService.AmbilIsOnboarded();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Gagal membaca is_onboarded: " + ex.Message);
                    MessageBox.Show(
                        "Pengaturan aplikasi tidak dapat dibaca.\r\n" +
                        "Periksa koneksi database lalu jalankan aplikasi kembali.",
                        "Pengaturan Aplikasi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                if (!sudahOnboarded)
                {
                    if (pengguna.Role != "super_admin")
                    {
                        MessageBox.Show(
                            "Sistem belum disiapkan. Hubungi Super Admin untuk menjalankan penyiapan awal toko.",
                            "Penyiapan Belum Selesai",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        continue;
                    }

                    using (OnboardingWizardForm formOnboarding = new OnboardingWizardForm())
                    {
                        formOnboarding.Pengguna = pengguna;

                        if (formOnboarding.ShowDialog() != DialogResult.OK)
                        {
                            // Batal atau tutup berarti tidak ada data yang ditulis dan kembali ke login.
                            continue;
                        }
                    }
                }

                using (MainForm formUtama = new MainForm())
                {
                    formUtama.Pengguna = pengguna;
                    Application.Run(formUtama);

                    if (!formUtama.KeluarKarenaLogout)
                    {
                        break;
                    }
                }
            }
        }
    }
}
