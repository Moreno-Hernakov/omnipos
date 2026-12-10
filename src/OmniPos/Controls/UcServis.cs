using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcServis : UserControl
    {
        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");
        private static readonly Color WarnaMerah = Color.FromArgb(185, 28, 28);
        private static readonly Color WarnaProses = Color.FromArgb(29, 78, 216);
        private static readonly Color WarnaPeringatan = Color.FromArgb(194, 65, 12);

        private readonly ServisService servisService = new ServisService();
        private readonly ShiftService shiftService = new ShiftService();

        private User pengguna;
        private PengaturanAplikasi pengaturan;

        public UcServis()
        {
            InitializeComponent();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
            this.pengaturan = pengaturan ?? new PengaturanAplikasi();

            comboBoxStatus.SelectedIndex = 0; // Semua
            dateTimePickerTanggal.Value = DateTime.Today;
            dateTimePickerTanggal.Checked = true;

            MuatFilterCabang();
            MuatDaftarAntrean();
        }

        private void MuatFilterCabang()
        {
            comboBoxCabang.Items.Clear();

            bool tampilCabang = pengguna != null
                && pengguna.Role == "super_admin"
                && pengaturan.EnableMultiBranch;

            labelCabang.Visible = tampilCabang;
            comboBoxCabang.Visible = tampilCabang;

            if (!tampilCabang)
            {
                return;
            }

            Cabang semua = new Cabang();
            semua.Id = 0;
            semua.NamaCabang = "Semua cabang";
            comboBoxCabang.Items.Add(semua);

            string pesanError;
            List<Cabang> daftarCabang = shiftService.AmbilDaftarCabang(out pesanError);

            foreach (Cabang cabang in daftarCabang)
            {
                comboBoxCabang.Items.Add(cabang);
            }

            comboBoxCabang.SelectedIndex = 0;
        }

        private void MuatDaftarAntrean(int? pilihJobId = null)
        {
            dataGridViewAntrean.Rows.Clear();

            int? branchFilter = null;
            if (pengguna != null && pengguna.Role == "super_admin" && comboBoxCabang.Visible)
            {
                Cabang cabang = comboBoxCabang.SelectedItem as Cabang;
                if (cabang != null && cabang.Id > 0)
                {
                    branchFilter = cabang.Id;
                }
            }

            string statusDipilih = comboBoxStatus.SelectedItem == null
                ? "Semua"
                : comboBoxStatus.SelectedItem.ToString();
            string statusFilter = statusDipilih == "Semua" ? "all" : statusDipilih;

            DateTime? tanggalFilter = dateTimePickerTanggal.Checked
                ? (DateTime?)dateTimePickerTanggal.Value.Date
                : null;

            string pesanError;
            List<ServiceJob> daftar = servisService.AmbilDaftarAntrean(
                pengguna,
                branchFilter,
                statusFilter,
                tanggalFilter,
                (int)numericUpDownHalaman.Value,
                out pesanError);

            if (!string.IsNullOrEmpty(pesanError))
            {
                labelKosong.Text = pesanError;
                labelKosong.Visible = true;
                dataGridViewAntrean.Visible = false;
                TampilkanDetailJobTerpilih();
                return;
            }

            if (daftar.Count == 0)
            {
                labelKosong.Text = "Tidak ada antrean servis untuk filter ini.";
                labelKosong.Visible = true;
                dataGridViewAntrean.Visible = false;
                TampilkanDetailJobTerpilih();
                return;
            }

            labelKosong.Visible = false;
            dataGridViewAntrean.Visible = true;

            int indeksPilih = 0;
            for (int i = 0; i < daftar.Count; i++)
            {
                ServiceJob job = daftar[i];
                string label = string.IsNullOrWhiteSpace(job.LabelPelanggan) ? "-" : job.LabelPelanggan;
                string layanan = string.IsNullOrWhiteSpace(job.DaftarLayanan) ? "-" : job.DaftarLayanan;
                string masuk = job.TanggalMasuk.ToString("dd/MM HH:mm", BudayaIndonesia);
                string teknisi = string.IsNullOrWhiteSpace(job.NamaTeknisi) ? "-" : job.NamaTeknisi;

                int idx = dataGridViewAntrean.Rows.Add(
                    job.NomorAntrean,
                    job.NomorNota,
                    label,
                    layanan,
                    masuk,
                    teknisi,
                    job.Status);

                DataGridViewRow baris = dataGridViewAntrean.Rows[idx];
                baris.Tag = job;
                baris.Cells["colStatus"].Style.ForeColor = WarnaStatus(job.Status);

                if (pilihJobId.HasValue && job.Id == pilihJobId.Value)
                {
                    indeksPilih = idx;
                }
            }

            if (dataGridViewAntrean.Rows.Count > 0)
            {
                dataGridViewAntrean.Rows[indeksPilih].Selected = true;
            }

            TampilkanDetailJobTerpilih();
        }

        private ServiceJob AmbilJobTerpilih()
        {
            if (dataGridViewAntrean.SelectedRows.Count == 0)
            {
                return null;
            }

            return dataGridViewAntrean.SelectedRows[0].Tag as ServiceJob;
        }

        private void TampilkanDetailJobTerpilih()
        {
            ServiceJob job = AmbilJobTerpilih();

            if (job == null)
            {
                labelJudulDetail.Text = "Pekerjaan terpilih: -";
                labelDetailNota.Text = "Nota: -";
                labelDetailLabel.Text = "Label: -";
                labelDetailStatus.Text = "Status: -";
                labelDetailStatus.ForeColor = Color.FromArgb(30, 41, 59);
                labelDetailLayanan.Text = "Layanan: -";

                comboBoxTeknisi.Items.Clear();
                textBoxCatatan.Clear();

                comboBoxTeknisi.Enabled = false;
                textBoxCatatan.Enabled = false;
                buttonMulaiDikerjakan.Enabled = false;
                buttonSelesai.Enabled = false;
                buttonDiambil.Enabled = false;
                buttonBatalkan.Enabled = false;
                buttonSimpanDetail.Enabled = false;
                return;
            }

            labelJudulDetail.Text = "Pekerjaan terpilih: " + job.NomorAntrean;
            labelDetailNota.Text = "Nota: " + job.NomorNota + " (" + job.NamaCabang + ")";
            labelDetailLabel.Text = "Label: " + (string.IsNullOrWhiteSpace(job.LabelPelanggan) ? "-" : job.LabelPelanggan);
            labelDetailStatus.Text = "Status: " + job.Status;
            labelDetailStatus.ForeColor = WarnaStatus(job.Status);
            labelDetailLayanan.Text = "Layanan: " + (string.IsNullOrWhiteSpace(job.DaftarLayanan) ? "-" : job.DaftarLayanan);
            textBoxCatatan.Text = job.Catatan ?? "";

            MuatTeknisiCabang(job.BranchId, job.TeknisiUserId, job.NamaTeknisi);

            bool belumFinal = job.Status != "diambil" && job.Status != "batal";
            comboBoxTeknisi.Enabled = belumFinal;
            textBoxCatatan.Enabled = belumFinal;
            buttonSimpanDetail.Enabled = belumFinal;

            buttonMulaiDikerjakan.Enabled = job.Status == "antri";
            buttonSelesai.Enabled = job.Status == "dikerjakan";
            buttonDiambil.Enabled = job.Status == "selesai";
            buttonBatalkan.Enabled = job.Status == "antri" || job.Status == "dikerjakan";
        }

        private void MuatTeknisiCabang(int branchId, int? teknisiIdTerpilih, string namaTeknisiTerpilih)
        {
            comboBoxTeknisi.Items.Clear();

            TeknisiOption kosong = new TeknisiOption();
            kosong.Id = null;
            kosong.NamaLengkap = "(Belum ditentukan)";
            comboBoxTeknisi.Items.Add(kosong);

            string pesanError;
            List<TeknisiOption> daftar = servisService.AmbilDaftarTeknisi(pengguna, branchId, out pesanError);

            int indeksPilih = 0;
            foreach (TeknisiOption t in daftar)
            {
                comboBoxTeknisi.Items.Add(t);

                if (teknisiIdTerpilih.HasValue && t.Id == teknisiIdTerpilih.Value)
                {
                    indeksPilih = comboBoxTeknisi.Items.Count - 1;
                }
            }

            if (teknisiIdTerpilih.HasValue && indeksPilih == 0 && !string.IsNullOrWhiteSpace(namaTeknisiTerpilih))
            {
                TeknisiOption lama = new TeknisiOption();
                lama.Id = teknisiIdTerpilih.Value;
                lama.NamaLengkap = namaTeknisiTerpilih + " (nonaktif)";
                comboBoxTeknisi.Items.Add(lama);
                indeksPilih = comboBoxTeknisi.Items.Count - 1;
            }

            comboBoxTeknisi.SelectedIndex = indeksPilih;
        }

        private void SetSibuk(bool sibuk)
        {
            buttonMuat.Enabled = !sibuk;
            buttonMulaiDikerjakan.Enabled = !sibuk;
            buttonSelesai.Enabled = !sibuk;
            buttonDiambil.Enabled = !sibuk;
            buttonBatalkan.Enabled = !sibuk;
            buttonSimpanDetail.Enabled = !sibuk;
            Cursor = sibuk ? Cursors.WaitCursor : Cursors.Default;
        }

        private void ProsesUbahStatus(string statusBaru, string judulDialog)
        {
            ServiceJob job = AmbilJobTerpilih();
            if (job == null)
            {
                return;
            }

            SetSibuk(true);
            try
            {
                HasilServis hasil = servisService.UbahStatus(pengguna, job.Id, statusBaru);

                if (!hasil.Berhasil)
                {
                    MessageBox.Show(hasil.Pesan, judulDialog, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MuatDaftarAntrean(job.Id);
            }
            finally
            {
                SetSibuk(false);
                TampilkanDetailJobTerpilih();
            }
        }

        private void buttonMuat_Click(object sender, EventArgs e)
        {
            MuatDaftarAntrean();
        }

        private void dataGridViewAntrean_SelectionChanged(object sender, EventArgs e)
        {
            TampilkanDetailJobTerpilih();
        }

        private void buttonMulaiDikerjakan_Click(object sender, EventArgs e)
        {
            ProsesUbahStatus("dikerjakan", "Mulai Pekerjaan");
        }

        private void buttonSelesai_Click(object sender, EventArgs e)
        {
            ProsesUbahStatus("selesai", "Selesaikan Pekerjaan");
        }

        private void buttonDiambil_Click(object sender, EventArgs e)
        {
            ProsesUbahStatus("diambil", "Ambil Pekerjaan");
        }

        private void buttonBatalkan_Click(object sender, EventArgs e)
        {
            ServiceJob job = AmbilJobTerpilih();
            if (job == null)
            {
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Batalkan pekerjaan " + job.NomorAntrean + "?\r\n\r\n" +
                "Catatan: Membatalkan pekerjaan servis tidak otomatis membatalkan (void) nota transaksi.",
                "Batalkan Pekerjaan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            ProsesUbahStatus("batal", "Batalkan Pekerjaan");
        }

        private void buttonSimpanDetail_Click(object sender, EventArgs e)
        {
            ServiceJob job = AmbilJobTerpilih();
            if (job == null)
            {
                return;
            }

            TeknisiOption teknisiDipilih = comboBoxTeknisi.SelectedItem as TeknisiOption;
            int? teknisiId = teknisiDipilih != null ? teknisiDipilih.Id : null;

            SetSibuk(true);
            try
            {
                HasilServis hasil = servisService.SimpanTeknisiDanCatatan(
                    pengguna,
                    job.Id,
                    teknisiId,
                    textBoxCatatan.Text);

                if (!hasil.Berhasil)
                {
                    MessageBox.Show(hasil.Pesan, "Simpan Detail Servis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(hasil.Pesan, "Simpan Detail Servis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                MuatDaftarAntrean(job.Id);
            }
            finally
            {
                SetSibuk(false);
                TampilkanDetailJobTerpilih();
            }
        }

        private Color WarnaStatus(string status)
        {
            if (status == "antri")
            {
                return WarnaPeringatan;
            }

            if (status == "dikerjakan")
            {
                return WarnaProses;
            }

            if (status == "selesai" || status == "diambil")
            {
                return Tema.SuksesTeks;
            }

            if (status == "batal")
            {
                return WarnaMerah;
            }

            return Color.FromArgb(30, 41, 59);
        }
    }
}
