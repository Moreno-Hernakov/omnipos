using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Forms
{
    public partial class DaftarNotaForm : Form
    {
        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");
        private static readonly Color WarnaMerah = Color.FromArgb(185, 28, 28);
        private static readonly Color WarnaPeringatan = Color.FromArgb(194, 65, 12);

        private readonly TransactionService transactionService = new TransactionService();
        private readonly StrukService strukService = new StrukService();

        private User pengguna;
        private PengaturanAplikasi pengaturan;
        private int? branchId;

        public Transaksi NotaUntukDilunasi { get; private set; }
        public bool AdaPerubahanData { get; private set; }

        public DaftarNotaForm()
        {
            InitializeComponent();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan, int? branchId)
        {
            this.pengguna = pengguna;
            this.pengaturan = pengaturan ?? new PengaturanAplikasi();
            this.branchId = branchId;

            comboBoxStatus.SelectedIndex = 0; // hold
            dateTimePickerTanggal.Value = DateTime.Today;
            dateTimePickerTanggal.Checked = true;

            MuatDaftar();
        }

        private void MuatDaftar()
        {
            dataGridViewNota.Rows.Clear();

            string statusDipilih = comboBoxStatus.SelectedItem == null
                ? "hold"
                : comboBoxStatus.SelectedItem.ToString();
            string statusFilter = statusDipilih == "Semua" ? "all" : statusDipilih;
            DateTime? tanggalFilter = dateTimePickerTanggal.Checked
                ? (DateTime?)dateTimePickerTanggal.Value.Date
                : null;

            string pesanError;
            List<Transaksi> daftar = transactionService.AmbilDaftarTransaksi(
                pengguna,
                branchId,
                statusFilter,
                tanggalFilter,
                (int)numericUpDownHalaman.Value,
                out pesanError);

            if (!string.IsNullOrEmpty(pesanError))
            {
                labelKosong.Text = pesanError;
                labelKosong.Visible = true;
                dataGridViewNota.Visible = false;
                PerbaruiStatusTombol();
                return;
            }

            if (daftar.Count == 0)
            {
                labelKosong.Text = "Tidak ada nota untuk filter ini.";
                labelKosong.Visible = true;
                dataGridViewNota.Visible = false;
                PerbaruiStatusTombol();
                return;
            }

            labelKosong.Visible = false;
            dataGridViewNota.Visible = true;

            foreach (Transaksi item in daftar)
            {
                string waktu = item.Waktu.ToString("dd/MM HH:mm", BudayaIndonesia);
                string label = string.IsNullOrWhiteSpace(item.LabelMejaPelanggan) ? "-" : item.LabelMejaPelanggan;
                string pelanggan = string.IsNullOrWhiteSpace(item.NamaPelanggan) ? "Umum" : item.NamaPelanggan;
                string total = item.TotalAkhir.ToString("N0", BudayaIndonesia);

                int idx = dataGridViewNota.Rows.Add(
                    item.NomorNota,
                    waktu,
                    label,
                    pelanggan,
                    total,
                    item.Status);

                DataGridViewRow baris = dataGridViewNota.Rows[idx];
                baris.Tag = item;

                if (item.Status == "hold")
                {
                    baris.Cells["colStatus"].Style.ForeColor = WarnaPeringatan;
                }
                else if (item.Status == "void")
                {
                    baris.Cells["colStatus"].Style.ForeColor = WarnaMerah;
                }
                else
                {
                    baris.Cells["colStatus"].Style.ForeColor = Tema.SuksesTeks;
                }
            }

            PerbaruiStatusTombol();
        }

        private Transaksi AmbilNotaTerpilih()
        {
            if (dataGridViewNota.SelectedRows.Count == 0)
            {
                return null;
            }

            return dataGridViewNota.SelectedRows[0].Tag as Transaksi;
        }

        private void PerbaruiStatusTombol()
        {
            Transaksi terpilih = AmbilNotaTerpilih();

            if (terpilih == null)
            {
                buttonBukaLunasi.Enabled = false;
                buttonCetakUlang.Enabled = false;
                buttonVoid.Enabled = false;
                return;
            }

            buttonBukaLunasi.Enabled = terpilih.Status == "hold";
            buttonCetakUlang.Enabled = true;

            if (terpilih.Status == "hold")
            {
                buttonVoid.Enabled = true;
            }
            else if (terpilih.Status == "paid")
            {
                buttonVoid.Enabled = pengguna != null
                    && (pengguna.Role == "super_admin" || pengguna.Role == "branch_manager");
            }
            else
            {
                buttonVoid.Enabled = false;
            }
        }

        private void buttonMuat_Click(object sender, EventArgs e)
        {
            MuatDaftar();
        }

        private void dataGridViewNota_SelectionChanged(object sender, EventArgs e)
        {
            PerbaruiStatusTombol();
        }

        private void dataGridViewNota_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            Transaksi terpilih = AmbilNotaTerpilih();
            if (terpilih != null && terpilih.Status == "hold")
            {
                buttonBukaLunasi.PerformClick();
            }
        }

        private void buttonBukaLunasi_Click(object sender, EventArgs e)
        {
            Transaksi terpilih = AmbilNotaTerpilih();

            if (terpilih == null || terpilih.Status != "hold")
            {
                return;
            }

            string pesanError;
            Transaksi detail = transactionService.AmbilDetailTransaksi(pengguna, terpilih.Id, out pesanError);

            if (detail == null)
            {
                MessageBox.Show(
                    string.IsNullOrEmpty(pesanError) ? "Detail nota tidak dapat dimuat." : pesanError,
                    "Buka & Lunasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            NotaUntukDilunasi = detail;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCetakUlang_Click(object sender, EventArgs e)
        {
            Transaksi terpilih = AmbilNotaTerpilih();

            if (terpilih == null)
            {
                return;
            }

            string pesanError;
            DataStruk dataStruk = strukService.SiapkanDataCetakUlang(pengguna, terpilih.Id, out pesanError);

            if (dataStruk == null)
            {
                MessageBox.Show(
                    string.IsNullOrEmpty(pesanError) ? "Data struk tidak dapat dimuat." : pesanError,
                    "Cetak Ulang Struk",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (StrukPreviewForm preview = new StrukPreviewForm())
            {
                preview.AturData(dataStruk);
                preview.ShowDialog(this);
            }
        }

        private void buttonVoid_Click(object sender, EventArgs e)
        {
            Transaksi terpilih = AmbilNotaTerpilih();

            if (terpilih == null || terpilih.Status == "void")
            {
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Batalkan (void) nota " + terpilih.NomorNota + "?\r\nStok yang sudah dipotong akan dikembalikan.",
                "Konfirmasi Void Nota",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            buttonBukaLunasi.Enabled = false;
            buttonCetakUlang.Enabled = false;
            buttonVoid.Enabled = false;
            buttonMuat.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                HasilTransaksi hasil = transactionService.VoidTransaksi(pengguna, terpilih.Id);

                if (!hasil.Berhasil)
                {
                    MessageBox.Show(hasil.Pesan, "Void Nota", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AdaPerubahanData = true;
                MessageBox.Show(hasil.Pesan, "Void Nota", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MuatDaftar();
            }
            finally
            {
                buttonMuat.Enabled = true;
                Cursor = Cursors.Default;
                PerbaruiStatusTombol();
            }
        }

        private void buttonTutup_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
