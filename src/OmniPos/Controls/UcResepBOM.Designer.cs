namespace OmniPos.Controls
{
    partial class UcResepBOM
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCabang;
        private System.Windows.Forms.Label labelCabang;
        private System.Windows.Forms.ComboBox comboBoxCabang;
        private System.Windows.Forms.TableLayoutPanel tableLayoutUtama;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Label labelJudulMenu;
        private System.Windows.Forms.DataGridView dataGridViewMenu;
        private System.Windows.Forms.Label labelCatatanMenu;
        private System.Windows.Forms.Panel panelResep;
        private System.Windows.Forms.Label labelJudulResep;
        private System.Windows.Forms.DataGridView dataGridViewResep;
        private System.Windows.Forms.Panel panelBawahResep;
        private System.Windows.Forms.Label labelBahan;
        private System.Windows.Forms.ComboBox comboBoxBahan;
        private System.Windows.Forms.Label labelTakaran;
        private System.Windows.Forms.NumericUpDown numericUpDownTakaran;
        private System.Windows.Forms.Label labelSatuanTakaran;
        private System.Windows.Forms.Button buttonTambahBahan;
        private System.Windows.Forms.Button buttonHapusBaris;
        private System.Windows.Forms.Panel panelGarisResep;
        private System.Windows.Forms.Label labelHargaJualJudul;
        private System.Windows.Forms.Label labelHargaJualNilai;
        private System.Windows.Forms.Label labelHppJudul;
        private System.Windows.Forms.Label labelHppNilai;
        private System.Windows.Forms.Button buttonSimpanResep;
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
            System.Windows.Forms.DataGridViewCellStyle headerMenuStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellMenuStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerResepStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellResepStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelCabang = new System.Windows.Forms.Panel();
            this.comboBoxCabang = new System.Windows.Forms.ComboBox();
            this.labelCabang = new System.Windows.Forms.Label();
            this.tableLayoutUtama = new System.Windows.Forms.TableLayoutPanel();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.dataGridViewMenu = new System.Windows.Forms.DataGridView();
            this.labelCatatanMenu = new System.Windows.Forms.Label();
            this.labelJudulMenu = new System.Windows.Forms.Label();
            this.panelResep = new System.Windows.Forms.Panel();
            this.dataGridViewResep = new System.Windows.Forms.DataGridView();
            this.panelBawahResep = new System.Windows.Forms.Panel();
            this.labelPesan = new System.Windows.Forms.Label();
            this.buttonSimpanResep = new System.Windows.Forms.Button();
            this.labelHppNilai = new System.Windows.Forms.Label();
            this.labelHppJudul = new System.Windows.Forms.Label();
            this.labelHargaJualNilai = new System.Windows.Forms.Label();
            this.labelHargaJualJudul = new System.Windows.Forms.Label();
            this.panelGarisResep = new System.Windows.Forms.Panel();
            this.buttonHapusBaris = new System.Windows.Forms.Button();
            this.buttonTambahBahan = new System.Windows.Forms.Button();
            this.labelSatuanTakaran = new System.Windows.Forms.Label();
            this.numericUpDownTakaran = new System.Windows.Forms.NumericUpDown();
            this.labelTakaran = new System.Windows.Forms.Label();
            this.comboBoxBahan = new System.Windows.Forms.ComboBox();
            this.labelBahan = new System.Windows.Forms.Label();
            this.labelJudulResep = new System.Windows.Forms.Label();
            this.panelCabang.SuspendLayout();
            this.tableLayoutUtama.SuspendLayout();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMenu)).BeginInit();
            this.panelResep.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResep)).BeginInit();
            this.panelBawahResep.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTakaran)).BeginInit();
            this.SuspendLayout();
            // 
            // panelCabang
            // 
            this.panelCabang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelCabang.Controls.Add(this.comboBoxCabang);
            this.panelCabang.Controls.Add(this.labelCabang);
            this.panelCabang.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabang.Location = new System.Drawing.Point(0, 0);
            this.panelCabang.Name = "panelCabang";
            this.panelCabang.Size = new System.Drawing.Size(960, 40);
            this.panelCabang.TabIndex = 0;
            // 
            // comboBoxCabang
            // 
            this.comboBoxCabang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxCabang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxCabang.FormattingEnabled = true;
            this.comboBoxCabang.Location = new System.Drawing.Point(752, 6);
            this.comboBoxCabang.Name = "comboBoxCabang";
            this.comboBoxCabang.Size = new System.Drawing.Size(208, 24);
            this.comboBoxCabang.TabIndex = 1;
            this.comboBoxCabang.SelectedIndexChanged += new System.EventHandler(this.comboBoxCabang_SelectedIndexChanged);
            // 
            // labelCabang
            // 
            this.labelCabang.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelCabang.AutoSize = true;
            this.labelCabang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelCabang.Location = new System.Drawing.Point(694, 10);
            this.labelCabang.Name = "labelCabang";
            this.labelCabang.Size = new System.Drawing.Size(51, 15);
            this.labelCabang.TabIndex = 0;
            this.labelCabang.Text = "Cabang";
            // 
            // tableLayoutUtama
            // 
            this.tableLayoutUtama.ColumnCount = 2;
            this.tableLayoutUtama.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutUtama.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutUtama.Controls.Add(this.panelMenu, 0, 0);
            this.tableLayoutUtama.Controls.Add(this.panelResep, 1, 0);
            this.tableLayoutUtama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutUtama.Location = new System.Drawing.Point(0, 40);
            this.tableLayoutUtama.Name = "tableLayoutUtama";
            this.tableLayoutUtama.RowCount = 1;
            this.tableLayoutUtama.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutUtama.Size = new System.Drawing.Size(960, 600);
            this.tableLayoutUtama.TabIndex = 1;
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.White;
            this.panelMenu.Controls.Add(this.dataGridViewMenu);
            this.panelMenu.Controls.Add(this.labelCatatanMenu);
            this.panelMenu.Controls.Add(this.labelJudulMenu);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Padding = new System.Windows.Forms.Padding(16);
            this.panelMenu.Size = new System.Drawing.Size(376, 600);
            this.panelMenu.TabIndex = 0;
            // 
            // dataGridViewMenu
            // 
            this.dataGridViewMenu.AllowUserToAddRows = false;
            this.dataGridViewMenu.AllowUserToDeleteRows = false;
            this.dataGridViewMenu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMenu.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewMenu.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewMenu.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerMenuStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerMenuStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerMenuStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerMenuStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerMenuStyle.Padding = new System.Windows.Forms.Padding(6, 8, 6, 8);
            headerMenuStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewMenu.ColumnHeadersDefaultCellStyle = headerMenuStyle;
            this.dataGridViewMenu.ColumnHeadersHeight = 36;
            this.dataGridViewMenu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellMenuStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellMenuStyle.BackColor = System.Drawing.Color.White;
            cellMenuStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellMenuStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellMenuStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            cellMenuStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellMenuStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            cellMenuStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewMenu.DefaultCellStyle = cellMenuStyle;
            this.dataGridViewMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewMenu.EnableHeadersVisualStyles = false;
            this.dataGridViewMenu.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewMenu.Location = new System.Drawing.Point(16, 48);
            this.dataGridViewMenu.MultiSelect = false;
            this.dataGridViewMenu.Name = "dataGridViewMenu";
            this.dataGridViewMenu.ReadOnly = true;
            this.dataGridViewMenu.RowHeadersVisible = false;
            this.dataGridViewMenu.RowTemplate.Height = 32;
            this.dataGridViewMenu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewMenu.Size = new System.Drawing.Size(344, 506);
            this.dataGridViewMenu.TabIndex = 1;
            this.dataGridViewMenu.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewMenu_CellClick);
            this.dataGridViewMenu.SelectionChanged += new System.EventHandler(this.dataGridViewMenu_SelectionChanged);
            // 
            // labelCatatanMenu
            // 
            this.labelCatatanMenu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelCatatanMenu.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.labelCatatanMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelCatatanMenu.Location = new System.Drawing.Point(16, 554);
            this.labelCatatanMenu.Name = "labelCatatanMenu";
            this.labelCatatanMenu.Size = new System.Drawing.Size(344, 30);
            this.labelCatatanMenu.TabIndex = 2;
            this.labelCatatanMenu.Text = "Hanya menu bertipe F&B.";
            this.labelCatatanMenu.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // labelJudulMenu
            // 
            this.labelJudulMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelJudulMenu.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.labelJudulMenu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulMenu.Location = new System.Drawing.Point(16, 16);
            this.labelJudulMenu.Name = "labelJudulMenu";
            this.labelJudulMenu.Size = new System.Drawing.Size(344, 32);
            this.labelJudulMenu.TabIndex = 0;
            this.labelJudulMenu.Text = "Menu";
            // 
            // panelResep
            // 
            this.panelResep.BackColor = System.Drawing.Color.White;
            this.panelResep.Controls.Add(this.dataGridViewResep);
            this.panelResep.Controls.Add(this.panelBawahResep);
            this.panelResep.Controls.Add(this.labelJudulResep);
            this.panelResep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelResep.Location = new System.Drawing.Point(392, 0);
            this.panelResep.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelResep.Name = "panelResep";
            this.panelResep.Padding = new System.Windows.Forms.Padding(16);
            this.panelResep.Size = new System.Drawing.Size(568, 600);
            this.panelResep.TabIndex = 1;
            // 
            // dataGridViewResep
            // 
            this.dataGridViewResep.AllowUserToAddRows = false;
            this.dataGridViewResep.AllowUserToDeleteRows = false;
            this.dataGridViewResep.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewResep.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewResep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewResep.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerResepStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerResepStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerResepStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerResepStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerResepStyle.Padding = new System.Windows.Forms.Padding(6, 8, 6, 8);
            headerResepStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewResep.ColumnHeadersDefaultCellStyle = headerResepStyle;
            this.dataGridViewResep.ColumnHeadersHeight = 36;
            this.dataGridViewResep.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellResepStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellResepStyle.BackColor = System.Drawing.Color.White;
            cellResepStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellResepStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellResepStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            cellResepStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellResepStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            cellResepStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewResep.DefaultCellStyle = cellResepStyle;
            this.dataGridViewResep.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewResep.EnableHeadersVisualStyles = false;
            this.dataGridViewResep.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewResep.Location = new System.Drawing.Point(16, 48);
            this.dataGridViewResep.MultiSelect = false;
            this.dataGridViewResep.Name = "dataGridViewResep";
            this.dataGridViewResep.ReadOnly = true;
            this.dataGridViewResep.RowHeadersVisible = false;
            this.dataGridViewResep.RowTemplate.Height = 32;
            this.dataGridViewResep.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewResep.Size = new System.Drawing.Size(536, 314);
            this.dataGridViewResep.TabIndex = 1;
            // 
            // panelBawahResep
            // 
            this.panelBawahResep.Controls.Add(this.labelPesan);
            this.panelBawahResep.Controls.Add(this.buttonSimpanResep);
            this.panelBawahResep.Controls.Add(this.labelHppNilai);
            this.panelBawahResep.Controls.Add(this.labelHppJudul);
            this.panelBawahResep.Controls.Add(this.labelHargaJualNilai);
            this.panelBawahResep.Controls.Add(this.labelHargaJualJudul);
            this.panelBawahResep.Controls.Add(this.panelGarisResep);
            this.panelBawahResep.Controls.Add(this.buttonHapusBaris);
            this.panelBawahResep.Controls.Add(this.buttonTambahBahan);
            this.panelBawahResep.Controls.Add(this.labelSatuanTakaran);
            this.panelBawahResep.Controls.Add(this.numericUpDownTakaran);
            this.panelBawahResep.Controls.Add(this.labelTakaran);
            this.panelBawahResep.Controls.Add(this.comboBoxBahan);
            this.panelBawahResep.Controls.Add(this.labelBahan);
            this.panelBawahResep.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBawahResep.Location = new System.Drawing.Point(16, 362);
            this.panelBawahResep.Name = "panelBawahResep";
            this.panelBawahResep.Size = new System.Drawing.Size(536, 222);
            this.panelBawahResep.TabIndex = 2;
            // 
            // labelPesan
            // 
            this.labelPesan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPesan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPesan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.labelPesan.Location = new System.Drawing.Point(156, 180);
            this.labelPesan.Name = "labelPesan";
            this.labelPesan.Size = new System.Drawing.Size(376, 32);
            this.labelPesan.TabIndex = 13;
            this.labelPesan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonSimpanResep
            // 
            this.buttonSimpanResep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonSimpanResep.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSimpanResep.FlatAppearance.BorderSize = 0;
            this.buttonSimpanResep.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonSimpanResep.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimpanResep.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSimpanResep.ForeColor = System.Drawing.Color.White;
            this.buttonSimpanResep.Location = new System.Drawing.Point(0, 178);
            this.buttonSimpanResep.Name = "buttonSimpanResep";
            this.buttonSimpanResep.Size = new System.Drawing.Size(142, 36);
            this.buttonSimpanResep.TabIndex = 12;
            this.buttonSimpanResep.Text = "Simpan Resep";
            this.buttonSimpanResep.UseVisualStyleBackColor = false;
            this.buttonSimpanResep.Click += new System.EventHandler(this.buttonSimpanResep_Click);
            // 
            // labelHppNilai
            // 
            this.labelHppNilai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHppNilai.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.labelHppNilai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.labelHppNilai.Location = new System.Drawing.Point(346, 138);
            this.labelHppNilai.Name = "labelHppNilai";
            this.labelHppNilai.Size = new System.Drawing.Size(190, 22);
            this.labelHppNilai.TabIndex = 11;
            this.labelHppNilai.Text = "Rp 0";
            this.labelHppNilai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelHppJudul
            // 
            this.labelHppJudul.AutoSize = true;
            this.labelHppJudul.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.labelHppJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelHppJudul.Location = new System.Drawing.Point(0, 140);
            this.labelHppJudul.Name = "labelHppJudul";
            this.labelHppJudul.Size = new System.Drawing.Size(102, 19);
            this.labelHppJudul.TabIndex = 10;
            this.labelHppJudul.Text = "HPP per porsi";
            // 
            // labelHargaJualNilai
            // 
            this.labelHargaJualNilai.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHargaJualNilai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelHargaJualNilai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelHargaJualNilai.Location = new System.Drawing.Point(346, 112);
            this.labelHargaJualNilai.Name = "labelHargaJualNilai";
            this.labelHargaJualNilai.Size = new System.Drawing.Size(190, 20);
            this.labelHargaJualNilai.TabIndex = 9;
            this.labelHargaJualNilai.Text = "Rp 0";
            this.labelHargaJualNilai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelHargaJualJudul
            // 
            this.labelHargaJualJudul.AutoSize = true;
            this.labelHargaJualJudul.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelHargaJualJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelHargaJualJudul.Location = new System.Drawing.Point(0, 113);
            this.labelHargaJualJudul.Name = "labelHargaJualJudul";
            this.labelHargaJualJudul.Size = new System.Drawing.Size(69, 17);
            this.labelHargaJualJudul.TabIndex = 8;
            this.labelHargaJualJudul.Text = "Harga jual";
            // 
            // panelGarisResep
            // 
            this.panelGarisResep.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelGarisResep.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelGarisResep.Location = new System.Drawing.Point(0, 96);
            this.panelGarisResep.Name = "panelGarisResep";
            this.panelGarisResep.Size = new System.Drawing.Size(536, 1);
            this.panelGarisResep.TabIndex = 7;
            // 
            // buttonHapusBaris
            // 
            this.buttonHapusBaris.BackColor = System.Drawing.Color.White;
            this.buttonHapusBaris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonHapusBaris.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(165)))), ((int)(((byte)(165)))));
            this.buttonHapusBaris.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.buttonHapusBaris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHapusBaris.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.buttonHapusBaris.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.buttonHapusBaris.Location = new System.Drawing.Point(108, 52);
            this.buttonHapusBaris.Name = "buttonHapusBaris";
            this.buttonHapusBaris.Size = new System.Drawing.Size(112, 32);
            this.buttonHapusBaris.TabIndex = 6;
            this.buttonHapusBaris.Text = "Hapus baris";
            this.buttonHapusBaris.UseVisualStyleBackColor = false;
            this.buttonHapusBaris.Click += new System.EventHandler(this.buttonHapusBaris_Click);
            // 
            // buttonTambahBahan
            // 
            this.buttonTambahBahan.BackColor = System.Drawing.Color.White;
            this.buttonTambahBahan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTambahBahan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.buttonTambahBahan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.buttonTambahBahan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTambahBahan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.buttonTambahBahan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonTambahBahan.Location = new System.Drawing.Point(0, 52);
            this.buttonTambahBahan.Name = "buttonTambahBahan";
            this.buttonTambahBahan.Size = new System.Drawing.Size(98, 32);
            this.buttonTambahBahan.TabIndex = 5;
            this.buttonTambahBahan.Text = "Tambah";
            this.buttonTambahBahan.UseVisualStyleBackColor = false;
            this.buttonTambahBahan.Click += new System.EventHandler(this.buttonTambahBahan_Click);
            // 
            // labelSatuanTakaran
            // 
            this.labelSatuanTakaran.AutoSize = true;
            this.labelSatuanTakaran.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelSatuanTakaran.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelSatuanTakaran.Location = new System.Drawing.Point(442, 19);
            this.labelSatuanTakaran.Name = "labelSatuanTakaran";
            this.labelSatuanTakaran.Size = new System.Drawing.Size(37, 15);
            this.labelSatuanTakaran.TabIndex = 4;
            this.labelSatuanTakaran.Text = "gram";
            // 
            // numericUpDownTakaran
            // 
            this.numericUpDownTakaran.DecimalPlaces = 2;
            this.numericUpDownTakaran.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDownTakaran.Location = new System.Drawing.Point(344, 15);
            this.numericUpDownTakaran.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numericUpDownTakaran.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDownTakaran.Name = "numericUpDownTakaran";
            this.numericUpDownTakaran.Size = new System.Drawing.Size(92, 24);
            this.numericUpDownTakaran.TabIndex = 3;
            this.numericUpDownTakaran.ThousandsSeparator = true;
            this.numericUpDownTakaran.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // labelTakaran
            // 
            this.labelTakaran.AutoSize = true;
            this.labelTakaran.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelTakaran.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelTakaran.Location = new System.Drawing.Point(282, 18);
            this.labelTakaran.Name = "labelTakaran";
            this.labelTakaran.Size = new System.Drawing.Size(53, 15);
            this.labelTakaran.TabIndex = 2;
            this.labelTakaran.Text = "Takaran";
            // 
            // comboBoxBahan
            // 
            this.comboBoxBahan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxBahan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxBahan.FormattingEnabled = true;
            this.comboBoxBahan.Location = new System.Drawing.Point(52, 15);
            this.comboBoxBahan.Name = "comboBoxBahan";
            this.comboBoxBahan.Size = new System.Drawing.Size(216, 24);
            this.comboBoxBahan.TabIndex = 1;
            this.comboBoxBahan.SelectedIndexChanged += new System.EventHandler(this.comboBoxBahan_SelectedIndexChanged);
            // 
            // labelBahan
            // 
            this.labelBahan.AutoSize = true;
            this.labelBahan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelBahan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelBahan.Location = new System.Drawing.Point(0, 18);
            this.labelBahan.Name = "labelBahan";
            this.labelBahan.Size = new System.Drawing.Size(43, 15);
            this.labelBahan.TabIndex = 0;
            this.labelBahan.Text = "Bahan";
            // 
            // labelJudulResep
            // 
            this.labelJudulResep.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelJudulResep.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.labelJudulResep.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulResep.Location = new System.Drawing.Point(16, 16);
            this.labelJudulResep.Name = "labelJudulResep";
            this.labelJudulResep.Size = new System.Drawing.Size(536, 32);
            this.labelJudulResep.TabIndex = 0;
            this.labelJudulResep.Text = "Resep: -";
            // 
            // UcResepBOM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tableLayoutUtama);
            this.Controls.Add(this.panelCabang);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcResepBOM";
            this.Size = new System.Drawing.Size(960, 640);
            this.panelCabang.ResumeLayout(false);
            this.panelCabang.PerformLayout();
            this.tableLayoutUtama.ResumeLayout(false);
            this.panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMenu)).EndInit();
            this.panelResep.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResep)).EndInit();
            this.panelBawahResep.ResumeLayout(false);
            this.panelBawahResep.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTakaran)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
