namespace OmniPos.Controls
{
    partial class UcBahanBaku
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label labelCari;
        private System.Windows.Forms.TextBox textBoxCari;
        private System.Windows.Forms.Label labelCabang;
        private System.Windows.Forms.ComboBox comboBoxCabang;
        private System.Windows.Forms.CheckBox checkBoxStokMenipis;
        private System.Windows.Forms.Panel panelPemisahAtas;
        private System.Windows.Forms.Panel panelGrid;
        private System.Windows.Forms.DataGridView dataGridViewBahan;
        private System.Windows.Forms.Panel panelPemisahBawah;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.TableLayoutPanel tableLayoutDetail;
        private System.Windows.Forms.Panel panelFieldNama;
        private System.Windows.Forms.Label labelNamaBahan;
        private System.Windows.Forms.TextBox textBoxNamaBahan;
        private System.Windows.Forms.Panel panelFieldSatuan;
        private System.Windows.Forms.Label labelSatuan;
        private System.Windows.Forms.ComboBox comboBoxSatuan;
        private System.Windows.Forms.Panel panelFieldHarga;
        private System.Windows.Forms.Label labelHargaBeli;
        private System.Windows.Forms.NumericUpDown numericUpDownHargaBeli;
        private System.Windows.Forms.Panel panelFieldStokMin;
        private System.Windows.Forms.Label labelStokMin;
        private System.Windows.Forms.NumericUpDown numericUpDownStokMin;
        private System.Windows.Forms.Panel panelFieldStokSaatIni;
        private System.Windows.Forms.Label labelStokSaatIniJudul;
        private System.Windows.Forms.Label labelStokSaatIniNilai;
        private System.Windows.Forms.Panel panelFieldCatatan;
        private System.Windows.Forms.Label labelCatatanStok;
        private System.Windows.Forms.Panel panelTombol;
        private System.Windows.Forms.Button buttonBaru;
        private System.Windows.Forms.Button buttonSimpan;
        private System.Windows.Forms.Button buttonHapus;
        private System.Windows.Forms.Label labelPesan;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelFilter = new System.Windows.Forms.Panel();
            this.checkBoxStokMenipis = new System.Windows.Forms.CheckBox();
            this.comboBoxCabang = new System.Windows.Forms.ComboBox();
            this.labelCabang = new System.Windows.Forms.Label();
            this.textBoxCari = new System.Windows.Forms.TextBox();
            this.labelCari = new System.Windows.Forms.Label();
            this.panelPemisahAtas = new System.Windows.Forms.Panel();
            this.panelGrid = new System.Windows.Forms.Panel();
            this.dataGridViewBahan = new System.Windows.Forms.DataGridView();
            this.panelPemisahBawah = new System.Windows.Forms.Panel();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.tableLayoutDetail = new System.Windows.Forms.TableLayoutPanel();
            this.panelFieldNama = new System.Windows.Forms.Panel();
            this.textBoxNamaBahan = new System.Windows.Forms.TextBox();
            this.labelNamaBahan = new System.Windows.Forms.Label();
            this.panelFieldStokMin = new System.Windows.Forms.Panel();
            this.numericUpDownStokMin = new System.Windows.Forms.NumericUpDown();
            this.labelStokMin = new System.Windows.Forms.Label();
            this.panelFieldSatuan = new System.Windows.Forms.Panel();
            this.comboBoxSatuan = new System.Windows.Forms.ComboBox();
            this.labelSatuan = new System.Windows.Forms.Label();
            this.panelFieldStokSaatIni = new System.Windows.Forms.Panel();
            this.labelStokSaatIniNilai = new System.Windows.Forms.Label();
            this.labelStokSaatIniJudul = new System.Windows.Forms.Label();
            this.panelFieldHarga = new System.Windows.Forms.Panel();
            this.numericUpDownHargaBeli = new System.Windows.Forms.NumericUpDown();
            this.labelHargaBeli = new System.Windows.Forms.Label();
            this.panelFieldCatatan = new System.Windows.Forms.Panel();
            this.labelCatatanStok = new System.Windows.Forms.Label();
            this.panelTombol = new System.Windows.Forms.Panel();
            this.labelPesan = new System.Windows.Forms.Label();
            this.buttonHapus = new System.Windows.Forms.Button();
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.buttonBaru = new System.Windows.Forms.Button();
            this.panelFilter.SuspendLayout();
            this.panelGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBahan)).BeginInit();
            this.panelDetail.SuspendLayout();
            this.tableLayoutDetail.SuspendLayout();
            this.panelFieldNama.SuspendLayout();
            this.panelFieldStokMin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStokMin)).BeginInit();
            this.panelFieldSatuan.SuspendLayout();
            this.panelFieldStokSaatIni.SuspendLayout();
            this.panelFieldHarga.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHargaBeli)).BeginInit();
            this.panelFieldCatatan.SuspendLayout();
            this.panelTombol.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.checkBoxStokMenipis);
            this.panelFilter.Controls.Add(this.comboBoxCabang);
            this.panelFilter.Controls.Add(this.labelCabang);
            this.panelFilter.Controls.Add(this.textBoxCari);
            this.panelFilter.Controls.Add(this.labelCari);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(960, 52);
            this.panelFilter.TabIndex = 0;
            // 
            // checkBoxStokMenipis
            // 
            this.checkBoxStokMenipis.AutoSize = true;
            this.checkBoxStokMenipis.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxStokMenipis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.checkBoxStokMenipis.Location = new System.Drawing.Point(552, 17);
            this.checkBoxStokMenipis.Name = "checkBoxStokMenipis";
            this.checkBoxStokMenipis.Size = new System.Drawing.Size(160, 24);
            this.checkBoxStokMenipis.TabIndex = 4;
            this.checkBoxStokMenipis.Text = "Hanya stok menipis";
            this.checkBoxStokMenipis.UseVisualStyleBackColor = true;
            this.checkBoxStokMenipis.CheckedChanged += new System.EventHandler(this.FilterBahan_Changed);
            // 
            // comboBoxCabang
            // 
            this.comboBoxCabang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxCabang.FormattingEnabled = true;
            this.comboBoxCabang.Location = new System.Drawing.Point(344, 14);
            this.comboBoxCabang.Name = "comboBoxCabang";
            this.comboBoxCabang.Size = new System.Drawing.Size(188, 28);
            this.comboBoxCabang.TabIndex = 3;
            this.comboBoxCabang.SelectedIndexChanged += new System.EventHandler(this.comboBoxCabang_SelectedIndexChanged);
            // 
            // labelCabang
            // 
            this.labelCabang.AutoSize = true;
            this.labelCabang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelCabang.Location = new System.Drawing.Point(286, 17);
            this.labelCabang.Name = "labelCabang";
            this.labelCabang.Size = new System.Drawing.Size(61, 20);
            this.labelCabang.TabIndex = 2;
            this.labelCabang.Text = "Cabang";
            // 
            // textBoxCari
            // 
            this.textBoxCari.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxCari.Location = new System.Drawing.Point(56, 14);
            this.textBoxCari.Name = "textBoxCari";
            this.textBoxCari.Size = new System.Drawing.Size(210, 27);
            this.textBoxCari.TabIndex = 1;
            this.textBoxCari.TextChanged += new System.EventHandler(this.FilterBahan_Changed);
            // 
            // labelCari
            // 
            this.labelCari.AutoSize = true;
            this.labelCari.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelCari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelCari.Location = new System.Drawing.Point(16, 17);
            this.labelCari.Name = "labelCari";
            this.labelCari.Size = new System.Drawing.Size(36, 20);
            this.labelCari.TabIndex = 0;
            this.labelCari.Text = "Cari";
            // 
            // panelPemisahAtas
            // 
            this.panelPemisahAtas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelPemisahAtas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPemisahAtas.Location = new System.Drawing.Point(0, 52);
            this.panelPemisahAtas.Name = "panelPemisahAtas";
            this.panelPemisahAtas.Size = new System.Drawing.Size(960, 10);
            this.panelPemisahAtas.TabIndex = 3;
            // 
            // panelGrid
            // 
            this.panelGrid.BackColor = System.Drawing.Color.White;
            this.panelGrid.Controls.Add(this.dataGridViewBahan);
            this.panelGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGrid.Location = new System.Drawing.Point(0, 62);
            this.panelGrid.Name = "panelGrid";
            this.panelGrid.Padding = new System.Windows.Forms.Padding(14);
            this.panelGrid.Size = new System.Drawing.Size(960, 366);
            this.panelGrid.TabIndex = 1;
            // 
            // dataGridViewBahan
            // 
            this.dataGridViewBahan.AllowUserToAddRows = false;
            this.dataGridViewBahan.AllowUserToDeleteRows = false;
            this.dataGridViewBahan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBahan.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewBahan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewBahan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(6, 8, 6, 8);
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewBahan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewBahan.ColumnHeadersHeight = 36;
            this.dataGridViewBahan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewBahan.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewBahan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewBahan.EnableHeadersVisualStyles = false;
            this.dataGridViewBahan.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewBahan.Location = new System.Drawing.Point(14, 14);
            this.dataGridViewBahan.MultiSelect = false;
            this.dataGridViewBahan.Name = "dataGridViewBahan";
            this.dataGridViewBahan.ReadOnly = true;
            this.dataGridViewBahan.RowHeadersVisible = false;
            this.dataGridViewBahan.RowHeadersWidth = 51;
            this.dataGridViewBahan.RowTemplate.Height = 32;
            this.dataGridViewBahan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewBahan.Size = new System.Drawing.Size(932, 338);
            this.dataGridViewBahan.TabIndex = 0;
            this.dataGridViewBahan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBahan_CellContentClick);
            this.dataGridViewBahan.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridViewBahan_CellFormatting);
            this.dataGridViewBahan.SelectionChanged += new System.EventHandler(this.dataGridViewBahan_SelectionChanged);
            // 
            // panelPemisahBawah
            // 
            this.panelPemisahBawah.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelPemisahBawah.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPemisahBawah.Location = new System.Drawing.Point(0, 428);
            this.panelPemisahBawah.Name = "panelPemisahBawah";
            this.panelPemisahBawah.Size = new System.Drawing.Size(960, 10);
            this.panelPemisahBawah.TabIndex = 4;
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.White;
            this.panelDetail.Controls.Add(this.tableLayoutDetail);
            this.panelDetail.Controls.Add(this.panelTombol);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDetail.Location = new System.Drawing.Point(0, 438);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(16, 14, 16, 12);
            this.panelDetail.Size = new System.Drawing.Size(960, 202);
            this.panelDetail.TabIndex = 2;
            // 
            // tableLayoutDetail
            // 
            this.tableLayoutDetail.ColumnCount = 2;
            this.tableLayoutDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutDetail.Controls.Add(this.panelFieldNama, 0, 0);
            this.tableLayoutDetail.Controls.Add(this.panelFieldStokMin, 1, 0);
            this.tableLayoutDetail.Controls.Add(this.panelFieldSatuan, 0, 1);
            this.tableLayoutDetail.Controls.Add(this.panelFieldStokSaatIni, 1, 1);
            this.tableLayoutDetail.Controls.Add(this.panelFieldHarga, 0, 2);
            this.tableLayoutDetail.Controls.Add(this.panelFieldCatatan, 1, 2);
            this.tableLayoutDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutDetail.Location = new System.Drawing.Point(16, 14);
            this.tableLayoutDetail.Name = "tableLayoutDetail";
            this.tableLayoutDetail.RowCount = 3;
            this.tableLayoutDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutDetail.Size = new System.Drawing.Size(928, 132);
            this.tableLayoutDetail.TabIndex = 0;
            // 
            // panelFieldNama
            // 
            this.panelFieldNama.Controls.Add(this.textBoxNamaBahan);
            this.panelFieldNama.Controls.Add(this.labelNamaBahan);
            this.panelFieldNama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldNama.Location = new System.Drawing.Point(0, 0);
            this.panelFieldNama.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelFieldNama.Name = "panelFieldNama";
            this.panelFieldNama.Size = new System.Drawing.Size(452, 44);
            this.panelFieldNama.TabIndex = 0;
            // 
            // textBoxNamaBahan
            // 
            this.textBoxNamaBahan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNamaBahan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBoxNamaBahan.Location = new System.Drawing.Point(144, 8);
            this.textBoxNamaBahan.MaxLength = 100;
            this.textBoxNamaBahan.Name = "textBoxNamaBahan";
            this.textBoxNamaBahan.Size = new System.Drawing.Size(302, 29);
            this.textBoxNamaBahan.TabIndex = 1;
            // 
            // labelNamaBahan
            // 
            this.labelNamaBahan.AutoSize = true;
            this.labelNamaBahan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelNamaBahan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelNamaBahan.Location = new System.Drawing.Point(0, 11);
            this.labelNamaBahan.Name = "labelNamaBahan";
            this.labelNamaBahan.Size = new System.Drawing.Size(109, 20);
            this.labelNamaBahan.TabIndex = 0;
            this.labelNamaBahan.Text = "Nama bahan *";
            // 
            // panelFieldStokMin
            // 
            this.panelFieldStokMin.Controls.Add(this.numericUpDownStokMin);
            this.panelFieldStokMin.Controls.Add(this.labelStokMin);
            this.panelFieldStokMin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldStokMin.Location = new System.Drawing.Point(476, 0);
            this.panelFieldStokMin.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelFieldStokMin.Name = "panelFieldStokMin";
            this.panelFieldStokMin.Size = new System.Drawing.Size(452, 44);
            this.panelFieldStokMin.TabIndex = 3;
            // 
            // numericUpDownStokMin
            // 
            this.numericUpDownStokMin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDownStokMin.DecimalPlaces = 2;
            this.numericUpDownStokMin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDownStokMin.Location = new System.Drawing.Point(122, 8);
            this.numericUpDownStokMin.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            131072});
            this.numericUpDownStokMin.Name = "numericUpDownStokMin";
            this.numericUpDownStokMin.Size = new System.Drawing.Size(324, 29);
            this.numericUpDownStokMin.TabIndex = 1;
            this.numericUpDownStokMin.ThousandsSeparator = true;
            this.numericUpDownStokMin.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // labelStokMin
            // 
            this.labelStokMin.AutoSize = true;
            this.labelStokMin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelStokMin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelStokMin.Location = new System.Drawing.Point(0, 11);
            this.labelStokMin.Name = "labelStokMin";
            this.labelStokMin.Size = new System.Drawing.Size(112, 20);
            this.labelStokMin.TabIndex = 0;
            this.labelStokMin.Text = "Stok minimum";
            // 
            // panelFieldSatuan
            // 
            this.panelFieldSatuan.Controls.Add(this.comboBoxSatuan);
            this.panelFieldSatuan.Controls.Add(this.labelSatuan);
            this.panelFieldSatuan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldSatuan.Location = new System.Drawing.Point(0, 44);
            this.panelFieldSatuan.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelFieldSatuan.Name = "panelFieldSatuan";
            this.panelFieldSatuan.Size = new System.Drawing.Size(452, 44);
            this.panelFieldSatuan.TabIndex = 1;
            // 
            // comboBoxSatuan
            // 
            this.comboBoxSatuan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxSatuan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxSatuan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxSatuan.FormattingEnabled = true;
            this.comboBoxSatuan.Items.AddRange(new object[] {
            "gram",
            "ml",
            "pcs",
            "butir"});
            this.comboBoxSatuan.Location = new System.Drawing.Point(144, 8);
            this.comboBoxSatuan.Name = "comboBoxSatuan";
            this.comboBoxSatuan.Size = new System.Drawing.Size(302, 29);
            this.comboBoxSatuan.TabIndex = 1;
            this.comboBoxSatuan.SelectedIndexChanged += new System.EventHandler(this.comboBoxSatuan_SelectedIndexChanged);
            // 
            // labelSatuan
            // 
            this.labelSatuan.AutoSize = true;
            this.labelSatuan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelSatuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelSatuan.Location = new System.Drawing.Point(0, 11);
            this.labelSatuan.Name = "labelSatuan";
            this.labelSatuan.Size = new System.Drawing.Size(57, 20);
            this.labelSatuan.TabIndex = 0;
            this.labelSatuan.Text = "Satuan";
            // 
            // panelFieldStokSaatIni
            // 
            this.panelFieldStokSaatIni.Controls.Add(this.labelStokSaatIniNilai);
            this.panelFieldStokSaatIni.Controls.Add(this.labelStokSaatIniJudul);
            this.panelFieldStokSaatIni.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldStokSaatIni.Location = new System.Drawing.Point(476, 44);
            this.panelFieldStokSaatIni.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelFieldStokSaatIni.Name = "panelFieldStokSaatIni";
            this.panelFieldStokSaatIni.Size = new System.Drawing.Size(452, 44);
            this.panelFieldStokSaatIni.TabIndex = 4;
            // 
            // labelStokSaatIniNilai
            // 
            this.labelStokSaatIniNilai.AutoSize = true;
            this.labelStokSaatIniNilai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelStokSaatIniNilai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelStokSaatIniNilai.Location = new System.Drawing.Point(122, 11);
            this.labelStokSaatIniNilai.Name = "labelStokSaatIniNilai";
            this.labelStokSaatIniNilai.Size = new System.Drawing.Size(63, 21);
            this.labelStokSaatIniNilai.TabIndex = 1;
            this.labelStokSaatIniNilai.Text = "0 gram";
            // 
            // labelStokSaatIniJudul
            // 
            this.labelStokSaatIniJudul.AutoSize = true;
            this.labelStokSaatIniJudul.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelStokSaatIniJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelStokSaatIniJudul.Location = new System.Drawing.Point(0, 11);
            this.labelStokSaatIniJudul.Name = "labelStokSaatIniJudul";
            this.labelStokSaatIniJudul.Size = new System.Drawing.Size(94, 20);
            this.labelStokSaatIniJudul.TabIndex = 0;
            this.labelStokSaatIniJudul.Text = "Stok saat ini";
            // 
            // panelFieldHarga
            // 
            this.panelFieldHarga.Controls.Add(this.numericUpDownHargaBeli);
            this.panelFieldHarga.Controls.Add(this.labelHargaBeli);
            this.panelFieldHarga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldHarga.Location = new System.Drawing.Point(0, 88);
            this.panelFieldHarga.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelFieldHarga.Name = "panelFieldHarga";
            this.panelFieldHarga.Size = new System.Drawing.Size(452, 44);
            this.panelFieldHarga.TabIndex = 2;
            // 
            // numericUpDownHargaBeli
            // 
            this.numericUpDownHargaBeli.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDownHargaBeli.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDownHargaBeli.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericUpDownHargaBeli.Location = new System.Drawing.Point(144, 8);
            this.numericUpDownHargaBeli.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.numericUpDownHargaBeli.Name = "numericUpDownHargaBeli";
            this.numericUpDownHargaBeli.Size = new System.Drawing.Size(302, 29);
            this.numericUpDownHargaBeli.TabIndex = 1;
            this.numericUpDownHargaBeli.ThousandsSeparator = true;
            // 
            // labelHargaBeli
            // 
            this.labelHargaBeli.AutoSize = true;
            this.labelHargaBeli.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelHargaBeli.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelHargaBeli.Location = new System.Drawing.Point(0, 11);
            this.labelHargaBeli.Name = "labelHargaBeli";
            this.labelHargaBeli.Size = new System.Drawing.Size(169, 20);
            this.labelHargaBeli.TabIndex = 0;
            this.labelHargaBeli.Text = "Harga beli/satuan (Rp)";
            // 
            // panelFieldCatatan
            // 
            this.panelFieldCatatan.Controls.Add(this.labelCatatanStok);
            this.panelFieldCatatan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldCatatan.Location = new System.Drawing.Point(476, 88);
            this.panelFieldCatatan.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelFieldCatatan.Name = "panelFieldCatatan";
            this.panelFieldCatatan.Size = new System.Drawing.Size(452, 44);
            this.panelFieldCatatan.TabIndex = 5;
            // 
            // labelCatatanStok
            // 
            this.labelCatatanStok.AutoSize = true;
            this.labelCatatanStok.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.labelCatatanStok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelCatatanStok.Location = new System.Drawing.Point(122, 11);
            this.labelCatatanStok.Name = "labelCatatanStok";
            this.labelCatatanStok.Size = new System.Drawing.Size(168, 20);
            this.labelCatatanStok.TabIndex = 0;
            this.labelCatatanStok.Text = "(diubah lewat Inventaris)";
            // 
            // panelTombol
            // 
            this.panelTombol.Controls.Add(this.labelPesan);
            this.panelTombol.Controls.Add(this.buttonHapus);
            this.panelTombol.Controls.Add(this.buttonSimpan);
            this.panelTombol.Controls.Add(this.buttonBaru);
            this.panelTombol.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTombol.Location = new System.Drawing.Point(16, 146);
            this.panelTombol.Name = "panelTombol";
            this.panelTombol.Size = new System.Drawing.Size(928, 44);
            this.panelTombol.TabIndex = 1;
            // 
            // labelPesan
            // 
            this.labelPesan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPesan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPesan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.labelPesan.Location = new System.Drawing.Point(332, 10);
            this.labelPesan.Name = "labelPesan";
            this.labelPesan.Size = new System.Drawing.Size(592, 24);
            this.labelPesan.TabIndex = 3;
            this.labelPesan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonHapus
            // 
            this.buttonHapus.BackColor = System.Drawing.Color.White;
            this.buttonHapus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonHapus.Enabled = false;
            this.buttonHapus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(165)))), ((int)(((byte)(165)))));
            this.buttonHapus.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.buttonHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHapus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonHapus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.buttonHapus.Location = new System.Drawing.Point(216, 5);
            this.buttonHapus.Name = "buttonHapus";
            this.buttonHapus.Size = new System.Drawing.Size(100, 34);
            this.buttonHapus.TabIndex = 2;
            this.buttonHapus.Text = "Hapus";
            this.buttonHapus.UseVisualStyleBackColor = false;
            this.buttonHapus.Click += new System.EventHandler(this.buttonHapus_Click);
            // 
            // buttonSimpan
            // 
            this.buttonSimpan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonSimpan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSimpan.FlatAppearance.BorderSize = 0;
            this.buttonSimpan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimpan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSimpan.ForeColor = System.Drawing.Color.White;
            this.buttonSimpan.Location = new System.Drawing.Point(104, 5);
            this.buttonSimpan.Name = "buttonSimpan";
            this.buttonSimpan.Size = new System.Drawing.Size(102, 34);
            this.buttonSimpan.TabIndex = 1;
            this.buttonSimpan.Text = "Simpan";
            this.buttonSimpan.UseVisualStyleBackColor = false;
            this.buttonSimpan.Click += new System.EventHandler(this.buttonSimpan_Click);
            // 
            // buttonBaru
            // 
            this.buttonBaru.BackColor = System.Drawing.Color.White;
            this.buttonBaru.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBaru.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.buttonBaru.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.buttonBaru.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBaru.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonBaru.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonBaru.Location = new System.Drawing.Point(0, 5);
            this.buttonBaru.Name = "buttonBaru";
            this.buttonBaru.Size = new System.Drawing.Size(94, 34);
            this.buttonBaru.TabIndex = 0;
            this.buttonBaru.Text = "Baru";
            this.buttonBaru.UseVisualStyleBackColor = false;
            this.buttonBaru.Click += new System.EventHandler(this.buttonBaru_Click);
            // 
            // UcBahanBaku
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.panelGrid);
            this.Controls.Add(this.panelPemisahAtas);
            this.Controls.Add(this.panelFilter);
            this.Controls.Add(this.panelPemisahBawah);
            this.Controls.Add(this.panelDetail);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcBahanBaku";
            this.Size = new System.Drawing.Size(960, 640);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.panelGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBahan)).EndInit();
            this.panelDetail.ResumeLayout(false);
            this.tableLayoutDetail.ResumeLayout(false);
            this.panelFieldNama.ResumeLayout(false);
            this.panelFieldNama.PerformLayout();
            this.panelFieldStokMin.ResumeLayout(false);
            this.panelFieldStokMin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStokMin)).EndInit();
            this.panelFieldSatuan.ResumeLayout(false);
            this.panelFieldSatuan.PerformLayout();
            this.panelFieldStokSaatIni.ResumeLayout(false);
            this.panelFieldStokSaatIni.PerformLayout();
            this.panelFieldHarga.ResumeLayout(false);
            this.panelFieldHarga.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHargaBeli)).EndInit();
            this.panelFieldCatatan.ResumeLayout(false);
            this.panelFieldCatatan.PerformLayout();
            this.panelTombol.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
