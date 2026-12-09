using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcKategori : UserControl
    {
        private readonly MasterProdukService masterProdukService = new MasterProdukService();
        private User pengguna;
        private List<Kategori> daftarKategori = new List<Kategori>();
        private int kategoriTerpilihId;
        private bool sedangMemuat;

        public event EventHandler KategoriBerubah;

        public UcKategori()
        {
            InitializeComponent();
            SiapkanKolomGrid();
        }

        public void AturData(User pengguna)
        {
            this.pengguna = pengguna;
            MuatData();
            ResetForm();
        }

        private void SiapkanKolomGrid()
        {
            dataGridViewKategori.AutoGenerateColumns = false;
            dataGridViewKategori.Columns.Clear();

            DataGridViewTextBoxColumn kolomNama = new DataGridViewTextBoxColumn();
            kolomNama.Name = "colNamaKategori";
            kolomNama.HeaderText = "Nama kategori";
            kolomNama.DataPropertyName = "NamaKategori";
            kolomNama.FillWeight = 65F;

            DataGridViewTextBoxColumn kolomTipe = new DataGridViewTextBoxColumn();
            kolomTipe.Name = "colTipeBisnis";
            kolomTipe.HeaderText = "Tipe bisnis";
            kolomTipe.DataPropertyName = "TipeBisnis";
            kolomTipe.FillWeight = 35F;

            dataGridViewKategori.Columns.Add(kolomNama);
            dataGridViewKategori.Columns.Add(kolomTipe);
        }

        private void MuatData()
        {
            if (pengguna == null)
            {
                return;
            }

            sedangMemuat = true;

            try
            {
                daftarKategori = masterProdukService.AmbilDaftarKategori(pengguna);
                dataGridViewKategori.DataSource = null;
                dataGridViewKategori.DataSource = daftarKategori;
                dataGridViewKategori.ClearSelection();
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesan(ex.Message, false);
            }
            finally
            {
                sedangMemuat = false;
            }
        }

        private void ResetForm()
        {
            kategoriTerpilihId = 0;
            textBoxNamaKategori.Clear();

            if (comboBoxTipeBisnis.Items.Count > 0)
            {
                comboBoxTipeBisnis.SelectedIndex = 0;
            }

            buttonHapus.Enabled = false;
            labelPesan.Text = "";

            sedangMemuat = true;
            dataGridViewKategori.ClearSelection();
            sedangMemuat = false;

            textBoxNamaKategori.Focus();
        }

        private void dataGridViewKategori_SelectionChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || dataGridViewKategori.SelectedRows.Count == 0)
            {
                return;
            }

            Kategori terpilih = dataGridViewKategori.SelectedRows[0].DataBoundItem as Kategori;
            if (terpilih == null)
            {
                return;
            }

            kategoriTerpilihId = terpilih.Id;
            textBoxNamaKategori.Text = terpilih.NamaKategori;
            comboBoxTipeBisnis.SelectedItem = terpilih.TipeBisnis;
            buttonHapus.Enabled = true;
            labelPesan.Text = "";
        }

        private void buttonBaru_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            if (pengguna == null)
            {
                return;
            }

            Kategori kategori = new Kategori();
            kategori.Id = kategoriTerpilihId;
            kategori.NamaKategori = textBoxNamaKategori.Text;
            kategori.TipeBisnis = comboBoxTipeBisnis.SelectedItem == null
                ? ""
                : comboBoxTipeBisnis.SelectedItem.ToString();

            HasilOperasi hasil = masterProdukService.SimpanKategori(pengguna, kategori);

            if (!hasil.Berhasil)
            {
                TampilkanPesan(hasil.Pesan, false);
                return;
            }

            MuatData();
            PilihBarisBerdasarkanId(hasil.IdBaru);
            TampilkanPesan(hasil.Pesan, true);
            BeritahuKategoriBerubah();
        }

        private void buttonHapus_Click(object sender, EventArgs e)
        {
            if (pengguna == null || kategoriTerpilihId <= 0)
            {
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Hapus kategori '" + textBoxNamaKategori.Text.Trim() + "'?\r\nProduk dalam kategori ini akan menjadi tanpa kategori.",
                "Konfirmasi Hapus Kategori",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            HasilOperasi hasil = masterProdukService.HapusKategori(pengguna, kategoriTerpilihId);

            if (!hasil.Berhasil)
            {
                TampilkanPesan(hasil.Pesan, false);
                return;
            }

            MuatData();
            ResetForm();
            TampilkanPesan(hasil.Pesan, true);
            BeritahuKategoriBerubah();
        }

        private void PilihBarisBerdasarkanId(int id)
        {
            if (id <= 0)
            {
                return;
            }

            sedangMemuat = true;

            foreach (DataGridViewRow baris in dataGridViewKategori.Rows)
            {
                Kategori item = baris.DataBoundItem as Kategori;
                if (item != null && item.Id == id)
                {
                    baris.Selected = true;
                    kategoriTerpilihId = item.Id;
                    textBoxNamaKategori.Text = item.NamaKategori;
                    comboBoxTipeBisnis.SelectedItem = item.TipeBisnis;
                    buttonHapus.Enabled = true;
                    break;
                }
            }

            sedangMemuat = false;
        }

        private void TampilkanPesan(string pesan, bool sukses)
        {
            labelPesan.ForeColor = sukses
                ? Tema.SuksesTeks
                : Color.FromArgb(185, 28, 28);
            labelPesan.Text = pesan;
        }

        private void BeritahuKategoriBerubah()
        {
            if (KategoriBerubah != null)
            {
                KategoriBerubah(this, EventArgs.Empty);
            }
        }
    }
}
