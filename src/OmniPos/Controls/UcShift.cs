using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Reports;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcShift : UserControl
    {
        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");
        private static readonly Color WarnaDefisit = Color.FromArgb(185, 28, 28);

        private readonly ShiftService shiftService = new ShiftService();
        private readonly ReportService reportService = new ReportService();
        private User pengguna;
        private PengaturanAplikasi pengaturan;
        private Shift shiftAktif;
        private Shift shiftRekapTerakhir;

        public UcShift()
        {
            InitializeComponent();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
            this.pengaturan = pengaturan ?? new PengaturanAplikasi();

            MuatDaftarCabang();
            MuatData();
        }

        private void MuatDaftarCabang()
        {
            comboBoxCabang.Items.Clear();

            string pesanError;
            List<Cabang> daftarCabang = shiftService.AmbilDaftarCabang(out pesanError);

            foreach (Cabang cabang in daftarCabang)
            {
                comboBoxCabang.Items.Add(cabang);
            }

            bool bolehPilihCabang = pengguna != null && pengguna.Role == "super_admin";
            comboBoxCabang.Enabled = bolehPilihCabang;

            int indeksTerpilih = -1;

            if (pengguna != null && pengguna.BranchId.HasValue)
            {
                for (int i = 0; i < comboBoxCabang.Items.Count; i++)
                {
                    Cabang item = comboBoxCabang.Items[i] as Cabang;

                    if (item != null && item.Id == pengguna.BranchId.Value)
                    {
                        indeksTerpilih = i;
                        break;
                    }
                }

                if (indeksTerpilih < 0 && !bolehPilihCabang)
                {
                    Cabang cabangPengguna = new Cabang();
                    cabangPengguna.Id = pengguna.BranchId.Value;
                    cabangPengguna.NamaCabang = pengaturan.NamaCabang;
                    comboBoxCabang.Items.Add(cabangPengguna);
                    indeksTerpilih = comboBoxCabang.Items.Count - 1;
                }
            }

            if (indeksTerpilih < 0 && comboBoxCabang.Items.Count > 0)
            {
                indeksTerpilih = 0;
            }

            if (indeksTerpilih >= 0)
            {
                comboBoxCabang.SelectedIndex = indeksTerpilih;
            }

            if (!string.IsNullOrEmpty(pesanError))
            {
                MessageBox.Show(pesanError, "Shift Kasir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MuatData()
        {
            if (pengguna == null)
            {
                return;
            }

            string pesanErrorShift;
            shiftAktif = shiftService.AmbilShiftAktif(pengguna.Id, out pesanErrorShift);

            if (!string.IsNullOrEmpty(pesanErrorShift))
            {
                MessageBox.Show(pesanErrorShift, "Shift Kasir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (shiftAktif != null)
            {
                TampilkanKeadaanShiftAktif();
            }
            else
            {
                TampilkanKeadaanBukaShift();
            }

            MuatRiwayat();
        }

        private void MuatRiwayat()
        {
            dataGridViewRiwayat.Rows.Clear();

            string pesanError;
            List<Shift> riwayat = shiftService.AmbilRiwayat(pengguna, out pesanError);

            if (!string.IsNullOrEmpty(pesanError))
            {
                labelRiwayatKosong.Text = pesanError;
                labelRiwayatKosong.Visible = true;
                dataGridViewRiwayat.Visible = false;
                return;
            }

            if (riwayat.Count == 0)
            {
                labelRiwayatKosong.Text = "Belum ada riwayat shift.";
                labelRiwayatKosong.Visible = true;
                dataGridViewRiwayat.Visible = false;
                return;
            }

            labelRiwayatKosong.Visible = false;
            dataGridViewRiwayat.Visible = true;

            foreach (Shift item in riwayat)
            {
                bool sedangBuka = item.Status == "open";
                string buka = item.WaktuBuka.ToString("dd/MM HH:mm", BudayaIndonesia);
                string tutup = sedangBuka || !item.WaktuTutup.HasValue
                    ? "-"
                    : item.WaktuTutup.Value.ToString("dd/MM HH:mm", BudayaIndonesia);
                string modal = FormatAngka(item.ModalAwal);

                // Blind close: saldo sistem, fisik, dan selisih disembunyikan selama shift masih open.
                string sistem = sedangBuka ? "-" : FormatAngka(item.UangSistem);
                string fisik = sedangBuka ? "-" : FormatAngka(item.UangFisik);
                string selisih = sedangBuka ? "-" : FormatSelisihTabel(item.Selisih);

                int indeksBaris = dataGridViewRiwayat.Rows.Add(
                    item.NamaCabang,
                    item.NamaKasir,
                    buka,
                    tutup,
                    modal,
                    sistem,
                    fisik,
                    selisih,
                    item.Status);

                DataGridViewRow baris = dataGridViewRiwayat.Rows[indeksBaris];

                if (sedangBuka)
                {
                    baris.Cells["colStatus"].Style.ForeColor = Tema.SuksesTeks;
                }
                else if (item.Selisih < 0m)
                {
                    baris.Cells["colSelisih"].Style.ForeColor = WarnaDefisit;
                }
                else
                {
                    baris.Cells["colSelisih"].Style.ForeColor = Tema.SuksesTeks;
                }
            }
        }

        private void TampilkanKeadaanBukaShift()
        {
            string nama = pengguna != null ? pengguna.NamaLengkap : "pengguna ini";
            labelInfoBukaShift.Text = "Belum ada shift terbuka untuk " + nama + ".";
            AturPanelAktif(panelBukaShift);
        }

        private void TampilkanKeadaanShiftAktif()
        {
            if (shiftAktif == null)
            {
                TampilkanKeadaanBukaShift();
                return;
            }

            labelAktifKasir.Text = shiftAktif.NamaKasir;
            labelAktifCabang.Text = shiftAktif.NamaCabang;
            labelAktifWaktuBuka.Text = shiftAktif.WaktuBuka.ToString("dd/MM/yyyy HH:mm", BudayaIndonesia);
            labelAktifModalAwal.Text = FormatRupiah(shiftAktif.ModalAwal);
            labelAktifStatus.Text = shiftAktif.Status;

            AturPanelAktif(panelShiftAktif);
        }

        private void TampilkanKeadaanTutupShift()
        {
            numericUpDownUangFisik.Value = 0m;
            AturPanelAktif(panelTutupShift);
            numericUpDownUangFisik.Focus();
            numericUpDownUangFisik.Select(0, numericUpDownUangFisik.Text.Length);
        }

        private void TampilkanKeadaanRekap(Shift rekap)
        {
            shiftRekapTerakhir = rekap;
            labelRekapModal.Text = FormatRupiah(rekap.ModalAwal);
            labelRekapTunai.Text = FormatRupiah(rekap.TotalTunai);
            labelRekapSistem.Text = FormatRupiah(rekap.UangSistem);
            labelRekapFisik.Text = FormatRupiah(rekap.UangFisik);
            labelRekapNonTunai.Text = FormatRupiah(rekap.TotalNonTunai);

            if (rekap.Selisih < 0m)
            {
                labelRekapSelisih.Text = "- " + FormatRupiah(Math.Abs(rekap.Selisih)) + " (defisit)";
                labelRekapSelisih.ForeColor = WarnaDefisit;
            }
            else if (rekap.Selisih > 0m)
            {
                labelRekapSelisih.Text = "+ " + FormatRupiah(rekap.Selisih) + " (surplus)";
                labelRekapSelisih.ForeColor = Tema.SuksesTeks;
            }
            else
            {
                labelRekapSelisih.Text = FormatRupiah(0m) + " (cocok)";
                labelRekapSelisih.ForeColor = Tema.SuksesTeks;
            }

            AturPanelAktif(panelRekapShift);
        }

        private void AturPanelAktif(Panel panelTarget)
        {
            panelBukaShift.Visible = panelTarget == panelBukaShift;
            panelShiftAktif.Visible = panelTarget == panelShiftAktif;
            panelTutupShift.Visible = panelTarget == panelTutupShift;
            panelRekapShift.Visible = panelTarget == panelRekapShift;
            panelTarget.BringToFront();
        }

        private void buttonBukaShift_Click(object sender, EventArgs e)
        {
            Cabang cabangDipilih = comboBoxCabang.SelectedItem as Cabang;
            int branchId = cabangDipilih != null ? cabangDipilih.Id : 0;
            decimal modalAwal = numericUpDownModalAwal.Value;

            buttonBukaShift.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                HasilShift hasil = shiftService.BukaShift(pengguna, branchId, modalAwal);

                if (!hasil.Berhasil)
                {
                    MessageBox.Show(hasil.Pesan, "Buka Shift", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                shiftRekapTerakhir = null;
                shiftAktif = hasil.DataShift;
                TampilkanKeadaanShiftAktif();
                MuatRiwayat();
            }
            finally
            {
                buttonBukaShift.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void buttonMulaiTutup_Click(object sender, EventArgs e)
        {
            if (shiftAktif == null)
            {
                MuatData();
                return;
            }

            TampilkanKeadaanTutupShift();
        }

        private void buttonBatalTutup_Click(object sender, EventArgs e)
        {
            TampilkanKeadaanShiftAktif();
        }

        private void buttonTutupHitung_Click(object sender, EventArgs e)
        {
            if (shiftAktif == null)
            {
                MuatData();
                return;
            }

            decimal uangFisik = numericUpDownUangFisik.Value;

            DialogResult konfirmasi = MessageBox.Show(
                "Tutup shift sekarang dengan uang fisik " + FormatRupiah(uangFisik) + "?",
                "Konfirmasi Tutup Shift",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            buttonTutupHitung.Enabled = false;
            buttonBatalTutup.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                HasilShift hasil = shiftService.TutupShift(pengguna, shiftAktif.Id, uangFisik);

                if (!hasil.Berhasil)
                {
                    MessageBox.Show(hasil.Pesan, "Tutup Shift", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                shiftAktif = null;
                TampilkanKeadaanRekap(hasil.DataShift);
                MuatRiwayat();
            }
            finally
            {
                buttonTutupHitung.Enabled = true;
                buttonBatalTutup.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void buttonCetakRekap_Click(object sender, EventArgs e)
        {
            if (shiftRekapTerakhir == null || pengguna == null)
            {
                MessageBox.Show(
                    "Data rekap shift belum tersedia untuk dicetak.",
                    "Cetak Rekap PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            buttonCetakRekap.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                LaporanFilter filter = new LaporanFilter();
                filter.Jenis = ReportService.JENIS_REKAP_SHIFT;
                filter.Dari = shiftRekapTerakhir.WaktuBuka.Date;
                filter.Sampai = (shiftRekapTerakhir.WaktuTutup ?? DateTime.Now).Date;
                filter.BranchId = shiftRekapTerakhir.BranchId;
                filter.NamaCabang = shiftRekapTerakhir.NamaCabang;
                filter.UserId = shiftRekapTerakhir.UserId;
                filter.NamaKasir = shiftRekapTerakhir.NamaKasir;

                LaporanHasil hasil = reportService.AmbilRekapShiftById(shiftRekapTerakhir.Id, filter, pengguna);
                if (hasil == null || hasil.Kosong)
                {
                    MessageBox.Show(
                        "Data rekap shift tidak ditemukan untuk dicetak.",
                        "Cetak Rekap PDF",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                TokoInfo toko = reportService.AmbilIdentitasToko();
                Laporan.Cetak(hasil, toko);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal membuat PDF rekap shift: " + ex.Message,
                    "Cetak Rekap PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            finally
            {
                buttonCetakRekap.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void buttonSelesaiRekap_Click(object sender, EventArgs e)
        {
            shiftRekapTerakhir = null;
            numericUpDownModalAwal.Value = 0m;
            MuatData();
        }

        private string FormatRupiah(decimal nilai)
        {
            return "Rp " + nilai.ToString("N0", BudayaIndonesia);
        }

        private string FormatAngka(decimal nilai)
        {
            return nilai.ToString("N0", BudayaIndonesia);
        }

        private string FormatSelisihTabel(decimal selisih)
        {
            if (selisih > 0m)
            {
                return "+" + selisih.ToString("N0", BudayaIndonesia);
            }

            return selisih.ToString("N0", BudayaIndonesia);
        }
    }
}
