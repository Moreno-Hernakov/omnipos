namespace OmniPos.Controls
{
    partial class UcPengaturanPengguna
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelIsi;
        private System.Windows.Forms.TabControl tabUtama;
        private System.Windows.Forms.TabPage tabCabang;
        private System.Windows.Forms.TabPage tabPengguna;

        private System.Windows.Forms.Label labelInfoCabang;
        private System.Windows.Forms.DataGridView gridCabang;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomNamaCabang;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomAlamatCabang;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomTeleponCabang;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomPusat;
        private System.Windows.Forms.GroupBox groupDetailCabang;
        private System.Windows.Forms.Label labelNamaCabang;
        private System.Windows.Forms.TextBox textBoxNamaCabang;
        private System.Windows.Forms.Label labelAlamatCabang;
        private System.Windows.Forms.TextBox textBoxAlamatCabang;
        private System.Windows.Forms.Label labelTeleponCabang;
        private System.Windows.Forms.TextBox textBoxTeleponCabang;
        private System.Windows.Forms.CheckBox checkBoxPusat;
        private System.Windows.Forms.Button buttonBaruCabang;
        private System.Windows.Forms.Button buttonSimpanCabang;
        private System.Windows.Forms.Label labelPesanCabang;

        private System.Windows.Forms.Label labelInfoPengguna;
        private System.Windows.Forms.DataGridView gridPengguna;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomUsername;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomNamaLengkap;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomPeran;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomCabangPengguna;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomAktif;
        private System.Windows.Forms.GroupBox groupDetailPengguna;
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.Label labelNamaLengkap;
        private System.Windows.Forms.TextBox textBoxNamaLengkap;
        private System.Windows.Forms.Label labelPeran;
        private System.Windows.Forms.ComboBox comboPeran;
        private System.Windows.Forms.Label labelCabangPengguna;
        private System.Windows.Forms.ComboBox comboCabangPengguna;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.TextBox textBoxPassword;
        private System.Windows.Forms.Label labelKonfirmasi;
        private System.Windows.Forms.TextBox textBoxKonfirmasi;
        private System.Windows.Forms.CheckBox checkBoxAktif;
        private System.Windows.Forms.Label labelBantuanPassword;
        private System.Windows.Forms.Button buttonBaruPengguna;
        private System.Windows.Forms.Button buttonSimpanPengguna;
        private System.Windows.Forms.Button buttonNonaktifkan;
        private System.Windows.Forms.Label labelPesanPengguna;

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
            this.panelIsi = new System.Windows.Forms.Panel();
            this.tabUtama = new System.Windows.Forms.TabControl();
            this.tabCabang = new System.Windows.Forms.TabPage();
            this.labelPesanCabang = new System.Windows.Forms.Label();
            this.groupDetailCabang = new System.Windows.Forms.GroupBox();
            this.buttonSimpanCabang = new System.Windows.Forms.Button();
            this.buttonBaruCabang = new System.Windows.Forms.Button();
            this.checkBoxPusat = new System.Windows.Forms.CheckBox();
            this.labelTeleponCabang = new System.Windows.Forms.Label();
            this.textBoxTeleponCabang = new System.Windows.Forms.TextBox();
            this.textBoxAlamatCabang = new System.Windows.Forms.TextBox();
            this.labelAlamatCabang = new System.Windows.Forms.Label();
            this.textBoxNamaCabang = new System.Windows.Forms.TextBox();
            this.labelNamaCabang = new System.Windows.Forms.Label();
            this.gridCabang = new System.Windows.Forms.DataGridView();
            this.kolomNamaCabang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomAlamatCabang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomTeleponCabang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomPusat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelInfoCabang = new System.Windows.Forms.Label();
            this.tabPengguna = new System.Windows.Forms.TabPage();
            this.labelPesanPengguna = new System.Windows.Forms.Label();
            this.groupDetailPengguna = new System.Windows.Forms.GroupBox();
            this.labelBantuanPassword = new System.Windows.Forms.Label();
            this.checkBoxAktif = new System.Windows.Forms.CheckBox();
            this.buttonNonaktifkan = new System.Windows.Forms.Button();
            this.buttonSimpanPengguna = new System.Windows.Forms.Button();
            this.buttonBaruPengguna = new System.Windows.Forms.Button();
            this.textBoxKonfirmasi = new System.Windows.Forms.TextBox();
            this.labelKonfirmasi = new System.Windows.Forms.Label();
            this.textBoxPassword = new System.Windows.Forms.TextBox();
            this.labelPassword = new System.Windows.Forms.Label();
            this.comboCabangPengguna = new System.Windows.Forms.ComboBox();
            this.labelCabangPengguna = new System.Windows.Forms.Label();
            this.comboPeran = new System.Windows.Forms.ComboBox();
            this.labelPeran = new System.Windows.Forms.Label();
            this.textBoxNamaLengkap = new System.Windows.Forms.TextBox();
            this.labelNamaLengkap = new System.Windows.Forms.Label();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.labelUsername = new System.Windows.Forms.Label();
            this.gridPengguna = new System.Windows.Forms.DataGridView();
            this.kolomUsername = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomNamaLengkap = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomPeran = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomCabangPengguna = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomAktif = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelInfoPengguna = new System.Windows.Forms.Label();
            this.panelIsi.SuspendLayout();
            this.tabUtama.SuspendLayout();
            this.tabCabang.SuspendLayout();
            this.groupDetailCabang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCabang)).BeginInit();
            this.tabPengguna.SuspendLayout();
            this.groupDetailPengguna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPengguna)).BeginInit();
            this.SuspendLayout();
            // 
            // panelIsi
            // 
            this.panelIsi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelIsi.Controls.Add(this.tabUtama);
            this.panelIsi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelIsi.Location = new System.Drawing.Point(0, 0);
            this.panelIsi.Name = "panelIsi";
            this.panelIsi.Padding = new System.Windows.Forms.Padding(20);
            this.panelIsi.Size = new System.Drawing.Size(960, 640);
            this.panelIsi.TabIndex = 0;
            // 
            // tabUtama
            // 
            this.tabUtama.Controls.Add(this.tabCabang);
            this.tabUtama.Controls.Add(this.tabPengguna);
            this.tabUtama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabUtama.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabUtama.Location = new System.Drawing.Point(20, 20);
            this.tabUtama.Name = "tabUtama";
            this.tabUtama.SelectedIndex = 0;
            this.tabUtama.Size = new System.Drawing.Size(920, 600);
            this.tabUtama.TabIndex = 0;
            // 
            // tabCabang
            // 
            this.tabCabang.BackColor = System.Drawing.Color.White;
            this.tabCabang.Controls.Add(this.labelPesanCabang);
            this.tabCabang.Controls.Add(this.groupDetailCabang);
            this.tabCabang.Controls.Add(this.gridCabang);
            this.tabCabang.Controls.Add(this.labelInfoCabang);
            this.tabCabang.Location = new System.Drawing.Point(4, 24);
            this.tabCabang.Name = "tabCabang";
            this.tabCabang.Padding = new System.Windows.Forms.Padding(12);
            this.tabCabang.Size = new System.Drawing.Size(912, 572);
            this.tabCabang.TabIndex = 0;
            this.tabCabang.Text = "Cabang";
            // 
            // labelPesanCabang
            // 
            this.labelPesanCabang.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelPesanCabang.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelPesanCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.labelPesanCabang.Location = new System.Drawing.Point(12, 518);
            this.labelPesanCabang.Name = "labelPesanCabang";
            this.labelPesanCabang.Size = new System.Drawing.Size(888, 42);
            this.labelPesanCabang.TabIndex = 3;
            // 
            // groupDetailCabang
            // 
            this.groupDetailCabang.Controls.Add(this.buttonSimpanCabang);
            this.groupDetailCabang.Controls.Add(this.buttonBaruCabang);
            this.groupDetailCabang.Controls.Add(this.checkBoxPusat);
            this.groupDetailCabang.Controls.Add(this.labelTeleponCabang);
            this.groupDetailCabang.Controls.Add(this.textBoxTeleponCabang);
            this.groupDetailCabang.Controls.Add(this.textBoxAlamatCabang);
            this.groupDetailCabang.Controls.Add(this.labelAlamatCabang);
            this.groupDetailCabang.Controls.Add(this.textBoxNamaCabang);
            this.groupDetailCabang.Controls.Add(this.labelNamaCabang);
            this.groupDetailCabang.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupDetailCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupDetailCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.groupDetailCabang.Location = new System.Drawing.Point(12, 264);
            this.groupDetailCabang.Name = "groupDetailCabang";
            this.groupDetailCabang.Size = new System.Drawing.Size(888, 242);
            this.groupDetailCabang.TabIndex = 2;
            this.groupDetailCabang.TabStop = false;
            this.groupDetailCabang.Text = "Detail cabang";
            // 
            // buttonSimpanCabang
            // 
            this.buttonSimpanCabang.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonSimpanCabang.FlatAppearance.BorderSize = 0;
            this.buttonSimpanCabang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimpanCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSimpanCabang.ForeColor = System.Drawing.Color.White;
            this.buttonSimpanCabang.Location = new System.Drawing.Point(146, 190);
            this.buttonSimpanCabang.Name = "buttonSimpanCabang";
            this.buttonSimpanCabang.Size = new System.Drawing.Size(120, 36);
            this.buttonSimpanCabang.TabIndex = 8;
            this.buttonSimpanCabang.Text = "Simpan";
            this.buttonSimpanCabang.UseVisualStyleBackColor = false;
            this.buttonSimpanCabang.Click += new System.EventHandler(this.buttonSimpanCabang_Click);
            // 
            // buttonBaruCabang
            // 
            this.buttonBaruCabang.BackColor = System.Drawing.Color.White;
            this.buttonBaruCabang.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.buttonBaruCabang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBaruCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonBaruCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonBaruCabang.Location = new System.Drawing.Point(20, 190);
            this.buttonBaruCabang.Name = "buttonBaruCabang";
            this.buttonBaruCabang.Size = new System.Drawing.Size(112, 36);
            this.buttonBaruCabang.TabIndex = 7;
            this.buttonBaruCabang.Text = "Baru";
            this.buttonBaruCabang.UseVisualStyleBackColor = false;
            this.buttonBaruCabang.Click += new System.EventHandler(this.buttonBaruCabang_Click);
            // 
            // checkBoxPusat
            // 
            this.checkBoxPusat.AutoSize = true;
            this.checkBoxPusat.Enabled = false;
            this.checkBoxPusat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxPusat.Location = new System.Drawing.Point(146, 154);
            this.checkBoxPusat.Name = "checkBoxPusat";
            this.checkBoxPusat.Size = new System.Drawing.Size(210, 19);
            this.checkBoxPusat.TabIndex = 6;
            this.checkBoxPusat.Text = "Cabang pusat (status tidak diubah di sini)";
            this.checkBoxPusat.UseVisualStyleBackColor = true;
            // 
            // labelTeleponCabang
            // 
            this.labelTeleponCabang.AutoSize = true;
            this.labelTeleponCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelTeleponCabang.Location = new System.Drawing.Point(24, 120);
            this.labelTeleponCabang.Name = "labelTeleponCabang";
            this.labelTeleponCabang.Size = new System.Drawing.Size(57, 15);
            this.labelTeleponCabang.TabIndex = 4;
            this.labelTeleponCabang.Text = "Telepon *";
            // 
            // textBoxTeleponCabang
            // 
            this.textBoxTeleponCabang.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxTeleponCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxTeleponCabang.Location = new System.Drawing.Point(146, 117);
            this.textBoxTeleponCabang.Name = "textBoxTeleponCabang";
            this.textBoxTeleponCabang.Size = new System.Drawing.Size(280, 23);
            this.textBoxTeleponCabang.TabIndex = 5;
            // 
            // textBoxAlamatCabang
            // 
            this.textBoxAlamatCabang.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxAlamatCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxAlamatCabang.Location = new System.Drawing.Point(146, 62);
            this.textBoxAlamatCabang.Multiline = true;
            this.textBoxAlamatCabang.Name = "textBoxAlamatCabang";
            this.textBoxAlamatCabang.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxAlamatCabang.Size = new System.Drawing.Size(560, 44);
            this.textBoxAlamatCabang.TabIndex = 3;
            // 
            // labelAlamatCabang
            // 
            this.labelAlamatCabang.AutoSize = true;
            this.labelAlamatCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelAlamatCabang.Location = new System.Drawing.Point(24, 65);
            this.labelAlamatCabang.Name = "labelAlamatCabang";
            this.labelAlamatCabang.Size = new System.Drawing.Size(54, 15);
            this.labelAlamatCabang.TabIndex = 2;
            this.labelAlamatCabang.Text = "Alamat *";
            // 
            // textBoxNamaCabang
            // 
            this.textBoxNamaCabang.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNamaCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxNamaCabang.Location = new System.Drawing.Point(146, 28);
            this.textBoxNamaCabang.Name = "textBoxNamaCabang";
            this.textBoxNamaCabang.Size = new System.Drawing.Size(420, 23);
            this.textBoxNamaCabang.TabIndex = 1;
            // 
            // labelNamaCabang
            // 
            this.labelNamaCabang.AutoSize = true;
            this.labelNamaCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNamaCabang.Location = new System.Drawing.Point(24, 31);
            this.labelNamaCabang.Name = "labelNamaCabang";
            this.labelNamaCabang.Size = new System.Drawing.Size(85, 15);
            this.labelNamaCabang.TabIndex = 0;
            this.labelNamaCabang.Text = "Nama cabang *";
            // 
            // gridCabang
            // 
            this.gridCabang.AllowUserToAddRows = false;
            this.gridCabang.AllowUserToDeleteRows = false;
            this.gridCabang.AllowUserToResizeRows = false;
            this.gridCabang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridCabang.BackgroundColor = System.Drawing.Color.White;
            this.gridCabang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridCabang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridCabang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.kolomNamaCabang,
            this.kolomAlamatCabang,
            this.kolomTeleponCabang,
            this.kolomPusat});
            this.gridCabang.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridCabang.Location = new System.Drawing.Point(12, 52);
            this.gridCabang.MultiSelect = false;
            this.gridCabang.Name = "gridCabang";
            this.gridCabang.ReadOnly = true;
            this.gridCabang.RowHeadersVisible = false;
            this.gridCabang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridCabang.Size = new System.Drawing.Size(888, 212);
            this.gridCabang.TabIndex = 1;
            this.gridCabang.SelectionChanged += new System.EventHandler(this.gridCabang_SelectionChanged);
            // 
            // kolomNamaCabang
            // 
            this.kolomNamaCabang.FillWeight = 30F;
            this.kolomNamaCabang.HeaderText = "Cabang";
            this.kolomNamaCabang.Name = "kolomNamaCabang";
            this.kolomNamaCabang.ReadOnly = true;
            // 
            // kolomAlamatCabang
            // 
            this.kolomAlamatCabang.FillWeight = 45F;
            this.kolomAlamatCabang.HeaderText = "Alamat";
            this.kolomAlamatCabang.Name = "kolomAlamatCabang";
            this.kolomAlamatCabang.ReadOnly = true;
            // 
            // kolomTeleponCabang
            // 
            this.kolomTeleponCabang.FillWeight = 17F;
            this.kolomTeleponCabang.HeaderText = "Telepon";
            this.kolomTeleponCabang.Name = "kolomTeleponCabang";
            this.kolomTeleponCabang.ReadOnly = true;
            // 
            // kolomPusat
            // 
            this.kolomPusat.FillWeight = 8F;
            this.kolomPusat.HeaderText = "Pusat";
            this.kolomPusat.Name = "kolomPusat";
            this.kolomPusat.ReadOnly = true;
            // 
            // labelInfoCabang
            // 
            this.labelInfoCabang.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelInfoCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelInfoCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelInfoCabang.Location = new System.Drawing.Point(12, 12);
            this.labelInfoCabang.Name = "labelInfoCabang";
            this.labelInfoCabang.Padding = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.labelInfoCabang.Size = new System.Drawing.Size(888, 40);
            this.labelInfoCabang.TabIndex = 0;
            this.labelInfoCabang.Text = "Cabang pusat tidak bisa dihapus atau diganti statusnya dari sini. Cabang tidak memiliki status nonaktif.";
            // 
            // tabPengguna
            // 
            this.tabPengguna.BackColor = System.Drawing.Color.White;
            this.tabPengguna.Controls.Add(this.labelPesanPengguna);
            this.tabPengguna.Controls.Add(this.groupDetailPengguna);
            this.tabPengguna.Controls.Add(this.gridPengguna);
            this.tabPengguna.Controls.Add(this.labelInfoPengguna);
            this.tabPengguna.Location = new System.Drawing.Point(4, 24);
            this.tabPengguna.Name = "tabPengguna";
            this.tabPengguna.Padding = new System.Windows.Forms.Padding(12);
            this.tabPengguna.Size = new System.Drawing.Size(912, 572);
            this.tabPengguna.TabIndex = 1;
            this.tabPengguna.Text = "Pengguna";
            // 
            // labelPesanPengguna
            // 
            this.labelPesanPengguna.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelPesanPengguna.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelPesanPengguna.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.labelPesanPengguna.Location = new System.Drawing.Point(12, 518);
            this.labelPesanPengguna.Name = "labelPesanPengguna";
            this.labelPesanPengguna.Size = new System.Drawing.Size(888, 42);
            this.labelPesanPengguna.TabIndex = 3;
            // 
            // groupDetailPengguna
            // 
            this.groupDetailPengguna.Controls.Add(this.labelBantuanPassword);
            this.groupDetailPengguna.Controls.Add(this.checkBoxAktif);
            this.groupDetailPengguna.Controls.Add(this.buttonNonaktifkan);
            this.groupDetailPengguna.Controls.Add(this.buttonSimpanPengguna);
            this.groupDetailPengguna.Controls.Add(this.buttonBaruPengguna);
            this.groupDetailPengguna.Controls.Add(this.textBoxKonfirmasi);
            this.groupDetailPengguna.Controls.Add(this.labelKonfirmasi);
            this.groupDetailPengguna.Controls.Add(this.textBoxPassword);
            this.groupDetailPengguna.Controls.Add(this.labelPassword);
            this.groupDetailPengguna.Controls.Add(this.comboCabangPengguna);
            this.groupDetailPengguna.Controls.Add(this.labelCabangPengguna);
            this.groupDetailPengguna.Controls.Add(this.comboPeran);
            this.groupDetailPengguna.Controls.Add(this.labelPeran);
            this.groupDetailPengguna.Controls.Add(this.textBoxNamaLengkap);
            this.groupDetailPengguna.Controls.Add(this.labelNamaLengkap);
            this.groupDetailPengguna.Controls.Add(this.textBoxUsername);
            this.groupDetailPengguna.Controls.Add(this.labelUsername);
            this.groupDetailPengguna.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupDetailPengguna.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupDetailPengguna.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.groupDetailPengguna.Location = new System.Drawing.Point(12, 268);
            this.groupDetailPengguna.Name = "groupDetailPengguna";
            this.groupDetailPengguna.Size = new System.Drawing.Size(888, 246);
            this.groupDetailPengguna.TabIndex = 2;
            this.groupDetailPengguna.TabStop = false;
            this.groupDetailPengguna.Text = "Detail pengguna";
            // 
            // labelBantuanPassword
            // 
            this.labelBantuanPassword.AutoSize = true;
            this.labelBantuanPassword.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.labelBantuanPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelBantuanPassword.Location = new System.Drawing.Point(440, 94);
            this.labelBantuanPassword.Name = "labelBantuanPassword";
            this.labelBantuanPassword.Size = new System.Drawing.Size(206, 28);
            this.labelBantuanPassword.TabIndex = 16;
            this.labelBantuanPassword.Text = "Kosong saat edit berarti password lama\r\ntidak diubah. Minimal 6 karakter.";
            // 
            // checkBoxAktif
            // 
            this.checkBoxAktif.AutoSize = true;
            this.checkBoxAktif.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxAktif.Location = new System.Drawing.Point(443, 135);
            this.checkBoxAktif.Name = "checkBoxAktif";
            this.checkBoxAktif.Size = new System.Drawing.Size(54, 19);
            this.checkBoxAktif.TabIndex = 11;
            this.checkBoxAktif.Text = "Aktif";
            this.checkBoxAktif.UseVisualStyleBackColor = true;
            // 
            // buttonNonaktifkan
            // 
            this.buttonNonaktifkan.BackColor = System.Drawing.Color.White;
            this.buttonNonaktifkan.Enabled = false;
            this.buttonNonaktifkan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.buttonNonaktifkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonNonaktifkan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonNonaktifkan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.buttonNonaktifkan.Location = new System.Drawing.Point(280, 190);
            this.buttonNonaktifkan.Name = "buttonNonaktifkan";
            this.buttonNonaktifkan.Size = new System.Drawing.Size(120, 36);
            this.buttonNonaktifkan.TabIndex = 13;
            this.buttonNonaktifkan.Text = "Nonaktifkan";
            this.buttonNonaktifkan.UseVisualStyleBackColor = false;
            this.buttonNonaktifkan.Click += new System.EventHandler(this.buttonNonaktifkan_Click);
            // 
            // buttonSimpanPengguna
            // 
            this.buttonSimpanPengguna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonSimpanPengguna.FlatAppearance.BorderSize = 0;
            this.buttonSimpanPengguna.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimpanPengguna.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSimpanPengguna.ForeColor = System.Drawing.Color.White;
            this.buttonSimpanPengguna.Location = new System.Drawing.Point(150, 190);
            this.buttonSimpanPengguna.Name = "buttonSimpanPengguna";
            this.buttonSimpanPengguna.Size = new System.Drawing.Size(120, 36);
            this.buttonSimpanPengguna.TabIndex = 12;
            this.buttonSimpanPengguna.Text = "Simpan";
            this.buttonSimpanPengguna.UseVisualStyleBackColor = false;
            this.buttonSimpanPengguna.Click += new System.EventHandler(this.buttonSimpanPengguna_Click);
            // 
            // buttonBaruPengguna
            // 
            this.buttonBaruPengguna.BackColor = System.Drawing.Color.White;
            this.buttonBaruPengguna.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.buttonBaruPengguna.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBaruPengguna.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonBaruPengguna.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonBaruPengguna.Location = new System.Drawing.Point(20, 190);
            this.buttonBaruPengguna.Name = "buttonBaruPengguna";
            this.buttonBaruPengguna.Size = new System.Drawing.Size(112, 36);
            this.buttonBaruPengguna.TabIndex = 14;
            this.buttonBaruPengguna.Text = "Baru";
            this.buttonBaruPengguna.UseVisualStyleBackColor = false;
            this.buttonBaruPengguna.Click += new System.EventHandler(this.buttonBaruPengguna_Click);
            // 
            // textBoxKonfirmasi
            // 
            this.textBoxKonfirmasi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxKonfirmasi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxKonfirmasi.Location = new System.Drawing.Point(600, 128);
            this.textBoxKonfirmasi.Name = "textBoxKonfirmasi";
            this.textBoxKonfirmasi.Size = new System.Drawing.Size(240, 23);
            this.textBoxKonfirmasi.TabIndex = 10;
            this.textBoxKonfirmasi.UseSystemPasswordChar = true;
            // 
            // labelKonfirmasi
            // 
            this.labelKonfirmasi.AutoSize = true;
            this.labelKonfirmasi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelKonfirmasi.Location = new System.Drawing.Point(440, 131);
            this.labelKonfirmasi.Name = "labelKonfirmasi";
            this.labelKonfirmasi.Size = new System.Drawing.Size(118, 15);
            this.labelKonfirmasi.TabIndex = 9;
            this.labelKonfirmasi.Text = "Konfirmasi password";
            // 
            // textBoxPassword
            // 
            this.textBoxPassword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxPassword.Location = new System.Drawing.Point(600, 62);
            this.textBoxPassword.Name = "textBoxPassword";
            this.textBoxPassword.Size = new System.Drawing.Size(240, 23);
            this.textBoxPassword.TabIndex = 8;
            this.textBoxPassword.UseSystemPasswordChar = true;
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPassword.Location = new System.Drawing.Point(440, 65);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(57, 15);
            this.labelPassword.TabIndex = 7;
            this.labelPassword.Text = "Password";
            // 
            // comboCabangPengguna
            // 
            this.comboCabangPengguna.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCabangPengguna.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboCabangPengguna.FormattingEnabled = true;
            this.comboCabangPengguna.Location = new System.Drawing.Point(146, 128);
            this.comboCabangPengguna.Name = "comboCabangPengguna";
            this.comboCabangPengguna.Size = new System.Drawing.Size(260, 23);
            this.comboCabangPengguna.TabIndex = 6;
            // 
            // labelCabangPengguna
            // 
            this.labelCabangPengguna.AutoSize = true;
            this.labelCabangPengguna.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCabangPengguna.Location = new System.Drawing.Point(24, 131);
            this.labelCabangPengguna.Name = "labelCabangPengguna";
            this.labelCabangPengguna.Size = new System.Drawing.Size(52, 15);
            this.labelCabangPengguna.TabIndex = 5;
            this.labelCabangPengguna.Text = "Cabang *";
            // 
            // comboPeran
            // 
            this.comboPeran.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPeran.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboPeran.FormattingEnabled = true;
            this.comboPeran.Items.AddRange(new object[] {
            "super_admin",
            "branch_manager",
            "cashier"});
            this.comboPeran.Location = new System.Drawing.Point(146, 95);
            this.comboPeran.Name = "comboPeran";
            this.comboPeran.Size = new System.Drawing.Size(260, 23);
            this.comboPeran.TabIndex = 4;
            // 
            // labelPeran
            // 
            this.labelPeran.AutoSize = true;
            this.labelPeran.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPeran.Location = new System.Drawing.Point(24, 98);
            this.labelPeran.Name = "labelPeran";
            this.labelPeran.Size = new System.Drawing.Size(42, 15);
            this.labelPeran.TabIndex = 3;
            this.labelPeran.Text = "Peran *";
            // 
            // textBoxNamaLengkap
            // 
            this.textBoxNamaLengkap.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNamaLengkap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxNamaLengkap.Location = new System.Drawing.Point(146, 62);
            this.textBoxNamaLengkap.Name = "textBoxNamaLengkap";
            this.textBoxNamaLengkap.Size = new System.Drawing.Size(260, 23);
            this.textBoxNamaLengkap.TabIndex = 2;
            // 
            // labelNamaLengkap
            // 
            this.labelNamaLengkap.AutoSize = true;
            this.labelNamaLengkap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNamaLengkap.Location = new System.Drawing.Point(24, 65);
            this.labelNamaLengkap.Name = "labelNamaLengkap";
            this.labelNamaLengkap.Size = new System.Drawing.Size(88, 15);
            this.labelNamaLengkap.TabIndex = 1;
            this.labelNamaLengkap.Text = "Nama lengkap *";
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxUsername.CharacterCasing = System.Windows.Forms.CharacterCasing.Lower;
            this.textBoxUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxUsername.Location = new System.Drawing.Point(146, 29);
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(260, 23);
            this.textBoxUsername.TabIndex = 0;
            // 
            // labelUsername
            // 
            this.labelUsername.AutoSize = true;
            this.labelUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelUsername.Location = new System.Drawing.Point(24, 32);
            this.labelUsername.Name = "labelUsername";
            this.labelUsername.Size = new System.Drawing.Size(70, 15);
            this.labelUsername.TabIndex = 0;
            this.labelUsername.Text = "Username *";
            // 
            // gridPengguna
            // 
            this.gridPengguna.AllowUserToAddRows = false;
            this.gridPengguna.AllowUserToDeleteRows = false;
            this.gridPengguna.AllowUserToResizeRows = false;
            this.gridPengguna.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridPengguna.BackgroundColor = System.Drawing.Color.White;
            this.gridPengguna.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.gridPengguna.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridPengguna.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.kolomUsername,
            this.kolomNamaLengkap,
            this.kolomPeran,
            this.kolomCabangPengguna,
            this.kolomAktif});
            this.gridPengguna.Dock = System.Windows.Forms.DockStyle.Top;
            this.gridPengguna.Location = new System.Drawing.Point(12, 52);
            this.gridPengguna.MultiSelect = false;
            this.gridPengguna.Name = "gridPengguna";
            this.gridPengguna.ReadOnly = true;
            this.gridPengguna.RowHeadersVisible = false;
            this.gridPengguna.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridPengguna.Size = new System.Drawing.Size(888, 216);
            this.gridPengguna.TabIndex = 1;
            this.gridPengguna.SelectionChanged += new System.EventHandler(this.gridPengguna_SelectionChanged);
            // 
            // kolomUsername
            // 
            this.kolomUsername.FillWeight = 20F;
            this.kolomUsername.HeaderText = "Username";
            this.kolomUsername.Name = "kolomUsername";
            this.kolomUsername.ReadOnly = true;
            // 
            // kolomNamaLengkap
            // 
            this.kolomNamaLengkap.FillWeight = 30F;
            this.kolomNamaLengkap.HeaderText = "Nama lengkap";
            this.kolomNamaLengkap.Name = "kolomNamaLengkap";
            this.kolomNamaLengkap.ReadOnly = true;
            // 
            // kolomPeran
            // 
            this.kolomPeran.FillWeight = 20F;
            this.kolomPeran.HeaderText = "Peran";
            this.kolomPeran.Name = "kolomPeran";
            this.kolomPeran.ReadOnly = true;
            // 
            // kolomCabangPengguna
            // 
            this.kolomCabangPengguna.FillWeight = 22F;
            this.kolomCabangPengguna.HeaderText = "Cabang";
            this.kolomCabangPengguna.Name = "kolomCabangPengguna";
            this.kolomCabangPengguna.ReadOnly = true;
            // 
            // kolomAktif
            // 
            this.kolomAktif.FillWeight = 8F;
            this.kolomAktif.HeaderText = "Aktif";
            this.kolomAktif.Name = "kolomAktif";
            this.kolomAktif.ReadOnly = true;
            // 
            // labelInfoPengguna
            // 
            this.labelInfoPengguna.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelInfoPengguna.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelInfoPengguna.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelInfoPengguna.Location = new System.Drawing.Point(12, 12);
            this.labelInfoPengguna.Name = "labelInfoPengguna";
            this.labelInfoPengguna.Padding = new System.Windows.Forms.Padding(0, 4, 0, 8);
            this.labelInfoPengguna.Size = new System.Drawing.Size(888, 40);
            this.labelInfoPengguna.TabIndex = 0;
            this.labelInfoPengguna.Text = "Username hanya bisa diisi saat membuat pengguna. Tidak ada hapus: nonaktifkan akun agar riwayat transaksi tetap utuh.";
            // 
            // UcPengaturanPengguna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.panelIsi);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcPengaturanPengguna";
            this.Size = new System.Drawing.Size(960, 640);
            this.panelIsi.ResumeLayout(false);
            this.tabUtama.ResumeLayout(false);
            this.tabCabang.ResumeLayout(false);
            this.groupDetailCabang.ResumeLayout(false);
            this.groupDetailCabang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridCabang)).EndInit();
            this.tabPengguna.ResumeLayout(false);
            this.groupDetailPengguna.ResumeLayout(false);
            this.groupDetailPengguna.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridPengguna)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
