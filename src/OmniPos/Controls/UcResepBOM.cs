using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcResepBOM : UserControl
    {
        private readonly RecipeService recipeService = new RecipeService();
        private User pengguna;
        private List<Produk> daftarMenu = new List<Produk>();
        private List<BahanBaku> masterBahan = new List<BahanBaku>();
        private List<ResepItem> resepAktif = new List<ResepItem>();
        private Produk menuTerpilih;
        private bool sedangMemuat;
        private bool resepBerhasilDimuat;

        public UcResepBOM()
        {
            InitializeComponent();
            SiapkanKolomGridMenu();
            SiapkanKolomGridResep();
            KosongkanEditorResep();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;

            sedangMemuat = true;
            try
            {
                MuatCabang();
                MuatMasterBahan();
            }
            finally
            {
                sedangMemuat = false;
            }

            MuatDaftarMenu();
        }

        private void SiapkanKolomGridMenu()
        {
            dataGridViewMenu.AutoGenerateColumns = false;
            dataGridViewMenu.Columns.Clear();

            DataGridViewTextBoxColumn colKode = new DataGridViewTextBoxColumn();
            colKode.Name = "colKode";
            colKode.HeaderText = "Kode";
            colKode.DataPropertyName = "KodeItem";
            colKode.FillWeight = 28F;

            DataGridViewTextBoxColumn colMenu = new DataGridViewTextBoxColumn();
            colMenu.Name = "colMenu";
            colMenu.HeaderText = "Menu";
            colMenu.DataPropertyName = "NamaProduk";
            colMenu.FillWeight = 46F;

            DataGridViewTextBoxColumn colHpp = new DataGridViewTextBoxColumn();
            colHpp.Name = "colHpp";
            colHpp.HeaderText = "HPP";
            colHpp.DataPropertyName = "HppManual";
            colHpp.FillWeight = 26F;
            colHpp.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHpp.DefaultCellStyle.Format = "N0";

            dataGridViewMenu.Columns.Add(colKode);
            dataGridViewMenu.Columns.Add(colMenu);
            dataGridViewMenu.Columns.Add(colHpp);
        }

        private void SiapkanKolomGridResep()
        {
            dataGridViewResep.AutoGenerateColumns = false;
            dataGridViewResep.Columns.Clear();

            DataGridViewTextBoxColumn colBahan = new DataGridViewTextBoxColumn();
            colBahan.Name = "colBahan";
            colBahan.HeaderText = "Bahan";
            colBahan.DataPropertyName = "NamaBahan";
            colBahan.FillWeight = 32F;

            DataGridViewTextBoxColumn colSatuan = new DataGridViewTextBoxColumn();
            colSatuan.Name = "colSatuan";
            colSatuan.HeaderText = "Satuan";
            colSatuan.DataPropertyName = "Satuan";
            colSatuan.FillWeight = 14F;

            DataGridViewTextBoxColumn colTakaran = new DataGridViewTextBoxColumn();
            colTakaran.Name = "colTakaran";
            colTakaran.HeaderText = "Takaran";
            colTakaran.DataPropertyName = "Takaran";
            colTakaran.FillWeight = 16F;
            colTakaran.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTakaran.DefaultCellStyle.Format = "#,##0.##";

            DataGridViewTextBoxColumn colHarga = new DataGridViewTextBoxColumn();
            colHarga.Name = "colHarga";
            colHarga.HeaderText = "Harga";
            colHarga.DataPropertyName = "HargaBeliSatuan";
            colHarga.FillWeight = 18F;
            colHarga.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHarga.DefaultCellStyle.Format = "N0";

            DataGridViewTextBoxColumn colBiaya = new DataGridViewTextBoxColumn();
            colBiaya.Name = "colBiaya";
            colBiaya.HeaderText = "Biaya";
            colBiaya.DataPropertyName = "Biaya";
            colBiaya.FillWeight = 20F;
            colBiaya.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBiaya.DefaultCellStyle.Format = "N0";

            dataGridViewResep.Columns.Add(colBahan);
            dataGridViewResep.Columns.Add(colSatuan);
            dataGridViewResep.Columns.Add(colTakaran);
            dataGridViewResep.Columns.Add(colHarga);
            dataGridViewResep.Columns.Add(colBiaya);
        }

        private void MuatCabang()
        {
            if (pengguna == null)
            {
                return;
            }

            try
            {
                List<Branch> daftarCabang = recipeService.AmbilDaftarCabang(pengguna);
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
                TampilkanPesan(ex.Message, false);
            }
        }

        private void MuatMasterBahan()
        {
            if (pengguna == null)
            {
                return;
            }

            try
            {
                masterBahan = recipeService.AmbilSemuaMasterBahan(pengguna);
                comboBoxBahan.DisplayMember = "NamaBahan";
                comboBoxBahan.ValueMember = "Id";
                comboBoxBahan.DataSource = masterBahan;
                PerbaruiLabelSatuan();
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesan(ex.Message, false);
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

        private void MuatDaftarMenu(int pilihProductId = 0)
        {
            if (pengguna == null)
            {
                return;
            }

            int branchId = AmbilBranchTerpilihId();
            if (branchId <= 0)
            {
                KosongkanEditorResep();
                return;
            }

            sedangMemuat = true;

            try
            {
                daftarMenu = recipeService.AmbilDaftarMenuFnb(pengguna, branchId);
                dataGridViewMenu.DataSource = null;
                dataGridViewMenu.DataSource = daftarMenu;
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesan(ex.Message, false);
                daftarMenu = new List<Produk>();
                dataGridViewMenu.DataSource = null;
            }
            finally
            {
                sedangMemuat = false;
            }

            if (daftarMenu.Count == 0)
            {
                KosongkanEditorResep();
                return;
            }

            int targetIndex = 0;
            if (pilihProductId > 0)
            {
                for (int i = 0; i < dataGridViewMenu.Rows.Count; i++)
                {
                    Produk item = dataGridViewMenu.Rows[i].DataBoundItem as Produk;
                    if (item != null && item.Id == pilihProductId)
                    {
                        targetIndex = i;
                        break;
                    }
                }
            }

            sedangMemuat = true;
            try
            {
                dataGridViewMenu.ClearSelection();
                dataGridViewMenu.Rows[targetIndex].Selected = true;
            }
            finally
            {
                sedangMemuat = false;
            }

            MuatResepUntukMenuTerpilih();
        }

        private void KosongkanEditorResep()
        {
            menuTerpilih = null;
            resepBerhasilDimuat = false;
            resepAktif = new List<ResepItem>();
            labelJudulResep.Text = "Resep: (belum ada menu F&B)";
            labelHargaJualNilai.Text = "Rp 0";
            labelHppNilai.Text = "Rp 0";
            buttonTambahBahan.Enabled = false;
            buttonHapusBaris.Enabled = false;
            buttonSimpanResep.Enabled = false;
            PerbaruiGridResep();
        }

        private void dataGridViewMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (sedangMemuat || e.RowIndex < 0 || resepBerhasilDimuat)
            {
                return;
            }

            MuatResepUntukMenuTerpilih();
        }

        private void dataGridViewMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || dataGridViewMenu.SelectedRows.Count == 0)
            {
                return;
            }

            MuatResepUntukMenuTerpilih();
        }

        private void MuatResepUntukMenuTerpilih()
        {
            if (dataGridViewMenu.SelectedRows.Count == 0)
            {
                return;
            }

            Produk terpilih = dataGridViewMenu.SelectedRows[0].DataBoundItem as Produk;
            if (terpilih == null)
            {
                return;
            }

            menuTerpilih = terpilih;
            resepBerhasilDimuat = false;
            labelJudulResep.Text = "Resep: " + terpilih.NamaProduk;
            labelHargaJualNilai.Text = "Rp " + terpilih.HargaJual.ToString("N0");
            buttonTambahBahan.Enabled = false;
            buttonHapusBaris.Enabled = false;
            buttonSimpanResep.Enabled = false;
            labelPesan.Text = "";

            try
            {
                resepAktif = recipeService.AmbilResepProduk(pengguna, terpilih.Id);
                resepBerhasilDimuat = true;
                buttonTambahBahan.Enabled = masterBahan.Count > 0;
                buttonHapusBaris.Enabled = true;
                buttonSimpanResep.Enabled = true;
            }
            catch (InvalidOperationException ex)
            {
                resepAktif = new List<ResepItem>();
                TampilkanPesan(ex.Message, false);
            }

            PerbaruiGridResep();
        }

        private bool PerbaruiGridResep()
        {
            dataGridViewResep.DataSource = null;
            dataGridViewResep.DataSource = resepAktif;
            try
            {
                decimal totalHpp = recipeService.HitungHpp(resepAktif);
                labelHppNilai.Text = "Rp " + totalHpp.ToString("N0");
                buttonSimpanResep.Enabled = menuTerpilih != null;
                return true;
            }
            catch (InvalidOperationException ex)
            {
                labelHppNilai.Text = "Tidak valid";
                buttonSimpanResep.Enabled = false;
                TampilkanPesan(ex.Message, false);
                return false;
            }
        }

        private void comboBoxCabang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat)
            {
                return;
            }

            MuatDaftarMenu();
        }

        private void comboBoxBahan_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerbaruiLabelSatuan();
        }

        private void PerbaruiLabelSatuan()
        {
            BahanBaku bahan = comboBoxBahan.SelectedItem as BahanBaku;
            labelSatuanTakaran.Text = bahan == null ? "" : bahan.Satuan;
        }

        private void buttonTambahBahan_Click(object sender, EventArgs e)
        {
            if (menuTerpilih == null || !resepBerhasilDimuat)
            {
                TampilkanPesan("Pilih menu F&B dan pastikan resep berhasil dimuat terlebih dahulu.", false);
                return;
            }

            BahanBaku bahan = comboBoxBahan.SelectedItem as BahanBaku;
            if (bahan == null)
            {
                TampilkanPesan("Pilih bahan baku terlebih dahulu.", false);
                return;
            }

            decimal takaran = numericUpDownTakaran.Value;
            if (takaran <= 0m)
            {
                TampilkanPesan("Takaran harus lebih dari 0.", false);
                return;
            }

            ResepItem itemAda = null;
            foreach (ResepItem item in resepAktif)
            {
                if (item.RawMaterialId == bahan.Id)
                {
                    itemAda = item;
                    break;
                }
            }

            if (itemAda != null)
            {
                // Satu bahan hanya muncul sekali per resep; menambah bahan yang sama memperbarui takaran.
                itemAda.Takaran = takaran;
                itemAda.HargaBeliSatuan = bahan.HargaBeliSatuan;
            }
            else
            {
                ResepItem baru = new ResepItem();
                baru.ProductId = menuTerpilih.Id;
                baru.RawMaterialId = bahan.Id;
                baru.NamaBahan = bahan.NamaBahan;
                baru.Satuan = bahan.Satuan;
                baru.Takaran = takaran;
                baru.HargaBeliSatuan = bahan.HargaBeliSatuan;
                resepAktif.Add(baru);
            }

            if (PerbaruiGridResep())
                TampilkanPesan("Bahan ditambahkan ke daftar resep. Klik Simpan Resep untuk menyimpan.", true);
        }

        private void buttonHapusBaris_Click(object sender, EventArgs e)
        {
            if (menuTerpilih == null || !resepBerhasilDimuat || dataGridViewResep.SelectedRows.Count == 0)
            {
                TampilkanPesan("Pilih baris bahan yang ingin dihapus dari resep.", false);
                return;
            }

            ResepItem terpilih = dataGridViewResep.SelectedRows[0].DataBoundItem as ResepItem;
            if (terpilih == null)
            {
                return;
            }

            resepAktif.Remove(terpilih);
            if (PerbaruiGridResep())
                TampilkanPesan("Baris bahan dihapus. Klik Simpan Resep untuk menyimpan perubahan.", true);
        }

        private void buttonSimpanResep_Click(object sender, EventArgs e)
        {
            if (pengguna == null || menuTerpilih == null || !resepBerhasilDimuat)
            {
                return;
            }

            int productId = menuTerpilih.Id;
            HasilOperasi hasil = recipeService.SimpanResep(pengguna, productId, resepAktif);

            if (!hasil.Berhasil)
            {
                TampilkanPesan(hasil.Pesan, false);
                return;
            }

            MuatDaftarMenu(productId);
            TampilkanPesan(hasil.Pesan + " HPP: Rp " + hasil.NilaiDecimal.ToString("N0"), true);
        }

        private void TampilkanPesan(string pesan, bool sukses)
        {
            labelPesan.ForeColor = sukses
                ? Tema.SuksesTeks
                : Color.FromArgb(185, 28, 28);
            labelPesan.Text = pesan;
        }
    }
}
