using System;
using System.Windows.Forms;
using OmniPos.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    // Halaman Profil Toko: mengubah app_config yang sama dengan onboarding, kecuali is_onboarded.
    public partial class UcPengaturanToko : UserControl
    {
        private readonly PengaturanService pengaturanService = new PengaturanService();
        private bool resepPilihanTerakhir = true;
        private bool sedangMengubahResep;

        public User PenggunaLogin { get; set; }

        public UcPengaturanToko()
        {
            InitializeComponent();
        }

        // Dipanggil shell setelah kontrol ditambahkan agar constructor tetap hanya InitializeComponent().
        public void MuatData()
        {
            try
            {
                PengaturanToko toko = pengaturanService.AmbilProfilToko();

                textBoxNamaToko.Text = toko.NamaToko;
                textBoxAlamatToko.Text = toko.AlamatToko;
                textBoxTeleponToko.Text = toko.TeleponToko;
                checkBoxRetail.Checked = toko.EnableRetail;
                checkBoxFnb.Checked = toko.EnableFnb;
                checkBoxService.Checked = toko.EnableService;
                resepPilihanTerakhir = toko.EnableRecipeBom;
                checkBoxShift.Checked = toko.EnableShift;
                checkBoxMulti.Checked = toko.EnableMultiBranch;

                if (toko.TaxPercentage < numericPajak.Minimum)
                {
                    numericPajak.Value = numericPajak.Minimum;
                }
                else if (toko.TaxPercentage > numericPajak.Maximum)
                {
                    numericPajak.Value = numericPajak.Maximum;
                }
                else
                {
                    numericPajak.Value = toko.TaxPercentage;
                }

                AturResepSesuaiFnb();
                labelPesan.Text = "";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Muat profil toko gagal: " + ex.Message);
                labelPesan.Text = "Profil toko tidak dapat dimuat. Periksa koneksi database.";
            }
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

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            labelPesan.Text = "";

            PengaturanToko toko = new PengaturanToko();
            toko.NamaToko = textBoxNamaToko.Text;
            toko.AlamatToko = textBoxAlamatToko.Text;
            toko.TeleponToko = textBoxTeleponToko.Text;
            toko.EnableRetail = checkBoxRetail.Checked;
            toko.EnableFnb = checkBoxFnb.Checked;
            toko.EnableService = checkBoxService.Checked;
            toko.EnableRecipeBom = checkBoxFnb.Checked && checkBoxResep.Checked;
            toko.EnableShift = checkBoxShift.Checked;
            toko.EnableMultiBranch = checkBoxMulti.Checked;
            toko.TaxPercentage = numericPajak.Value;

            string pesan;

            if (!pengaturanService.SimpanProfilToko(toko, PenggunaLogin, out pesan))
            {
                labelPesan.Text = pesan;

                if (pesan == PesanAkses.SesiTidakValid)
                {
                    TanganiSesiTidakValid(pesan);
                    return;
                }

                MessageBox.Show(pesan, "Profil Toko", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(
                "Profil toko berhasil disimpan. Perubahan fitur dan nama toko berlaku setelah login berikutnya.",
                "Profil Toko",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void TanganiSesiTidakValid(string pesan)
        {
            MainForm main = FindForm() as MainForm;

            if (main != null)
            {
                main.PaksaKeluarKarenaSesi(pesan);
                return;
            }

            MessageBox.Show(pesan, "Sesi Berakhir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void buttonBatal_Click(object sender, EventArgs e)
        {
            // Batalkan berarti kembali ke nilai yang tersimpan di database.
            MuatData();
            AturResepSesuaiFnb();
        }
    }
}
