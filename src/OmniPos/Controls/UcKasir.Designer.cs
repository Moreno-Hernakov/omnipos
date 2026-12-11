namespace OmniPos.Controls
{
    partial class UcKasir
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelInfoAtas;
        private System.Windows.Forms.Label labelKasir;
        private System.Windows.Forms.Label labelCabang;
        private System.Windows.Forms.ComboBox comboBoxCabang;
        private System.Windows.Forms.Label labelStatusShift;
        private System.Windows.Forms.Panel panelBannerHold;
        private System.Windows.Forms.Label labelBannerHold;
        private System.Windows.Forms.Panel panelJarakAtas;
        private System.Windows.Forms.SplitContainer splitContainerKasir;
        private System.Windows.Forms.Panel panelKatalog;
        private System.Windows.Forms.Panel panelFilterKatalog;
        private System.Windows.Forms.Label labelCari;
        private System.Windows.Forms.TextBox textBoxCari;
        private System.Windows.Forms.Label labelKategori;
        private System.Windows.Forms.ComboBox comboBoxKategori;
        private System.Windows.Forms.Label labelKatalogKosong;
        private System.Windows.Forms.DataGridView dataGridViewKatalog;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKatKode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKatNama;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKatHarga;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKatStok;
        private System.Windows.Forms.Panel panelKatalogBawah;
        private System.Windows.Forms.Button buttonTambahKeranjang;
        private System.Windows.Forms.Label labelPetunjukKatalog;
        private System.Windows.Forms.Panel panelNota;
        private System.Windows.Forms.DataGridView dataGridViewKeranjang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemNama;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemHarga;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemSubtotal;
        private System.Windows.Forms.Panel panelNotaBawah;
        private System.Windows.Forms.Button buttonKurangQty;
        private System.Windows.Forms.Button buttonTambahQty;
        private System.Windows.Forms.Button buttonHapusItem;
        private System.Windows.Forms.Label labelPoinPelanggan;
        private System.Windows.Forms.Label labelPelanggan;
        private System.Windows.Forms.ComboBox comboBoxPelanggan;
        private System.Windows.Forms.Label labelMeja;
        private System.Windows.Forms.TextBox textBoxLabelMeja;
        private System.Windows.Forms.Label labelDiskon;
        private System.Windows.Forms.NumericUpDown numericUpDownDiskon;
        private System.Windows.Forms.Label labelPajak;
        private System.Windows.Forms.NumericUpDown numericUpDownPajak;
        private System.Windows.Forms.Panel panelGarisNota1;
        private System.Windows.Forms.Label labelTitleSubtotal;
        private System.Windows.Forms.Label labelNilaiSubtotal;
        private System.Windows.Forms.Label labelTitleDiskon;
        private System.Windows.Forms.Label labelNilaiDiskon;
        private System.Windows.Forms.Label labelTitlePajak;
        private System.Windows.Forms.Label labelNilaiPajak;
        private System.Windows.Forms.Label labelTitleTotal;
        private System.Windows.Forms.Label labelNilaiTotal;
        private System.Windows.Forms.Panel panelGarisNota2;
        private System.Windows.Forms.Label labelBayar;
        private System.Windows.Forms.RadioButton radioButtonTunai;
        private System.Windows.Forms.RadioButton radioButtonQris;
        private System.Windows.Forms.RadioButton radioButtonTransfer;
        private System.Windows.Forms.Label labelUangBayar;
        private System.Windows.Forms.NumericUpDown numericUpDownUangBayar;
        private System.Windows.Forms.Label labelJudulKembalian;
        private System.Windows.Forms.Label labelNilaiKembalian;
        private System.Windows.Forms.TableLayoutPanel tableLayoutTombol;
        private System.Windows.Forms.Button buttonSimpanTagihan;
        private System.Windows.Forms.Button buttonBayar;
        private System.Windows.Forms.Button buttonDaftarNota;
        private System.Windows.Forms.Button buttonBatalTransaksi;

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
            System.Windows.Forms.DataGridViewCellStyle headerKatStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellKatStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rightKatStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerCartStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellCartStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle rightCartStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelInfoAtas = new System.Windows.Forms.Panel();
            this.labelStatusShift = new System.Windows.Forms.Label();
            this.comboBoxCabang = new System.Windows.Forms.ComboBox();
            this.labelCabang = new System.Windows.Forms.Label();
            this.labelKasir = new System.Windows.Forms.Label();
            this.panelBannerHold = new System.Windows.Forms.Panel();
            this.labelBannerHold = new System.Windows.Forms.Label();
            this.panelJarakAtas = new System.Windows.Forms.Panel();
            this.splitContainerKasir = new System.Windows.Forms.SplitContainer();
            this.panelKatalog = new System.Windows.Forms.Panel();
            this.dataGridViewKatalog = new System.Windows.Forms.DataGridView();
            this.colKatKode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKatNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKatHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKatStok = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelKatalogKosong = new System.Windows.Forms.Label();
            this.panelKatalogBawah = new System.Windows.Forms.Panel();
            this.labelPetunjukKatalog = new System.Windows.Forms.Label();
            this.buttonTambahKeranjang = new System.Windows.Forms.Button();
            this.panelFilterKatalog = new System.Windows.Forms.Panel();
            this.comboBoxKategori = new System.Windows.Forms.ComboBox();
            this.labelKategori = new System.Windows.Forms.Label();
            this.textBoxCari = new System.Windows.Forms.TextBox();
            this.labelCari = new System.Windows.Forms.Label();
            this.panelNota = new System.Windows.Forms.Panel();
            this.dataGridViewKeranjang = new System.Windows.Forms.DataGridView();
            this.colItemNama = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemHarga = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colItemSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelNotaBawah = new System.Windows.Forms.Panel();
            this.tableLayoutTombol = new System.Windows.Forms.TableLayoutPanel();
            this.buttonBatalTransaksi = new System.Windows.Forms.Button();
            this.buttonDaftarNota = new System.Windows.Forms.Button();
            this.buttonBayar = new System.Windows.Forms.Button();
            this.buttonSimpanTagihan = new System.Windows.Forms.Button();
            this.labelNilaiKembalian = new System.Windows.Forms.Label();
            this.labelJudulKembalian = new System.Windows.Forms.Label();
            this.numericUpDownUangBayar = new System.Windows.Forms.NumericUpDown();
            this.labelUangBayar = new System.Windows.Forms.Label();
            this.radioButtonTransfer = new System.Windows.Forms.RadioButton();
            this.radioButtonQris = new System.Windows.Forms.RadioButton();
            this.radioButtonTunai = new System.Windows.Forms.RadioButton();
            this.labelBayar = new System.Windows.Forms.Label();
            this.panelGarisNota2 = new System.Windows.Forms.Panel();
            this.labelNilaiTotal = new System.Windows.Forms.Label();
            this.labelTitleTotal = new System.Windows.Forms.Label();
            this.labelNilaiPajak = new System.Windows.Forms.Label();
            this.labelTitlePajak = new System.Windows.Forms.Label();
            this.labelNilaiDiskon = new System.Windows.Forms.Label();
            this.labelTitleDiskon = new System.Windows.Forms.Label();
            this.labelNilaiSubtotal = new System.Windows.Forms.Label();
            this.labelTitleSubtotal = new System.Windows.Forms.Label();
            this.panelGarisNota1 = new System.Windows.Forms.Panel();
            this.numericUpDownPajak = new System.Windows.Forms.NumericUpDown();
            this.labelPajak = new System.Windows.Forms.Label();
            this.numericUpDownDiskon = new System.Windows.Forms.NumericUpDown();
            this.labelDiskon = new System.Windows.Forms.Label();
            this.textBoxLabelMeja = new System.Windows.Forms.TextBox();
            this.labelMeja = new System.Windows.Forms.Label();
            this.comboBoxPelanggan = new System.Windows.Forms.ComboBox();
            this.labelPelanggan = new System.Windows.Forms.Label();
            this.labelPoinPelanggan = new System.Windows.Forms.Label();
            this.buttonHapusItem = new System.Windows.Forms.Button();
            this.buttonTambahQty = new System.Windows.Forms.Button();
            this.buttonKurangQty = new System.Windows.Forms.Button();
            this.panelInfoAtas.SuspendLayout();
            this.panelBannerHold.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerKasir)).BeginInit();
            this.splitContainerKasir.Panel1.SuspendLayout();
            this.splitContainerKasir.Panel2.SuspendLayout();
            this.splitContainerKasir.SuspendLayout();
            this.panelKatalog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKatalog)).BeginInit();
            this.panelKatalogBawah.SuspendLayout();
            this.panelFilterKatalog.SuspendLayout();
            this.panelNota.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKeranjang)).BeginInit();
            this.panelNotaBawah.SuspendLayout();
            this.tableLayoutTombol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownUangBayar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPajak)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDiskon)).BeginInit();
            this.SuspendLayout();
            // 
            // panelInfoAtas
            // 
            this.panelInfoAtas.BackColor = System.Drawing.Color.White;
            this.panelInfoAtas.Controls.Add(this.labelStatusShift);
            this.panelInfoAtas.Controls.Add(this.comboBoxCabang);
            this.panelInfoAtas.Controls.Add(this.labelCabang);
            this.panelInfoAtas.Controls.Add(this.labelKasir);
            this.panelInfoAtas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelInfoAtas.Location = new System.Drawing.Point(0, 0);
            this.panelInfoAtas.Name = "panelInfoAtas";
            this.panelInfoAtas.Size = new System.Drawing.Size(960, 44);
            this.panelInfoAtas.TabIndex = 0;
            // 
            // labelKasir
            // 
            this.labelKasir.AutoEllipsis = true;
            this.labelKasir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelKasir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelKasir.Location = new System.Drawing.Point(14, 12);
            this.labelKasir.Name = "labelKasir";
            this.labelKasir.Size = new System.Drawing.Size(218, 20);
            this.labelKasir.TabIndex = 0;
            this.labelKasir.Text = "Kasir: -";
            // 
            // labelCabang
            // 
            this.labelCabang.AutoSize = true;
            this.labelCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelCabang.Location = new System.Drawing.Point(240, 13);
            this.labelCabang.Name = "labelCabang";
            this.labelCabang.Size = new System.Drawing.Size(55, 17);
            this.labelCabang.TabIndex = 1;
            this.labelCabang.Text = "Cabang:";
            // 
            // comboBoxCabang
            // 
            this.comboBoxCabang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCabang.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxCabang.FormattingEnabled = true;
            this.comboBoxCabang.Location = new System.Drawing.Point(300, 10);
            this.comboBoxCabang.Name = "comboBoxCabang";
            this.comboBoxCabang.Size = new System.Drawing.Size(176, 23);
            this.comboBoxCabang.TabIndex = 2;
            this.comboBoxCabang.SelectedIndexChanged += new System.EventHandler(this.comboBoxCabang_SelectedIndexChanged);
            // 
            // labelStatusShift
            // 
            this.labelStatusShift.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelStatusShift.AutoEllipsis = true;
            this.labelStatusShift.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelStatusShift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.labelStatusShift.Location = new System.Drawing.Point(680, 12);
            this.labelStatusShift.Name = "labelStatusShift";
            this.labelStatusShift.Size = new System.Drawing.Size(266, 20);
            this.labelStatusShift.TabIndex = 3;
            this.labelStatusShift.Text = "Shift: -";
            this.labelStatusShift.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelBannerHold
            // 
            this.panelBannerHold.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(247)))), ((int)(((byte)(237)))));
            this.panelBannerHold.Controls.Add(this.labelBannerHold);
            this.panelBannerHold.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelBannerHold.Location = new System.Drawing.Point(0, 44);
            this.panelBannerHold.Name = "panelBannerHold";
            this.panelBannerHold.Size = new System.Drawing.Size(960, 34);
            this.panelBannerHold.TabIndex = 1;
            this.panelBannerHold.Visible = false;
            // 
            // labelBannerHold
            // 
            this.labelBannerHold.AutoEllipsis = true;
            this.labelBannerHold.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelBannerHold.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelBannerHold.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this.labelBannerHold.Location = new System.Drawing.Point(0, 0);
            this.labelBannerHold.Name = "labelBannerHold";
            this.labelBannerHold.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.labelBannerHold.Size = new System.Drawing.Size(960, 34);
            this.labelBannerHold.TabIndex = 0;
            this.labelBannerHold.Text = "Mode pelunasan nota hold";
            this.labelBannerHold.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelJarakAtas
            // 
            this.panelJarakAtas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelJarakAtas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelJarakAtas.Location = new System.Drawing.Point(0, 78);
            this.panelJarakAtas.Name = "panelJarakAtas";
            this.panelJarakAtas.Size = new System.Drawing.Size(960, 12);
            this.panelJarakAtas.TabIndex = 2;
            // 
            // splitContainerKasir
            // 
            this.splitContainerKasir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.splitContainerKasir.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerKasir.Location = new System.Drawing.Point(0, 90);
            this.splitContainerKasir.Name = "splitContainerKasir";
            // 
            // splitContainerKasir.Panel1
            // 
            this.splitContainerKasir.Panel1.Controls.Add(this.panelKatalog);
            this.splitContainerKasir.Panel1MinSize = 310;
            // 
            // splitContainerKasir.Panel2
            // 
            this.splitContainerKasir.Panel2.Controls.Add(this.panelNota);
            this.splitContainerKasir.Panel2MinSize = 370;
            this.splitContainerKasir.Size = new System.Drawing.Size(960, 550);
            this.splitContainerKasir.SplitterDistance = 436;
            this.splitContainerKasir.SplitterWidth = 12;
            this.splitContainerKasir.TabIndex = 3;
            // 
            // panelKatalog
            // 
            this.panelKatalog.BackColor = System.Drawing.Color.White;
            this.panelKatalog.Controls.Add(this.dataGridViewKatalog);
            this.panelKatalog.Controls.Add(this.labelKatalogKosong);
            this.panelKatalog.Controls.Add(this.panelKatalogBawah);
            this.panelKatalog.Controls.Add(this.panelFilterKatalog);
            this.panelKatalog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKatalog.Location = new System.Drawing.Point(0, 0);
            this.panelKatalog.Name = "panelKatalog";
            this.panelKatalog.Padding = new System.Windows.Forms.Padding(14);
            this.panelKatalog.Size = new System.Drawing.Size(436, 550);
            this.panelKatalog.TabIndex = 0;
            // 
            // panelFilterKatalog
            // 
            this.panelFilterKatalog.Controls.Add(this.comboBoxKategori);
            this.panelFilterKatalog.Controls.Add(this.labelKategori);
            this.panelFilterKatalog.Controls.Add(this.textBoxCari);
            this.panelFilterKatalog.Controls.Add(this.labelCari);
            this.panelFilterKatalog.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilterKatalog.Location = new System.Drawing.Point(14, 14);
            this.panelFilterKatalog.Name = "panelFilterKatalog";
            this.panelFilterKatalog.Size = new System.Drawing.Size(408, 66);
            this.panelFilterKatalog.TabIndex = 0;
            // 
            // labelCari
            // 
            this.labelCari.AutoSize = true;
            this.labelCari.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelCari.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelCari.Location = new System.Drawing.Point(0, 6);
            this.labelCari.Name = "labelCari";
            this.labelCari.Size = new System.Drawing.Size(30, 17);
            this.labelCari.TabIndex = 0;
            this.labelCari.Text = "Cari";
            // 
            // textBoxCari
            // 
            this.textBoxCari.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxCari.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxCari.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBoxCari.Location = new System.Drawing.Point(70, 3);
            this.textBoxCari.Name = "textBoxCari";
            this.textBoxCari.Size = new System.Drawing.Size(338, 24);
            this.textBoxCari.TabIndex = 1;
            this.textBoxCari.TextChanged += new System.EventHandler(this.textBoxCari_TextChanged);
            this.textBoxCari.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBoxCari_KeyDown);
            // 
            // labelKategori
            // 
            this.labelKategori.AutoSize = true;
            this.labelKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelKategori.Location = new System.Drawing.Point(0, 36);
            this.labelKategori.Name = "labelKategori";
            this.labelKategori.Size = new System.Drawing.Size(55, 17);
            this.labelKategori.TabIndex = 2;
            this.labelKategori.Text = "Kategori";
            // 
            // comboBoxKategori
            // 
            this.comboBoxKategori.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxKategori.FormattingEnabled = true;
            this.comboBoxKategori.Location = new System.Drawing.Point(70, 33);
            this.comboBoxKategori.Name = "comboBoxKategori";
            this.comboBoxKategori.Size = new System.Drawing.Size(338, 24);
            this.comboBoxKategori.TabIndex = 3;
            this.comboBoxKategori.SelectedIndexChanged += new System.EventHandler(this.comboBoxKategori_SelectedIndexChanged);
            // 
            // panelKatalogBawah
            // 
            this.panelKatalogBawah.Controls.Add(this.labelPetunjukKatalog);
            this.panelKatalogBawah.Controls.Add(this.buttonTambahKeranjang);
            this.panelKatalogBawah.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelKatalogBawah.Location = new System.Drawing.Point(14, 474);
            this.panelKatalogBawah.Name = "panelKatalogBawah";
            this.panelKatalogBawah.Size = new System.Drawing.Size(408, 62);
            this.panelKatalogBawah.TabIndex = 2;
            // 
            // buttonTambahKeranjang
            // 
            this.buttonTambahKeranjang.BackColor = System.Drawing.Color.White;
            this.buttonTambahKeranjang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTambahKeranjang.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonTambahKeranjang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.buttonTambahKeranjang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTambahKeranjang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonTambahKeranjang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonTambahKeranjang.Location = new System.Drawing.Point(0, 6);
            this.buttonTambahKeranjang.Name = "buttonTambahKeranjang";
            this.buttonTambahKeranjang.Size = new System.Drawing.Size(188, 34);
            this.buttonTambahKeranjang.TabIndex = 0;
            this.buttonTambahKeranjang.Text = "Tambah ke Keranjang";
            this.buttonTambahKeranjang.UseVisualStyleBackColor = false;
            this.buttonTambahKeranjang.Click += new System.EventHandler(this.buttonTambahKeranjang_Click);
            // 
            // labelPetunjukKatalog
            // 
            this.labelPetunjukKatalog.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPetunjukKatalog.AutoEllipsis = true;
            this.labelPetunjukKatalog.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.labelPetunjukKatalog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelPetunjukKatalog.Location = new System.Drawing.Point(0, 44);
            this.labelPetunjukKatalog.Name = "labelPetunjukKatalog";
            this.labelPetunjukKatalog.Size = new System.Drawing.Size(408, 16);
            this.labelPetunjukKatalog.TabIndex = 1;
            this.labelPetunjukKatalog.Text = "Klik 2x baris = tambah 1 item. '-' = menu F&B atau jasa (tanpa stok).";
            // 
            // labelKatalogKosong
            // 
            this.labelKatalogKosong.AutoSize = false;
            this.labelKatalogKosong.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelKatalogKosong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelKatalogKosong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelKatalogKosong.Location = new System.Drawing.Point(14, 80);
            this.labelKatalogKosong.Name = "labelKatalogKosong";
            this.labelKatalogKosong.Size = new System.Drawing.Size(408, 28);
            this.labelKatalogKosong.TabIndex = 1;
            this.labelKatalogKosong.Text = "Tidak ada produk yang cocok.";
            this.labelKatalogKosong.Visible = false;
            // 
            // dataGridViewKatalog
            // 
            this.dataGridViewKatalog.AllowUserToAddRows = false;
            this.dataGridViewKatalog.AllowUserToDeleteRows = false;
            this.dataGridViewKatalog.AllowUserToResizeRows = false;
            this.dataGridViewKatalog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewKatalog.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewKatalog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewKatalog.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerKatStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerKatStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerKatStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerKatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerKatStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerKatStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.dataGridViewKatalog.ColumnHeadersDefaultCellStyle = headerKatStyle;
            this.dataGridViewKatalog.ColumnHeadersHeight = 32;
            this.dataGridViewKatalog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewKatalog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colKatKode,
            this.colKatNama,
            this.colKatHarga,
            this.colKatStok});
            cellKatStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellKatStyle.BackColor = System.Drawing.Color.White;
            cellKatStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellKatStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellKatStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellKatStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dataGridViewKatalog.DefaultCellStyle = cellKatStyle;
            this.dataGridViewKatalog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewKatalog.EnableHeadersVisualStyles = false;
            this.dataGridViewKatalog.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewKatalog.Location = new System.Drawing.Point(14, 108);
            this.dataGridViewKatalog.MultiSelect = false;
            this.dataGridViewKatalog.Name = "dataGridViewKatalog";
            this.dataGridViewKatalog.ReadOnly = true;
            this.dataGridViewKatalog.RowHeadersVisible = false;
            this.dataGridViewKatalog.RowTemplate.Height = 28;
            this.dataGridViewKatalog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewKatalog.Size = new System.Drawing.Size(408, 366);
            this.dataGridViewKatalog.TabIndex = 3;
            this.dataGridViewKatalog.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewKatalog_CellDoubleClick);
            // 
            // rightKatStyle
            // 
            rightKatStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // colKatKode
            // 
            this.colKatKode.FillWeight = 22F;
            this.colKatKode.HeaderText = "Kode";
            this.colKatKode.Name = "colKatKode";
            this.colKatKode.ReadOnly = true;
            // 
            // colKatNama
            // 
            this.colKatNama.FillWeight = 42F;
            this.colKatNama.HeaderText = "Nama";
            this.colKatNama.Name = "colKatNama";
            this.colKatNama.ReadOnly = true;
            // 
            // colKatHarga
            // 
            this.colKatHarga.DefaultCellStyle = rightKatStyle;
            this.colKatHarga.FillWeight = 21F;
            this.colKatHarga.HeaderText = "Harga";
            this.colKatHarga.Name = "colKatHarga";
            this.colKatHarga.ReadOnly = true;
            // 
            // colKatStok
            // 
            this.colKatStok.DefaultCellStyle = rightKatStyle;
            this.colKatStok.FillWeight = 15F;
            this.colKatStok.HeaderText = "Stok";
            this.colKatStok.Name = "colKatStok";
            this.colKatStok.ReadOnly = true;
            // 
            // panelNota
            // 
            this.panelNota.BackColor = System.Drawing.Color.White;
            this.panelNota.Controls.Add(this.dataGridViewKeranjang);
            this.panelNota.Controls.Add(this.panelNotaBawah);
            this.panelNota.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelNota.Location = new System.Drawing.Point(0, 0);
            this.panelNota.Name = "panelNota";
            this.panelNota.Padding = new System.Windows.Forms.Padding(14);
            this.panelNota.Size = new System.Drawing.Size(512, 550);
            this.panelNota.TabIndex = 0;
            // 
            // panelNotaBawah
            // 
            this.panelNotaBawah.Controls.Add(this.tableLayoutTombol);
            this.panelNotaBawah.Controls.Add(this.labelNilaiKembalian);
            this.panelNotaBawah.Controls.Add(this.labelJudulKembalian);
            this.panelNotaBawah.Controls.Add(this.numericUpDownUangBayar);
            this.panelNotaBawah.Controls.Add(this.labelUangBayar);
            this.panelNotaBawah.Controls.Add(this.radioButtonTransfer);
            this.panelNotaBawah.Controls.Add(this.radioButtonQris);
            this.panelNotaBawah.Controls.Add(this.radioButtonTunai);
            this.panelNotaBawah.Controls.Add(this.labelBayar);
            this.panelNotaBawah.Controls.Add(this.panelGarisNota2);
            this.panelNotaBawah.Controls.Add(this.labelNilaiTotal);
            this.panelNotaBawah.Controls.Add(this.labelTitleTotal);
            this.panelNotaBawah.Controls.Add(this.labelNilaiPajak);
            this.panelNotaBawah.Controls.Add(this.labelTitlePajak);
            this.panelNotaBawah.Controls.Add(this.labelNilaiDiskon);
            this.panelNotaBawah.Controls.Add(this.labelTitleDiskon);
            this.panelNotaBawah.Controls.Add(this.labelNilaiSubtotal);
            this.panelNotaBawah.Controls.Add(this.labelTitleSubtotal);
            this.panelNotaBawah.Controls.Add(this.panelGarisNota1);
            this.panelNotaBawah.Controls.Add(this.numericUpDownPajak);
            this.panelNotaBawah.Controls.Add(this.labelPajak);
            this.panelNotaBawah.Controls.Add(this.numericUpDownDiskon);
            this.panelNotaBawah.Controls.Add(this.labelDiskon);
            this.panelNotaBawah.Controls.Add(this.textBoxLabelMeja);
            this.panelNotaBawah.Controls.Add(this.labelMeja);
            this.panelNotaBawah.Controls.Add(this.comboBoxPelanggan);
            this.panelNotaBawah.Controls.Add(this.labelPelanggan);
            this.panelNotaBawah.Controls.Add(this.labelPoinPelanggan);
            this.panelNotaBawah.Controls.Add(this.buttonHapusItem);
            this.panelNotaBawah.Controls.Add(this.buttonTambahQty);
            this.panelNotaBawah.Controls.Add(this.buttonKurangQty);
            this.panelNotaBawah.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelNotaBawah.Location = new System.Drawing.Point(14, 176);
            this.panelNotaBawah.Name = "panelNotaBawah";
            this.panelNotaBawah.Size = new System.Drawing.Size(484, 360);
            this.panelNotaBawah.TabIndex = 1;
            // 
            // buttonKurangQty
            // 
            this.buttonKurangQty.BackColor = System.Drawing.Color.White;
            this.buttonKurangQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonKurangQty.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonKurangQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonKurangQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonKurangQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonKurangQty.Location = new System.Drawing.Point(0, 6);
            this.buttonKurangQty.Name = "buttonKurangQty";
            this.buttonKurangQty.Size = new System.Drawing.Size(34, 28);
            this.buttonKurangQty.TabIndex = 0;
            this.buttonKurangQty.Text = "-";
            this.buttonKurangQty.UseVisualStyleBackColor = false;
            this.buttonKurangQty.Click += new System.EventHandler(this.buttonKurangQty_Click);
            // 
            // buttonTambahQty
            // 
            this.buttonTambahQty.BackColor = System.Drawing.Color.White;
            this.buttonTambahQty.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTambahQty.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonTambahQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTambahQty.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonTambahQty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonTambahQty.Location = new System.Drawing.Point(40, 6);
            this.buttonTambahQty.Name = "buttonTambahQty";
            this.buttonTambahQty.Size = new System.Drawing.Size(34, 28);
            this.buttonTambahQty.TabIndex = 1;
            this.buttonTambahQty.Text = "+";
            this.buttonTambahQty.UseVisualStyleBackColor = false;
            this.buttonTambahQty.Click += new System.EventHandler(this.buttonTambahQty_Click);
            // 
            // buttonHapusItem
            // 
            this.buttonHapusItem.BackColor = System.Drawing.Color.White;
            this.buttonHapusItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonHapusItem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonHapusItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHapusItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.buttonHapusItem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.buttonHapusItem.Location = new System.Drawing.Point(80, 6);
            this.buttonHapusItem.Name = "buttonHapusItem";
            this.buttonHapusItem.Size = new System.Drawing.Size(96, 28);
            this.buttonHapusItem.TabIndex = 2;
            this.buttonHapusItem.Text = "Hapus Item";
            this.buttonHapusItem.UseVisualStyleBackColor = false;
            this.buttonHapusItem.Click += new System.EventHandler(this.buttonHapusItem_Click);
            // 
            // labelPoinPelanggan
            // 
            this.labelPoinPelanggan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPoinPelanggan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelPoinPelanggan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelPoinPelanggan.Location = new System.Drawing.Point(344, 10);
            this.labelPoinPelanggan.Name = "labelPoinPelanggan";
            this.labelPoinPelanggan.Size = new System.Drawing.Size(140, 20);
            this.labelPoinPelanggan.TabIndex = 3;
            this.labelPoinPelanggan.Text = "Poin: -";
            this.labelPoinPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelPelanggan
            // 
            this.labelPelanggan.AutoSize = true;
            this.labelPelanggan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPelanggan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelPelanggan.Location = new System.Drawing.Point(0, 44);
            this.labelPelanggan.Name = "labelPelanggan";
            this.labelPelanggan.Size = new System.Drawing.Size(61, 15);
            this.labelPelanggan.TabIndex = 4;
            this.labelPelanggan.Text = "Pelanggan";
            // 
            // comboBoxPelanggan
            // 
            this.comboBoxPelanggan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxPelanggan.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.comboBoxPelanggan.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.comboBoxPelanggan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxPelanggan.FormattingEnabled = true;
            this.comboBoxPelanggan.Location = new System.Drawing.Point(80, 41);
            this.comboBoxPelanggan.Name = "comboBoxPelanggan";
            this.comboBoxPelanggan.Size = new System.Drawing.Size(404, 23);
            this.comboBoxPelanggan.TabIndex = 5;
            this.comboBoxPelanggan.SelectedIndexChanged += new System.EventHandler(this.comboBoxPelanggan_SelectedIndexChanged);
            this.comboBoxPelanggan.Leave += new System.EventHandler(this.comboBoxPelanggan_Leave);
            // 
            // labelMeja
            // 
            this.labelMeja.AutoSize = true;
            this.labelMeja.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelMeja.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelMeja.Location = new System.Drawing.Point(0, 73);
            this.labelMeja.Name = "labelMeja";
            this.labelMeja.Size = new System.Drawing.Size(65, 15);
            this.labelMeja.TabIndex = 6;
            this.labelMeja.Text = "Meja/label";
            // 
            // textBoxLabelMeja
            // 
            this.textBoxLabelMeja.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxLabelMeja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBoxLabelMeja.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.textBoxLabelMeja.Location = new System.Drawing.Point(80, 70);
            this.textBoxLabelMeja.MaxLength = 100;
            this.textBoxLabelMeja.Name = "textBoxLabelMeja";
            this.textBoxLabelMeja.Size = new System.Drawing.Size(404, 23);
            this.textBoxLabelMeja.TabIndex = 7;
            // 
            // labelDiskon
            // 
            this.labelDiskon.AutoSize = true;
            this.labelDiskon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelDiskon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelDiskon.Location = new System.Drawing.Point(0, 102);
            this.labelDiskon.Name = "labelDiskon";
            this.labelDiskon.Size = new System.Drawing.Size(68, 15);
            this.labelDiskon.TabIndex = 8;
            this.labelDiskon.Text = "Diskon (Rp)";
            // 
            // numericUpDownDiskon
            // 
            this.numericUpDownDiskon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericUpDownDiskon.Increment = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numericUpDownDiskon.Location = new System.Drawing.Point(80, 99);
            this.numericUpDownDiskon.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numericUpDownDiskon.Name = "numericUpDownDiskon";
            this.numericUpDownDiskon.Size = new System.Drawing.Size(112, 23);
            this.numericUpDownDiskon.TabIndex = 9;
            this.numericUpDownDiskon.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericUpDownDiskon.ThousandsSeparator = true;
            this.numericUpDownDiskon.ValueChanged += new System.EventHandler(this.numericUpDownDiskonPajak_ValueChanged);
            // 
            // labelPajak
            // 
            this.labelPajak.AutoSize = true;
            this.labelPajak.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPajak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelPajak.Location = new System.Drawing.Point(200, 102);
            this.labelPajak.Name = "labelPajak";
            this.labelPajak.Size = new System.Drawing.Size(58, 15);
            this.labelPajak.TabIndex = 10;
            this.labelPajak.Text = "Pajak (%)";
            // 
            // numericUpDownPajak
            // 
            this.numericUpDownPajak.DecimalPlaces = 2;
            this.numericUpDownPajak.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericUpDownPajak.Location = new System.Drawing.Point(262, 99);
            this.numericUpDownPajak.Name = "numericUpDownPajak";
            this.numericUpDownPajak.Size = new System.Drawing.Size(78, 23);
            this.numericUpDownPajak.TabIndex = 11;
            this.numericUpDownPajak.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericUpDownPajak.ValueChanged += new System.EventHandler(this.numericUpDownDiskonPajak_ValueChanged);
            // 
            // panelGarisNota1
            // 
            this.panelGarisNota1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelGarisNota1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelGarisNota1.Location = new System.Drawing.Point(0, 129);
            this.panelGarisNota1.Name = "panelGarisNota1";
            this.panelGarisNota1.Size = new System.Drawing.Size(484, 1);
            this.panelGarisNota1.TabIndex = 12;
            // 
            // labelTitleSubtotal
            // 
            this.labelTitleSubtotal.AutoSize = true;
            this.labelTitleSubtotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelTitleSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleSubtotal.Location = new System.Drawing.Point(0, 136);
            this.labelTitleSubtotal.Name = "labelTitleSubtotal";
            this.labelTitleSubtotal.Size = new System.Drawing.Size(51, 15);
            this.labelTitleSubtotal.TabIndex = 13;
            this.labelTitleSubtotal.Text = "Subtotal";
            // 
            // labelNilaiSubtotal
            // 
            this.labelNilaiSubtotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNilaiSubtotal.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNilaiSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelNilaiSubtotal.Location = new System.Drawing.Point(180, 136);
            this.labelNilaiSubtotal.Name = "labelNilaiSubtotal";
            this.labelNilaiSubtotal.Size = new System.Drawing.Size(304, 16);
            this.labelNilaiSubtotal.TabIndex = 14;
            this.labelNilaiSubtotal.Text = "Rp 0";
            this.labelNilaiSubtotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleDiskon
            // 
            this.labelTitleDiskon.AutoSize = true;
            this.labelTitleDiskon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelTitleDiskon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleDiskon.Location = new System.Drawing.Point(0, 155);
            this.labelTitleDiskon.Name = "labelTitleDiskon";
            this.labelTitleDiskon.Size = new System.Drawing.Size(43, 15);
            this.labelTitleDiskon.TabIndex = 15;
            this.labelTitleDiskon.Text = "Diskon";
            // 
            // labelNilaiDiskon
            // 
            this.labelNilaiDiskon.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNilaiDiskon.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNilaiDiskon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelNilaiDiskon.Location = new System.Drawing.Point(180, 155);
            this.labelNilaiDiskon.Name = "labelNilaiDiskon";
            this.labelNilaiDiskon.Size = new System.Drawing.Size(304, 16);
            this.labelNilaiDiskon.TabIndex = 16;
            this.labelNilaiDiskon.Text = "Rp 0";
            this.labelNilaiDiskon.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitlePajak
            // 
            this.labelTitlePajak.AutoSize = true;
            this.labelTitlePajak.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelTitlePajak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitlePajak.Location = new System.Drawing.Point(0, 174);
            this.labelTitlePajak.Name = "labelTitlePajak";
            this.labelTitlePajak.Size = new System.Drawing.Size(61, 15);
            this.labelTitlePajak.TabIndex = 17;
            this.labelTitlePajak.Text = "Pajak 10%";
            // 
            // labelNilaiPajak
            // 
            this.labelNilaiPajak.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNilaiPajak.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNilaiPajak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelNilaiPajak.Location = new System.Drawing.Point(180, 174);
            this.labelNilaiPajak.Name = "labelNilaiPajak";
            this.labelNilaiPajak.Size = new System.Drawing.Size(304, 16);
            this.labelNilaiPajak.TabIndex = 18;
            this.labelNilaiPajak.Text = "Rp 0";
            this.labelNilaiPajak.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleTotal
            // 
            this.labelTitleTotal.AutoSize = true;
            this.labelTitleTotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.labelTitleTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelTitleTotal.Location = new System.Drawing.Point(0, 194);
            this.labelTitleTotal.Name = "labelTitleTotal";
            this.labelTitleTotal.Size = new System.Drawing.Size(51, 19);
            this.labelTitleTotal.TabIndex = 19;
            this.labelTitleTotal.Text = "TOTAL";
            // 
            // labelNilaiTotal
            // 
            this.labelNilaiTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNilaiTotal.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.labelNilaiTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.labelNilaiTotal.Location = new System.Drawing.Point(180, 194);
            this.labelNilaiTotal.Name = "labelNilaiTotal";
            this.labelNilaiTotal.Size = new System.Drawing.Size(304, 20);
            this.labelNilaiTotal.TabIndex = 20;
            this.labelNilaiTotal.Text = "Rp 0";
            this.labelNilaiTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panelGarisNota2
            // 
            this.panelGarisNota2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelGarisNota2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelGarisNota2.Location = new System.Drawing.Point(0, 219);
            this.panelGarisNota2.Name = "panelGarisNota2";
            this.panelGarisNota2.Size = new System.Drawing.Size(484, 1);
            this.panelGarisNota2.TabIndex = 21;
            // 
            // labelBayar
            // 
            this.labelBayar.AutoSize = true;
            this.labelBayar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelBayar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelBayar.Location = new System.Drawing.Point(0, 227);
            this.labelBayar.Name = "labelBayar";
            this.labelBayar.Size = new System.Drawing.Size(36, 15);
            this.labelBayar.TabIndex = 22;
            this.labelBayar.Text = "Bayar";
            // 
            // radioButtonTunai
            // 
            this.radioButtonTunai.AutoSize = true;
            this.radioButtonTunai.Checked = true;
            this.radioButtonTunai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButtonTunai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.radioButtonTunai.Location = new System.Drawing.Point(74, 225);
            this.radioButtonTunai.Name = "radioButtonTunai";
            this.radioButtonTunai.Size = new System.Drawing.Size(55, 19);
            this.radioButtonTunai.TabIndex = 23;
            this.radioButtonTunai.TabStop = true;
            this.radioButtonTunai.Text = "Tunai";
            this.radioButtonTunai.UseVisualStyleBackColor = true;
            this.radioButtonTunai.CheckedChanged += new System.EventHandler(this.radioButtonMetode_CheckedChanged);
            // 
            // radioButtonQris
            // 
            this.radioButtonQris.AutoSize = true;
            this.radioButtonQris.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButtonQris.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.radioButtonQris.Location = new System.Drawing.Point(144, 225);
            this.radioButtonQris.Name = "radioButtonQris";
            this.radioButtonQris.Size = new System.Drawing.Size(50, 19);
            this.radioButtonQris.TabIndex = 24;
            this.radioButtonQris.Text = "QRIS";
            this.radioButtonQris.UseVisualStyleBackColor = true;
            this.radioButtonQris.CheckedChanged += new System.EventHandler(this.radioButtonMetode_CheckedChanged);
            // 
            // radioButtonTransfer
            // 
            this.radioButtonTransfer.AutoSize = true;
            this.radioButtonTransfer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.radioButtonTransfer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.radioButtonTransfer.Location = new System.Drawing.Point(210, 225);
            this.radioButtonTransfer.Name = "radioButtonTransfer";
            this.radioButtonTransfer.Size = new System.Drawing.Size(67, 19);
            this.radioButtonTransfer.TabIndex = 25;
            this.radioButtonTransfer.Text = "Transfer";
            this.radioButtonTransfer.UseVisualStyleBackColor = true;
            this.radioButtonTransfer.CheckedChanged += new System.EventHandler(this.radioButtonMetode_CheckedChanged);
            // 
            // labelUangBayar
            // 
            this.labelUangBayar.AutoSize = true;
            this.labelUangBayar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelUangBayar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelUangBayar.Location = new System.Drawing.Point(0, 254);
            this.labelUangBayar.Name = "labelUangBayar";
            this.labelUangBayar.Size = new System.Drawing.Size(67, 15);
            this.labelUangBayar.TabIndex = 26;
            this.labelUangBayar.Text = "Uang bayar";
            // 
            // numericUpDownUangBayar
            // 
            this.numericUpDownUangBayar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numericUpDownUangBayar.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numericUpDownUangBayar.Location = new System.Drawing.Point(74, 251);
            this.numericUpDownUangBayar.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numericUpDownUangBayar.Name = "numericUpDownUangBayar";
            this.numericUpDownUangBayar.Size = new System.Drawing.Size(110, 23);
            this.numericUpDownUangBayar.TabIndex = 27;
            this.numericUpDownUangBayar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericUpDownUangBayar.ThousandsSeparator = true;
            this.numericUpDownUangBayar.ValueChanged += new System.EventHandler(this.numericUpDownUangBayar_ValueChanged);
            // 
            // labelJudulKembalian
            // 
            this.labelJudulKembalian.AutoSize = true;
            this.labelJudulKembalian.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelJudulKembalian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelJudulKembalian.Location = new System.Drawing.Point(190, 254);
            this.labelJudulKembalian.Name = "labelJudulKembalian";
            this.labelJudulKembalian.Size = new System.Drawing.Size(62, 15);
            this.labelJudulKembalian.TabIndex = 28;
            this.labelJudulKembalian.Text = "Kembalian";
            // 
            // labelNilaiKembalian
            // 
            this.labelNilaiKembalian.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNilaiKembalian.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelNilaiKembalian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.labelNilaiKembalian.Location = new System.Drawing.Point(254, 252);
            this.labelNilaiKembalian.Name = "labelNilaiKembalian";
            this.labelNilaiKembalian.Size = new System.Drawing.Size(230, 19);
            this.labelNilaiKembalian.TabIndex = 29;
            this.labelNilaiKembalian.Text = "Rp 0";
            this.labelNilaiKembalian.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tableLayoutTombol
            // 
            this.tableLayoutTombol.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutTombol.ColumnCount = 2;
            this.tableLayoutTombol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutTombol.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutTombol.Controls.Add(this.buttonSimpanTagihan, 0, 0);
            this.tableLayoutTombol.Controls.Add(this.buttonBayar, 1, 0);
            this.tableLayoutTombol.Controls.Add(this.buttonDaftarNota, 0, 1);
            this.tableLayoutTombol.Controls.Add(this.buttonBatalTransaksi, 1, 1);
            this.tableLayoutTombol.Location = new System.Drawing.Point(0, 282);
            this.tableLayoutTombol.Name = "tableLayoutTombol";
            this.tableLayoutTombol.RowCount = 2;
            this.tableLayoutTombol.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 53F));
            this.tableLayoutTombol.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 47F));
            this.tableLayoutTombol.Size = new System.Drawing.Size(484, 76);
            this.tableLayoutTombol.TabIndex = 30;
            // 
            // buttonSimpanTagihan
            // 
            this.buttonSimpanTagihan.BackColor = System.Drawing.Color.White;
            this.buttonSimpanTagihan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSimpanTagihan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonSimpanTagihan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonSimpanTagihan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonSimpanTagihan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimpanTagihan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSimpanTagihan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonSimpanTagihan.Location = new System.Drawing.Point(0, 0);
            this.buttonSimpanTagihan.Margin = new System.Windows.Forms.Padding(0, 0, 4, 4);
            this.buttonSimpanTagihan.Name = "buttonSimpanTagihan";
            this.buttonSimpanTagihan.Size = new System.Drawing.Size(238, 36);
            this.buttonSimpanTagihan.TabIndex = 0;
            this.buttonSimpanTagihan.Text = "Simpan Tagihan";
            this.buttonSimpanTagihan.UseVisualStyleBackColor = false;
            this.buttonSimpanTagihan.Click += new System.EventHandler(this.buttonSimpanTagihan_Click);
            // 
            // buttonBayar
            // 
            this.buttonBayar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonBayar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBayar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonBayar.FlatAppearance.BorderSize = 0;
            this.buttonBayar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonBayar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBayar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonBayar.ForeColor = System.Drawing.Color.White;
            this.buttonBayar.Location = new System.Drawing.Point(246, 0);
            this.buttonBayar.Margin = new System.Windows.Forms.Padding(4, 0, 0, 4);
            this.buttonBayar.Name = "buttonBayar";
            this.buttonBayar.Size = new System.Drawing.Size(238, 36);
            this.buttonBayar.TabIndex = 1;
            this.buttonBayar.Text = "Bayar";
            this.buttonBayar.UseVisualStyleBackColor = false;
            this.buttonBayar.Click += new System.EventHandler(this.buttonBayar_Click);
            // 
            // buttonDaftarNota
            // 
            this.buttonDaftarNota.BackColor = System.Drawing.Color.White;
            this.buttonDaftarNota.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonDaftarNota.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonDaftarNota.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonDaftarNota.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonDaftarNota.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonDaftarNota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.buttonDaftarNota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.buttonDaftarNota.Location = new System.Drawing.Point(0, 42);
            this.buttonDaftarNota.Margin = new System.Windows.Forms.Padding(0, 2, 4, 0);
            this.buttonDaftarNota.Name = "buttonDaftarNota";
            this.buttonDaftarNota.Size = new System.Drawing.Size(238, 34);
            this.buttonDaftarNota.TabIndex = 2;
            this.buttonDaftarNota.Text = "Daftar Nota";
            this.buttonDaftarNota.UseVisualStyleBackColor = false;
            this.buttonDaftarNota.Click += new System.EventHandler(this.buttonDaftarNota_Click);
            // 
            // buttonBatalTransaksi
            // 
            this.buttonBatalTransaksi.BackColor = System.Drawing.Color.White;
            this.buttonBatalTransaksi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBatalTransaksi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonBatalTransaksi.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonBatalTransaksi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonBatalTransaksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBatalTransaksi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.buttonBatalTransaksi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.buttonBatalTransaksi.Location = new System.Drawing.Point(246, 42);
            this.buttonBatalTransaksi.Margin = new System.Windows.Forms.Padding(4, 2, 0, 0);
            this.buttonBatalTransaksi.Name = "buttonBatalTransaksi";
            this.buttonBatalTransaksi.Size = new System.Drawing.Size(238, 34);
            this.buttonBatalTransaksi.TabIndex = 3;
            this.buttonBatalTransaksi.Text = "Bersihkan Keranjang";
            this.buttonBatalTransaksi.UseVisualStyleBackColor = false;
            this.buttonBatalTransaksi.Click += new System.EventHandler(this.buttonBatalTransaksi_Click);
            // 
            // dataGridViewKeranjang
            // 
            this.dataGridViewKeranjang.AllowUserToAddRows = false;
            this.dataGridViewKeranjang.AllowUserToDeleteRows = false;
            this.dataGridViewKeranjang.AllowUserToResizeRows = false;
            this.dataGridViewKeranjang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewKeranjang.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewKeranjang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewKeranjang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerCartStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerCartStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerCartStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerCartStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerCartStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerCartStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.dataGridViewKeranjang.ColumnHeadersDefaultCellStyle = headerCartStyle;
            this.dataGridViewKeranjang.ColumnHeadersHeight = 32;
            this.dataGridViewKeranjang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewKeranjang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colItemNama,
            this.colItemQty,
            this.colItemHarga,
            this.colItemSubtotal});
            cellCartStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellCartStyle.BackColor = System.Drawing.Color.White;
            cellCartStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellCartStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellCartStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellCartStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dataGridViewKeranjang.DefaultCellStyle = cellCartStyle;
            this.dataGridViewKeranjang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewKeranjang.EnableHeadersVisualStyles = false;
            this.dataGridViewKeranjang.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewKeranjang.Location = new System.Drawing.Point(14, 14);
            this.dataGridViewKeranjang.MultiSelect = false;
            this.dataGridViewKeranjang.Name = "dataGridViewKeranjang";
            this.dataGridViewKeranjang.ReadOnly = true;
            this.dataGridViewKeranjang.RowHeadersVisible = false;
            this.dataGridViewKeranjang.RowTemplate.Height = 28;
            this.dataGridViewKeranjang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewKeranjang.Size = new System.Drawing.Size(484, 162);
            this.dataGridViewKeranjang.TabIndex = 0;
            // 
            // rightCartStyle
            // 
            rightCartStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // colItemNama
            // 
            this.colItemNama.FillWeight = 42F;
            this.colItemNama.HeaderText = "Item";
            this.colItemNama.Name = "colItemNama";
            this.colItemNama.ReadOnly = true;
            // 
            // colItemQty
            // 
            this.colItemQty.DefaultCellStyle = rightCartStyle;
            this.colItemQty.FillWeight = 14F;
            this.colItemQty.HeaderText = "Qty";
            this.colItemQty.Name = "colItemQty";
            this.colItemQty.ReadOnly = true;
            // 
            // colItemHarga
            // 
            this.colItemHarga.DefaultCellStyle = rightCartStyle;
            this.colItemHarga.FillWeight = 21F;
            this.colItemHarga.HeaderText = "Harga";
            this.colItemHarga.Name = "colItemHarga";
            this.colItemHarga.ReadOnly = true;
            // 
            // colItemSubtotal
            // 
            this.colItemSubtotal.DefaultCellStyle = rightCartStyle;
            this.colItemSubtotal.FillWeight = 23F;
            this.colItemSubtotal.HeaderText = "Subtotal";
            this.colItemSubtotal.Name = "colItemSubtotal";
            this.colItemSubtotal.ReadOnly = true;
            // 
            // UcKasir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.splitContainerKasir);
            this.Controls.Add(this.panelJarakAtas);
            this.Controls.Add(this.panelBannerHold);
            this.Controls.Add(this.panelInfoAtas);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcKasir";
            this.Size = new System.Drawing.Size(960, 640);
            this.panelInfoAtas.ResumeLayout(false);
            this.panelInfoAtas.PerformLayout();
            this.panelBannerHold.ResumeLayout(false);
            this.splitContainerKasir.Panel1.ResumeLayout(false);
            this.splitContainerKasir.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerKasir)).EndInit();
            this.splitContainerKasir.ResumeLayout(false);
            this.panelKatalog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKatalog)).EndInit();
            this.panelKatalogBawah.ResumeLayout(false);
            this.panelFilterKatalog.ResumeLayout(false);
            this.panelFilterKatalog.PerformLayout();
            this.panelNota.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKeranjang)).EndInit();
            this.panelNotaBawah.ResumeLayout(false);
            this.panelNotaBawah.PerformLayout();
            this.tableLayoutTombol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownUangBayar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPajak)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDiskon)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
