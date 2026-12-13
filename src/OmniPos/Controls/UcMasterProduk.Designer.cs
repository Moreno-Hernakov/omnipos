namespace OmniPos.Controls
{
    partial class UcMasterProduk
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelCabang;
        private System.Windows.Forms.Label labelCabang;
        private System.Windows.Forms.ComboBox comboBoxCabang;
        private System.Windows.Forms.TabControl tabControlMaster;
        private System.Windows.Forms.TabPage tabPageProduk;
        private System.Windows.Forms.TabPage tabPageKategori;
        private OmniPos.Controls.UcKategori ucKategori;
        private System.Windows.Forms.Panel panelFilterProduk;
        private System.Windows.Forms.Label labelCari;
        private System.Windows.Forms.TextBox textBoxCari;
        private System.Windows.Forms.Label labelFilterKategori;
        private System.Windows.Forms.ComboBox comboBoxFilterKategori;
        private System.Windows.Forms.Label labelFilterTipe;
        private System.Windows.Forms.ComboBox comboBoxFilterTipe;
        private System.Windows.Forms.CheckBox checkBoxTampilkanNonaktif;
        private System.Windows.Forms.Panel panelPemisahFilter;
        private System.Windows.Forms.Panel panelGridProduk;
        private System.Windows.Forms.DataGridView dataGridViewProduk;
        private System.Windows.Forms.Panel panelPemisahDetail;
        private System.Windows.Forms.Panel panelDetailProduk;
        private System.Windows.Forms.TableLayoutPanel tableLayoutDetailProduk;
        private System.Windows.Forms.Panel panelFieldKode;
        private System.Windows.Forms.Label labelKode;
        private System.Windows.Forms.TextBox textBoxKode;
        private System.Windows.Forms.Panel panelFieldNama;
        private System.Windows.Forms.Label labelNama;
        private System.Windows.Forms.TextBox textBoxNama;
        private System.Windows.Forms.Panel panelFieldKategori;
        private System.Windows.Forms.Label labelKategori;
        private System.Windows.Forms.ComboBox comboBoxKategori;
        private System.Windows.Forms.Panel panelFieldAktif;
        private System.Windows.Forms.CheckBox checkBoxAktif;
        private System.Windows.Forms.Panel panelFieldTipe;
        private System.Windows.Forms.Label labelTipe;
        private System.Windows.Forms.ComboBox comboBoxTipe;
        private System.Windows.Forms.Panel panelFieldHarga;
        private System.Windows.Forms.Label labelHarga;
        private System.Windows.Forms.NumericUpDown numericUpDownHarga;
        private System.Windows.Forms.Panel panelFieldHpp;
        private System.Windows.Forms.Label labelHpp;
        private System.Windows.Forms.NumericUpDown numericUpDownHpp;
        private System.Windows.Forms.Label labelHppInfo;
        private System.Windows.Forms.Panel panelFieldStok;
        private System.Windows.Forms.Label labelStok;
        private System.Windows.Forms.Label labelStokNilai;
        private System.Windows.Forms.Panel panelTombolProduk;
        private System.Windows.Forms.Button buttonBaru;
        private System.Windows.Forms.Button buttonSimpan;
        private System.Windows.Forms.Button buttonNonaktifkan;
        private System.Windows.Forms.Label labelPesanProduk;
        private System.Windows.Forms.Panel panelKatalog;
        private System.Windows.Forms.Label labelKatalog;
        private System.Windows.Forms.ComboBox comboBoxKatalog;
        private System.Windows.Forms.Button buttonKelolaKatalog;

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
            this.panelCabang = new System.Windows.Forms.Panel();
            this.comboBoxCabang = new System.Windows.Forms.ComboBox();
            this.labelCabang = new System.Windows.Forms.Label();
            this.tabControlMaster = new System.Windows.Forms.TabControl();
            this.tabPageProduk = new System.Windows.Forms.TabPage();
            this.panelGridProduk = new System.Windows.Forms.Panel();
            this.dataGridViewProduk = new System.Windows.Forms.DataGridView();
            this.panelPemisahFilter = new System.Windows.Forms.Panel();
            this.panelFilterProduk = new System.Windows.Forms.Panel();
            this.checkBoxTampilkanNonaktif = new System.Windows.Forms.CheckBox();
            this.comboBoxFilterTipe = new System.Windows.Forms.ComboBox();
            this.labelFilterTipe = new System.Windows.Forms.Label();
            this.comboBoxFilterKategori = new System.Windows.Forms.ComboBox();
            this.labelFilterKategori = new System.Windows.Forms.Label();
            this.textBoxCari = new System.Windows.Forms.TextBox();
            this.labelCari = new System.Windows.Forms.Label();
            this.panelPemisahDetail = new System.Windows.Forms.Panel();
            this.panelDetailProduk = new System.Windows.Forms.Panel();
            this.tableLayoutDetailProduk = new System.Windows.Forms.TableLayoutPanel();
            this.panelFieldKode = new System.Windows.Forms.Panel();
            this.textBoxKode = new System.Windows.Forms.TextBox();
            this.labelKode = new System.Windows.Forms.Label();
            this.panelFieldTipe = new System.Windows.Forms.Panel();
            this.comboBoxTipe = new System.Windows.Forms.ComboBox();
            this.labelTipe = new System.Windows.Forms.Label();
            this.panelFieldNama = new System.Windows.Forms.Panel();
            this.textBoxNama = new System.Windows.Forms.TextBox();
            this.labelNama = new System.Windows.Forms.Label();
            this.panelFieldHarga = new System.Windows.Forms.Panel();
            this.numericUpDownHarga = new System.Windows.Forms.NumericUpDown();
            this.labelHarga = new System.Windows.Forms.Label();
            this.panelFieldKategori = new System.Windows.Forms.Panel();
            this.comboBoxKategori = new System.Windows.Forms.ComboBox();
            this.labelKategori = new System.Windows.Forms.Label();
            this.panelFieldHpp = new System.Windows.Forms.Panel();
            this.labelHppInfo = new System.Windows.Forms.Label();
            this.numericUpDownHpp = new System.Windows.Forms.NumericUpDown();
            this.labelHpp = new System.Windows.Forms.Label();
            this.panelFieldAktif = new System.Windows.Forms.Panel();
            this.checkBoxAktif = new System.Windows.Forms.CheckBox();
            this.panelFieldStok = new System.Windows.Forms.Panel();
            this.labelStokNilai = new System.Windows.Forms.Label();
            this.labelStok = new System.Windows.Forms.Label();
            this.panelTombolProduk = new System.Windows.Forms.Panel();
            this.labelPesanProduk = new System.Windows.Forms.Label();
            this.buttonNonaktifkan = new System.Windows.Forms.Button();
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.buttonBaru = new System.Windows.Forms.Button();
            this.tabPageKategori = new System.Windows.Forms.TabPage();
            this.ucKategori = new OmniPos.Controls.UcKategori();
            this.panelKatalog = new System.Windows.Forms.Panel();
            this.labelKatalog = new System.Windows.Forms.Label();
            this.comboBoxKatalog = new System.Windows.Forms.ComboBox();
            this.buttonKelolaKatalog = new System.Windows.Forms.Button();
            this.panelCabang.SuspendLayout();
            this.tabControlMaster.SuspendLayout();
            this.tabPageProduk.SuspendLayout();
            this.panelGridProduk.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProduk)).BeginInit();
            this.panelFilterProduk.SuspendLayout();
            this.panelDetailProduk.SuspendLayout();
            this.tableLayoutDetailProduk.SuspendLayout();
            this.panelFieldKode.SuspendLayout();
            this.panelFieldTipe.SuspendLayout();
            this.panelFieldNama.SuspendLayout();
            this.panelFieldHarga.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHarga)).BeginInit();
            this.panelFieldKategori.SuspendLayout();
            this.panelFieldHpp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHpp)).BeginInit();
            this.panelFieldAktif.SuspendLayout();
            this.panelFieldStok.SuspendLayout();
            this.panelTombolProduk.SuspendLayout();
            this.tabPageKategori.SuspendLayout();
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
            // tabControlMaster
            // 
            this.tabControlMaster.Controls.Add(this.tabPageProduk);
            this.tabControlMaster.Controls.Add(this.tabPageKategori);
            this.tabControlMaster.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMaster.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabControlMaster.Location = new System.Drawing.Point(0, 40);
            this.tabControlMaster.Name = "tabControlMaster";
            this.tabControlMaster.SelectedIndex = 0;
            this.tabControlMaster.Size = new System.Drawing.Size(960, 600);
            this.tabControlMaster.TabIndex = 1;
            this.tabControlMaster.SelectedIndexChanged += new System.EventHandler(this.tabControlMaster_SelectedIndexChanged);
            // 
            // tabPageProduk
            // 
            this.tabPageProduk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tabPageProduk.Controls.Add(this.panelGridProduk);
            this.tabPageProduk.Controls.Add(this.panelPemisahFilter);
            this.tabPageProduk.Controls.Add(this.panelFilterProduk);
            this.tabPageProduk.Controls.Add(this.panelPemisahDetail);
            this.tabPageProduk.Controls.Add(this.panelDetailProduk);
            this.tabPageProduk.Location = new System.Drawing.Point(4, 25);
            this.tabPageProduk.Name = "tabPageProduk";
            this.tabPageProduk.Padding = new System.Windows.Forms.Padding(8);
            this.tabPageProduk.Size = new System.Drawing.Size(952, 571);
            this.tabPageProduk.TabIndex = 0;
            this.tabPageProduk.Text = "Produk";
            // 
            // panelGridProduk
            // 
            this.panelGridProduk.BackColor = System.Drawing.Color.White;
            this.panelGridProduk.Controls.Add(this.dataGridViewProduk);
            this.panelGridProduk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelGridProduk.Location = new System.Drawing.Point(8, 66);
            this.panelGridProduk.Name = "panelGridProduk";
            this.panelGridProduk.Padding = new System.Windows.Forms.Padding(12);
            this.panelGridProduk.Size = new System.Drawing.Size(936, 261);
            this.panelGridProduk.TabIndex = 1;
            // 
            // dataGridViewProduk
            // 
            this.dataGridViewProduk.AllowUserToAddRows = false;
            this.dataGridViewProduk.AllowUserToDeleteRows = false;
            this.dataGridViewProduk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewProduk.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewProduk.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewProduk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 8, 6, 8);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewProduk.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dataGridViewProduk.ColumnHeadersHeight = 36;
            this.dataGridViewProduk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewProduk.DefaultCellStyle = cellStyle;
            this.dataGridViewProduk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewProduk.EnableHeadersVisualStyles = false;
            this.dataGridViewProduk.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewProduk.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewProduk.MultiSelect = false;
            this.dataGridViewProduk.Name = "dataGridViewProduk";
            this.dataGridViewProduk.ReadOnly = true;
            this.dataGridViewProduk.RowHeadersVisible = false;
            this.dataGridViewProduk.RowTemplate.Height = 32;
            this.dataGridViewProduk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewProduk.Size = new System.Drawing.Size(912, 237);
            this.dataGridViewProduk.TabIndex = 0;
            this.dataGridViewProduk.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridViewProduk_CellFormatting);
            this.dataGridViewProduk.SelectionChanged += new System.EventHandler(this.dataGridViewProduk_SelectionChanged);
            // 
            // panelPemisahFilter
            // 
            this.panelPemisahFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelPemisahFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPemisahFilter.Location = new System.Drawing.Point(8, 58);
            this.panelPemisahFilter.Name = "panelPemisahFilter";
            this.panelPemisahFilter.Size = new System.Drawing.Size(936, 8);
            this.panelPemisahFilter.TabIndex = 3;
            // 
            // panelFilterProduk
            // 
            this.panelFilterProduk.BackColor = System.Drawing.Color.White;
            this.panelFilterProduk.Controls.Add(this.checkBoxTampilkanNonaktif);
            this.panelFilterProduk.Controls.Add(this.comboBoxFilterTipe);
            this.panelFilterProduk.Controls.Add(this.labelFilterTipe);
            this.panelFilterProduk.Controls.Add(this.comboBoxFilterKategori);
            this.panelFilterProduk.Controls.Add(this.labelFilterKategori);
            this.panelFilterProduk.Controls.Add(this.textBoxCari);
            this.panelFilterProduk.Controls.Add(this.labelCari);
            this.panelFilterProduk.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilterProduk.Location = new System.Drawing.Point(8, 8);
            this.panelFilterProduk.Name = "panelFilterProduk";
            this.panelFilterProduk.Size = new System.Drawing.Size(936, 50);
            this.panelFilterProduk.TabIndex = 0;
            // 
            // checkBoxTampilkanNonaktif
            // 
            this.checkBoxTampilkanNonaktif.AutoSize = true;
            this.checkBoxTampilkanNonaktif.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxTampilkanNonaktif.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.checkBoxTampilkanNonaktif.Location = new System.Drawing.Point(650, 15);
            this.checkBoxTampilkanNonaktif.Name = "checkBoxTampilkanNonaktif";
            this.checkBoxTampilkanNonaktif.Size = new System.Drawing.Size(134, 19);
            this.checkBoxTampilkanNonaktif.TabIndex = 6;
            this.checkBoxTampilkanNonaktif.Text = "Tampilkan nonaktif";
            this.checkBoxTampilkanNonaktif.UseVisualStyleBackColor = true;
            this.checkBoxTampilkanNonaktif.CheckedChanged += new System.EventHandler(this.FilterProduk_Changed);
            // 
            // comboBoxFilterTipe
            // 
            this.comboBoxFilterTipe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilterTipe.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxFilterTipe.FormattingEnabled = true;
            this.comboBoxFilterTipe.Items.AddRange(new object[] {
            "Semua",
            "retail",
            "fnb",
            "service"});
            this.comboBoxFilterTipe.Location = new System.Drawing.Point(524, 12);
            this.comboBoxFilterTipe.Name = "comboBoxFilterTipe";
            this.comboBoxFilterTipe.Size = new System.Drawing.Size(108, 23);
            this.comboBoxFilterTipe.TabIndex = 5;
            this.comboBoxFilterTipe.SelectedIndexChanged += new System.EventHandler(this.FilterProduk_Changed);
            // 
            // labelFilterTipe
            // 
            this.labelFilterTipe.AutoSize = true;
            this.labelFilterTipe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelFilterTipe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelFilterTipe.Location = new System.Drawing.Point(484, 15);
            this.labelFilterTipe.Name = "labelFilterTipe";
            this.labelFilterTipe.Size = new System.Drawing.Size(34, 15);
            this.labelFilterTipe.TabIndex = 4;
            this.labelFilterTipe.Text = "Tipe";
            // 
            // comboBoxFilterKategori
            // 
            this.comboBoxFilterKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFilterKategori.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxFilterKategori.FormattingEnabled = true;
            this.comboBoxFilterKategori.Location = new System.Drawing.Point(314, 12);
            this.comboBoxFilterKategori.Name = "comboBoxFilterKategori";
            this.comboBoxFilterKategori.Size = new System.Drawing.Size(154, 23);
            this.comboBoxFilterKategori.TabIndex = 3;
            this.comboBoxFilterKategori.SelectedIndexChanged += new System.EventHandler(this.FilterProduk_Changed);
            // 
            // labelFilterKategori
            // 
            this.labelFilterKategori.AutoSize = true;
            this.labelFilterKategori.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelFilterKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelFilterKategori.Location = new System.Drawing.Point(252, 15);
            this.labelFilterKategori.Name = "labelFilterKategori";
            this.labelFilterKategori.Size = new System.Drawing.Size(56, 15);
            this.labelFilterKategori.TabIndex = 2;
            this.labelFilterKategori.Text = "Kategori";
            // 
            // textBoxCari
            // 
            this.textBoxCari.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxCari.Location = new System.Drawing.Point(54, 12);
            this.textBoxCari.Name = "textBoxCari";
            this.textBoxCari.Size = new System.Drawing.Size(180, 23);
            this.textBoxCari.TabIndex = 1;
            this.textBoxCari.TextChanged += new System.EventHandler(this.FilterProduk_Changed);
            // 
            // labelCari
            // 
            this.labelCari.AutoSize = true;
            this.labelCari.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelCari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelCari.Location = new System.Drawing.Point(16, 15);
            this.labelCari.Name = "labelCari";
            this.labelCari.Size = new System.Drawing.Size(30, 15);
            this.labelCari.TabIndex = 0;
            this.labelCari.Text = "Cari";
            // 
            // panelPemisahDetail
            // 
            this.panelPemisahDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelPemisahDetail.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelPemisahDetail.Location = new System.Drawing.Point(8, 327);
            this.panelPemisahDetail.Name = "panelPemisahDetail";
            this.panelPemisahDetail.Size = new System.Drawing.Size(936, 8);
            this.panelPemisahDetail.TabIndex = 4;
            // 
            // panelDetailProduk
            // 
            this.panelDetailProduk.BackColor = System.Drawing.Color.White;
            this.panelDetailProduk.Controls.Add(this.tableLayoutDetailProduk);
            this.panelDetailProduk.Controls.Add(this.panelKatalog);
            this.panelDetailProduk.Controls.Add(this.panelTombolProduk);
            this.panelDetailProduk.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelDetailProduk.Location = new System.Drawing.Point(8, 335);
            this.panelDetailProduk.Name = "panelDetailProduk";
            this.panelDetailProduk.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.panelDetailProduk.Size = new System.Drawing.Size(936, 276);
            this.panelDetailProduk.TabIndex = 2;
            // 
            // tableLayoutDetailProduk
            // 
            this.tableLayoutDetailProduk.ColumnCount = 2;
            this.tableLayoutDetailProduk.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutDetailProduk.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutDetailProduk.Controls.Add(this.panelFieldKode, 0, 0);
            this.tableLayoutDetailProduk.Controls.Add(this.panelFieldTipe, 1, 0);
            this.tableLayoutDetailProduk.Controls.Add(this.panelFieldNama, 0, 1);
            this.tableLayoutDetailProduk.Controls.Add(this.panelFieldHarga, 1, 1);
            this.tableLayoutDetailProduk.Controls.Add(this.panelFieldKategori, 0, 2);
            this.tableLayoutDetailProduk.Controls.Add(this.panelFieldHpp, 1, 2);
            this.tableLayoutDetailProduk.Controls.Add(this.panelFieldAktif, 0, 3);
            this.tableLayoutDetailProduk.Controls.Add(this.panelFieldStok, 1, 3);
            this.tableLayoutDetailProduk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutDetailProduk.Location = new System.Drawing.Point(16, 12);
            this.tableLayoutDetailProduk.Name = "tableLayoutDetailProduk";
            this.tableLayoutDetailProduk.RowCount = 4;
            this.tableLayoutDetailProduk.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutDetailProduk.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutDetailProduk.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutDetailProduk.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutDetailProduk.Size = new System.Drawing.Size(904, 160);
            this.tableLayoutDetailProduk.TabIndex = 0;
            this.panelKatalog.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelKatalog.Height = 48;
            this.panelKatalog.Controls.Add(this.labelKatalog);
            this.panelKatalog.Controls.Add(this.comboBoxKatalog);
            this.panelKatalog.Controls.Add(this.buttonKelolaKatalog);
            this.labelKatalog.Text = "Identitas retail";
            this.labelKatalog.Location = new System.Drawing.Point(0, 5);
            this.labelKatalog.Size = new System.Drawing.Size(110, 30);
            this.comboBoxKatalog.Name = "comboBoxKatalog";
            this.comboBoxKatalog.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxKatalog.Location = new System.Drawing.Point(120, 4);
            this.comboBoxKatalog.Size = new System.Drawing.Size(470, 25);
            this.buttonKelolaKatalog.Name = "buttonKelolaKatalog";
            this.buttonKelolaKatalog.Text = "Kelola katalog";
            this.buttonKelolaKatalog.Location = new System.Drawing.Point(600, 2);
            this.buttonKelolaKatalog.Size = new System.Drawing.Size(130, 30);
            this.buttonKelolaKatalog.Click += new System.EventHandler(this.buttonKelolaKatalog_Click);
            // 
            // panelFieldKode
            // 
            this.panelFieldKode.Controls.Add(this.textBoxKode);
            this.panelFieldKode.Controls.Add(this.labelKode);
            this.panelFieldKode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldKode.Location = new System.Drawing.Point(0, 0);
            this.panelFieldKode.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelFieldKode.Name = "panelFieldKode";
            this.panelFieldKode.Size = new System.Drawing.Size(440, 40);
            this.panelFieldKode.TabIndex = 0;
            // 
            // textBoxKode
            // 
            this.textBoxKode.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxKode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBoxKode.Location = new System.Drawing.Point(110, 6);
            this.textBoxKode.MaxLength = 50;
            this.textBoxKode.Name = "textBoxKode";
            this.textBoxKode.Size = new System.Drawing.Size(324, 24);
            this.textBoxKode.TabIndex = 1;
            // 
            // labelKode
            // 
            this.labelKode.AutoSize = true;
            this.labelKode.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelKode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelKode.Location = new System.Drawing.Point(0, 9);
            this.labelKode.Name = "labelKode";
            this.labelKode.Size = new System.Drawing.Size(47, 15);
            this.labelKode.TabIndex = 0;
            this.labelKode.Text = "Kode *";
            // 
            // panelFieldTipe
            // 
            this.panelFieldTipe.Controls.Add(this.comboBoxTipe);
            this.panelFieldTipe.Controls.Add(this.labelTipe);
            this.panelFieldTipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldTipe.Location = new System.Drawing.Point(464, 0);
            this.panelFieldTipe.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelFieldTipe.Name = "panelFieldTipe";
            this.panelFieldTipe.Size = new System.Drawing.Size(440, 40);
            this.panelFieldTipe.TabIndex = 4;
            // 
            // comboBoxTipe
            // 
            this.comboBoxTipe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxTipe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTipe.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxTipe.FormattingEnabled = true;
            this.comboBoxTipe.Items.AddRange(new object[] {
            "retail",
            "fnb",
            "service"});
            this.comboBoxTipe.Location = new System.Drawing.Point(126, 6);
            this.comboBoxTipe.Name = "comboBoxTipe";
            this.comboBoxTipe.Size = new System.Drawing.Size(310, 24);
            this.comboBoxTipe.TabIndex = 1;
            this.comboBoxTipe.SelectedIndexChanged += new System.EventHandler(this.comboBoxTipe_SelectedIndexChanged);
            // 
            // labelTipe
            // 
            this.labelTipe.AutoSize = true;
            this.labelTipe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelTipe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelTipe.Location = new System.Drawing.Point(0, 9);
            this.labelTipe.Name = "labelTipe";
            this.labelTipe.Size = new System.Drawing.Size(34, 15);
            this.labelTipe.TabIndex = 0;
            this.labelTipe.Text = "Tipe";
            // 
            // panelFieldNama
            // 
            this.panelFieldNama.Controls.Add(this.textBoxNama);
            this.panelFieldNama.Controls.Add(this.labelNama);
            this.panelFieldNama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldNama.Location = new System.Drawing.Point(0, 40);
            this.panelFieldNama.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelFieldNama.Name = "panelFieldNama";
            this.panelFieldNama.Size = new System.Drawing.Size(440, 40);
            this.panelFieldNama.TabIndex = 1;
            // 
            // textBoxNama
            // 
            this.textBoxNama.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNama.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBoxNama.Location = new System.Drawing.Point(110, 6);
            this.textBoxNama.MaxLength = 150;
            this.textBoxNama.Name = "textBoxNama";
            this.textBoxNama.Size = new System.Drawing.Size(324, 24);
            this.textBoxNama.TabIndex = 1;
            // 
            // labelNama
            // 
            this.labelNama.AutoSize = true;
            this.labelNama.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelNama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelNama.Location = new System.Drawing.Point(0, 9);
            this.labelNama.Name = "labelNama";
            this.labelNama.Size = new System.Drawing.Size(51, 15);
            this.labelNama.TabIndex = 0;
            this.labelNama.Text = "Nama *";
            // 
            // panelFieldHarga
            // 
            this.panelFieldHarga.Controls.Add(this.numericUpDownHarga);
            this.panelFieldHarga.Controls.Add(this.labelHarga);
            this.panelFieldHarga.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldHarga.Location = new System.Drawing.Point(464, 40);
            this.panelFieldHarga.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelFieldHarga.Name = "panelFieldHarga";
            this.panelFieldHarga.Size = new System.Drawing.Size(440, 40);
            this.panelFieldHarga.TabIndex = 5;
            // 
            // numericUpDownHarga
            // 
            this.numericUpDownHarga.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDownHarga.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDownHarga.Increment = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDownHarga.Location = new System.Drawing.Point(126, 6);
            this.numericUpDownHarga.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.numericUpDownHarga.Name = "numericUpDownHarga";
            this.numericUpDownHarga.Size = new System.Drawing.Size(310, 24);
            this.numericUpDownHarga.TabIndex = 1;
            this.numericUpDownHarga.ThousandsSeparator = true;
            // 
            // labelHarga
            // 
            this.labelHarga.AutoSize = true;
            this.labelHarga.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelHarga.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelHarga.Location = new System.Drawing.Point(0, 9);
            this.labelHarga.Name = "labelHarga";
            this.labelHarga.Size = new System.Drawing.Size(96, 15);
            this.labelHarga.TabIndex = 0;
            this.labelHarga.Text = "Harga jual (Rp)";
            // 
            // panelFieldKategori
            // 
            this.panelFieldKategori.Controls.Add(this.comboBoxKategori);
            this.panelFieldKategori.Controls.Add(this.labelKategori);
            this.panelFieldKategori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldKategori.Location = new System.Drawing.Point(0, 80);
            this.panelFieldKategori.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelFieldKategori.Name = "panelFieldKategori";
            this.panelFieldKategori.Size = new System.Drawing.Size(440, 40);
            this.panelFieldKategori.TabIndex = 2;
            // 
            // comboBoxKategori
            // 
            this.comboBoxKategori.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxKategori.FormattingEnabled = true;
            this.comboBoxKategori.Location = new System.Drawing.Point(110, 6);
            this.comboBoxKategori.Name = "comboBoxKategori";
            this.comboBoxKategori.Size = new System.Drawing.Size(324, 24);
            this.comboBoxKategori.TabIndex = 1;
            // 
            // labelKategori
            // 
            this.labelKategori.AutoSize = true;
            this.labelKategori.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelKategori.Location = new System.Drawing.Point(0, 9);
            this.labelKategori.Name = "labelKategori";
            this.labelKategori.Size = new System.Drawing.Size(56, 15);
            this.labelKategori.TabIndex = 0;
            this.labelKategori.Text = "Kategori";
            // 
            // panelFieldHpp
            // 
            this.panelFieldHpp.Controls.Add(this.labelHppInfo);
            this.panelFieldHpp.Controls.Add(this.numericUpDownHpp);
            this.panelFieldHpp.Controls.Add(this.labelHpp);
            this.panelFieldHpp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldHpp.Location = new System.Drawing.Point(464, 80);
            this.panelFieldHpp.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelFieldHpp.Name = "panelFieldHpp";
            this.panelFieldHpp.Size = new System.Drawing.Size(440, 40);
            this.panelFieldHpp.TabIndex = 6;
            // 
            // labelHppInfo
            // 
            this.labelHppInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHppInfo.AutoSize = true;
            this.labelHppInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.labelHppInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelHppInfo.Location = new System.Drawing.Point(324, 10);
            this.labelHppInfo.Name = "labelHppInfo";
            this.labelHppInfo.Size = new System.Drawing.Size(112, 15);
            this.labelHppInfo.TabIndex = 2;
            this.labelHppInfo.Text = "otomatis dari resep";
            // 
            // numericUpDownHpp
            // 
            this.numericUpDownHpp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numericUpDownHpp.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDownHpp.Increment = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDownHpp.Location = new System.Drawing.Point(126, 6);
            this.numericUpDownHpp.Maximum = new decimal(new int[] {
            1410065407,
            2,
            0,
            0});
            this.numericUpDownHpp.Name = "numericUpDownHpp";
            this.numericUpDownHpp.Size = new System.Drawing.Size(192, 24);
            this.numericUpDownHpp.TabIndex = 1;
            this.numericUpDownHpp.ThousandsSeparator = true;
            // 
            // labelHpp
            // 
            this.labelHpp.AutoSize = true;
            this.labelHpp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelHpp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelHpp.Location = new System.Drawing.Point(0, 9);
            this.labelHpp.Name = "labelHpp";
            this.labelHpp.Size = new System.Drawing.Size(58, 15);
            this.labelHpp.TabIndex = 0;
            this.labelHpp.Text = "HPP (Rp)";
            // 
            // panelFieldAktif
            // 
            this.panelFieldAktif.Controls.Add(this.checkBoxAktif);
            this.panelFieldAktif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldAktif.Location = new System.Drawing.Point(0, 120);
            this.panelFieldAktif.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.panelFieldAktif.Name = "panelFieldAktif";
            this.panelFieldAktif.Size = new System.Drawing.Size(440, 40);
            this.panelFieldAktif.TabIndex = 3;
            // 
            // checkBoxAktif
            // 
            this.checkBoxAktif.AutoSize = true;
            this.checkBoxAktif.Checked = true;
            this.checkBoxAktif.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxAktif.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.checkBoxAktif.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.checkBoxAktif.Location = new System.Drawing.Point(110, 8);
            this.checkBoxAktif.Name = "checkBoxAktif";
            this.checkBoxAktif.Size = new System.Drawing.Size(52, 21);
            this.checkBoxAktif.TabIndex = 0;
            this.checkBoxAktif.Text = "Aktif";
            this.checkBoxAktif.UseVisualStyleBackColor = true;
            // 
            // panelFieldStok
            // 
            this.panelFieldStok.Controls.Add(this.labelStokNilai);
            this.panelFieldStok.Controls.Add(this.labelStok);
            this.panelFieldStok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFieldStok.Location = new System.Drawing.Point(464, 120);
            this.panelFieldStok.Margin = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.panelFieldStok.Name = "panelFieldStok";
            this.panelFieldStok.Size = new System.Drawing.Size(440, 40);
            this.panelFieldStok.TabIndex = 7;
            // 
            // labelStokNilai
            // 
            this.labelStokNilai.AutoSize = true;
            this.labelStokNilai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelStokNilai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelStokNilai.Location = new System.Drawing.Point(126, 9);
            this.labelStokNilai.Name = "labelStokNilai";
            this.labelStokNilai.Size = new System.Drawing.Size(134, 17);
            this.labelStokNilai.TabIndex = 1;
            this.labelStokNilai.Text = "0 (lewat Inventaris)";
            // 
            // labelStok
            // 
            this.labelStok.AutoSize = true;
            this.labelStok.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelStok.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelStok.Location = new System.Drawing.Point(0, 9);
            this.labelStok.Name = "labelStok";
            this.labelStok.Size = new System.Drawing.Size(34, 15);
            this.labelStok.TabIndex = 0;
            this.labelStok.Text = "Stok";
            // 
            // panelTombolProduk
            // 
            this.panelTombolProduk.Controls.Add(this.labelPesanProduk);
            this.panelTombolProduk.Controls.Add(this.buttonNonaktifkan);
            this.panelTombolProduk.Controls.Add(this.buttonSimpan);
            this.panelTombolProduk.Controls.Add(this.buttonBaru);
            this.panelTombolProduk.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelTombolProduk.Location = new System.Drawing.Point(16, 172);
            this.panelTombolProduk.Name = "panelTombolProduk";
            this.panelTombolProduk.Size = new System.Drawing.Size(904, 44);
            this.panelTombolProduk.TabIndex = 1;
            // 
            // labelPesanProduk
            // 
            this.labelPesanProduk.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPesanProduk.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPesanProduk.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.labelPesanProduk.Location = new System.Drawing.Point(344, 11);
            this.labelPesanProduk.Name = "labelPesanProduk";
            this.labelPesanProduk.Size = new System.Drawing.Size(556, 24);
            this.labelPesanProduk.TabIndex = 3;
            this.labelPesanProduk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // buttonNonaktifkan
            // 
            this.buttonNonaktifkan.BackColor = System.Drawing.Color.White;
            this.buttonNonaktifkan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonNonaktifkan.Enabled = false;
            this.buttonNonaktifkan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.buttonNonaktifkan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.buttonNonaktifkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonNonaktifkan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonNonaktifkan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.buttonNonaktifkan.Location = new System.Drawing.Point(216, 5);
            this.buttonNonaktifkan.Name = "buttonNonaktifkan";
            this.buttonNonaktifkan.Size = new System.Drawing.Size(114, 34);
            this.buttonNonaktifkan.TabIndex = 2;
            this.buttonNonaktifkan.Text = "Nonaktifkan";
            this.buttonNonaktifkan.UseVisualStyleBackColor = false;
            this.buttonNonaktifkan.Click += new System.EventHandler(this.buttonNonaktifkan_Click);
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
            // tabPageKategori
            // 
            this.tabPageKategori.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tabPageKategori.Controls.Add(this.ucKategori);
            this.tabPageKategori.Location = new System.Drawing.Point(4, 25);
            this.tabPageKategori.Name = "tabPageKategori";
            this.tabPageKategori.Size = new System.Drawing.Size(952, 571);
            this.tabPageKategori.TabIndex = 1;
            this.tabPageKategori.Text = "Kategori";
            // 
            // ucKategori
            // 
            this.ucKategori.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ucKategori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucKategori.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ucKategori.Location = new System.Drawing.Point(0, 0);
            this.ucKategori.Name = "ucKategori";
            this.ucKategori.Size = new System.Drawing.Size(952, 571);
            this.ucKategori.TabIndex = 0;
            // 
            // UcMasterProduk
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tabControlMaster);
            this.Controls.Add(this.panelCabang);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcMasterProduk";
            this.Size = new System.Drawing.Size(960, 640);
            this.panelCabang.ResumeLayout(false);
            this.panelCabang.PerformLayout();
            this.tabControlMaster.ResumeLayout(false);
            this.tabPageProduk.ResumeLayout(false);
            this.panelGridProduk.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProduk)).EndInit();
            this.panelFilterProduk.ResumeLayout(false);
            this.panelFilterProduk.PerformLayout();
            this.panelDetailProduk.ResumeLayout(false);
            this.tableLayoutDetailProduk.ResumeLayout(false);
            this.panelFieldKode.ResumeLayout(false);
            this.panelFieldKode.PerformLayout();
            this.panelFieldTipe.ResumeLayout(false);
            this.panelFieldTipe.PerformLayout();
            this.panelFieldNama.ResumeLayout(false);
            this.panelFieldNama.PerformLayout();
            this.panelFieldHarga.ResumeLayout(false);
            this.panelFieldHarga.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHarga)).EndInit();
            this.panelFieldKategori.ResumeLayout(false);
            this.panelFieldKategori.PerformLayout();
            this.panelFieldHpp.ResumeLayout(false);
            this.panelFieldHpp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHpp)).EndInit();
            this.panelFieldAktif.ResumeLayout(false);
            this.panelFieldAktif.PerformLayout();
            this.panelFieldStok.ResumeLayout(false);
            this.panelFieldStok.PerformLayout();
            this.panelTombolProduk.ResumeLayout(false);
            this.tabPageKategori.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
