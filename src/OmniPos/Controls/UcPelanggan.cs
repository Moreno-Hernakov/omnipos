using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcPelanggan : UserControl
    {
        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");
        private readonly PelangganService pelangganService = new PelangganService();
        private List<Cabang> daftarCabang = new List<Cabang>();
        private List<Pelanggan> daftarPelanggan = new List<Pelanggan>();
        private User pengguna;
        private bool sedangMemuat;
        private int pelangganTerpilihId;

        public UcPelanggan()
        {
            InitializeComponent();
            Resize += delegate { AturProporsiSplit(); };
        }

        private void AturProporsiSplit()
        {
            if (splitPelanggan.Width <= 0) return;
            int kiri = (int)(splitPelanggan.Width * 0.50);
            int minimum = splitPelanggan.Panel1MinSize;
            int maksimum = splitPelanggan.Width - splitPelanggan.Panel2MinSize - splitPelanggan.SplitterWidth;
            if (kiri < minimum) kiri = minimum;
            if (maksimum > minimum && kiri > maksimum) kiri = maksimum;
            if (kiri > 0) splitPelanggan.SplitterDistance = kiri;
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
            if (pengguna == null)
            {
                labelStatusPelanggan.Text = "Sesi pengguna tidak tersedia.";
                NonaktifkanAksi();
                return;
            }

            try
            {
                string pesan;
                daftarCabang = pelangganService.AmbilDaftarCabang(pengguna, out pesan);
                if (daftarCabang.Count == 0)
                {
                    labelStatusPelanggan.Text = pesan;
                    NonaktifkanAksi();
                    return;
                }

                sedangMemuat = true;
                comboBoxCabangPelanggan.DisplayMember = "NamaCabang";
                comboBoxCabangPelanggan.ValueMember = "Id";
                comboBoxCabangPelanggan.DataSource = daftarCabang;
                if (pengguna.BranchId.HasValue)
                {
                    for (int i = 0; i < daftarCabang.Count; i++)
                    {
                        if (daftarCabang[i].Id == pengguna.BranchId.Value)
                        {
                            comboBoxCabangPelanggan.SelectedIndex = i;
                            break;
                        }
                    }
                }
                comboBoxCabangPelanggan.Enabled = pengguna.Role == "super_admin";
                numericUpDownPoinPelanggan.Enabled = pengguna.Role != "cashier";
                sedangMemuat = false;
                AturProporsiSplit();

                MuatDaftar();
                AturPelangganBaru();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("UcPelanggan.AturData gagal: " + ex.Message);
                labelStatusPelanggan.Text = "Halaman pelanggan gagal dimuat. Periksa koneksi database.";
                NonaktifkanAksi();
            }
        }

        private void MuatDaftar(int? pilihId = null)
        {
            if (sedangMemuat || pengguna == null) return;
            string pesan;
            daftarPelanggan = pelangganService.AmbilDaftar(
                pengguna,
                CabangTerpilih(),
                checkBoxTampilkanNonaktif.Checked,
                textBoxCariPelanggan.Text,
                out pesan);

            sedangMemuat = true;
            dataGridViewPelanggan.Rows.Clear();
            int indeksPilihan = -1;
            foreach (Pelanggan pelanggan in daftarPelanggan)
            {
                int indeks = dataGridViewPelanggan.Rows.Add(
                    pelanggan.Nama,
                    pelanggan.NoTelp,
                    pelanggan.Poin.ToString("N0", BudayaIndonesia),
                    pelanggan.IsActive ? "aktif" : "nonaktif");
                dataGridViewPelanggan.Rows[indeks].Tag = pelanggan;
                if (!pelanggan.IsActive)
                {
                    dataGridViewPelanggan.Rows[indeks].DefaultCellStyle.ForeColor =
                        System.Drawing.Color.FromArgb(100, 116, 139);
                }
                if (pilihId.HasValue && pelanggan.Id == pilihId.Value)
                {
                    indeksPilihan = indeks;
                }
            }
            dataGridViewPelanggan.ClearSelection();
            if (!pilihId.HasValue && dataGridViewPelanggan.Rows.Count > 0)
            {
                indeksPilihan = 0;
            }
            if (indeksPilihan >= 0)
            {
                dataGridViewPelanggan.Rows[indeksPilihan].Selected = true;
            }
            sedangMemuat = false;

            if (!string.IsNullOrEmpty(pesan))
            {
                labelStatusPelanggan.Text = pesan;
                labelStatusPelanggan.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            }
            else if (daftarPelanggan.Count == 0)
            {
                labelStatusPelanggan.Text = "Belum ada pelanggan untuk filter ini.";
            }
            else
            {
                labelStatusPelanggan.Text = daftarPelanggan.Count + " pelanggan ditampilkan.";
            }
            if (string.IsNullOrEmpty(pesan))
            {
                labelStatusPelanggan.ForeColor = Tema.TeksLembut;
            }

            if (dataGridViewPelanggan.SelectedRows.Count > 0)
            {
                Pelanggan terpilih = dataGridViewPelanggan.SelectedRows[0].Tag as Pelanggan;
                if (terpilih != null)
                {
                    IsiFormDariPelanggan(terpilih);
                }
            }
            else
            {
                AturPelangganBaru();
            }
            AturTombol();
        }

        private void IsiFormDariPelanggan(Pelanggan pelanggan)
        {
            pelangganTerpilihId = pelanggan.Id;
            textBoxNamaPelanggan.Text = pelanggan.Nama;
            textBoxTeleponPelanggan.Text = pelanggan.NoTelp;
            textBoxEmailPelanggan.Text = pelanggan.Email;
            numericUpDownPoinPelanggan.Value = pelanggan.Poin;
            checkBoxAktifPelanggan.Checked = pelanggan.IsActive;
            for (int i = 0; i < daftarCabang.Count; i++)
            {
                if (daftarCabang[i].Id == pelanggan.BranchId)
                {
                    comboBoxCabangPelanggan.SelectedIndex = i;
                    break;
                }
            }
        }

        private int CabangTerpilih()
        {
            Cabang cabang = comboBoxCabangPelanggan.SelectedItem as Cabang;
            return cabang == null ? 0 : cabang.Id;
        }

        private void textBoxCariPelanggan_TextChanged(object sender, EventArgs e)
        {
            MuatDaftar();
        }

        private void checkBoxTampilkanNonaktif_CheckedChanged(object sender, EventArgs e)
        {
            MuatDaftar();
        }

        private void comboBoxCabangPelanggan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!sedangMemuat)
            {
                AturPelangganBaru();
                MuatDaftar();
            }
        }

        private void dataGridViewPelanggan_SelectionChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || dataGridViewPelanggan.SelectedRows.Count == 0) return;
            Pelanggan pelanggan = dataGridViewPelanggan.SelectedRows[0].Tag as Pelanggan;
            if (pelanggan == null) return;

            IsiFormDariPelanggan(pelanggan);
            labelPesanPelanggan.Text = "";
            AturTombol();
        }

        private void buttonBaruPelanggan_Click(object sender, EventArgs e)
        {
            AturPelangganBaru();
        }

        private void buttonSimpanPelanggan_Click(object sender, EventArgs e)
        {
            Pelanggan calon = new Pelanggan();
            calon.Id = pelangganTerpilihId;
            calon.BranchId = CabangTerpilih();
            calon.Nama = textBoxNamaPelanggan.Text;
            calon.NoTelp = textBoxTeleponPelanggan.Text;
            calon.Email = textBoxEmailPelanggan.Text;
            calon.Poin = (int)numericUpDownPoinPelanggan.Value;
            calon.IsActive = checkBoxAktifPelanggan.Checked;

            HasilOperasi hasil = pelangganService.Simpan(pengguna, calon);
            if (!hasil.Berhasil)
            {
                labelPesanPelanggan.Text = hasil.Pesan;
                return;
            }

            pelangganTerpilihId = hasil.IdBaru;
            MuatDaftar(hasil.IdBaru);
            labelPesanPelanggan.Text = hasil.Pesan;
            labelPesanPelanggan.ForeColor = Tema.SuksesTeks;
        }

        private void buttonNonaktifkanPelanggan_Click(object sender, EventArgs e)
        {
            if (pelangganTerpilihId <= 0) return;
            HasilOperasi hasil = pelangganService.Nonaktifkan(pengguna, pelangganTerpilihId);
            TampilkanHasil(hasil);
        }

        private void buttonHapusPelanggan_Click(object sender, EventArgs e)
        {
            if (pelangganTerpilihId <= 0) return;
            DialogResult jawaban = MessageBox.Show(
                "Hapus pelanggan ini? Nota lama tetap tersimpan tanpa tautan pelanggan.",
                "Hapus Pelanggan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);
            if (jawaban != DialogResult.Yes) return;

            HasilOperasi hasil = pelangganService.Hapus(pengguna, pelangganTerpilihId);
            if (hasil.Berhasil)
            {
                AturPelangganBaru();
            }
            TampilkanHasil(hasil);
        }

        private void TampilkanHasil(HasilOperasi hasil)
        {
            if (hasil.Berhasil)
            {
                MuatDaftar(pelangganTerpilihId > 0 ? (int?)pelangganTerpilihId : null);
            }
            labelPesanPelanggan.Text = hasil.Pesan;
            labelPesanPelanggan.ForeColor = hasil.Berhasil ? Tema.SuksesTeks : System.Drawing.Color.FromArgb(185, 28, 28);
        }

        private void AturPelangganBaru()
        {
            pelangganTerpilihId = 0;
            textBoxNamaPelanggan.Clear();
            textBoxTeleponPelanggan.Clear();
            textBoxEmailPelanggan.Clear();
            numericUpDownPoinPelanggan.Value = 0;
            checkBoxAktifPelanggan.Checked = true;
            labelPesanPelanggan.Text = "";
            sedangMemuat = true;
            dataGridViewPelanggan.ClearSelection();
            sedangMemuat = false;
            AturTombol();
            textBoxNamaPelanggan.Focus();
        }

        private void AturTombol()
        {
            buttonNonaktifkanPelanggan.Enabled = pelangganTerpilihId > 0
                && !(dataGridViewPelanggan.SelectedRows.Count > 0
                    && dataGridViewPelanggan.SelectedRows[0].Tag is Pelanggan
                    && !((Pelanggan)dataGridViewPelanggan.SelectedRows[0].Tag).IsActive);
            buttonHapusPelanggan.Enabled = pelangganTerpilihId > 0;
            buttonSimpanPelanggan.Enabled = true;
        }

        private void NonaktifkanAksi()
        {
            buttonSimpanPelanggan.Enabled = false;
            buttonNonaktifkanPelanggan.Enabled = false;
            buttonBaruPelanggan.Enabled = false;
            buttonHapusPelanggan.Enabled = false;
            textBoxNamaPelanggan.Enabled = false;
            textBoxTeleponPelanggan.Enabled = false;
            textBoxEmailPelanggan.Enabled = false;
            numericUpDownPoinPelanggan.Enabled = false;
            checkBoxAktifPelanggan.Enabled = false;
            comboBoxCabangPelanggan.Enabled = false;
        }
    }
}
