using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcMasterProduk : UserControl
    {
        private const decimal BatasMaksimalHarga = 9999999999m;
        private readonly MasterProdukService masterProdukService = new MasterProdukService();
        private User pengguna;
        private PengaturanAplikasi pengaturan = new PengaturanAplikasi();
        private List<Produk> daftarProduk = new List<Produk>();
        private int produkTerpilihId;
        private bool produkTerpilihAktif = true;
        private bool sedangMemuat;

        public UcMasterProduk()
        {
            InitializeComponent();
            SiapkanKolomGrid();
            ucKategori.KategoriBerubah += UcKategori_KategoriBerubah;
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
            this.pengaturan = pengaturan ?? new PengaturanAplikasi();

            sedangMemuat = true;

            try
            {
                MuatCabang();
                MuatKatalog(null);
                buttonKelolaKatalog.Visible = pengguna != null && pengguna.Role == "super_admin";
                MuatKategoriDropdown();

                if (comboBoxFilterTipe.Items.Count > 0)
                {
                    comboBoxFilterTipe.SelectedIndex = 0;
                }
            }
            finally
            {
                sedangMemuat = false;
            }

            ucKategori.AturData(pengguna);
            MuatDaftarProduk();
            ResetFormProduk();
        }

        private void SiapkanKolomGrid()
        {
            dataGridViewProduk.AutoGenerateColumns = false;
            dataGridViewProduk.Columns.Clear();

            DataGridViewTextBoxColumn colKode = new DataGridViewTextBoxColumn();
            colKode.Name = "colKode";
            colKode.HeaderText = "Kode";
            colKode.DataPropertyName = "KodeItem";
            colKode.FillWeight = 13F;

            DataGridViewTextBoxColumn colNama = new DataGridViewTextBoxColumn();
            colNama.Name = "colNama";
            colNama.HeaderText = "Nama";
            colNama.DataPropertyName = "NamaProduk";
            colNama.FillWeight = 23F;

            DataGridViewTextBoxColumn colKategori = new DataGridViewTextBoxColumn();
            colKategori.Name = "colKategori";
            colKategori.HeaderText = "Kategori";
            colKategori.DataPropertyName = "NamaKategori";
            colKategori.FillWeight = 16F;

            DataGridViewTextBoxColumn colTipe = new DataGridViewTextBoxColumn();
            colTipe.Name = "colTipe";
            colTipe.HeaderText = "Tipe";
            colTipe.DataPropertyName = "Tipe";
            colTipe.FillWeight = 10F;

            DataGridViewTextBoxColumn colHarga = new DataGridViewTextBoxColumn();
            colHarga.Name = "colHarga";
            colHarga.HeaderText = "Harga";
            colHarga.DataPropertyName = "HargaJual";
            colHarga.FillWeight = 12F;
            colHarga.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHarga.DefaultCellStyle.Format = "N0";

            DataGridViewTextBoxColumn colHpp = new DataGridViewTextBoxColumn();
            colHpp.Name = "colHpp";
            colHpp.HeaderText = "HPP";
            colHpp.DataPropertyName = "HppManual";
            colHpp.FillWeight = 11F;
            colHpp.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHpp.DefaultCellStyle.Format = "N0";

            DataGridViewTextBoxColumn colStok = new DataGridViewTextBoxColumn();
            colStok.Name = "colStok";
            colStok.HeaderText = "Stok";
            colStok.DataPropertyName = "Stok";
            colStok.FillWeight = 8F;
            colStok.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            DataGridViewTextBoxColumn colAktif = new DataGridViewTextBoxColumn();
            colAktif.Name = "colAktif";
            colAktif.HeaderText = "Aktif";
            colAktif.DataPropertyName = "IsActive";
            colAktif.FillWeight = 7F;
            colAktif.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridViewProduk.Columns.Add(colKode);
            dataGridViewProduk.Columns.Add(colNama);
            dataGridViewProduk.Columns.Add(colKategori);
            dataGridViewProduk.Columns.Add(colTipe);
            dataGridViewProduk.Columns.Add(colHarga);
            dataGridViewProduk.Columns.Add(colHpp);
            dataGridViewProduk.Columns.Add(colStok);
            dataGridViewProduk.Columns.Add(colAktif);
        }

        private void MuatCabang()
        {
            if (pengguna == null)
            {
                return;
            }

            try
            {
                List<Branch> daftarCabang = masterProdukService.AmbilDaftarCabang(pengguna);
                comboBoxCabang.DisplayMember = "NamaCabang";
                comboBoxCabang.ValueMember = "Id";
                comboBoxCabang.DataSource = daftarCabang;

                if (pengguna.BranchId.HasValue)
                {
                    comboBoxCabang.SelectedValue = pengguna.BranchId.Value;
                }

                comboBoxCabang.Enabled = pengguna.Role == "super_admin";
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesanProduk(ex.Message, false);
            }
        }

        private void MuatKategoriDropdown()
        {
            if (pengguna == null)
            {
                return;
            }

            try
            {
                List<Kategori> daftarKategori = masterProdukService.AmbilDaftarKategori(pengguna);

                object filterTerpilih = comboBoxFilterKategori.SelectedValue;
                object detailTerpilih = comboBoxKategori.SelectedValue;

                List<Kategori> itemFilter = new List<Kategori>();
                Kategori semua = new Kategori();
                semua.Id = 0;
                semua.NamaKategori = "Semua";
                itemFilter.Add(semua);
                itemFilter.AddRange(daftarKategori);

                comboBoxFilterKategori.DisplayMember = "NamaKategori";
                comboBoxFilterKategori.ValueMember = "Id";
                comboBoxFilterKategori.DataSource = itemFilter;

                if (filterTerpilih is int)
                {
                    comboBoxFilterKategori.SelectedValue = (int)filterTerpilih;
                }
                if (comboBoxFilterKategori.SelectedIndex < 0 && comboBoxFilterKategori.Items.Count > 0)
                {
                    comboBoxFilterKategori.SelectedIndex = 0;
                }

                List<Kategori> itemDetail = new List<Kategori>();
                Kategori tanpaKategori = new Kategori();
                tanpaKategori.Id = 0;
                tanpaKategori.NamaKategori = "(Tanpa Kategori)";
                itemDetail.Add(tanpaKategori);
                itemDetail.AddRange(daftarKategori);

                comboBoxKategori.DisplayMember = "NamaKategori";
                comboBoxKategori.ValueMember = "Id";
                comboBoxKategori.DataSource = itemDetail;

                if (detailTerpilih is int)
                {
                    comboBoxKategori.SelectedValue = (int)detailTerpilih;
                }
                if (comboBoxKategori.SelectedIndex < 0 && comboBoxKategori.Items.Count > 0)
                {
                    comboBoxKategori.SelectedIndex = 0;
                }
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesanProduk(ex.Message, false);
            }
        }

        private int AmbilBranchTerpilihId()
        {
            if (comboBoxCabang.SelectedValue is int)
            {
                return (int)comboBoxCabang.SelectedValue;
            }

            if (pengguna != null && pengguna.BranchId.HasValue)
            {
                return pengguna.BranchId.Value;
            }

            return 0;
        }

        private void MuatDaftarProduk()
        {
            if (pengguna == null)
            {
                return;
            }

            int branchId = AmbilBranchTerpilihId();
            if (branchId <= 0)
            {
                return;
            }

            int? categoryId = null;
            if (comboBoxFilterKategori.SelectedValue is int && (int)comboBoxFilterKategori.SelectedValue > 0)
            {
                categoryId = (int)comboBoxFilterKategori.SelectedValue;
            }

            string tipe = comboBoxFilterTipe.SelectedItem == null
                ? "Semua"
                : comboBoxFilterTipe.SelectedItem.ToString();

            sedangMemuat = true;

            try
            {
                daftarProduk = masterProdukService.AmbilDaftarProduk(
                    pengguna,
                    branchId,
                    textBoxCari.Text,
                    categoryId,
                    tipe,
                    checkBoxTampilkanNonaktif.Checked);

                dataGridViewProduk.DataSource = null;
                dataGridViewProduk.DataSource = daftarProduk;
                dataGridViewProduk.ClearSelection();
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesanProduk(ex.Message, false);
            }
            finally
            {
                sedangMemuat = false;
            }
        }

        private void ResetFormProduk()
        {
            produkTerpilihId = 0;
            produkTerpilihAktif = true;

            textBoxKode.Clear();
            textBoxNama.Clear();
            if (comboBoxKatalog.Items.Count > 0) comboBoxKatalog.SelectedValue = 0;

            if (comboBoxKategori.Items.Count > 0)
            {
                comboBoxKategori.SelectedIndex = 0;
            }

            if (comboBoxTipe.Items.Count > 0)
            {
                comboBoxTipe.SelectedIndex = 0;
            }

            AturNilaiNumeric(numericUpDownHarga, 0m, BatasMaksimalHarga, true);
            AturNilaiNumeric(numericUpDownHpp, 0m, BatasMaksimalHarga, true);
            checkBoxAktif.Checked = true;
            buttonNonaktifkan.Text = "Nonaktifkan";
            buttonNonaktifkan.Enabled = false;
            labelPesanProduk.Text = "";

            sedangMemuat = true;
            dataGridViewProduk.ClearSelection();
            sedangMemuat = false;

            PerbaruiKontrolMenurutTipe(0m);
            textBoxKode.Focus();
        }

        private void PerbaruiKontrolMenurutTipe(decimal stokSaatIni)
        {
            string tipe = comboBoxTipe.SelectedItem == null
                ? "retail"
                : comboBoxTipe.SelectedItem.ToString();

            bool hppOtomatis = tipe == "fnb" && pengaturan.EnableRecipeBom;
            numericUpDownHpp.Enabled = !hppOtomatis;
            numericUpDownHpp.ReadOnly = hppOtomatis;
            labelHppInfo.Visible = hppOtomatis;
            comboBoxKatalog.Enabled = tipe == "retail";

            if (tipe == "retail")
            {
                labelStokNilai.Text = stokSaatIni.ToString("0.##") + " (lewat Inventaris)";
            }
            else
            {
                labelStokNilai.Text = "- (lewat Inventaris)";
            }
        }

        private void dataGridViewProduk_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridViewProduk.Rows.Count)
            {
                return;
            }

            Produk produk = dataGridViewProduk.Rows[e.RowIndex].DataBoundItem as Produk;
            if (produk == null)
            {
                return;
            }

            string namaKolom = dataGridViewProduk.Columns[e.ColumnIndex].Name;

            if (namaKolom == "colStok")
            {
                e.Value = produk.Tipe == "retail"
                    ? produk.Stok.ToString("0.##")
                    : "-";
                e.FormattingApplied = true;
            }
            else if (namaKolom == "colAktif")
            {
                e.Value = produk.IsActive ? "Ya" : "Tidak";
                e.FormattingApplied = true;
            }

            if (!produk.IsActive)
            {
                e.CellStyle.ForeColor = Color.FromArgb(148, 163, 184);
                e.CellStyle.BackColor = Color.FromArgb(248, 250, 252);
            }
        }

        private void dataGridViewProduk_SelectionChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || dataGridViewProduk.SelectedRows.Count == 0)
            {
                return;
            }

            Produk terpilih = dataGridViewProduk.SelectedRows[0].DataBoundItem as Produk;
            if (terpilih == null)
            {
                return;
            }

            IsiFormDariProduk(terpilih);
        }

        private void IsiFormDariProduk(Produk terpilih)
        {
            produkTerpilihId = terpilih.Id;
            produkTerpilihAktif = terpilih.IsActive;

            textBoxKode.Text = terpilih.KodeItem;
            textBoxNama.Text = terpilih.NamaProduk;
            comboBoxKategori.SelectedValue = terpilih.CategoryId.HasValue ? terpilih.CategoryId.Value : 0;
            MuatKatalog(terpilih.KatalogId);
            comboBoxTipe.SelectedItem = terpilih.Tipe;
            AturNilaiNumeric(numericUpDownHarga, terpilih.HargaJual, BatasMaksimalHarga, true);
            AturNilaiNumeric(numericUpDownHpp, terpilih.HppManual, BatasMaksimalHarga, true);
            checkBoxAktif.Checked = terpilih.IsActive;

            buttonNonaktifkan.Enabled = true;
            buttonNonaktifkan.Text = terpilih.IsActive ? "Nonaktifkan" : "Aktifkan";
            labelPesanProduk.Text = "";

            PerbaruiKontrolMenurutTipe(terpilih.Stok);
        }

        private void AturNilaiNumeric(NumericUpDown kontrol, decimal nilai, decimal batasMaksimalDefault, bool sesuaikanDesimal)
        {
            kontrol.Minimum = nilai < 0m ? nilai : 0m;
            kontrol.Maximum = nilai > batasMaksimalDefault ? nilai : batasMaksimalDefault;

            if (sesuaikanDesimal)
            {
                if (nilai != decimal.Truncate(nilai))
                {
                    int skala = (decimal.GetBits(nilai)[3] >> 16) & 0x7F;
                    kontrol.DecimalPlaces = Math.Min(Math.Max(2, skala), 4);
                }
                else
                {
                    kontrol.DecimalPlaces = 0;
                }
            }

            kontrol.Value = nilai;
        }

        private void comboBoxTipe_SelectedIndexChanged(object sender, EventArgs e)
        {
            decimal stokSaatIni = 0m;
            if (produkTerpilihId > 0 && dataGridViewProduk.SelectedRows.Count > 0)
            {
                Produk terpilih = dataGridViewProduk.SelectedRows[0].DataBoundItem as Produk;
                if (terpilih != null)
                {
                    stokSaatIni = terpilih.Stok;
                }
            }

            PerbaruiKontrolMenurutTipe(stokSaatIni);
        }

        private void comboBoxCabang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat)
            {
                return;
            }

            MuatDaftarProduk();
            ResetFormProduk();
        }

        private void FilterProduk_Changed(object sender, EventArgs e)
        {
            if (sedangMemuat)
            {
                return;
            }

            MuatDaftarProduk();
        }

        private void buttonBaru_Click(object sender, EventArgs e)
        {
            ResetFormProduk();
        }

        private void buttonSimpan_Click(object sender, EventArgs e)
        {
            if (pengguna == null)
            {
                return;
            }

            Produk produk = new Produk();
            produk.Id = produkTerpilihId;
            produk.BranchId = AmbilBranchTerpilihId();

            int? categoryId = null;
            if (comboBoxKategori.SelectedValue is int && (int)comboBoxKategori.SelectedValue > 0)
            {
                categoryId = (int)comboBoxKategori.SelectedValue;
            }
            produk.CategoryId = categoryId;

            produk.KodeItem = textBoxKode.Text;
            produk.NamaProduk = textBoxNama.Text;
            produk.Tipe = comboBoxTipe.SelectedItem == null ? "retail" : comboBoxTipe.SelectedItem.ToString();
            produk.HargaJual = numericUpDownHarga.Value;
            produk.HppManual = numericUpDownHpp.Value;
            produk.KatalogId = produk.Tipe == "retail" && comboBoxKatalog.SelectedValue is int &&
                (int)comboBoxKatalog.SelectedValue > 0 ? (int?)comboBoxKatalog.SelectedValue : null;
            produk.IsActive = checkBoxAktif.Checked;

            HasilOperasi hasil = masterProdukService.SimpanProduk(pengguna, produk, pengaturan.EnableRecipeBom);

            if (!hasil.Berhasil)
            {
                TampilkanPesanProduk(hasil.Pesan, false);
                return;
            }

            if (!produk.IsActive && !checkBoxTampilkanNonaktif.Checked)
            {
                sedangMemuat = true;
                checkBoxTampilkanNonaktif.Checked = true;
                sedangMemuat = false;
            }

            MuatDaftarProduk();
            PilihBarisProduk(hasil.IdBaru);
            TampilkanPesanProduk(hasil.Pesan, true);
        }

        private void buttonNonaktifkan_Click(object sender, EventArgs e)
        {
            if (pengguna == null || produkTerpilihId <= 0)
            {
                return;
            }

            bool targetStatus = !produkTerpilihAktif;
            string aksi = targetStatus ? "aktifkan" : "nonaktifkan";

            DialogResult konfirmasi = MessageBox.Show(
                "Apakah Anda yakin ingin me" + aksi + " produk '" + textBoxNama.Text.Trim() + "'?",
                "Konfirmasi Status Produk",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            HasilOperasi hasil = masterProdukService.UbahStatusAktifProduk(pengguna, produkTerpilihId, targetStatus);

            if (!hasil.Berhasil)
            {
                TampilkanPesanProduk(hasil.Pesan, false);
                return;
            }

            if (!targetStatus && !checkBoxTampilkanNonaktif.Checked)
            {
                MuatDaftarProduk();
                ResetFormProduk();
            }
            else
            {
                MuatDaftarProduk();
                PilihBarisProduk(hasil.IdBaru);
            }

            TampilkanPesanProduk(hasil.Pesan, true);
        }

        private void PilihBarisProduk(int id)
        {
            if (id <= 0)
            {
                return;
            }

            sedangMemuat = true;

            foreach (DataGridViewRow baris in dataGridViewProduk.Rows)
            {
                Produk item = baris.DataBoundItem as Produk;
                if (item != null && item.Id == id)
                {
                    baris.Selected = true;
                    IsiFormDariProduk(item);
                    break;
                }
            }

            sedangMemuat = false;
        }

        private void tabControlMaster_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControlMaster.SelectedTab == tabPageProduk && pengguna != null)
            {
                sedangMemuat = true;
                MuatKategoriDropdown();
                sedangMemuat = false;
                MuatDaftarProduk();
            }
        }

        private void UcKategori_KategoriBerubah(object sender, EventArgs e)
        {
            if (pengguna == null)
            {
                return;
            }

            sedangMemuat = true;
            MuatKategoriDropdown();
            sedangMemuat = false;
            MuatDaftarProduk();
        }

        private void TampilkanPesanProduk(string pesan, bool sukses)
        {
            labelPesanProduk.ForeColor = sukses
                ? Tema.SuksesTeks
                : Color.FromArgb(185, 28, 28);
            labelPesanProduk.Text = pesan;
        }
        private void MuatKatalog(int? dipilih)
        {
            try
            {
                List<ProdukKatalog> pilihan = new ProductCatalogService().AmbilPilihan(pengguna, AmbilBranchTerpilihId());
                pilihan.Insert(0, new ProdukKatalog { Id = 0, Sku = "Belum tertaut", NamaBarang = "tidak dapat transfer", IsActive = true });
                comboBoxKatalog.DataSource = null;
                comboBoxKatalog.DisplayMember = "Tampilan";
                comboBoxKatalog.ValueMember = "Id";
                comboBoxKatalog.DataSource = pilihan;
                comboBoxKatalog.SelectedValue = dipilih ?? 0;
            }
            catch (InvalidOperationException ex) { TampilkanPesanProduk(ex.Message, false); }
        }

        private void buttonKelolaKatalog_Click(object sender, EventArgs e)
        {
            using (OmniPos.Forms.KatalogForm form = new OmniPos.Forms.KatalogForm())
            {
                form.Pengguna = pengguna;
                form.CabangId = AmbilBranchTerpilihId();
                form.ShowDialog(this);
            }
            int? dipilih = comboBoxKatalog.SelectedValue is int ? (int?)comboBoxKatalog.SelectedValue : null;
            MuatKatalog(dipilih);
        }
    }
}
