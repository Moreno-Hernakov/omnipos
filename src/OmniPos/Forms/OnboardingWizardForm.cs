using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Forms
{
    public partial class OnboardingWizardForm : Form
    {
        private readonly OnboardingService onboardingService = new OnboardingService();
        private int langkah = 1;
        private bool prefillCabangDilakukan;
        private bool resepPilihanTerakhir = true;
        private bool sedangMengubahResep;

        public User Pengguna { get; set; }

        public OnboardingWizardForm()
        {
            InitializeComponent();
        }

        private void OnboardingWizardForm_Load(object sender, EventArgs e)
        {
            checkBoxRetail.Checked = true;
            checkBoxFnb.Checked = true;
            checkBoxService.Checked = false;
            checkBoxResep.Checked = true;
            checkBoxShift.Checked = true;
            checkBoxMulti.Checked = true;
            numericPajak.Value = 10m;

            if (Pengguna != null && !string.IsNullOrEmpty(Pengguna.Username))
            {
                textBoxUsername.Text = Pengguna.Username;
            }
            else
            {
                textBoxUsername.Text = "admin";
            }

            if (Pengguna != null && !string.IsNullOrEmpty(Pengguna.NamaLengkap))
            {
                textBoxNamaAdmin.Text = Pengguna.NamaLengkap;
            }
            else
            {
                textBoxNamaAdmin.Text = "Super Administrator";
            }

            AturResepSesuaiFnb();
            TampilkanLangkah(1);
        }

        private void TampilkanLangkah(int nomor)
        {
            langkah = nomor;

            panelLangkah1.Visible = nomor == 1;
            panelLangkah2.Visible = nomor == 2;
            panelLangkah3.Visible = nomor == 3;
            panelLangkah4.Visible = nomor == 4;

            labelLangkah.Text = "Langkah " + nomor + " dari 4";
            buttonKembali.Enabled = nomor > 1;
            buttonLanjut.Text = nomor == 4 ? "Selesai" : "Lanjut";

            labelPesan1.Text = "";
            labelPesan2.Text = "";
            labelPesan3.Text = "";
            labelPesan4.Text = "";

            AturIndikator();
            AturResepSesuaiFnb();

            if (nomor == 4)
            {
                SiapkanPrefillCabangSekali();
                textBoxNamaCabang.Focus();
            }
            else if (nomor == 1)
            {
                textBoxNamaUsaha.Focus();
            }
        }

        private void AturIndikator()
        {
            AturLabelIndikator(labelLangkah1, langkah, 1);
            AturLabelIndikator(labelLangkah2, langkah, 2);
            AturLabelIndikator(labelLangkah3, langkah, 3);
            AturLabelIndikator(labelLangkah4, langkah, 4);
        }

        private void AturLabelIndikator(Label label, int langkahAktif, int nomor)
        {
            if (nomor == langkahAktif)
            {
                label.ForeColor = Color.FromArgb(37, 99, 235);
            }
            else if (nomor < langkahAktif)
            {
                label.ForeColor = Color.FromArgb(4, 120, 87);
            }
            else
            {
                label.ForeColor = Color.FromArgb(148, 163, 184);
            }
        }

        private void AturResepSesuaiFnb()
        {
            sedangMengubahResep = true;

            if (checkBoxFnb.Checked)
            {
                checkBoxResep.Enabled = true;
                checkBoxResep.Checked = resepPilihanTerakhir;
            }
            else
            {
                checkBoxResep.Enabled = false;
                checkBoxResep.Checked = false;
            }

            sedangMengubahResep = false;
        }

        private void checkBoxFnb_CheckedChanged(object sender, EventArgs e)
        {
            if (!checkBoxFnb.Checked && checkBoxResep.Enabled)
            {
                resepPilihanTerakhir = checkBoxResep.Checked;
            }

            AturResepSesuaiFnb();
        }

        private void checkBoxResep_CheckedChanged(object sender, EventArgs e)
        {
            if (!sedangMengubahResep && checkBoxResep.Enabled)
            {
                resepPilihanTerakhir = checkBoxResep.Checked;
            }
        }

        private void SiapkanPrefillCabangSekali()
        {
            if (prefillCabangDilakukan)
            {
                return;
            }

            textBoxNamaCabang.Text = textBoxNamaUsaha.Text.Trim();
            textBoxAlamatCabang.Text = textBoxAlamatUsaha.Text.Trim();
            textBoxTeleponCabang.Text = textBoxTeleponUsaha.Text.Trim();
            prefillCabangDilakukan = true;
        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {
            DialogResult jawaban = MessageBox.Show(
                "Batalkan penyiapan toko? Semua isian akan hilang dan Anda kembali ke login.",
                "Batalkan Penyiapan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (jawaban == DialogResult.Yes)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void buttonKembali_Click(object sender, EventArgs e)
        {
            if (langkah > 1)
            {
                TampilkanLangkah(langkah - 1);
            }
        }

        private void buttonLanjut_Click(object sender, EventArgs e)
        {
            if (langkah == 1)
            {
                if (!ValidasiLangkah1())
                {
                    return;
                }

                TampilkanLangkah(2);
                return;
            }

            if (langkah == 2)
            {
                if (!ValidasiLangkah2())
                {
                    return;
                }

                TampilkanLangkah(3);
                return;
            }

            if (langkah == 3)
            {
                if (!ValidasiLangkah3())
                {
                    return;
                }

                TampilkanLangkah(4);
                return;
            }

            if (!ValidasiLangkah4())
            {
                return;
            }

            SimpanOnboarding();
        }

        private bool ValidasiLangkah1()
        {
            string pesan = ValidasiData.ValidasiNamaToko(textBoxNamaUsaha.Text);

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiAlamat(textBoxAlamatUsaha.Text);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiTelepon(textBoxTeleponUsaha.Text);
            }

            if (pesan != "")
            {
                labelPesan1.Text = pesan;
                return false;
            }

            return true;
        }

        private bool ValidasiLangkah2()
        {
            string pesan = ValidasiData.ValidasiModelBisnis(
                checkBoxRetail.Checked,
                checkBoxFnb.Checked,
                checkBoxService.Checked);

            if (pesan != "")
            {
                labelPesan2.Text = pesan;
                return false;
            }

            return true;
        }

        private bool ValidasiLangkah3()
        {
            string pesan = ValidasiData.ValidasiPajak(numericPajak.Value);

            if (pesan != "")
            {
                labelPesan3.Text = pesan;
                return false;
            }

            return true;
        }

        private bool ValidasiLangkah4()
        {
            string pesan = ValidasiData.ValidasiNamaCabang(textBoxNamaCabang.Text);

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiAlamat(textBoxAlamatCabang.Text);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiTelepon(textBoxTeleponCabang.Text);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiUsername(textBoxUsername.Text);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiNamaLengkap(textBoxNamaAdmin.Text);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiPassword(
                    textBoxPassword.Text,
                    textBoxKonfirmasi.Text,
                    true);
            }

            if (pesan != "")
            {
                labelPesan4.Text = pesan;
                return false;
            }

            return true;
        }

        private void SimpanOnboarding()
        {
            buttonLanjut.Enabled = false;

            try
            {
                DataOnboarding data = AmbilDataOnboarding();
                HasilOnboarding hasil = onboardingService.Simpan(data);

                if (!hasil.Berhasil)
                {
                    labelPesan4.Text = hasil.Pesan;
                    MessageBox.Show(
                        hasil.Pesan,
                        "Penyiapan Toko",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(
                    "Penyiapan toko berhasil. Anda akan masuk ke menu utama.",
                    "Penyiapan Toko",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (Pengguna != null)
                {
                    // Supaya MainForm langsung memakai identitas admin yang baru tanpa restart.
                    Pengguna.Id = 1;
                    Pengguna.Username = data.UsernameAdmin.Trim();
                    Pengguna.NamaLengkap = data.NamaLengkapAdmin.Trim();
                    Pengguna.BranchId = 1;
                    Pengguna.Role = "super_admin";
                    Pengguna.IsActive = true;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Onboarding gagal: " + ex.Message);
                labelPesan4.Text = "Penyiapan toko gagal. Periksa data lalu coba lagi.";
                MessageBox.Show(
                    labelPesan4.Text,
                    "Penyiapan Toko",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    buttonLanjut.Enabled = true;
                }
            }
        }

        private DataOnboarding AmbilDataOnboarding()
        {
            DataOnboarding data = new DataOnboarding();

            data.NamaUsaha = textBoxNamaUsaha.Text;
            data.AlamatUsaha = textBoxAlamatUsaha.Text;
            data.TeleponUsaha = textBoxTeleponUsaha.Text;

            data.EnableRetail = checkBoxRetail.Checked;
            data.EnableFnb = checkBoxFnb.Checked;
            data.EnableService = checkBoxService.Checked;
            data.EnableRecipeBom = checkBoxFnb.Checked && checkBoxResep.Checked;
            data.EnableShift = checkBoxShift.Checked;
            data.EnableMultiBranch = checkBoxMulti.Checked;
            data.TaxPercentage = numericPajak.Value;

            data.NamaCabang = textBoxNamaCabang.Text;
            data.AlamatCabang = textBoxAlamatCabang.Text;
            data.TeleponCabang = textBoxTeleponCabang.Text;

            data.UsernameAdmin = textBoxUsername.Text;
            data.NamaLengkapAdmin = textBoxNamaAdmin.Text;
            data.Password = textBoxPassword.Text;
            data.KonfirmasiPassword = textBoxKonfirmasi.Text;

            return data;
        }
    }
}
