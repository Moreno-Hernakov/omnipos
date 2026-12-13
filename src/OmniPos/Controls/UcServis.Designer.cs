namespace OmniPos.Controls
{
    partial class UcServis
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.Label labelTanggal;
        private System.Windows.Forms.DateTimePicker dateTimePickerTanggal;
        private System.Windows.Forms.Label labelCabang;
        private System.Windows.Forms.ComboBox comboBoxCabang;
        private System.Windows.Forms.Label labelHalaman;
        private System.Windows.Forms.NumericUpDown numericUpDownHalaman;
        private System.Windows.Forms.Button buttonMuat;
        private System.Windows.Forms.Panel panelJarak1;
        private System.Windows.Forms.Panel panelDaftar;
        private System.Windows.Forms.Label labelKosong;
        private System.Windows.Forms.DataGridView dataGridViewAntrean;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAntrean;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNota;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLayanan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMasuk;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTeknisi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Panel panelJarak2;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label labelJudulDetail;
        private System.Windows.Forms.Label labelDetailNota;
        private System.Windows.Forms.Label labelDetailLabel;
        private System.Windows.Forms.Label labelDetailStatus;
        private System.Windows.Forms.Label labelDetailLayanan;
        private System.Windows.Forms.Label labelTeknisi;
        private System.Windows.Forms.ComboBox comboBoxTeknisi;
        private System.Windows.Forms.Label labelCatatan;
        private System.Windows.Forms.TextBox textBoxCatatan;
        private System.Windows.Forms.Button buttonMulaiDikerjakan;
        private System.Windows.Forms.Button buttonSelesai;
        private System.Windows.Forms.Button buttonDiambil;
        private System.Windows.Forms.Button buttonBatalkan;
        private System.Windows.Forms.Button buttonSimpanDetail;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.numericUpDownHalaman = new System.Windows.Forms.NumericUpDown();
            this.labelHalaman = new System.Windows.Forms.Label();
            this.buttonMuat = new System.Windows.Forms.Button();
            this.comboBoxCabang = new System.Windows.Forms.ComboBox();
            this.labelCabang = new System.Windows.Forms.Label();
            this.dateTimePickerTanggal = new System.Windows.Forms.DateTimePicker();
            this.labelTanggal = new System.Windows.Forms.Label();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.panelJarak1 = new System.Windows.Forms.Panel();
            this.panelDaftar = new System.Windows.Forms.Panel();
            this.dataGridViewAntrean = new System.Windows.Forms.DataGridView();
            this.colAntrean = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNota = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLayanan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMasuk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTeknisi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelKosong = new System.Windows.Forms.Label();
            this.panelJarak2 = new System.Windows.Forms.Panel();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.buttonSimpanDetail = new System.Windows.Forms.Button();
            this.buttonBatalkan = new System.Windows.Forms.Button();
            this.buttonDiambil = new System.Windows.Forms.Button();
            this.buttonSelesai = new System.Windows.Forms.Button();
            this.buttonMulaiDikerjakan = new System.Windows.Forms.Button();
            this.textBoxCatatan = new System.Windows.Forms.TextBox();
            this.labelCatatan = new System.Windows.Forms.Label();
            this.comboBoxTeknisi = new System.Windows.Forms.ComboBox();
            this.labelTeknisi = new System.Windows.Forms.Label();
            this.labelDetailLayanan = new System.Windows.Forms.Label();
            this.labelDetailStatus = new System.Windows.Forms.Label();
            this.labelDetailLabel = new System.Windows.Forms.Label();
            this.labelDetailNota = new System.Windows.Forms.Label();
            this.labelJudulDetail = new System.Windows.Forms.Label();
            this.panelFilter.SuspendLayout();
            this.panelDaftar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAntrean)).BeginInit();
            this.panelDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHalaman)).BeginInit();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.numericUpDownHalaman);
            this.panelFilter.Controls.Add(this.labelHalaman);
            this.panelFilter.Controls.Add(this.buttonMuat);
            this.panelFilter.Controls.Add(this.comboBoxCabang);
            this.panelFilter.Controls.Add(this.labelCabang);
            this.panelFilter.Controls.Add(this.dateTimePickerTanggal);
            this.panelFilter.Controls.Add(this.labelTanggal);
            this.panelFilter.Controls.Add(this.comboBoxStatus);
            this.panelFilter.Controls.Add(this.labelStatus);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(960, 88);
            this.panelFilter.TabIndex = 0;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelStatus.Location = new System.Drawing.Point(14, 16);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(45, 17);
            this.labelStatus.TabIndex = 0;
            this.labelStatus.Text = "Status";
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Items.AddRange(new object[] {
            "Semua",
            "antri",
            "dikerjakan",
            "selesai",
            "diambil",
            "batal"});
            this.comboBoxStatus.Location = new System.Drawing.Point(64, 13);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(120, 23);
            this.comboBoxStatus.TabIndex = 1;
            // 
            // labelTanggal
            // 
            this.labelTanggal.AutoSize = true;
            this.labelTanggal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTanggal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelTanggal.Location = new System.Drawing.Point(196, 16);
            this.labelTanggal.Name = "labelTanggal";
            this.labelTanggal.Size = new System.Drawing.Size(55, 17);
            this.labelTanggal.TabIndex = 2;
            this.labelTanggal.Text = "Tanggal";
            // 
            // dateTimePickerTanggal
            // 
            this.dateTimePickerTanggal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dateTimePickerTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerTanggal.Location = new System.Drawing.Point(254, 13);
            this.dateTimePickerTanggal.Name = "dateTimePickerTanggal";
            this.dateTimePickerTanggal.ShowCheckBox = true;
            this.dateTimePickerTanggal.Size = new System.Drawing.Size(132, 23);
            this.dateTimePickerTanggal.TabIndex = 3;
            // 
            // labelCabang
            // 
            this.labelCabang.AutoSize = true;
            this.labelCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelCabang.Location = new System.Drawing.Point(398, 16);
            this.labelCabang.Name = "labelCabang";
            this.labelCabang.Size = new System.Drawing.Size(52, 17);
            this.labelCabang.TabIndex = 4;
            this.labelCabang.Text = "Cabang";
            // 
            // comboBoxCabang
            // 
            this.comboBoxCabang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxCabang.FormattingEnabled = true;
            this.comboBoxCabang.Location = new System.Drawing.Point(456, 13);
            this.comboBoxCabang.Name = "comboBoxCabang";
            this.comboBoxCabang.Size = new System.Drawing.Size(164, 23);
            this.comboBoxCabang.TabIndex = 5;
            // 
            // buttonMuat
            // 
            this.buttonMuat.BackColor = System.Drawing.Color.White;
            this.buttonMuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMuat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonMuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonMuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMuat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.buttonMuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonMuat.Location = new System.Drawing.Point(154, 48);
            this.buttonMuat.Name = "buttonMuat";
            this.buttonMuat.Size = new System.Drawing.Size(88, 28);
            this.buttonMuat.TabIndex = 6;
            this.buttonMuat.Text = "Muat";
            this.buttonMuat.UseVisualStyleBackColor = false;
            this.buttonMuat.Click += new System.EventHandler(this.buttonMuat_Click);
            // 
            // labelHalaman
            // 
            this.labelHalaman.AutoSize = true;
            this.labelHalaman.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelHalaman.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelHalaman.Location = new System.Drawing.Point(14, 53);
            this.labelHalaman.Name = "labelHalaman";
            this.labelHalaman.Size = new System.Drawing.Size(58, 17);
            this.labelHalaman.TabIndex = 6;
            this.labelHalaman.Text = "Halaman";
            // 
            // numericUpDownHalaman
            // 
            this.numericUpDownHalaman.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericUpDownHalaman.Location = new System.Drawing.Point(76, 50);
            this.numericUpDownHalaman.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericUpDownHalaman.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownHalaman.Name = "numericUpDownHalaman";
            this.numericUpDownHalaman.Size = new System.Drawing.Size(66, 23);
            this.numericUpDownHalaman.TabIndex = 7;
            this.numericUpDownHalaman.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // panelJarak1
            // 
            this.panelJarak1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelJarak1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelJarak1.Location = new System.Drawing.Point(0, 52);
            this.panelJarak1.Name = "panelJarak1";
            this.panelJarak1.Size = new System.Drawing.Size(960, 12);
            this.panelJarak1.TabIndex = 1;
            // 
            // panelDaftar
            // 
            this.panelDaftar.BackColor = System.Drawing.Color.White;
            this.panelDaftar.Controls.Add(this.dataGridViewAntrean);
            this.panelDaftar.Controls.Add(this.labelKosong);
            this.panelDaftar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDaftar.Location = new System.Drawing.Point(0, 64);
            this.panelDaftar.Name = "panelDaftar";
            this.panelDaftar.Padding = new System.Windows.Forms.Padding(14);
            this.panelDaftar.Size = new System.Drawing.Size(960, 312);
            this.panelDaftar.TabIndex = 2;
            // 
            // labelKosong
            // 
            this.labelKosong.AutoSize = false;
            this.labelKosong.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelKosong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelKosong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelKosong.Location = new System.Drawing.Point(14, 14);
            this.labelKosong.Name = "labelKosong";
            this.labelKosong.Size = new System.Drawing.Size(932, 28);
            this.labelKosong.TabIndex = 0;
            this.labelKosong.Text = "Tidak ada antrean servis untuk filter ini.";
            this.labelKosong.Visible = false;
            // 
            // dataGridViewAntrean
            // 
            this.dataGridViewAntrean.AllowUserToAddRows = false;
            this.dataGridViewAntrean.AllowUserToDeleteRows = false;
            this.dataGridViewAntrean.AllowUserToResizeRows = false;
            this.dataGridViewAntrean.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewAntrean.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewAntrean.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewAntrean.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.dataGridViewAntrean.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dataGridViewAntrean.ColumnHeadersHeight = 32;
            this.dataGridViewAntrean.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewAntrean.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAntrean,
            this.colNota,
            this.colLabel,
            this.colLayanan,
            this.colMasuk,
            this.colTeknisi,
            this.colStatus});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dataGridViewAntrean.DefaultCellStyle = cellStyle;
            this.dataGridViewAntrean.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewAntrean.EnableHeadersVisualStyles = false;
            this.dataGridViewAntrean.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewAntrean.Location = new System.Drawing.Point(14, 42);
            this.dataGridViewAntrean.MultiSelect = false;
            this.dataGridViewAntrean.Name = "dataGridViewAntrean";
            this.dataGridViewAntrean.ReadOnly = true;
            this.dataGridViewAntrean.RowHeadersVisible = false;
            this.dataGridViewAntrean.RowTemplate.Height = 28;
            this.dataGridViewAntrean.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewAntrean.Size = new System.Drawing.Size(932, 256);
            this.dataGridViewAntrean.TabIndex = 1;
            this.dataGridViewAntrean.SelectionChanged += new System.EventHandler(this.dataGridViewAntrean_SelectionChanged);
            // 
            // colAntrean
            // 
            this.colAntrean.FillWeight = 10F;
            this.colAntrean.HeaderText = "Antrean";
            this.colAntrean.Name = "colAntrean";
            this.colAntrean.ReadOnly = true;
            // 
            // colNota
            // 
            this.colNota.FillWeight = 20F;
            this.colNota.HeaderText = "Nota";
            this.colNota.Name = "colNota";
            this.colNota.ReadOnly = true;
            // 
            // colLabel
            // 
            this.colLabel.FillWeight = 13F;
            this.colLabel.HeaderText = "Label";
            this.colLabel.Name = "colLabel";
            this.colLabel.ReadOnly = true;
            // 
            // colLayanan
            // 
            this.colLayanan.FillWeight = 22F;
            this.colLayanan.HeaderText = "Layanan";
            this.colLayanan.Name = "colLayanan";
            this.colLayanan.ReadOnly = true;
            // 
            // colMasuk
            // 
            this.colMasuk.FillWeight = 12F;
            this.colMasuk.HeaderText = "Masuk";
            this.colMasuk.Name = "colMasuk";
            this.colMasuk.ReadOnly = true;
            // 
            // colTeknisi
            // 
            this.colTeknisi.FillWeight = 14F;
            this.colTeknisi.HeaderText = "Teknisi";
            this.colTeknisi.Name = "colTeknisi";
            this.colTeknisi.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 9F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // panelJarak2
            // 
            this.panelJarak2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelJarak2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelJarak2.Location = new System.Drawing.Point(0, 376);
            this.panelJarak2.Name = "panelJarak2";
            this.panelJarak2.Size = new System.Drawing.Size(960, 12);
            this.panelJarak2.TabIndex = 3;
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.White;
            this.panelDetail.Controls.Add(this.buttonSimpanDetail);
            this.panelDetail.Controls.Add(this.buttonBatalkan);
            this.panelDetail.Controls.Add(this.buttonDiambil);
            this.panelDetail.Controls.Add(this.buttonSelesai);
            this.panelDetail.Controls.Add(this.buttonMulaiDikerjakan);
            this.panelDetail.Controls.Add(this.textBoxCatatan);
            this.panelDetail.Controls.Add(this.labelCatatan);
            this.panelDetail.Controls.Add(this.comboBoxTeknisi);
            this.panelDetail.Controls.Add(this.labelTeknisi);
            this.panelDetail.Controls.Add(this.labelDetailLayanan);
            this.panelDetail.Controls.Add(this.labelDetailStatus);
            this.panelDetail.Controls.Add(this.labelDetailLabel);
            this.panelDetail.Controls.Add(this.labelDetailNota);
            this.panelDetail.Controls.Add(this.labelJudulDetail);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDetail.Location = new System.Drawing.Point(0, 388);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(16);
            this.panelDetail.Size = new System.Drawing.Size(960, 252);
            this.panelDetail.TabIndex = 4;
            // 
            // labelJudulDetail
            // 
            this.labelJudulDetail.AutoSize = true;
            this.labelJudulDetail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelJudulDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulDetail.Location = new System.Drawing.Point(16, 14);
            this.labelJudulDetail.Name = "labelJudulDetail";
            this.labelJudulDetail.Size = new System.Drawing.Size(142, 20);
            this.labelJudulDetail.TabIndex = 0;
            this.labelJudulDetail.Text = "Pekerjaan terpilih: -";
            // 
            // labelDetailNota
            // 
            this.labelDetailNota.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelDetailNota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelDetailNota.Location = new System.Drawing.Point(16, 44);
            this.labelDetailNota.Name = "labelDetailNota";
            this.labelDetailNota.Size = new System.Drawing.Size(420, 18);
            this.labelDetailNota.TabIndex = 1;
            this.labelDetailNota.Text = "Nota: -";
            // 
            // labelDetailLabel
            // 
            this.labelDetailLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDetailLabel.AutoEllipsis = true;
            this.labelDetailLabel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelDetailLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelDetailLabel.Location = new System.Drawing.Point(640, 44);
            this.labelDetailLabel.Name = "labelDetailLabel";
            this.labelDetailLabel.Size = new System.Drawing.Size(304, 18);
            this.labelDetailLabel.TabIndex = 2;
            this.labelDetailLabel.Text = "Label: -";
            this.labelDetailLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelDetailStatus
            // 
            this.labelDetailStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelDetailStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelDetailStatus.Location = new System.Drawing.Point(16, 68);
            this.labelDetailStatus.Name = "labelDetailStatus";
            this.labelDetailStatus.Size = new System.Drawing.Size(200, 18);
            this.labelDetailStatus.TabIndex = 3;
            this.labelDetailStatus.Text = "Status: -";
            // 
            // labelDetailLayanan
            // 
            this.labelDetailLayanan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDetailLayanan.AutoEllipsis = true;
            this.labelDetailLayanan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelDetailLayanan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelDetailLayanan.Location = new System.Drawing.Point(224, 68);
            this.labelDetailLayanan.Name = "labelDetailLayanan";
            this.labelDetailLayanan.Size = new System.Drawing.Size(720, 18);
            this.labelDetailLayanan.TabIndex = 4;
            this.labelDetailLayanan.Text = "Layanan: -";
            // 
            // labelTeknisi
            // 
            this.labelTeknisi.AutoSize = true;
            this.labelTeknisi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTeknisi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelTeknisi.Location = new System.Drawing.Point(16, 98);
            this.labelTeknisi.Name = "labelTeknisi";
            this.labelTeknisi.Size = new System.Drawing.Size(49, 17);
            this.labelTeknisi.TabIndex = 5;
            this.labelTeknisi.Text = "Teknisi";
            // 
            // comboBoxTeknisi
            // 
            this.comboBoxTeknisi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTeknisi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxTeknisi.FormattingEnabled = true;
            this.comboBoxTeknisi.Location = new System.Drawing.Point(96, 95);
            this.comboBoxTeknisi.Name = "comboBoxTeknisi";
            this.comboBoxTeknisi.Size = new System.Drawing.Size(280, 24);
            this.comboBoxTeknisi.TabIndex = 6;
            // 
            // labelCatatan
            // 
            this.labelCatatan.AutoSize = true;
            this.labelCatatan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelCatatan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelCatatan.Location = new System.Drawing.Point(16, 130);
            this.labelCatatan.Name = "labelCatatan";
            this.labelCatatan.Size = new System.Drawing.Size(52, 17);
            this.labelCatatan.TabIndex = 7;
            this.labelCatatan.Text = "Catatan";
            // 
            // textBoxCatatan
            // 
            this.textBoxCatatan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxCatatan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxCatatan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBoxCatatan.Location = new System.Drawing.Point(96, 127);
            this.textBoxCatatan.MaxLength = 500;
            this.textBoxCatatan.Name = "textBoxCatatan";
            this.textBoxCatatan.Size = new System.Drawing.Size(848, 24);
            this.textBoxCatatan.TabIndex = 8;
            // 
            // buttonMulaiDikerjakan
            // 
            this.buttonMulaiDikerjakan.BackColor = System.Drawing.Color.White;
            this.buttonMulaiDikerjakan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMulaiDikerjakan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonMulaiDikerjakan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonMulaiDikerjakan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMulaiDikerjakan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonMulaiDikerjakan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonMulaiDikerjakan.Location = new System.Drawing.Point(16, 164);
            this.buttonMulaiDikerjakan.Name = "buttonMulaiDikerjakan";
            this.buttonMulaiDikerjakan.Size = new System.Drawing.Size(146, 34);
            this.buttonMulaiDikerjakan.TabIndex = 9;
            this.buttonMulaiDikerjakan.Text = "Mulai Dikerjakan";
            this.buttonMulaiDikerjakan.UseVisualStyleBackColor = false;
            this.buttonMulaiDikerjakan.Click += new System.EventHandler(this.buttonMulaiDikerjakan_Click);
            // 
            // buttonSelesai
            // 
            this.buttonSelesai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonSelesai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSelesai.FlatAppearance.BorderSize = 0;
            this.buttonSelesai.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonSelesai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSelesai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSelesai.ForeColor = System.Drawing.Color.White;
            this.buttonSelesai.Location = new System.Drawing.Point(172, 164);
            this.buttonSelesai.Name = "buttonSelesai";
            this.buttonSelesai.Size = new System.Drawing.Size(110, 34);
            this.buttonSelesai.TabIndex = 10;
            this.buttonSelesai.Text = "Selesai";
            this.buttonSelesai.UseVisualStyleBackColor = false;
            this.buttonSelesai.Click += new System.EventHandler(this.buttonSelesai_Click);
            // 
            // buttonDiambil
            // 
            this.buttonDiambil.BackColor = System.Drawing.Color.White;
            this.buttonDiambil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonDiambil.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonDiambil.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonDiambil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDiambil.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonDiambil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonDiambil.Location = new System.Drawing.Point(292, 164);
            this.buttonDiambil.Name = "buttonDiambil";
            this.buttonDiambil.Size = new System.Drawing.Size(110, 34);
            this.buttonDiambil.TabIndex = 11;
            this.buttonDiambil.Text = "Diambil";
            this.buttonDiambil.UseVisualStyleBackColor = false;
            this.buttonDiambil.Click += new System.EventHandler(this.buttonDiambil_Click);
            // 
            // buttonBatalkan
            // 
            this.buttonBatalkan.BackColor = System.Drawing.Color.White;
            this.buttonBatalkan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBatalkan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.buttonBatalkan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.buttonBatalkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBatalkan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonBatalkan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.buttonBatalkan.Location = new System.Drawing.Point(412, 164);
            this.buttonBatalkan.Name = "buttonBatalkan";
            this.buttonBatalkan.Size = new System.Drawing.Size(158, 34);
            this.buttonBatalkan.TabIndex = 12;
            this.buttonBatalkan.Text = "Batalkan Pekerjaan";
            this.buttonBatalkan.UseVisualStyleBackColor = false;
            this.buttonBatalkan.Click += new System.EventHandler(this.buttonBatalkan_Click);
            // 
            // buttonSimpanDetail
            // 
            this.buttonSimpanDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonSimpanDetail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSimpanDetail.FlatAppearance.BorderSize = 0;
            this.buttonSimpanDetail.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonSimpanDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimpanDetail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSimpanDetail.ForeColor = System.Drawing.Color.White;
            this.buttonSimpanDetail.Location = new System.Drawing.Point(16, 206);
            this.buttonSimpanDetail.Name = "buttonSimpanDetail";
            this.buttonSimpanDetail.Size = new System.Drawing.Size(220, 34);
            this.buttonSimpanDetail.TabIndex = 13;
            this.buttonSimpanDetail.Text = "Simpan Teknisi & Catatan";
            this.buttonSimpanDetail.UseVisualStyleBackColor = false;
            this.buttonSimpanDetail.Click += new System.EventHandler(this.buttonSimpanDetail_Click);
            // 
            // UcServis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.panelDaftar);
            this.Controls.Add(this.panelJarak2);
            this.Controls.Add(this.panelDetail);
            this.Controls.Add(this.panelJarak1);
            this.Controls.Add(this.panelFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcServis";
            this.Size = new System.Drawing.Size(960, 640);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.panelDaftar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAntrean)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHalaman)).EndInit();
            this.panelDetail.ResumeLayout(false);
            this.panelDetail.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
