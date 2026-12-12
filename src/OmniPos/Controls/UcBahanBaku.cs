using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcBahanBaku : UserControl
    {
        private const decimal BatasMaksimalHarga = 9999999999m;
        private const decimal BatasMaksimalStokMin = 99999999.99m;
        private readonly RecipeService recipeService = new RecipeService();
        private User pengguna;
        private List<BahanBaku> daftarBahan = new List<BahanBaku>();
        private int bahanTerpilihId;
        private decimal stokCabangTerpilih;
        private bool sedangMemuat;

        public UcBahanBaku()
        {
            InitializeComponent();
            SiapkanKolomGrid();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;

            sedangMemuat = true;
            try
            {
                MuatCabang();
            }
            finally
            {
                sedangMemuat = false;
            }

            MuatDaftarBahan();
            ResetForm();
        }

        private void SiapkanKolomGrid()
        {
            dataGridViewBahan.AutoGenerateColumns = false;
            dataGridViewBahan.Columns.Clear();

            DataGridViewTextBoxColumn colBahan = new DataGridViewTextBoxColumn();
            colBahan.Name = "colBahan";
            colBahan.HeaderText = "Bahan";
            colBahan.DataPropertyName = "NamaBahan";
            colBahan.FillWeight = 28F;

            DataGridViewTextBoxColumn colSatuan = new DataGridViewTextBoxColumn();
            colSatuan.Name = "colSatuan";
            colSatuan.HeaderText = "Satuan";
            colSatuan.DataPropertyName = "Satuan";
            colSatuan.FillWeight = 12F;

            DataGridViewTextBoxColumn colHarga = new DataGridViewTextBoxColumn();
            colHarga.Name = "colHarga";
            colHarga.HeaderText = "Harga beli";
            colHarga.DataPropertyName = "HargaBeliSatuan";
            colHarga.FillWeight = 16F;
            colHarga.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHarga.DefaultCellStyle.Format = "N0";

            DataGridViewTextBoxColumn colStok = new DataGridViewTextBoxColumn();
            colStok.Name = "colStok";
            colStok.HeaderText = "Stok";
            colStok.DataPropertyName = "StokCabang";
            colStok.FillWeight = 15F;
            colStok.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colStok.DefaultCellStyle.Format = "#,##0.##";

            DataGridViewTextBoxColumn colStokMin = new DataGridViewTextBoxColumn();
            colStokMin.Name = "colStokMin";
            colStokMin.HeaderText = "Stok min";
            colStokMin.DataPropertyName = "StokMinimum";
            colStokMin.FillWeight = 15F;
            colStokMin.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colStokMin.DefaultCellStyle.Format = "#,##0.##";

            DataGridViewTextBoxColumn colStatus = new DataGridViewTextBoxColumn();
            colStatus.Name = "colStatus";
            colStatus.HeaderText = "Status";
            colStatus.DataPropertyName = "Id";
            colStatus.FillWeight = 14F;
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dataGridViewBahan.Columns.Add(colBahan);
            dataGridViewBahan.Columns.Add(colSatuan);
            dataGridViewBahan.Columns.Add(colHarga);
            dataGridViewBahan.Columns.Add(colStok);
            dataGridViewBahan.Columns.Add(colStokMin);
            dataGridViewBahan.Columns.Add(colStatus);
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

        private void MuatDaftarBahan()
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

            sedangMemuat = true;

            try
            {
                daftarBahan = recipeService.AmbilDaftarBahan(
                    pengguna,
                    branchId,
                    textBoxCari.Text,
                    checkBoxStokMenipis.Checked);

                dataGridViewBahan.DataSource = null;
                dataGridViewBahan.DataSource = daftarBahan;
                dataGridViewBahan.ClearSelection();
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
            bahanTerpilihId = 0;
            stokCabangTerpilih = 0m;

            textBoxNamaBahan.Clear();
            if (comboBoxSatuan.Items.Count > 0)
            {
                comboBoxSatuan.SelectedIndex = 0;
            }
            AturNilaiNumeric(numericUpDownHargaBeli, 0m, BatasMaksimalHarga, true);
            AturNilaiNumeric(numericUpDownStokMin, 5m, BatasMaksimalStokMin, false);
            buttonHapus.Enabled = false;
            labelPesan.Text = "";

            PerbaruiLabelStokSaatIni();

            sedangMemuat = true;
            dataGridViewBahan.ClearSelection();
            sedangMemuat = false;

            textBoxNamaBahan.Focus();
        }

        private void PerbaruiLabelStokSaatIni()
        {
            string satuan = comboBoxSatuan.SelectedItem == null ? "" : comboBoxSatuan.SelectedItem.ToString();
            labelStokSaatIniNilai.Text = stokCabangTerpilih.ToString("#,##0.##") + " " + satuan;
        }

        private void dataGridViewBahan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridViewBahan.Rows.Count)
            {
                return;
            }

            BahanBaku item = dataGridViewBahan.Rows[e.RowIndex].DataBoundItem as BahanBaku;
            if (item == null)
            {
                return;
            }

            bool menipis = item.StokCabang <= item.StokMinimum;
            string namaKolom = dataGridViewBahan.Columns[e.ColumnIndex].Name;

            if (namaKolom == "colStatus")
            {
                e.Value = menipis ? "Menipis" : "OK";
                e.FormattingApplied = true;
            }

            if (menipis)
            {
                e.CellStyle.BackColor = Tema.PeringatanLatar;
                e.CellStyle.ForeColor = Tema.PeringatanTeks;

                if (namaKolom == "colStatus")
                {
                    e.CellStyle.Font = new Font(dataGridViewBahan.Font, FontStyle.Bold);
                }
            }
            else if (namaKolom == "colStatus")
            {
                e.CellStyle.ForeColor = Tema.SuksesTeks;
                e.CellStyle.Font = new Font(dataGridViewBahan.Font, FontStyle.Bold);
            }
        }

        private void dataGridViewBahan_SelectionChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || dataGridViewBahan.SelectedRows.Count == 0)
            {
                return;
            }

            BahanBaku terpilih = dataGridViewBahan.SelectedRows[0].DataBoundItem as BahanBaku;
            if (terpilih == null)
            {
                return;
            }

            IsiFormDariBahan(terpilih);
        }

        private void IsiFormDariBahan(BahanBaku terpilih)
        {
            bahanTerpilihId = terpilih.Id;
            stokCabangTerpilih = terpilih.StokCabang;

            textBoxNamaBahan.Text = terpilih.NamaBahan;
            if (comboBoxSatuan.Items.Contains(terpilih.Satuan))
            {
                comboBoxSatuan.SelectedItem = terpilih.Satuan;
            }
            else if (comboBoxSatuan.Items.Count > 0)
            {
                comboBoxSatuan.SelectedIndex = 0;
            }

            AturNilaiNumeric(numericUpDownHargaBeli, terpilih.HargaBeliSatuan, BatasMaksimalHarga, true);
            AturNilaiNumeric(numericUpDownStokMin, terpilih.StokMinimum, BatasMaksimalStokMin, false);
            buttonHapus.Enabled = true;
            labelPesan.Text = "";

            PerbaruiLabelStokSaatIni();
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

        private void comboBoxCabang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat)
            {
                return;
            }

            MuatDaftarBahan();
            ResetForm();
        }

        private void FilterBahan_Changed(object sender, EventArgs e)
        {
            if (sedangMemuat)
            {
                return;
            }

            MuatDaftarBahan();
        }

        private void comboBoxSatuan_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerbaruiLabelStokSaatIni();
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

            BahanBaku bahan = new BahanBaku();
            bahan.Id = bahanTerpilihId;
            bahan.NamaBahan = textBoxNamaBahan.Text;
            bahan.Satuan = comboBoxSatuan.SelectedItem == null ? "" : comboBoxSatuan.SelectedItem.ToString();
            bahan.HargaBeliSatuan = numericUpDownHargaBeli.Value;
            bahan.StokMinimum = numericUpDownStokMin.Value;

            HasilOperasi hasil = recipeService.SimpanBahan(pengguna, bahan);

            if (!hasil.Berhasil)
            {
                TampilkanPesan(hasil.Pesan, false);
                return;
            }

            MuatDaftarBahan();
            PilihBarisBahan(hasil.IdBaru);
            TampilkanPesan(hasil.Pesan, true);
        }

        private void buttonHapus_Click(object sender, EventArgs e)
        {
            if (pengguna == null || bahanTerpilihId <= 0)
            {
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Hapus bahan baku '" + textBoxNamaBahan.Text.Trim() + "'?",
                "Konfirmasi Hapus Bahan Baku",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            HasilOperasi hasil = recipeService.HapusBahan(pengguna, bahanTerpilihId);

            if (!hasil.Berhasil)
            {
                TampilkanPesan(hasil.Pesan, false);
                return;
            }

            MuatDaftarBahan();
            ResetForm();
            TampilkanPesan(hasil.Pesan, true);
        }

        private void PilihBarisBahan(int id)
        {
            if (id <= 0)
            {
                return;
            }

            sedangMemuat = true;

            foreach (DataGridViewRow baris in dataGridViewBahan.Rows)
            {
                BahanBaku item = baris.DataBoundItem as BahanBaku;
                if (item != null && item.Id == id)
                {
                    baris.Selected = true;
                    IsiFormDariBahan(item);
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

        private void dataGridViewBahan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
