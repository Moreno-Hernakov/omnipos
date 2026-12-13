using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Reports;
using OmniPos.Services;

namespace OmniPos.Controls
{
    // T-32: halaman Laporan. Dynamic component (kontrol dibangun di kode). UI hanya memanggil service.
    public partial class UcLaporan : UserControl
    {
        private User pengguna;
        private PengaturanAplikasi pengaturan = new PengaturanAplikasi();
        private readonly ReportService reportService;

        private LaporanHasil hasilAktif;

        // kontrol dinamis
        private ComboBox comboJenis;
        private DateTimePicker pickerDari;
        private DateTimePicker pickerSampai;
        private ComboBox comboCabang;
        private ComboBox comboKasir;
        private ComboBox comboStatus;
        private ComboBox comboMetodeBayar;
        private ComboBox comboTipeItem;
        private ComboBox comboSumber;
        private Button buttonTampilkan;
        private Button buttonCetakPdf;
        private DataGridView grid;
        private Label labelKosong;
        private Label labelTotal;
        private Panel panelAreaGrid;

        // label + pasangan filter (untuk show/hide per jenis)
        private Control[] grupKasir;
        private Control[] grupStatus;
        private Control grupMetodeBayar;
        private Control grupTipeItem;
        private Control grupSumber;
        private Control[] grupCabang;
        private FlowLayoutPanel panelFilterEkstra;

        private string[] kolomUangAktif = new string[0];

        public UcLaporan()
        {
            reportService = new ReportService();
            InitializeComponent();
            SusunTampilan();
        }

        // Data masuk lewat method publik, bukan constructor.
        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
            this.pengaturan = pengaturan ?? new PengaturanAplikasi();

            MuatPilihanFilter();
            PerbaruiFilterJenis();

            // Muat data otomatis supaya grid tidak kosong saat dibuka; tetap bisa di-refresh via Tampilkan.
            MuatData();
        }

        // ---------- susun tampilan dinamis ----------
        private void SusunTampilan()
        {
            BackColor = Color.FromArgb(241, 245, 249); // LatarKonten
            Font = new Font("Segoe UI", 9.5f);
            Padding = new Padding(0);

            SuspendLayout();

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;
            root.Padding = new Padding(0);
            root.Margin = new Padding(0);
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            root.Controls.Add(BuatPanelFilter(), 0, 0);
            root.Controls.Add(BuatPanelGrid(), 0, 1);
            root.Controls.Add(BuatPanelFooter(), 0, 2);

            Controls.Add(root);
            ResumeLayout(true);
        }

        private Control BuatPanelFilter()
        {
            Panel kartu = new Panel();
            kartu.Dock = DockStyle.Fill;
            kartu.BackColor = Color.White;
            kartu.Padding = new Padding(12);
            kartu.AutoSize = true;

            TableLayoutPanel t = new TableLayoutPanel();
            t.Dock = DockStyle.Fill;
            t.AutoSize = true;
            t.ColumnCount = 12;
            t.RowCount = 2;
            for (int i = 0; i < 12; i++)
            {
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 12f));
            }

            // Baris 1: Jenis, Dari, Sampai
            Label lJenis = LabelTeks("Jenis");
            comboJenis = ComboBawaan();
            comboJenis.Name = "comboJenis";
            comboJenis.Items.AddRange(new object[] { "Penjualan", "Laba kotor", "Mutasi stok", "Rekap shift" });
            comboJenis.SelectedIndex = 0;
            comboJenis.SelectedIndexChanged += comboJenis_SelectedIndexChanged;

            Label lDari = LabelTeks("Dari");
            pickerDari = new DateTimePicker();
            pickerDari.Format = DateTimePickerFormat.Custom;
            pickerDari.CustomFormat = "dd/MM/yyyy";
            pickerDari.Value = DateTime.Today.AddDays(-30);
            pickerDari.Width = 96;

            Label lSampai = LabelTeks("Sampai");
            pickerSampai = new DateTimePicker();
            pickerSampai.Format = DateTimePickerFormat.Custom;
            pickerSampai.CustomFormat = "dd/MM/yyyy";
            pickerSampai.Value = DateTime.Today;
            pickerSampai.Width = 96;

            t.Controls.Add(lJenis, 0, 0);
            t.Controls.Add(comboJenis, 1, 0);
            t.Controls.Add(lDari, 2, 0);
            t.Controls.Add(pickerDari, 3, 0);
            t.Controls.Add(lSampai, 4, 0);
            t.Controls.Add(pickerSampai, 5, 0);

            // Baris 1 kanan: tombol
            buttonTampilkan = TombolSekunder("Tampilkan");
            buttonTampilkan.Click += buttonTampilkan_Click;
            t.Controls.Add(buttonTampilkan, 6, 0);
            t.SetColumnSpan(buttonTampilkan, 2);

            buttonCetakPdf = TombolUtama("Cetak PDF");
            buttonCetakPdf.Name = "buttonCetakPdf";
            buttonCetakPdf.Click += buttonCetakPdf_Click;
            buttonCetakPdf.Enabled = false;
            t.Controls.Add(buttonCetakPdf, 8, 0);
            t.SetColumnSpan(buttonCetakPdf, 2);

            // Baris 2: filter per jenis
            Label lCabang = LabelTeks("Cabang");
            comboCabang = ComboBawaan();
            grupCabang = new Control[] { lCabang, comboCabang };
            t.Controls.Add(lCabang, 0, 1);
            t.Controls.Add(comboCabang, 1, 1);

            Label lKasir = LabelTeks("Kasir");
            comboKasir = ComboBawaan();
            grupKasir = new Control[] { lKasir, comboKasir };
            t.Controls.Add(lKasir, 2, 1);
            t.Controls.Add(comboKasir, 3, 1);

            Label lStatus = LabelTeks("Status");
            comboStatus = ComboBawaan();
            comboStatus.Items.AddRange(new object[] { "Semua", "paid", "hold", "void" });
            comboStatus.SelectedIndex = 0;
            grupStatus = new Control[] { lStatus, comboStatus };
            t.Controls.Add(lStatus, 4, 1);
            t.Controls.Add(comboStatus, 5, 1);

            // Metode bayar / tipe item / sumber memakai satu area ekstra.
            // Satu host mencegah beberapa kontrol menumpuk di sel TableLayoutPanel
            // yang sama (posisi kontrol kedua dst. tidak dihitung ulang saat Visible).
            comboMetodeBayar = ComboBawaan();
            comboMetodeBayar.Items.AddRange(new object[] { "Semua", "cash", "qris", "transfer" });
            comboMetodeBayar.SelectedIndex = 0;
            grupMetodeBayar = BuatGrupFilter("Metode bayar", comboMetodeBayar);

            comboTipeItem = ComboBawaan();
            comboTipeItem.Items.AddRange(new object[] { "Semua", "product", "material" });
            comboTipeItem.SelectedIndex = 0;
            grupTipeItem = BuatGrupFilter("Tipe item", comboTipeItem);

            comboSumber = ComboBawaan();
            comboSumber.Items.AddRange(new object[] { "Semua", "sale", "restock", "opname", "transfer_in", "transfer_out", "void", "transfer_cancel" });
            comboSumber.SelectedIndex = 0;
            grupSumber = BuatGrupFilter("Sumber", comboSumber);

            panelFilterEkstra = new FlowLayoutPanel();
            panelFilterEkstra.AutoSize = true;
            panelFilterEkstra.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelFilterEkstra.Dock = DockStyle.Top;
            panelFilterEkstra.FlowDirection = FlowDirection.LeftToRight;
            panelFilterEkstra.WrapContents = false;
            panelFilterEkstra.Margin = new Padding(0);
            panelFilterEkstra.Controls.Add(grupMetodeBayar);
            panelFilterEkstra.Controls.Add(grupTipeItem);
            panelFilterEkstra.Controls.Add(grupSumber);
            t.Controls.Add(panelFilterEkstra, 6, 1);
            t.SetColumnSpan(panelFilterEkstra, 6);

            kartu.Controls.Add(t);
            return kartu;
        }

        private static FlowLayoutPanel BuatGrupFilter(string teks, ComboBox combo)
        {
            FlowLayoutPanel grup = new FlowLayoutPanel();
            grup.AutoSize = true;
            grup.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grup.FlowDirection = FlowDirection.LeftToRight;
            grup.WrapContents = false;
            grup.Margin = new Padding(0, 0, 16, 0);

            Label label = LabelTeks(teks);
            label.Margin = new Padding(0, 8, 4, 0);
            grup.Controls.Add(label);
            grup.Controls.Add(combo);
            return grup;
        }

        private Control BuatPanelGrid()
        {
            panelAreaGrid = new Panel();
            panelAreaGrid.Dock = DockStyle.Fill;
            panelAreaGrid.BackColor = Color.White;
            panelAreaGrid.Padding = new Padding(12, 8, 12, 8);

            grid = new DataGridView();
            grid.Name = "dataGridViewLaporan";
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoGenerateColumns = true;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(226, 232, 240);
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            grid.ColumnHeadersHeight = 32;
            grid.RowTemplate.Height = 28;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 41, 59);
            grid.CellFormatting += grid_CellFormatting;

            labelKosong = new Label();
            labelKosong.Name = "labelKosong";
            labelKosong.Dock = DockStyle.Fill;
            labelKosong.TextAlign = ContentAlignment.MiddleCenter;
            labelKosong.Font = new Font("Segoe UI", 10f);
            labelKosong.ForeColor = Color.FromArgb(71, 85, 105);
            labelKosong.Text = "";
            labelKosong.Visible = false;

            panelAreaGrid.Controls.Add(labelKosong);
            panelAreaGrid.Controls.Add(grid);
            labelKosong.BringToFront();
            return panelAreaGrid;
        }

        private Control BuatPanelFooter()
        {
            Panel kartu = new Panel();
            kartu.Dock = DockStyle.Fill;
            kartu.BackColor = Color.FromArgb(248, 250, 252);
            kartu.Padding = new Padding(12, 8, 12, 8);
            kartu.Height = 44;

            labelTotal = new Label();
            labelTotal.Name = "labelTotal";
            labelTotal.Dock = DockStyle.Fill;
            labelTotal.TextAlign = ContentAlignment.MiddleLeft;
            labelTotal.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            labelTotal.ForeColor = Color.FromArgb(30, 41, 59);
            labelTotal.Text = "";

            kartu.Controls.Add(labelTotal);
            return kartu;
        }

        // ---------- filter ----------
        private void MuatPilihanFilter()
        {
            if (pengguna == null)
            {
                return;
            }

            bool bolehCabang = reportService.BolehPilihCabang(pengguna, pengaturan.EnableMultiBranch);

            comboCabang.Items.Clear();
            comboCabang.Items.Add(new Cabang { Id = 0, NamaCabang = "Semua cabang" });

            List<Cabang> daftarCabang;
            try
            {
                daftarCabang = reportService.AmbilCabang(pengguna);
            }
            catch (Exception)
            {
                daftarCabang = new List<Cabang>();
            }

            if (bolehCabang)
            {
                for (int i = 0; i < daftarCabang.Count; i++)
                {
                    comboCabang.Items.Add(daftarCabang[i]);
                }

                comboCabang.Enabled = true;
                comboCabang.SelectedIndex = 0;
            }
            else
            {
                // Branch Manager / tanpa multi-cabang terkunci ke cabang sendiri.
                int idCabang = pengguna.BranchId.HasValue ? pengguna.BranchId.Value : 0;
                string nama = pengaturan.NamaCabang;
                for (int i = 0; i < daftarCabang.Count; i++)
                {
                    if (daftarCabang[i].Id == idCabang)
                    {
                        nama = daftarCabang[i].NamaCabang;
                        break;
                    }
                }

                comboCabang.Items.Clear();
                comboCabang.Items.Add(new Cabang { Id = idCabang, NamaCabang = nama });
                comboCabang.Enabled = false;
                comboCabang.SelectedIndex = 0;
            }

            comboCabang.DisplayMember = "NamaCabang";
            comboCabang.ValueMember = "Id";

            // Kasir.
            comboKasir.Items.Clear();
            comboKasir.Items.Add(new User { Id = 0, NamaLengkap = "Semua" });

            List<User> daftarKasir;
            try
            {
                daftarKasir = reportService.AmbilKasir(pengguna);
            }
            catch (Exception)
            {
                daftarKasir = new List<User>();
            }

            for (int i = 0; i < daftarKasir.Count; i++)
            {
                comboKasir.Items.Add(daftarKasir[i]);
            }

            comboKasir.DisplayMember = "NamaLengkap";
            comboKasir.ValueMember = "Id";
            comboKasir.SelectedIndex = 0;
        }

        private string JenisDipilih()
        {
            switch (comboJenis.SelectedIndex)
            {
                case 1: return ReportService.JENIS_LABA_KOTOR;
                case 2: return ReportService.JENIS_MUTASI_STOK;
                case 3: return ReportService.JENIS_REKAP_SHIFT;
                default: return ReportService.JENIS_PENJUALAN;
            }
        }

        private void comboJenis_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerbaruiFilterJenis();
        }

        private void PerbaruiFilterJenis()
        {
            string jenis = JenisDipilih();

            bool penjualan = jenis == ReportService.JENIS_PENJUALAN;
            bool mutasi = jenis == ReportService.JENIS_MUTASI_STOK;
            bool rekap = jenis == ReportService.JENIS_REKAP_SHIFT;

            Tampilkan(grupKasir, penjualan || rekap);
            Tampilkan(grupStatus, penjualan);
            grupMetodeBayar.Visible = penjualan;
            grupTipeItem.Visible = mutasi;
            grupSumber.Visible = mutasi;
            // Cabang selalu tampil; aktif hanya SA + multi-cabang (diatur di MuatPilihanFilter).
            Tampilkan(grupCabang, true);
        }

        private void Tampilkan(Control[] grup, bool tampil)
        {
            if (grup == null) return;
            for (int i = 0; i < grup.Length; i++)
            {
                grup[i].Visible = tampil;
            }
        }

        // ---------- muat data ----------
        private void buttonTampilkan_Click(object sender, EventArgs e)
        {
            MuatData();
        }

        public void MuatData()
        {
            if (pengguna == null)
            {
                return;
            }

            try
            {
                // Sesi lama tidak boleh memakai role/cabang basi saat refresh.
                User terkini = reportService.AmbilPenggunaTerkini(pengguna);
                bool berubah = terkini.Role != pengguna.Role
                    || terkini.BranchId != pengguna.BranchId
                    || terkini.NamaLengkap != pengguna.NamaLengkap;
                pengguna = terkini;

                if (berubah)
                {
                    MuatPilihanFilter();
                    PerbaruiFilterJenis();
                }
            }
            catch (Exception ex)
            {
                hasilAktif = null;
                TampilkanKosong("Gagal memuat laporan: " + ex.Message);
                labelTotal.Text = "";
                buttonCetakPdf.Enabled = false;
                return;
            }

            LaporanFilter filter = BacaFilter();

            try
            {
                hasilAktif = reportService.Ambil(filter, pengguna);
            }
            catch (Exception ex)
            {
                hasilAktif = null;
                TampilkanKosong("Gagal memuat laporan: " + ex.Message);
                labelTotal.Text = "";
                buttonCetakPdf.Enabled = false;
                return;
            }

            IsiGrid(hasilAktif);
        }

        private LaporanFilter BacaFilter()
        {
            LaporanFilter filter = new LaporanFilter();
            filter.Jenis = JenisDipilih();
            filter.Dari = pickerDari.Value.Date;
            filter.Sampai = pickerSampai.Value.Date;
            filter.BranchId = BacaIdCabang();
            filter.UserId = BacaIdKasir();

            Cabang cabangDipilih = comboCabang.SelectedItem as Cabang;
            filter.NamaCabang = cabangDipilih == null || cabangDipilih.Id == 0 ? "Semua" : cabangDipilih.NamaCabang;

            User kasirDipilih = comboKasir.SelectedItem as User;
            filter.NamaKasir = kasirDipilih == null || kasirDipilih.Id == 0 ? "Semua" : kasirDipilih.NamaLengkap;

            filter.Status = comboStatus.SelectedItem == null ? "Semua" : comboStatus.SelectedItem.ToString();
            filter.TipeBayar = comboMetodeBayar.SelectedItem == null ? "Semua" : comboMetodeBayar.SelectedItem.ToString();
            filter.TipeItem = comboTipeItem.SelectedItem == null ? "Semua" : comboTipeItem.SelectedItem.ToString();
            filter.Sumber = comboSumber.SelectedItem == null ? "Semua" : comboSumber.SelectedItem.ToString();
            return filter;
        }

        private int? BacaIdCabang()
        {
            Cabang c = comboCabang.SelectedItem as Cabang;
            if (c == null || c.Id == 0)
            {
                return null;
            }

            return c.Id;
        }

        private int? BacaIdKasir()
        {
            User u = comboKasir.SelectedItem as User;
            if (u == null || u.Id == 0)
            {
                return null;
            }

            return u.Id;
        }

        private void IsiGrid(LaporanHasil hasil)
        {
            kolomUangAktif = KolomUang(hasil.Jenis);

            if (hasil.Kosong)
            {
                TampilkanKosong("Tidak ada data untuk filter ini.");
                labelTotal.Text = BangunFooter(hasil);
                buttonCetakPdf.Enabled = false;
                return;
            }

            grid.DataSource = hasil.Data;
            AturFormatKolom();
            grid.CurrentCell = null;
            grid.ClearSelection();
            labelKosong.Visible = false;
            grid.Visible = true;
            labelTotal.Text = BangunFooter(hasil);
            buttonCetakPdf.Enabled = true;
        }

        private void TampilkanKosong(string pesan)
        {
            grid.DataSource = null;
            grid.Visible = false;
            labelKosong.Text = pesan;
            labelKosong.Visible = true;
        }

        private void AturFormatKolom()
        {
            for (int i = 0; i < grid.Columns.Count; i++)
            {
                DataGridViewColumn kolom = grid.Columns[i];
                string nama = kolom.Name;

                // DataGridView mempertahankan DisplayIndex lama antar-Detail saat DataSource
                // berganti jenis laporan; paksa urutan kolom sesuai kontrak.
                kolom.DisplayIndex = i;
                kolom.HeaderText = JudulKolom(nama);
                int bobot = BobotKolom(nama);
                if (bobot > 0)
                {
                    kolom.FillWeight = bobot;
                }

                if (ApakahUang(nama))
                {
                    kolom.DefaultCellStyle.Format = "N0";
                    kolom.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    kolom.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (ApakahAngka(nama))
                {
                    // Qty stok bertipe DECIMAL(10,2); jangan dibulatkan ke bilangan bulat.
                    kolom.DefaultCellStyle.Format = nama == "margin_persen" ? "N1" : "N2";
                    kolom.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    kolom.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                if (nama == "waktu" || nama == "waktu_buka" || nama == "waktu_tutup")
                {
                    kolom.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                }
            }
        }

        private static string JudulKolom(string nama)
        {
            switch (nama)
            {
                case "nomor_nota": return "Nomor nota";
                case "waktu": return "Waktu";
                case "nama_cabang": return "Cabang";
                case "nama_kasir": return "Kasir";
                case "nama_pelanggan": return "Pelanggan";
                case "tipe_bayar": return "Bayar";
                case "status": return "Status";
                case "subtotal": return "Subtotal";
                case "diskon": return "Diskon";
                case "pajak": return "Pajak";
                case "total_akhir": return "Total";
                case "nama_produk": return "Produk";
                case "nama_kategori": return "Kategori";
                case "qty_terjual": return "Qty";
                case "omzet": return "Omzet";
                case "hpp": return "HPP";
                case "laba_kotor": return "Laba kotor";
                case "margin_persen": return "Margin %";
                case "nomor_dokumen": return "Dokumen";
                case "nama_item": return "Item";
                case "tipe_item": return "Tipe";
                case "satuan": return "Satuan";
                case "masuk": return "Masuk";
                case "keluar": return "Keluar";
                case "saldo": return "Saldo";
                case "sumber": return "Sumber";
                case "keterangan": return "Keterangan";
                case "nama_user": return "User";
                case "waktu_buka": return "Buka";
                case "waktu_tutup": return "Tutup";
                case "modal_awal": return "Modal awal";
                case "total_tunai": return "Tunai";
                case "total_non_tunai": return "Non-tunai";
                case "uang_sistem": return "Uang sistem";
                case "uang_fisik": return "Fisik";
                case "selisih": return "Selisih";
                default: return nama;
            }
        }

        private static int BobotKolom(string nama)
        {
            switch (nama)
            {
                case "nomor_nota": return 180;
                case "waktu": return 120;
                case "nama_cabang": return 100;
                case "nama_kasir": return 130;
                case "nama_pelanggan": return 105;
                case "tipe_bayar": return 70;
                case "status": return 70;
                case "subtotal": return 85;
                case "diskon": return 75;
                case "pajak": return 75;
                case "total_akhir": return 85;
                case "nama_produk": return 220;
                case "nama_kategori": return 120;
                case "qty_terjual": return 60;
                case "omzet": return 100;
                case "hpp": return 100;
                case "laba_kotor": return 100;
                case "margin_persen": return 80;
                case "nomor_dokumen": return 180;
                case "nama_item": return 150;
                case "tipe_item": return 65;
                case "satuan": return 65;
                case "masuk": return 70;
                case "keluar": return 70;
                case "saldo": return 70;
                case "sumber": return 100;
                case "keterangan": return 200;
                case "nama_user": return 100;
                case "waktu_buka":
                case "waktu_tutup": return 130;
                case "modal_awal": return 90;
                case "total_tunai":
                case "total_non_tunai":
                case "uang_sistem":
                case "uang_fisik": return 90;
                case "selisih": return 80;
                default: return 0;
            }
        }

        private void grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // nama_pelanggan kosong -> Umum (06 §7.1).
            if (e.Value != null && e.Value != DBNull.Value)
            {
                if (e.Value.ToString() == "" && grid.Columns[e.ColumnIndex].Name == "nama_pelanggan")
                {
                    e.Value = "Umum";
                    e.FormattingApplied = true;
                }
            }
        }

        // ---------- footer total ----------
        private string BangunFooter(LaporanHasil hasil)
        {
            Dictionary<string, decimal> t = hasil.Totals ?? new Dictionary<string, decimal>();
            string jenis = hasil.Jenis;

            switch (jenis)
            {
                case ReportService.JENIS_LABA_KOTOR:
                    return "Jumlah produk " + hasil.Data.Rows.Count
                        + " | Total omzet " + Uang(Ambil(t, "total_omzet"))
                        + " | Total HPP " + Uang(Ambil(t, "total_hpp"))
                        + " | Total laba kotor " + Uang(Ambil(t, "total_laba_kotor"))
                        + " | Margin total " + Ambil(t, "margin_total_persen").ToString("N1") + "%";
                case ReportService.JENIS_MUTASI_STOK:
                    return "Jumlah baris " + hasil.Data.Rows.Count
                        + " | Total masuk " + Ambil(t, "total_masuk").ToString("N2")
                        + " | Total keluar " + Ambil(t, "total_keluar").ToString("N2");
                case ReportService.JENIS_REKAP_SHIFT:
                    return "Jumlah shift " + hasil.Data.Rows.Count
                        + " | Total modal " + Uang(Ambil(t, "total_modal_awal"))
                        + " | Total uang sistem " + Uang(Ambil(t, "total_uang_sistem"))
                        + " | Total fisik " + Uang(Ambil(t, "total_uang_fisik"))
                        + " | Total selisih " + Uang(Ambil(t, "total_selisih"));
                default:
                    return "Jumlah nota " + Ambil(t, "jumlah_nota").ToString("N0")
                        + " | Subtotal " + Uang(Ambil(t, "total_subtotal"))
                        + " | Diskon " + Uang(Ambil(t, "total_diskon"))
                        + " | Pajak " + Uang(Ambil(t, "total_pajak"))
                        + " | Total " + Uang(Ambil(t, "total_akhir"));
            }
        }

        // ---------- cetak PDF (T-31) ----------
        private void buttonCetakPdf_Click(object sender, EventArgs e)
        {
            if (hasilAktif == null || hasilAktif.Kosong)
            {
                return;
            }

            try
            {
                TokoInfo toko = reportService.AmbilIdentitasToko();
                string path = Laporan.Cetak(hasilAktif, toko);
                // PDF dibuka otomatis oleh Laporan.
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal membuat PDF: " + ex.Message,
                    "Cetak PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ---------- helper ----------
        private static string[] KolomUang(string jenis)
        {
            switch (jenis)
            {
                case ReportService.JENIS_LABA_KOTOR:
                    return new string[] { "omzet", "hpp", "laba_kotor" };
                case ReportService.JENIS_MUTASI_STOK:
                    return new string[] { };
                case ReportService.JENIS_REKAP_SHIFT:
                    return new string[] { "modal_awal", "total_tunai", "total_non_tunai", "uang_sistem", "uang_fisik", "selisih" };
                default:
                    return new string[] { "subtotal", "diskon", "pajak", "total_akhir" };
            }
        }

        private bool ApakahUang(string nama)
        {
            for (int i = 0; i < kolomUangAktif.Length; i++)
            {
                if (kolomUangAktif[i] == nama) return true;
            }

            return false;
        }

        private static bool ApakahAngka(string nama)
        {
            switch (nama)
            {
                case "qty_terjual":
                case "margin_persen":
                case "masuk":
                case "keluar":
                case "saldo":
                    return true;
                default:
                    return false;
            }
        }

        private static string Uang(decimal nilai)
        {
            return nilai.ToString("N0");
        }

        private static decimal Ambil(Dictionary<string, decimal> t, string kunci)
        {
            decimal nilai;
            if (t.TryGetValue(kunci, out nilai)) return nilai;
            return 0m;
        }

        private static Label LabelTeks(string teks)
        {
            Label l = new Label();
            l.Text = teks;
            l.AutoSize = true;
            l.ForeColor = Color.FromArgb(71, 85, 105);
            l.Margin = new Padding(4, 8, 4, 2);
            return l;
        }

        private static ComboBox ComboBawaan()
        {
            ComboBox c = new ComboBox();
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Width = 120;
            return c;
        }

        private static Button TombolSekunder(string teks)
        {
            Button b = new Button();
            b.Text = teks;
            b.Width = 110;
            b.Height = 34;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Color.White;
            b.ForeColor = Color.FromArgb(30, 41, 59);
            b.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            return b;
        }

        private static Button TombolUtama(string teks)
        {
            Button b = new Button();
            b.Text = teks;
            b.Width = 120;
            b.Height = 34;
            b.FlatStyle = FlatStyle.Flat;
            b.BackColor = Color.FromArgb(37, 99, 235);
            b.ForeColor = Color.White;
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
