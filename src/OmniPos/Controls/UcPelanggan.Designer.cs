namespace OmniPos.Controls
{
    partial class UcPelanggan
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelAtas;
        private System.Windows.Forms.Label labelCari;
        private System.Windows.Forms.TextBox textBoxCariPelanggan;
        private System.Windows.Forms.CheckBox checkBoxTampilkanNonaktif;
        private System.Windows.Forms.Label labelStatusPelanggan;
        private System.Windows.Forms.SplitContainer splitPelanggan;
        private System.Windows.Forms.Panel panelDaftar;
        private System.Windows.Forms.Label labelJudulDaftar;
        private System.Windows.Forms.DataGridView dataGridViewPelanggan;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomNamaPelanggan;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomTeleponPelanggan;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomPoinPelanggan;
        private System.Windows.Forms.DataGridViewTextBoxColumn kolomStatusPelanggan;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label labelJudulDetail;
        private System.Windows.Forms.TableLayoutPanel tableDetail;
        private System.Windows.Forms.Label labelNamaPelanggan;
        private System.Windows.Forms.TextBox textBoxNamaPelanggan;
        private System.Windows.Forms.Label labelTeleponPelanggan;
        private System.Windows.Forms.TextBox textBoxTeleponPelanggan;
        private System.Windows.Forms.Label labelEmailPelanggan;
        private System.Windows.Forms.TextBox textBoxEmailPelanggan;
        private System.Windows.Forms.Label labelPoinPelanggan;
        private System.Windows.Forms.NumericUpDown numericUpDownPoinPelanggan;
        private System.Windows.Forms.CheckBox checkBoxAktifPelanggan;
        private System.Windows.Forms.Label labelCabangPelanggan;
        private System.Windows.Forms.ComboBox comboBoxCabangPelanggan;
        private System.Windows.Forms.FlowLayoutPanel panelTombolPelanggan;
        private System.Windows.Forms.Button buttonSimpanPelanggan;
        private System.Windows.Forms.Button buttonNonaktifkanPelanggan;
        private System.Windows.Forms.Button buttonBaruPelanggan;
        private System.Windows.Forms.Button buttonHapusPelanggan;
        private System.Windows.Forms.Label labelPesanPelanggan;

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
            this.panelAtas = new System.Windows.Forms.Panel();
            this.labelCari = new System.Windows.Forms.Label();
            this.textBoxCariPelanggan = new System.Windows.Forms.TextBox();
            this.checkBoxTampilkanNonaktif = new System.Windows.Forms.CheckBox();
            this.labelStatusPelanggan = new System.Windows.Forms.Label();
            this.splitPelanggan = new System.Windows.Forms.SplitContainer();
            this.panelDaftar = new System.Windows.Forms.Panel();
            this.labelJudulDaftar = new System.Windows.Forms.Label();
            this.dataGridViewPelanggan = new System.Windows.Forms.DataGridView();
            this.kolomNamaPelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomTeleponPelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomPoinPelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kolomStatusPelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.labelJudulDetail = new System.Windows.Forms.Label();
            this.tableDetail = new System.Windows.Forms.TableLayoutPanel();
            this.labelNamaPelanggan = new System.Windows.Forms.Label();
            this.textBoxNamaPelanggan = new System.Windows.Forms.TextBox();
            this.labelTeleponPelanggan = new System.Windows.Forms.Label();
            this.textBoxTeleponPelanggan = new System.Windows.Forms.TextBox();
            this.labelEmailPelanggan = new System.Windows.Forms.Label();
            this.textBoxEmailPelanggan = new System.Windows.Forms.TextBox();
            this.labelPoinPelanggan = new System.Windows.Forms.Label();
            this.numericUpDownPoinPelanggan = new System.Windows.Forms.NumericUpDown();
            this.checkBoxAktifPelanggan = new System.Windows.Forms.CheckBox();
            this.labelCabangPelanggan = new System.Windows.Forms.Label();
            this.comboBoxCabangPelanggan = new System.Windows.Forms.ComboBox();
            this.panelTombolPelanggan = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonSimpanPelanggan = new System.Windows.Forms.Button();
            this.buttonNonaktifkanPelanggan = new System.Windows.Forms.Button();
            this.buttonBaruPelanggan = new System.Windows.Forms.Button();
            this.buttonHapusPelanggan = new System.Windows.Forms.Button();
            this.labelPesanPelanggan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitPelanggan)).BeginInit();
            this.splitPelanggan.Panel1.SuspendLayout();
            this.splitPelanggan.Panel2.SuspendLayout();
            this.splitPelanggan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPelanggan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPoinPelanggan)).BeginInit();
            this.panelAtas.SuspendLayout();
            this.panelDaftar.SuspendLayout();
            this.panelDetail.SuspendLayout();
            this.tableDetail.SuspendLayout();
            this.panelTombolPelanggan.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelAtas
            // 
            this.panelAtas.BackColor = System.Drawing.Color.White;
            this.panelAtas.Controls.Add(this.labelStatusPelanggan);
            this.panelAtas.Controls.Add(this.checkBoxTampilkanNonaktif);
            this.panelAtas.Controls.Add(this.textBoxCariPelanggan);
            this.panelAtas.Controls.Add(this.labelCari);
            this.panelAtas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAtas.Location = new System.Drawing.Point(0, 0);
            this.panelAtas.Name = "panelAtas";
            this.panelAtas.Size = new System.Drawing.Size(1000, 64);
            this.panelAtas.TabIndex = 0;
            // 
            // labelCari
            // 
            this.labelCari.AutoSize = true;
            this.labelCari.Location = new System.Drawing.Point(20, 23);
            this.labelCari.Name = "labelCari";
            this.labelCari.Size = new System.Drawing.Size(96, 15);
            this.labelCari.TabIndex = 0;
            this.labelCari.Text = "Cari nama / telepon";
            // 
            // textBoxCariPelanggan
            // 
            this.textBoxCariPelanggan.Location = new System.Drawing.Point(130, 20);
            this.textBoxCariPelanggan.Name = "textBoxCariPelanggan";
            this.textBoxCariPelanggan.Size = new System.Drawing.Size(260, 23);
            this.textBoxCariPelanggan.TabIndex = 1;
            this.textBoxCariPelanggan.TextChanged += new System.EventHandler(this.textBoxCariPelanggan_TextChanged);
            // 
            // checkBoxTampilkanNonaktif
            // 
            this.checkBoxTampilkanNonaktif.AutoSize = true;
            this.checkBoxTampilkanNonaktif.Location = new System.Drawing.Point(404, 22);
            this.checkBoxTampilkanNonaktif.Name = "checkBoxTampilkanNonaktif";
            this.checkBoxTampilkanNonaktif.Size = new System.Drawing.Size(140, 19);
            this.checkBoxTampilkanNonaktif.TabIndex = 2;
            this.checkBoxTampilkanNonaktif.Text = "Tampilkan nonaktif";
            this.checkBoxTampilkanNonaktif.UseVisualStyleBackColor = true;
            this.checkBoxTampilkanNonaktif.CheckedChanged += new System.EventHandler(this.checkBoxTampilkanNonaktif_CheckedChanged);
            // 
            // labelStatusPelanggan
            // 
            this.labelStatusPelanggan.AutoSize = true;
            this.labelStatusPelanggan.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.labelStatusPelanggan.Location = new System.Drawing.Point(564, 23);
            this.labelStatusPelanggan.Name = "labelStatusPelanggan";
            this.labelStatusPelanggan.Size = new System.Drawing.Size(0, 15);
            this.labelStatusPelanggan.TabIndex = 3;
            // 
            // splitPelanggan
            // 
            this.splitPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPelanggan.Location = new System.Drawing.Point(0, 64);
            this.splitPelanggan.Name = "splitPelanggan";
            // 
            // splitPelanggan.Panel1
            // 
            this.splitPelanggan.Panel1.Controls.Add(this.panelDaftar);
            this.splitPelanggan.Panel1MinSize = 340;
            // 
            // splitPelanggan.Panel2
            // 
            this.splitPelanggan.Panel2.Controls.Add(this.panelDetail);
            this.splitPelanggan.Panel2MinSize = 372;
            this.splitPelanggan.Size = new System.Drawing.Size(1000, 536);
            this.splitPelanggan.SplitterDistance = 520;
            this.splitPelanggan.TabIndex = 1;
            // 
            // panelDaftar
            // 
            this.panelDaftar.BackColor = System.Drawing.Color.White;
            this.panelDaftar.Controls.Add(this.dataGridViewPelanggan);
            this.panelDaftar.Controls.Add(this.labelJudulDaftar);
            this.panelDaftar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDaftar.Location = new System.Drawing.Point(0, 0);
            this.panelDaftar.Name = "panelDaftar";
            this.panelDaftar.Padding = new System.Windows.Forms.Padding(16);
            this.panelDaftar.Size = new System.Drawing.Size(520, 536);
            this.panelDaftar.TabIndex = 0;
            // 
            // labelJudulDaftar
            // 
            this.labelJudulDaftar.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelJudulDaftar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelJudulDaftar.Location = new System.Drawing.Point(16, 16);
            this.labelJudulDaftar.Name = "labelJudulDaftar";
            this.labelJudulDaftar.Size = new System.Drawing.Size(488, 26);
            this.labelJudulDaftar.TabIndex = 0;
            this.labelJudulDaftar.Text = "Daftar pelanggan";
            // 
            // dataGridViewPelanggan
            // 
            this.dataGridViewPelanggan.AllowUserToAddRows = false;
            this.dataGridViewPelanggan.AllowUserToDeleteRows = false;
            this.dataGridViewPelanggan.AllowUserToResizeRows = false;
            this.dataGridViewPelanggan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPelanggan.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewPelanggan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewPelanggan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPelanggan.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.kolomNamaPelanggan,
            this.kolomTeleponPelanggan,
            this.kolomPoinPelanggan,
            this.kolomStatusPelanggan});
            this.dataGridViewPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewPelanggan.Location = new System.Drawing.Point(16, 42);
            this.dataGridViewPelanggan.MultiSelect = false;
            this.dataGridViewPelanggan.Name = "dataGridViewPelanggan";
            this.dataGridViewPelanggan.ReadOnly = true;
            this.dataGridViewPelanggan.RowHeadersVisible = false;
            this.dataGridViewPelanggan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPelanggan.Size = new System.Drawing.Size(488, 478);
            this.dataGridViewPelanggan.TabIndex = 1;
            this.dataGridViewPelanggan.SelectionChanged += new System.EventHandler(this.dataGridViewPelanggan_SelectionChanged);
            // 
            // kolomNamaPelanggan
            // 
            this.kolomNamaPelanggan.HeaderText = "Nama";
            this.kolomNamaPelanggan.Name = "kolomNamaPelanggan";
            this.kolomNamaPelanggan.ReadOnly = true;
            // 
            // kolomTeleponPelanggan
            // 
            this.kolomTeleponPelanggan.HeaderText = "Telepon";
            this.kolomTeleponPelanggan.Name = "kolomTeleponPelanggan";
            this.kolomTeleponPelanggan.ReadOnly = true;
            // 
            // kolomPoinPelanggan
            // 
            this.kolomPoinPelanggan.HeaderText = "Poin";
            this.kolomPoinPelanggan.Name = "kolomPoinPelanggan";
            this.kolomPoinPelanggan.ReadOnly = true;
            // 
            // kolomStatusPelanggan
            // 
            this.kolomStatusPelanggan.HeaderText = "Status";
            this.kolomStatusPelanggan.Name = "kolomStatusPelanggan";
            this.kolomStatusPelanggan.ReadOnly = true;
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.White;
            this.panelDetail.Controls.Add(this.labelPesanPelanggan);
            this.panelDetail.Controls.Add(this.panelTombolPelanggan);
            this.panelDetail.Controls.Add(this.tableDetail);
            this.panelDetail.Controls.Add(this.labelJudulDetail);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetail.Location = new System.Drawing.Point(0, 0);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(16);
            this.panelDetail.Size = new System.Drawing.Size(476, 536);
            this.panelDetail.TabIndex = 0;
            // 
            // labelJudulDetail
            // 
            this.labelJudulDetail.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelJudulDetail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelJudulDetail.Location = new System.Drawing.Point(16, 16);
            this.labelJudulDetail.Name = "labelJudulDetail";
            this.labelJudulDetail.Size = new System.Drawing.Size(444, 26);
            this.labelJudulDetail.TabIndex = 0;
            this.labelJudulDetail.Text = "Detail pelanggan";
            // 
            // tableDetail
            // 
            this.tableDetail.ColumnCount = 2;
            this.tableDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tableDetail.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableDetail.Controls.Add(this.labelNamaPelanggan, 0, 0);
            this.tableDetail.Controls.Add(this.textBoxNamaPelanggan, 1, 0);
            this.tableDetail.Controls.Add(this.labelTeleponPelanggan, 0, 1);
            this.tableDetail.Controls.Add(this.textBoxTeleponPelanggan, 1, 1);
            this.tableDetail.Controls.Add(this.labelEmailPelanggan, 0, 2);
            this.tableDetail.Controls.Add(this.textBoxEmailPelanggan, 1, 2);
            this.tableDetail.Controls.Add(this.labelPoinPelanggan, 0, 3);
            this.tableDetail.Controls.Add(this.numericUpDownPoinPelanggan, 1, 3);
            this.tableDetail.Controls.Add(this.checkBoxAktifPelanggan, 1, 4);
            this.tableDetail.Controls.Add(this.labelCabangPelanggan, 0, 5);
            this.tableDetail.Controls.Add(this.comboBoxCabangPelanggan, 1, 5);
            this.tableDetail.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableDetail.Location = new System.Drawing.Point(16, 42);
            this.tableDetail.Name = "tableDetail";
            this.tableDetail.RowCount = 6;
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tableDetail.Size = new System.Drawing.Size(444, 204);
            this.tableDetail.TabIndex = 1;
            // 
            // labelNamaPelanggan
            // 
            this.labelNamaPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelNamaPelanggan.Name = "labelNamaPelanggan";
            this.labelNamaPelanggan.Size = new System.Drawing.Size(82, 34);
            this.labelNamaPelanggan.TabIndex = 0;
            this.labelNamaPelanggan.Text = "Nama *";
            this.labelNamaPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxNamaPelanggan
            // 
            this.textBoxNamaPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxNamaPelanggan.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.textBoxNamaPelanggan.Name = "textBoxNamaPelanggan";
            this.textBoxNamaPelanggan.Size = new System.Drawing.Size(362, 23);
            this.textBoxNamaPelanggan.TabIndex = 1;
            // 
            // labelTeleponPelanggan
            // 
            this.labelTeleponPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelTeleponPelanggan.Name = "labelTeleponPelanggan";
            this.labelTeleponPelanggan.Size = new System.Drawing.Size(82, 34);
            this.labelTeleponPelanggan.TabIndex = 2;
            this.labelTeleponPelanggan.Text = "Telepon";
            this.labelTeleponPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxTeleponPelanggan
            // 
            this.textBoxTeleponPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxTeleponPelanggan.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.textBoxTeleponPelanggan.Name = "textBoxTeleponPelanggan";
            this.textBoxTeleponPelanggan.Size = new System.Drawing.Size(362, 23);
            this.textBoxTeleponPelanggan.TabIndex = 3;
            // 
            // labelEmailPelanggan
            // 
            this.labelEmailPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelEmailPelanggan.Name = "labelEmailPelanggan";
            this.labelEmailPelanggan.Size = new System.Drawing.Size(82, 34);
            this.labelEmailPelanggan.TabIndex = 4;
            this.labelEmailPelanggan.Text = "Email";
            this.labelEmailPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBoxEmailPelanggan
            // 
            this.textBoxEmailPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBoxEmailPelanggan.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.textBoxEmailPelanggan.Name = "textBoxEmailPelanggan";
            this.textBoxEmailPelanggan.Size = new System.Drawing.Size(362, 23);
            this.textBoxEmailPelanggan.TabIndex = 5;
            // 
            // labelPoinPelanggan
            // 
            this.labelPoinPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelPoinPelanggan.Name = "labelPoinPelanggan";
            this.labelPoinPelanggan.Size = new System.Drawing.Size(82, 34);
            this.labelPoinPelanggan.TabIndex = 6;
            this.labelPoinPelanggan.Text = "Poin";
            this.labelPoinPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numericUpDownPoinPelanggan
            // 
            this.numericUpDownPoinPelanggan.Dock = System.Windows.Forms.DockStyle.Left;
            this.numericUpDownPoinPelanggan.Location = new System.Drawing.Point(88, 107);
            this.numericUpDownPoinPelanggan.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.numericUpDownPoinPelanggan.Maximum = new decimal(new int[] { 2147483647, 0, 0, 0 });
            this.numericUpDownPoinPelanggan.Name = "numericUpDownPoinPelanggan";
            this.numericUpDownPoinPelanggan.Size = new System.Drawing.Size(120, 23);
            this.numericUpDownPoinPelanggan.TabIndex = 7;
            // 
            // checkBoxAktifPelanggan
            // 
            this.checkBoxAktifPelanggan.AutoSize = true;
            this.checkBoxAktifPelanggan.Checked = true;
            this.checkBoxAktifPelanggan.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxAktifPelanggan.Location = new System.Drawing.Point(88, 141);
            this.checkBoxAktifPelanggan.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.checkBoxAktifPelanggan.Name = "checkBoxAktifPelanggan";
            this.checkBoxAktifPelanggan.Size = new System.Drawing.Size(52, 19);
            this.checkBoxAktifPelanggan.TabIndex = 8;
            this.checkBoxAktifPelanggan.Text = "Aktif";
            this.checkBoxAktifPelanggan.UseVisualStyleBackColor = true;
            // 
            // labelCabangPelanggan
            // 
            this.labelCabangPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.labelCabangPelanggan.Name = "labelCabangPelanggan";
            this.labelCabangPelanggan.Size = new System.Drawing.Size(82, 34);
            this.labelCabangPelanggan.TabIndex = 9;
            this.labelCabangPelanggan.Text = "Cabang";
            this.labelCabangPelanggan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // comboBoxCabangPelanggan
            // 
            this.comboBoxCabangPelanggan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.comboBoxCabangPelanggan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCabangPelanggan.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.comboBoxCabangPelanggan.Name = "comboBoxCabangPelanggan";
            this.comboBoxCabangPelanggan.Size = new System.Drawing.Size(362, 23);
            this.comboBoxCabangPelanggan.TabIndex = 10;
            this.comboBoxCabangPelanggan.SelectedIndexChanged += new System.EventHandler(this.comboBoxCabangPelanggan_SelectedIndexChanged);
            // 
            // panelTombolPelanggan
            // 
            this.panelTombolPelanggan.Controls.Add(this.buttonSimpanPelanggan);
            this.panelTombolPelanggan.Controls.Add(this.buttonNonaktifkanPelanggan);
            this.panelTombolPelanggan.Controls.Add(this.buttonBaruPelanggan);
            this.panelTombolPelanggan.Controls.Add(this.buttonHapusPelanggan);
            this.panelTombolPelanggan.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTombolPelanggan.Location = new System.Drawing.Point(16, 246);
            this.panelTombolPelanggan.Name = "panelTombolPelanggan";
            this.panelTombolPelanggan.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panelTombolPelanggan.Size = new System.Drawing.Size(444, 52);
            this.panelTombolPelanggan.TabIndex = 2;
            this.panelTombolPelanggan.WrapContents = false;
            // 
            // buttonSimpanPelanggan
            // 
            this.buttonSimpanPelanggan.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.buttonSimpanPelanggan.FlatAppearance.BorderSize = 0;
            this.buttonSimpanPelanggan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimpanPelanggan.ForeColor = System.Drawing.Color.White;
            this.buttonSimpanPelanggan.Location = new System.Drawing.Point(0, 10);
            this.buttonSimpanPelanggan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.buttonSimpanPelanggan.Name = "buttonSimpanPelanggan";
            this.buttonSimpanPelanggan.Size = new System.Drawing.Size(76, 34);
            this.buttonSimpanPelanggan.TabIndex = 0;
            this.buttonSimpanPelanggan.Text = "Simpan";
            this.buttonSimpanPelanggan.UseVisualStyleBackColor = false;
            this.buttonSimpanPelanggan.Click += new System.EventHandler(this.buttonSimpanPelanggan_Click);
            // 
            // buttonNonaktifkanPelanggan
            // 
            this.buttonNonaktifkanPelanggan.Location = new System.Drawing.Point(84, 10);
            this.buttonNonaktifkanPelanggan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.buttonNonaktifkanPelanggan.Name = "buttonNonaktifkanPelanggan";
            this.buttonNonaktifkanPelanggan.Size = new System.Drawing.Size(92, 34);
            this.buttonNonaktifkanPelanggan.TabIndex = 1;
            this.buttonNonaktifkanPelanggan.Text = "Nonaktifkan";
            this.buttonNonaktifkanPelanggan.UseVisualStyleBackColor = true;
            this.buttonNonaktifkanPelanggan.Click += new System.EventHandler(this.buttonNonaktifkanPelanggan_Click);
            // 
            // buttonBaruPelanggan
            // 
            this.buttonBaruPelanggan.Location = new System.Drawing.Point(184, 10);
            this.buttonBaruPelanggan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.buttonBaruPelanggan.Name = "buttonBaruPelanggan";
            this.buttonBaruPelanggan.Size = new System.Drawing.Size(60, 34);
            this.buttonBaruPelanggan.TabIndex = 2;
            this.buttonBaruPelanggan.Text = "Baru";
            this.buttonBaruPelanggan.UseVisualStyleBackColor = true;
            this.buttonBaruPelanggan.Click += new System.EventHandler(this.buttonBaruPelanggan_Click);
            // 
            // buttonHapusPelanggan
            // 
            this.buttonHapusPelanggan.Location = new System.Drawing.Point(252, 10);
            this.buttonHapusPelanggan.Margin = new System.Windows.Forms.Padding(0);
            this.buttonHapusPelanggan.Name = "buttonHapusPelanggan";
            this.buttonHapusPelanggan.Size = new System.Drawing.Size(60, 34);
            this.buttonHapusPelanggan.TabIndex = 3;
            this.buttonHapusPelanggan.Text = "Hapus";
            this.buttonHapusPelanggan.UseVisualStyleBackColor = true;
            this.buttonHapusPelanggan.Click += new System.EventHandler(this.buttonHapusPelanggan_Click);
            // 
            // labelPesanPelanggan
            // 
            this.labelPesanPelanggan.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelPesanPelanggan.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.labelPesanPelanggan.Location = new System.Drawing.Point(16, 298);
            this.labelPesanPelanggan.Name = "labelPesanPelanggan";
            this.labelPesanPelanggan.Size = new System.Drawing.Size(444, 40);
            this.labelPesanPelanggan.TabIndex = 3;
            // 
            // UcPelanggan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this.splitPelanggan);
            this.Controls.Add(this.panelAtas);
            this.Name = "UcPelanggan";
            this.Size = new System.Drawing.Size(1000, 600);
            this.splitPelanggan.Panel1.ResumeLayout(false);
            this.splitPelanggan.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPelanggan)).EndInit();
            this.splitPelanggan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPelanggan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPoinPelanggan)).EndInit();
            this.panelAtas.ResumeLayout(false);
            this.panelAtas.PerformLayout();
            this.panelDaftar.ResumeLayout(false);
            this.panelDetail.ResumeLayout(false);
            this.tableDetail.ResumeLayout(false);
            this.tableDetail.PerformLayout();
            this.panelTombolPelanggan.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
