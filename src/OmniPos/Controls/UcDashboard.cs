using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    // T-33: Dashboard Produk Terlaris. Dynamic component. Tabel + grafik batang GDI+ (tanpa NuGet baru).
    public partial class UcDashboard : UserControl
    {
        private User pengguna;
        private PengaturanAplikasi pengaturan = new PengaturanAplikasi();
        private readonly ReportService reportService;

        private DateTimePicker pickerDari;
        private DateTimePicker pickerSampai;
        private ComboBox comboCabang;
        private RadioButton radioQty;
        private RadioButton radioOmzet;
        private Button buttonTampilkan;
        private DataGridView grid;
        private Panel panelGrafik;
        private Label labelSkala;
        private Label labelKosong;
        private Label labelJudulGrafik;

        private List<ProdukTerlaris> data = new List<ProdukTerlaris>();

        public UcDashboard()
        {
            reportService = new ReportService();
            InitializeComponent();
            SusunTampilan();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
            this.pengaturan = pengaturan ?? new PengaturanAplikasi();
            MuatCabang();
            MuatData();
        }

        // ---------- susun tampilan dinamis ----------
        private void SusunTampilan()
        {
            BackColor = Color.FromArgb(241, 245, 249);
            Font = new Font("Segoe UI", 9.5f);

            SuspendLayout();

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 2;
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            root.Controls.Add(BuatPanelFilter(), 0, 0);
            root.Controls.Add(BuatPanelIsi(), 0, 1);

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
            t.ColumnCount = 8;
            t.RowCount = 2;
            for (int i = 0; i < 8; i++)
            {
                t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 8f));
            }

            Label lDari = LabelTeks("Dari");
            pickerDari = new DateTimePicker();
            pickerDari.Format = DateTimePickerFormat.Custom;
            pickerDari.CustomFormat = "dd/MM/yyyy";
            pickerDari.Value = DateTime.Today.AddDays(-30);
            pickerDari.Width = 110;

            Label lSampai = LabelTeks("Sampai");
            pickerSampai = new DateTimePicker();
            pickerSampai.Format = DateTimePickerFormat.Custom;
            pickerSampai.CustomFormat = "dd/MM/yyyy";
            pickerSampai.Value = DateTime.Today;
            pickerSampai.Width = 110;

            Label lCabang = LabelTeks("Cabang");
            comboCabang = new ComboBox();
            comboCabang.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCabang.Width = 140;

            t.Controls.Add(lDari, 0, 0);
            t.Controls.Add(pickerDari, 1, 0);
            t.Controls.Add(lSampai, 2, 0);
            t.Controls.Add(pickerSampai, 3, 0);
            t.Controls.Add(lCabang, 4, 0);
            t.Controls.Add(comboCabang, 5, 0);

            // Urutkan: Jumlah terjual / Omzet
            FlowLayoutPanel urutan = new FlowLayoutPanel();
            urutan.FlowDirection = FlowDirection.LeftToRight;
            urutan.AutoSize = true;
            Label lUrut = LabelTeks("Urutkan");
            radioQty = new RadioButton();
            radioQty.Text = "Jumlah terjual";
            radioQty.Checked = true;
            radioQty.AutoSize = true;
            radioOmzet = new RadioButton();
            radioOmzet.Text = "Omzet";
            radioOmzet.AutoSize = true;
            radioQty.CheckedChanged += radio_CheckedChanged;
            radioOmzet.CheckedChanged += radio_CheckedChanged;
            urutan.Controls.Add(lUrut);
            urutan.Controls.Add(radioQty);
            urutan.Controls.Add(radioOmzet);
            t.Controls.Add(urutan, 0, 1);
            t.SetColumnSpan(urutan, 5);

            buttonTampilkan = new Button();
            buttonTampilkan.Text = "Tampilkan";
            buttonTampilkan.Width = 110;
            buttonTampilkan.Height = 34;
            buttonTampilkan.FlatStyle = FlatStyle.Flat;
            buttonTampilkan.BackColor = Color.FromArgb(37, 99, 235);
            buttonTampilkan.ForeColor = Color.White;
            buttonTampilkan.FlatAppearance.BorderSize = 0;
            buttonTampilkan.Click += buttonTampilkan_Click;
            t.Controls.Add(buttonTampilkan, 6, 1);
            t.SetColumnSpan(buttonTampilkan, 2);

            kartu.Controls.Add(t);
            return kartu;
        }

        private Control BuatPanelIsi()
        {
            TableLayoutPanel t = new TableLayoutPanel();
            t.Dock = DockStyle.Fill;
            t.ColumnCount = 2;
            t.RowCount = 1;
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            t.Padding = new Padding(8);

            // Kiri: tabel
            Panel panelTabel = new Panel();
            panelTabel.Dock = DockStyle.Fill;
            panelTabel.BackColor = Color.White;
            panelTabel.Padding = new Padding(8);

            grid = new DataGridView();
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
            grid.Columns.Add("No", "#");
            grid.Columns.Add("Produk", "Produk");
            DataGridViewTextBoxColumn kQty = new DataGridViewTextBoxColumn();
            kQty.Name = "Qty";
            kQty.HeaderText = "Qty";
            kQty.FillWeight = 60;
            kQty.DefaultCellStyle.Format = "N2";
            kQty.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            kQty.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns.Add(kQty);
            DataGridViewTextBoxColumn kOmzet = new DataGridViewTextBoxColumn();
            kOmzet.Name = "Omzet";
            kOmzet.HeaderText = "Omzet";
            kOmzet.FillWeight = 100;
            kOmzet.DefaultCellStyle.Format = "N0";
            kOmzet.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            kOmzet.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns.Add(kOmzet);
            grid.Columns["No"].FillWeight = 35;
            grid.Columns["Produk"].FillWeight = 200;

            labelKosong = new Label();
            labelKosong.Dock = DockStyle.Fill;
            labelKosong.TextAlign = ContentAlignment.MiddleCenter;
            labelKosong.Font = new Font("Segoe UI", 10f);
            labelKosong.ForeColor = Color.FromArgb(71, 85, 105);
            labelKosong.Text = "";
            labelKosong.Visible = false;

            panelTabel.Controls.Add(grid);
            panelTabel.Controls.Add(labelKosong);
            labelKosong.BringToFront();

            // Kanan: grafik batang
            Panel panelChart = new Panel();
            panelChart.Dock = DockStyle.Fill;
            panelChart.BackColor = Color.White;
            panelChart.Padding = new Padding(8);

            Label lJudulChart = new Label();
            lJudulChart.Dock = DockStyle.Top;
            lJudulChart.Height = 22;
            lJudulChart.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lJudulChart.Text = "Grafik batang (jumlah terjual)";
            labelJudulGrafik = lJudulChart;

            panelGrafik = new Panel();
            panelGrafik.Dock = DockStyle.Fill;
            panelGrafik.BackColor = Color.White;
            panelGrafik.Paint += panelGrafik_Paint;

            labelSkala = new Label();
            labelSkala.Dock = DockStyle.Bottom;
            labelSkala.Height = 18;
            labelSkala.ForeColor = Color.FromArgb(100, 116, 139);
            labelSkala.Text = "";

            panelChart.Controls.Add(panelGrafik);
            panelChart.Controls.Add(labelSkala);
            panelChart.Controls.Add(lJudulChart);

            t.Controls.Add(panelTabel, 0, 0);
            t.Controls.Add(panelChart, 1, 0);
            return t;
        }

        // ---------- data ----------
        private void buttonTampilkan_Click(object sender, EventArgs e)
        {
            MuatData();
        }

        private void radio_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radio = sender as RadioButton;
            if (radio != null && !radio.Checked)
            {
                return;
            }

            // re-render dari data yang sudah ada + muat ulang urutan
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
                    MuatCabang();
                }
            }
            catch (Exception ex)
            {
                data = new List<ProdukTerlaris>();
                grid.Rows.Clear();
                labelKosong.Text = "Gagal memuat dashboard: " + ex.Message;
                labelKosong.Visible = true;
                grid.Visible = false;
                labelSkala.Text = "";
                panelGrafik.Invalidate();
                return;
            }

            LaporanFilter filter = new LaporanFilter();
            filter.Dari = pickerDari.Value.Date;
            filter.Sampai = pickerSampai.Value.Date;
            filter.BranchId = BacaIdCabang();
            filter.UrutanDashboard = radioOmzet.Checked ? "omzet" : "qty";

            try
            {
                data = reportService.AmbilDashboardProdukTerlaris(filter, pengguna);
            }
            catch (Exception ex)
            {
                data = new List<ProdukTerlaris>();
                grid.Rows.Clear();
                labelKosong.Text = "Gagal memuat dashboard: " + ex.Message;
                labelKosong.Visible = true;
                grid.Visible = false;
                labelSkala.Text = "";
                panelGrafik.Invalidate();
                return;
            }

            IsiTabel();
            panelGrafik.Invalidate();
        }

        private void IsiTabel()
        {
            grid.Rows.Clear();

            if (labelJudulGrafik != null)
            {
                labelJudulGrafik.Text = radioOmzet.Checked
                    ? "Grafik batang (omzet)"
                    : "Grafik batang (jumlah terjual)";
            }

            if (data == null || data.Count == 0)
            {
                labelKosong.Text = "Tidak ada data untuk filter ini.";
                labelKosong.Visible = true;
                grid.Visible = false;
                labelSkala.Text = "";
                return;
            }

            labelKosong.Visible = false;
            grid.Visible = true;

            for (int i = 0; i < data.Count; i++)
            {
                grid.Rows.Add(data[i].No, data[i].NamaProduk, data[i].QtyTerjual, data[i].Omzet);
            }

            grid.ClearSelection();

            decimal maks = NilaiMaks();
            labelSkala.Text = maks > 0m
                ? "Skala: bar penuh = " + (radioOmzet.Checked ? Uang(maks) : maks.ToString("N2"))
                : "";
        }

        // ---------- grafik batang GDI+ ----------
        private void panelGrafik_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            if (data == null || data.Count == 0)
            {
                return;
            }

            int n = data.Count;
            int lebarLabel = 150;
            int kanan = 70;
            int areaBatang = panelGrafik.ClientSize.Width - lebarLabel - kanan - 16;
            if (areaBatang < 10) areaBatang = 10;

            int tinggiBaris = (panelGrafik.ClientSize.Height - 8) / n;
            if (tinggiBaris < 12) tinggiBaris = 12;
            int tinggiBar = tinggiBaris - 6;
            if (tinggiBar < 4) tinggiBar = 4;

            decimal maks = NilaiMaks();
            if (maks <= 0m) maks = 1m;

            Font font = new Font("Segoe UI", 8f);
            Color warnaBar = Color.FromArgb(37, 99, 235);

            using (SolidBrush kuasTeks = new SolidBrush(Color.FromArgb(30, 41, 59)))
            using (SolidBrush kuasBar = new SolidBrush(warnaBar))
            using (StringFormat formatLabel = new StringFormat())
            {
                formatLabel.Trimming = StringTrimming.EllipsisCharacter;
                formatLabel.FormatFlags = StringFormatFlags.NoWrap;

                for (int i = 0; i < n; i++)
                {
                    int y = 4 + (i * tinggiBaris);

                    // Nama produk dipotong dengan elipsis bila melebihi area label.
                    string nama = data[i].NamaProduk ?? "";
                    RectangleF areaLabel = new RectangleF(4f, y + 2f, lebarLabel - 12f, tinggiBaris - 4f);
                    g.DrawString(nama, font, kuasTeks, areaLabel, formatLabel);

                    decimal nilai = NilaiBaris(i);
                    int panjangBar = (int)((nilai / maks) * areaBatang);
                    if (panjangBar < 1 && nilai > 0m) panjangBar = 1;

                    Rectangle bar = new Rectangle(lebarLabel, y + 3, panjangBar, tinggiBar);
                    g.FillRectangle(kuasBar, bar);

                    // nilai
                    string teksNilai = radioOmzet.Checked ? Uang(nilai) : nilai.ToString("N2");
                    g.DrawString(teksNilai, font, kuasTeks, lebarLabel + panjangBar + 4f, y + 2f);
                }
            }

            font.Dispose();
        }

        // ---------- cabang ----------
        private void MuatCabang()
        {
            if (pengguna == null)
            {
                return;
            }

            bool bolehCabang = reportService.BolehPilihCabang(pengguna, pengaturan.EnableMultiBranch);

            comboCabang.Items.Clear();
            comboCabang.Items.Add(new Cabang { Id = 0, NamaCabang = "Semua cabang" });

            if (bolehCabang)
            {
                List<Cabang> daftarCabang;
                try
                {
                    daftarCabang = reportService.AmbilCabang(pengguna);
                }
                catch (Exception)
                {
                    daftarCabang = new List<Cabang>();
                }

                for (int i = 0; i < daftarCabang.Count; i++)
                {
                    comboCabang.Items.Add(daftarCabang[i]);
                }

                comboCabang.Enabled = true;
                comboCabang.SelectedIndex = 0;
            }
            else
            {
                int idCabang = pengguna.BranchId.HasValue ? pengguna.BranchId.Value : 0;
                string nama = pengaturan.NamaCabang;

                try
                {
                    List<Cabang> semuaCabang = reportService.AmbilCabang(pengguna);
                    for (int i = 0; i < semuaCabang.Count; i++)
                    {
                        if (semuaCabang[i].Id == idCabang)
                        {
                            nama = semuaCabang[i].NamaCabang;
                            break;
                        }
                    }
                }
                catch (Exception)
                {
                    // Nama dari pengaturan dipakai bila daftar cabang tidak bisa dibaca.
                }

                comboCabang.Items.Clear();
                comboCabang.Items.Add(new Cabang { Id = idCabang, NamaCabang = nama });
                comboCabang.Enabled = false;
                comboCabang.SelectedIndex = 0;
            }

            comboCabang.DisplayMember = "NamaCabang";
            comboCabang.ValueMember = "Id";
        }

        private int? BacaIdCabang()
        {
            Cabang c = comboCabang.SelectedItem as Cabang;
            if (c == null || c.Id == 0) return null;
            return c.Id;
        }

        // ---------- helper ----------
        private decimal NilaiBaris(int i)
        {
            return radioOmzet.Checked ? data[i].Omzet : data[i].QtyTerjual;
        }

        private decimal NilaiMaks()
        {
            decimal maks = 0m;
            if (data == null) return maks;

            for (int i = 0; i < data.Count; i++)
            {
                decimal nilai = NilaiBaris(i);
                if (nilai > maks) maks = nilai;
            }

            return maks;
        }

        private static string Uang(decimal nilai)
        {
            return nilai.ToString("N0");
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
    }
}
