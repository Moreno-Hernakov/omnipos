namespace OmniPos.Controls
{
    partial class UcShift
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelKartuAtas;
        private System.Windows.Forms.Panel panelBukaShift;
        private System.Windows.Forms.Label labelJudulBuka;
        private System.Windows.Forms.Label labelInfoBukaShift;
        private System.Windows.Forms.Label labelCabang;
        private System.Windows.Forms.ComboBox comboBoxCabang;
        private System.Windows.Forms.Label labelModalAwal;
        private System.Windows.Forms.NumericUpDown numericUpDownModalAwal;
        private System.Windows.Forms.Button buttonBukaShift;
        private System.Windows.Forms.Panel panelShiftAktif;
        private System.Windows.Forms.Label labelJudulAktif;
        private System.Windows.Forms.Label labelTitleKasir;
        private System.Windows.Forms.Label labelAktifKasir;
        private System.Windows.Forms.Label labelTitleCabang;
        private System.Windows.Forms.Label labelAktifCabang;
        private System.Windows.Forms.Label labelTitleWaktuBuka;
        private System.Windows.Forms.Label labelAktifWaktuBuka;
        private System.Windows.Forms.Label labelTitleModalAktif;
        private System.Windows.Forms.Label labelAktifModalAwal;
        private System.Windows.Forms.Label labelTitleStatusAktif;
        private System.Windows.Forms.Label labelAktifStatus;
        private System.Windows.Forms.Label labelCatatanBlindClose;
        private System.Windows.Forms.Button buttonMulaiTutup;
        private System.Windows.Forms.Panel panelTutupShift;
        private System.Windows.Forms.Label labelJudulTutup;
        private System.Windows.Forms.Label labelInstruksiTutup1;
        private System.Windows.Forms.Label labelInstruksiTutup2;
        private System.Windows.Forms.Label labelUangFisik;
        private System.Windows.Forms.NumericUpDown numericUpDownUangFisik;
        private System.Windows.Forms.Button buttonTutupHitung;
        private System.Windows.Forms.Button buttonBatalTutup;
        private System.Windows.Forms.Panel panelRekapShift;
        private System.Windows.Forms.Label labelJudulRekap;
        private System.Windows.Forms.Label labelTitleRekapModal;
        private System.Windows.Forms.Label labelRekapModal;
        private System.Windows.Forms.Label labelTitleRekapTunai;
        private System.Windows.Forms.Label labelRekapTunai;
        private System.Windows.Forms.Label labelTitleRekapSistem;
        private System.Windows.Forms.Label labelRekapSistem;
        private System.Windows.Forms.Label labelTitleRekapFisik;
        private System.Windows.Forms.Label labelRekapFisik;
        private System.Windows.Forms.Label labelTitleRekapSelisih;
        private System.Windows.Forms.Label labelRekapSelisih;
        private System.Windows.Forms.Label labelTitleRekapNonTunai;
        private System.Windows.Forms.Label labelRekapNonTunai;
        private System.Windows.Forms.Button buttonCetakRekap;
        private System.Windows.Forms.Button buttonSelesaiRekap;
        private System.Windows.Forms.Panel panelJarak;
        private System.Windows.Forms.Panel panelRiwayat;
        private System.Windows.Forms.Label labelJudulRiwayat;
        private System.Windows.Forms.Label labelRiwayatKosong;
        private System.Windows.Forms.DataGridView dataGridViewRiwayat;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCabang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colKasir;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuka;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTutup;
        private System.Windows.Forms.DataGridViewTextBoxColumn colModal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSistem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFisik;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSelisih;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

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
            System.Windows.Forms.DataGridViewCellStyle rightCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelKartuAtas = new System.Windows.Forms.Panel();
            this.panelBukaShift = new System.Windows.Forms.Panel();
            this.buttonBukaShift = new System.Windows.Forms.Button();
            this.numericUpDownModalAwal = new System.Windows.Forms.NumericUpDown();
            this.labelModalAwal = new System.Windows.Forms.Label();
            this.comboBoxCabang = new System.Windows.Forms.ComboBox();
            this.labelCabang = new System.Windows.Forms.Label();
            this.labelInfoBukaShift = new System.Windows.Forms.Label();
            this.labelJudulBuka = new System.Windows.Forms.Label();
            this.panelShiftAktif = new System.Windows.Forms.Panel();
            this.buttonMulaiTutup = new System.Windows.Forms.Button();
            this.labelCatatanBlindClose = new System.Windows.Forms.Label();
            this.labelAktifStatus = new System.Windows.Forms.Label();
            this.labelTitleStatusAktif = new System.Windows.Forms.Label();
            this.labelAktifModalAwal = new System.Windows.Forms.Label();
            this.labelTitleModalAktif = new System.Windows.Forms.Label();
            this.labelAktifWaktuBuka = new System.Windows.Forms.Label();
            this.labelTitleWaktuBuka = new System.Windows.Forms.Label();
            this.labelAktifCabang = new System.Windows.Forms.Label();
            this.labelTitleCabang = new System.Windows.Forms.Label();
            this.labelAktifKasir = new System.Windows.Forms.Label();
            this.labelTitleKasir = new System.Windows.Forms.Label();
            this.labelJudulAktif = new System.Windows.Forms.Label();
            this.panelTutupShift = new System.Windows.Forms.Panel();
            this.buttonBatalTutup = new System.Windows.Forms.Button();
            this.buttonTutupHitung = new System.Windows.Forms.Button();
            this.numericUpDownUangFisik = new System.Windows.Forms.NumericUpDown();
            this.labelUangFisik = new System.Windows.Forms.Label();
            this.labelInstruksiTutup2 = new System.Windows.Forms.Label();
            this.labelInstruksiTutup1 = new System.Windows.Forms.Label();
            this.labelJudulTutup = new System.Windows.Forms.Label();
            this.panelRekapShift = new System.Windows.Forms.Panel();
            this.buttonSelesaiRekap = new System.Windows.Forms.Button();
            this.buttonCetakRekap = new System.Windows.Forms.Button();
            this.labelRekapNonTunai = new System.Windows.Forms.Label();
            this.labelTitleRekapNonTunai = new System.Windows.Forms.Label();
            this.labelRekapSelisih = new System.Windows.Forms.Label();
            this.labelTitleRekapSelisih = new System.Windows.Forms.Label();
            this.labelRekapFisik = new System.Windows.Forms.Label();
            this.labelTitleRekapFisik = new System.Windows.Forms.Label();
            this.labelRekapSistem = new System.Windows.Forms.Label();
            this.labelTitleRekapSistem = new System.Windows.Forms.Label();
            this.labelRekapTunai = new System.Windows.Forms.Label();
            this.labelTitleRekapTunai = new System.Windows.Forms.Label();
            this.labelRekapModal = new System.Windows.Forms.Label();
            this.labelTitleRekapModal = new System.Windows.Forms.Label();
            this.labelJudulRekap = new System.Windows.Forms.Label();
            this.panelJarak = new System.Windows.Forms.Panel();
            this.panelRiwayat = new System.Windows.Forms.Panel();
            this.dataGridViewRiwayat = new System.Windows.Forms.DataGridView();
            this.colCabang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colKasir = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuka = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTutup = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colModal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSistem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFisik = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSelisih = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelRiwayatKosong = new System.Windows.Forms.Label();
            this.labelJudulRiwayat = new System.Windows.Forms.Label();
            this.panelKartuAtas.SuspendLayout();
            this.panelBukaShift.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownModalAwal)).BeginInit();
            this.panelShiftAktif.SuspendLayout();
            this.panelTutupShift.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownUangFisik)).BeginInit();
            this.panelRekapShift.SuspendLayout();
            this.panelRiwayat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRiwayat)).BeginInit();
            this.SuspendLayout();
            // 
            // panelKartuAtas
            // 
            this.panelKartuAtas.BackColor = System.Drawing.Color.White;
            this.panelKartuAtas.Controls.Add(this.panelRekapShift);
            this.panelKartuAtas.Controls.Add(this.panelTutupShift);
            this.panelKartuAtas.Controls.Add(this.panelShiftAktif);
            this.panelKartuAtas.Controls.Add(this.panelBukaShift);
            this.panelKartuAtas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelKartuAtas.Location = new System.Drawing.Point(0, 0);
            this.panelKartuAtas.Name = "panelKartuAtas";
            this.panelKartuAtas.Size = new System.Drawing.Size(960, 304);
            this.panelKartuAtas.TabIndex = 0;
            // 
            // panelBukaShift
            // 
            this.panelBukaShift.BackColor = System.Drawing.Color.White;
            this.panelBukaShift.Controls.Add(this.buttonBukaShift);
            this.panelBukaShift.Controls.Add(this.numericUpDownModalAwal);
            this.panelBukaShift.Controls.Add(this.labelModalAwal);
            this.panelBukaShift.Controls.Add(this.comboBoxCabang);
            this.panelBukaShift.Controls.Add(this.labelCabang);
            this.panelBukaShift.Controls.Add(this.labelInfoBukaShift);
            this.panelBukaShift.Controls.Add(this.labelJudulBuka);
            this.panelBukaShift.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBukaShift.Location = new System.Drawing.Point(0, 0);
            this.panelBukaShift.Name = "panelBukaShift";
            this.panelBukaShift.Size = new System.Drawing.Size(960, 304);
            this.panelBukaShift.TabIndex = 0;
            // 
            // labelJudulBuka
            // 
            this.labelJudulBuka.AutoSize = true;
            this.labelJudulBuka.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelJudulBuka.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulBuka.Location = new System.Drawing.Point(24, 20);
            this.labelJudulBuka.Name = "labelJudulBuka";
            this.labelJudulBuka.Size = new System.Drawing.Size(87, 21);
            this.labelJudulBuka.TabIndex = 0;
            this.labelJudulBuka.Text = "Buka Shift";
            // 
            // labelInfoBukaShift
            // 
            this.labelInfoBukaShift.AutoSize = true;
            this.labelInfoBukaShift.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelInfoBukaShift.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelInfoBukaShift.Location = new System.Drawing.Point(24, 52);
            this.labelInfoBukaShift.Name = "labelInfoBukaShift";
            this.labelInfoBukaShift.Size = new System.Drawing.Size(262, 17);
            this.labelInfoBukaShift.TabIndex = 1;
            this.labelInfoBukaShift.Text = "Belum ada shift terbuka untuk pengguna ini.";
            // 
            // labelCabang
            // 
            this.labelCabang.AutoSize = true;
            this.labelCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelCabang.Location = new System.Drawing.Point(24, 96);
            this.labelCabang.Name = "labelCabang";
            this.labelCabang.Size = new System.Drawing.Size(55, 17);
            this.labelCabang.TabIndex = 2;
            this.labelCabang.Text = "Cabang";
            // 
            // comboBoxCabang
            // 
            this.comboBoxCabang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxCabang.FormattingEnabled = true;
            this.comboBoxCabang.Location = new System.Drawing.Point(168, 92);
            this.comboBoxCabang.Name = "comboBoxCabang";
            this.comboBoxCabang.Size = new System.Drawing.Size(280, 24);
            this.comboBoxCabang.TabIndex = 3;
            // 
            // labelModalAwal
            // 
            this.labelModalAwal.AutoSize = true;
            this.labelModalAwal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelModalAwal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelModalAwal.Location = new System.Drawing.Point(24, 140);
            this.labelModalAwal.Name = "labelModalAwal";
            this.labelModalAwal.Size = new System.Drawing.Size(102, 17);
            this.labelModalAwal.TabIndex = 4;
            this.labelModalAwal.Text = "Modal awal (Rp)";
            // 
            // numericUpDownModalAwal
            // 
            this.numericUpDownModalAwal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDownModalAwal.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numericUpDownModalAwal.Location = new System.Drawing.Point(168, 136);
            this.numericUpDownModalAwal.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numericUpDownModalAwal.Name = "numericUpDownModalAwal";
            this.numericUpDownModalAwal.Size = new System.Drawing.Size(280, 24);
            this.numericUpDownModalAwal.TabIndex = 5;
            this.numericUpDownModalAwal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericUpDownModalAwal.ThousandsSeparator = true;
            // 
            // buttonBukaShift
            // 
            this.buttonBukaShift.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonBukaShift.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBukaShift.FlatAppearance.BorderSize = 0;
            this.buttonBukaShift.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonBukaShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBukaShift.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonBukaShift.ForeColor = System.Drawing.Color.White;
            this.buttonBukaShift.Location = new System.Drawing.Point(168, 188);
            this.buttonBukaShift.Name = "buttonBukaShift";
            this.buttonBukaShift.Size = new System.Drawing.Size(160, 40);
            this.buttonBukaShift.TabIndex = 6;
            this.buttonBukaShift.Text = "Buka Shift";
            this.buttonBukaShift.UseVisualStyleBackColor = false;
            this.buttonBukaShift.Click += new System.EventHandler(this.buttonBukaShift_Click);
            // 
            // panelShiftAktif
            // 
            this.panelShiftAktif.BackColor = System.Drawing.Color.White;
            this.panelShiftAktif.Controls.Add(this.buttonMulaiTutup);
            this.panelShiftAktif.Controls.Add(this.labelCatatanBlindClose);
            this.panelShiftAktif.Controls.Add(this.labelAktifStatus);
            this.panelShiftAktif.Controls.Add(this.labelTitleStatusAktif);
            this.panelShiftAktif.Controls.Add(this.labelAktifModalAwal);
            this.panelShiftAktif.Controls.Add(this.labelTitleModalAktif);
            this.panelShiftAktif.Controls.Add(this.labelAktifWaktuBuka);
            this.panelShiftAktif.Controls.Add(this.labelTitleWaktuBuka);
            this.panelShiftAktif.Controls.Add(this.labelAktifCabang);
            this.panelShiftAktif.Controls.Add(this.labelTitleCabang);
            this.panelShiftAktif.Controls.Add(this.labelAktifKasir);
            this.panelShiftAktif.Controls.Add(this.labelTitleKasir);
            this.panelShiftAktif.Controls.Add(this.labelJudulAktif);
            this.panelShiftAktif.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelShiftAktif.Location = new System.Drawing.Point(0, 0);
            this.panelShiftAktif.Name = "panelShiftAktif";
            this.panelShiftAktif.Size = new System.Drawing.Size(960, 304);
            this.panelShiftAktif.TabIndex = 1;
            this.panelShiftAktif.Visible = false;
            // 
            // labelJudulAktif
            // 
            this.labelJudulAktif.AutoSize = true;
            this.labelJudulAktif.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelJudulAktif.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulAktif.Location = new System.Drawing.Point(24, 20);
            this.labelJudulAktif.Name = "labelJudulAktif";
            this.labelJudulAktif.Size = new System.Drawing.Size(87, 21);
            this.labelJudulAktif.TabIndex = 0;
            this.labelJudulAktif.Text = "Shift Aktif";
            // 
            // labelTitleKasir
            // 
            this.labelTitleKasir.AutoSize = true;
            this.labelTitleKasir.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleKasir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleKasir.Location = new System.Drawing.Point(24, 56);
            this.labelTitleKasir.Name = "labelTitleKasir";
            this.labelTitleKasir.Size = new System.Drawing.Size(37, 17);
            this.labelTitleKasir.TabIndex = 1;
            this.labelTitleKasir.Text = "Kasir";
            // 
            // labelAktifKasir
            // 
            this.labelAktifKasir.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelAktifKasir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelAktifKasir.Location = new System.Drawing.Point(220, 56);
            this.labelAktifKasir.Name = "labelAktifKasir";
            this.labelAktifKasir.Size = new System.Drawing.Size(320, 20);
            this.labelAktifKasir.TabIndex = 2;
            this.labelAktifKasir.Text = "-";
            this.labelAktifKasir.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleCabang
            // 
            this.labelTitleCabang.AutoSize = true;
            this.labelTitleCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleCabang.Location = new System.Drawing.Point(24, 84);
            this.labelTitleCabang.Name = "labelTitleCabang";
            this.labelTitleCabang.Size = new System.Drawing.Size(55, 17);
            this.labelTitleCabang.TabIndex = 3;
            this.labelTitleCabang.Text = "Cabang";
            // 
            // labelAktifCabang
            // 
            this.labelAktifCabang.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelAktifCabang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelAktifCabang.Location = new System.Drawing.Point(220, 84);
            this.labelAktifCabang.Name = "labelAktifCabang";
            this.labelAktifCabang.Size = new System.Drawing.Size(320, 20);
            this.labelAktifCabang.TabIndex = 4;
            this.labelAktifCabang.Text = "-";
            this.labelAktifCabang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleWaktuBuka
            // 
            this.labelTitleWaktuBuka.AutoSize = true;
            this.labelTitleWaktuBuka.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleWaktuBuka.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleWaktuBuka.Location = new System.Drawing.Point(24, 112);
            this.labelTitleWaktuBuka.Name = "labelTitleWaktuBuka";
            this.labelTitleWaktuBuka.Size = new System.Drawing.Size(50, 17);
            this.labelTitleWaktuBuka.TabIndex = 5;
            this.labelTitleWaktuBuka.Text = "Dibuka";
            // 
            // labelAktifWaktuBuka
            // 
            this.labelAktifWaktuBuka.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelAktifWaktuBuka.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelAktifWaktuBuka.Location = new System.Drawing.Point(220, 112);
            this.labelAktifWaktuBuka.Name = "labelAktifWaktuBuka";
            this.labelAktifWaktuBuka.Size = new System.Drawing.Size(320, 20);
            this.labelAktifWaktuBuka.TabIndex = 6;
            this.labelAktifWaktuBuka.Text = "-";
            this.labelAktifWaktuBuka.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleModalAktif
            // 
            this.labelTitleModalAktif.AutoSize = true;
            this.labelTitleModalAktif.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleModalAktif.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleModalAktif.Location = new System.Drawing.Point(24, 140);
            this.labelTitleModalAktif.Name = "labelTitleModalAktif";
            this.labelTitleModalAktif.Size = new System.Drawing.Size(75, 17);
            this.labelTitleModalAktif.TabIndex = 7;
            this.labelTitleModalAktif.Text = "Modal awal";
            // 
            // labelAktifModalAwal
            // 
            this.labelAktifModalAwal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelAktifModalAwal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelAktifModalAwal.Location = new System.Drawing.Point(220, 140);
            this.labelAktifModalAwal.Name = "labelAktifModalAwal";
            this.labelAktifModalAwal.Size = new System.Drawing.Size(320, 20);
            this.labelAktifModalAwal.TabIndex = 8;
            this.labelAktifModalAwal.Text = "Rp 0";
            this.labelAktifModalAwal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleStatusAktif
            // 
            this.labelTitleStatusAktif.AutoSize = true;
            this.labelTitleStatusAktif.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleStatusAktif.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleStatusAktif.Location = new System.Drawing.Point(24, 168);
            this.labelTitleStatusAktif.Name = "labelTitleStatusAktif";
            this.labelTitleStatusAktif.Size = new System.Drawing.Size(45, 17);
            this.labelTitleStatusAktif.TabIndex = 9;
            this.labelTitleStatusAktif.Text = "Status";
            // 
            // labelAktifStatus
            // 
            this.labelAktifStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelAktifStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.labelAktifStatus.Location = new System.Drawing.Point(220, 168);
            this.labelAktifStatus.Name = "labelAktifStatus";
            this.labelAktifStatus.Size = new System.Drawing.Size(320, 20);
            this.labelAktifStatus.TabIndex = 10;
            this.labelAktifStatus.Text = "open";
            this.labelAktifStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelCatatanBlindClose
            // 
            this.labelCatatanBlindClose.AutoSize = true;
            this.labelCatatanBlindClose.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelCatatanBlindClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelCatatanBlindClose.Location = new System.Drawing.Point(24, 206);
            this.labelCatatanBlindClose.Name = "labelCatatanBlindClose";
            this.labelCatatanBlindClose.Size = new System.Drawing.Size(392, 15);
            this.labelCatatanBlindClose.TabIndex = 11;
            this.labelCatatanBlindClose.Text = "Saldo sistem disembunyikan sampai shift ditutup (blind close).";
            // 
            // buttonMulaiTutup
            // 
            this.buttonMulaiTutup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonMulaiTutup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMulaiTutup.FlatAppearance.BorderSize = 0;
            this.buttonMulaiTutup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonMulaiTutup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMulaiTutup.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonMulaiTutup.ForeColor = System.Drawing.Color.White;
            this.buttonMulaiTutup.Location = new System.Drawing.Point(24, 238);
            this.buttonMulaiTutup.Name = "buttonMulaiTutup";
            this.buttonMulaiTutup.Size = new System.Drawing.Size(160, 40);
            this.buttonMulaiTutup.TabIndex = 12;
            this.buttonMulaiTutup.Text = "Tutup Shift";
            this.buttonMulaiTutup.UseVisualStyleBackColor = false;
            this.buttonMulaiTutup.Click += new System.EventHandler(this.buttonMulaiTutup_Click);
            // 
            // panelTutupShift
            // 
            this.panelTutupShift.BackColor = System.Drawing.Color.White;
            this.panelTutupShift.Controls.Add(this.buttonBatalTutup);
            this.panelTutupShift.Controls.Add(this.buttonTutupHitung);
            this.panelTutupShift.Controls.Add(this.numericUpDownUangFisik);
            this.panelTutupShift.Controls.Add(this.labelUangFisik);
            this.panelTutupShift.Controls.Add(this.labelInstruksiTutup2);
            this.panelTutupShift.Controls.Add(this.labelInstruksiTutup1);
            this.panelTutupShift.Controls.Add(this.labelJudulTutup);
            this.panelTutupShift.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTutupShift.Location = new System.Drawing.Point(0, 0);
            this.panelTutupShift.Name = "panelTutupShift";
            this.panelTutupShift.Size = new System.Drawing.Size(960, 304);
            this.panelTutupShift.TabIndex = 2;
            this.panelTutupShift.Visible = false;
            // 
            // labelJudulTutup
            // 
            this.labelJudulTutup.AutoSize = true;
            this.labelJudulTutup.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelJudulTutup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulTutup.Location = new System.Drawing.Point(24, 20);
            this.labelJudulTutup.Name = "labelJudulTutup";
            this.labelJudulTutup.Size = new System.Drawing.Size(198, 21);
            this.labelJudulTutup.TabIndex = 0;
            this.labelJudulTutup.Text = "Tutup Shift (Blind Close)";
            // 
            // labelInstruksiTutup1
            // 
            this.labelInstruksiTutup1.AutoSize = true;
            this.labelInstruksiTutup1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelInstruksiTutup1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelInstruksiTutup1.Location = new System.Drawing.Point(24, 54);
            this.labelInstruksiTutup1.Name = "labelInstruksiTutup1";
            this.labelInstruksiTutup1.Size = new System.Drawing.Size(344, 17);
            this.labelInstruksiTutup1.TabIndex = 1;
            this.labelInstruksiTutup1.Text = "Hitung uang tunai fisik di laci, lalu isi nominalnya.";
            // 
            // labelInstruksiTutup2
            // 
            this.labelInstruksiTutup2.AutoSize = true;
            this.labelInstruksiTutup2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelInstruksiTutup2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelInstruksiTutup2.Location = new System.Drawing.Point(24, 78);
            this.labelInstruksiTutup2.Name = "labelInstruksiTutup2";
            this.labelInstruksiTutup2.Size = new System.Drawing.Size(277, 15);
            this.labelInstruksiTutup2.TabIndex = 2;
            this.labelInstruksiTutup2.Text = "Saldo sistem baru tampil setelah shift ditutup.";
            // 
            // labelUangFisik
            // 
            this.labelUangFisik.AutoSize = true;
            this.labelUangFisik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelUangFisik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelUangFisik.Location = new System.Drawing.Point(24, 124);
            this.labelUangFisik.Name = "labelUangFisik";
            this.labelUangFisik.Size = new System.Drawing.Size(96, 17);
            this.labelUangFisik.TabIndex = 3;
            this.labelUangFisik.Text = "Uang fisik (Rp)";
            // 
            // numericUpDownUangFisik
            // 
            this.numericUpDownUangFisik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDownUangFisik.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numericUpDownUangFisik.Location = new System.Drawing.Point(168, 120);
            this.numericUpDownUangFisik.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numericUpDownUangFisik.Name = "numericUpDownUangFisik";
            this.numericUpDownUangFisik.Size = new System.Drawing.Size(280, 24);
            this.numericUpDownUangFisik.TabIndex = 4;
            this.numericUpDownUangFisik.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numericUpDownUangFisik.ThousandsSeparator = true;
            // 
            // buttonTutupHitung
            // 
            this.buttonTutupHitung.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonTutupHitung.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTutupHitung.FlatAppearance.BorderSize = 0;
            this.buttonTutupHitung.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonTutupHitung.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTutupHitung.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonTutupHitung.ForeColor = System.Drawing.Color.White;
            this.buttonTutupHitung.Location = new System.Drawing.Point(168, 174);
            this.buttonTutupHitung.Name = "buttonTutupHitung";
            this.buttonTutupHitung.Size = new System.Drawing.Size(160, 40);
            this.buttonTutupHitung.TabIndex = 5;
            this.buttonTutupHitung.Text = "Tutup & Hitung";
            this.buttonTutupHitung.UseVisualStyleBackColor = false;
            this.buttonTutupHitung.Click += new System.EventHandler(this.buttonTutupHitung_Click);
            // 
            // buttonBatalTutup
            // 
            this.buttonBatalTutup.BackColor = System.Drawing.Color.White;
            this.buttonBatalTutup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBatalTutup.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonBatalTutup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonBatalTutup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBatalTutup.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonBatalTutup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.buttonBatalTutup.Location = new System.Drawing.Point(340, 174);
            this.buttonBatalTutup.Name = "buttonBatalTutup";
            this.buttonBatalTutup.Size = new System.Drawing.Size(108, 40);
            this.buttonBatalTutup.TabIndex = 6;
            this.buttonBatalTutup.Text = "Batal";
            this.buttonBatalTutup.UseVisualStyleBackColor = false;
            this.buttonBatalTutup.Click += new System.EventHandler(this.buttonBatalTutup_Click);
            // 
            // panelRekapShift
            // 
            this.panelRekapShift.BackColor = System.Drawing.Color.White;
            this.panelRekapShift.Controls.Add(this.buttonSelesaiRekap);
            this.panelRekapShift.Controls.Add(this.buttonCetakRekap);
            this.panelRekapShift.Controls.Add(this.labelRekapNonTunai);
            this.panelRekapShift.Controls.Add(this.labelTitleRekapNonTunai);
            this.panelRekapShift.Controls.Add(this.labelRekapSelisih);
            this.panelRekapShift.Controls.Add(this.labelTitleRekapSelisih);
            this.panelRekapShift.Controls.Add(this.labelRekapFisik);
            this.panelRekapShift.Controls.Add(this.labelTitleRekapFisik);
            this.panelRekapShift.Controls.Add(this.labelRekapSistem);
            this.panelRekapShift.Controls.Add(this.labelTitleRekapSistem);
            this.panelRekapShift.Controls.Add(this.labelRekapTunai);
            this.panelRekapShift.Controls.Add(this.labelTitleRekapTunai);
            this.panelRekapShift.Controls.Add(this.labelRekapModal);
            this.panelRekapShift.Controls.Add(this.labelTitleRekapModal);
            this.panelRekapShift.Controls.Add(this.labelJudulRekap);
            this.panelRekapShift.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRekapShift.Location = new System.Drawing.Point(0, 0);
            this.panelRekapShift.Name = "panelRekapShift";
            this.panelRekapShift.Size = new System.Drawing.Size(960, 304);
            this.panelRekapShift.TabIndex = 3;
            this.panelRekapShift.Visible = false;
            // 
            // labelJudulRekap
            // 
            this.labelJudulRekap.AutoSize = true;
            this.labelJudulRekap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.labelJudulRekap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulRekap.Location = new System.Drawing.Point(24, 20);
            this.labelJudulRekap.Name = "labelJudulRekap";
            this.labelJudulRekap.Size = new System.Drawing.Size(100, 21);
            this.labelJudulRekap.TabIndex = 0;
            this.labelJudulRekap.Text = "Rekap Shift";
            // 
            // labelTitleRekapModal
            // 
            this.labelTitleRekapModal.AutoSize = true;
            this.labelTitleRekapModal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleRekapModal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleRekapModal.Location = new System.Drawing.Point(24, 54);
            this.labelTitleRekapModal.Name = "labelTitleRekapModal";
            this.labelTitleRekapModal.Size = new System.Drawing.Size(75, 17);
            this.labelTitleRekapModal.TabIndex = 1;
            this.labelTitleRekapModal.Text = "Modal awal";
            // 
            // labelRekapModal
            // 
            this.labelRekapModal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelRekapModal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelRekapModal.Location = new System.Drawing.Point(260, 54);
            this.labelRekapModal.Name = "labelRekapModal";
            this.labelRekapModal.Size = new System.Drawing.Size(300, 20);
            this.labelRekapModal.TabIndex = 2;
            this.labelRekapModal.Text = "Rp 0";
            this.labelRekapModal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleRekapTunai
            // 
            this.labelTitleRekapTunai.AutoSize = true;
            this.labelTitleRekapTunai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleRekapTunai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleRekapTunai.Location = new System.Drawing.Point(24, 82);
            this.labelTitleRekapTunai.Name = "labelTitleRekapTunai";
            this.labelTitleRekapTunai.Size = new System.Drawing.Size(142, 17);
            this.labelTitleRekapTunai.TabIndex = 3;
            this.labelTitleRekapTunai.Text = "Total tunai (shift ini)";
            // 
            // labelRekapTunai
            // 
            this.labelRekapTunai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelRekapTunai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelRekapTunai.Location = new System.Drawing.Point(260, 82);
            this.labelRekapTunai.Name = "labelRekapTunai";
            this.labelRekapTunai.Size = new System.Drawing.Size(300, 20);
            this.labelRekapTunai.TabIndex = 4;
            this.labelRekapTunai.Text = "Rp 0";
            this.labelRekapTunai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleRekapSistem
            // 
            this.labelTitleRekapSistem.AutoSize = true;
            this.labelTitleRekapSistem.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleRekapSistem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleRekapSistem.Location = new System.Drawing.Point(24, 110);
            this.labelTitleRekapSistem.Name = "labelTitleRekapSistem";
            this.labelTitleRekapSistem.Size = new System.Drawing.Size(181, 17);
            this.labelTitleRekapSistem.TabIndex = 5;
            this.labelTitleRekapSistem.Text = "Uang sistem (modal + tunai)";
            // 
            // labelRekapSistem
            // 
            this.labelRekapSistem.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelRekapSistem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelRekapSistem.Location = new System.Drawing.Point(260, 110);
            this.labelRekapSistem.Name = "labelRekapSistem";
            this.labelRekapSistem.Size = new System.Drawing.Size(300, 20);
            this.labelRekapSistem.TabIndex = 6;
            this.labelRekapSistem.Text = "Rp 0";
            this.labelRekapSistem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleRekapFisik
            // 
            this.labelTitleRekapFisik.AutoSize = true;
            this.labelTitleRekapFisik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleRekapFisik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleRekapFisik.Location = new System.Drawing.Point(24, 138);
            this.labelTitleRekapFisik.Name = "labelTitleRekapFisik";
            this.labelTitleRekapFisik.Size = new System.Drawing.Size(65, 17);
            this.labelTitleRekapFisik.TabIndex = 7;
            this.labelTitleRekapFisik.Text = "Uang fisik";
            // 
            // labelRekapFisik
            // 
            this.labelRekapFisik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelRekapFisik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelRekapFisik.Location = new System.Drawing.Point(260, 138);
            this.labelRekapFisik.Name = "labelRekapFisik";
            this.labelRekapFisik.Size = new System.Drawing.Size(300, 20);
            this.labelRekapFisik.TabIndex = 8;
            this.labelRekapFisik.Text = "Rp 0";
            this.labelRekapFisik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleRekapSelisih
            // 
            this.labelTitleRekapSelisih.AutoSize = true;
            this.labelTitleRekapSelisih.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleRekapSelisih.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleRekapSelisih.Location = new System.Drawing.Point(24, 166);
            this.labelTitleRekapSelisih.Name = "labelTitleRekapSelisih";
            this.labelTitleRekapSelisih.Size = new System.Drawing.Size(145, 17);
            this.labelTitleRekapSelisih.TabIndex = 9;
            this.labelTitleRekapSelisih.Text = "Selisih (fisik - sistem)";
            // 
            // labelRekapSelisih
            // 
            this.labelRekapSelisih.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelRekapSelisih.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(120)))), ((int)(((byte)(87)))));
            this.labelRekapSelisih.Location = new System.Drawing.Point(260, 166);
            this.labelRekapSelisih.Name = "labelRekapSelisih";
            this.labelRekapSelisih.Size = new System.Drawing.Size(300, 20);
            this.labelRekapSelisih.TabIndex = 10;
            this.labelRekapSelisih.Text = "Rp 0 (cocok)";
            this.labelRekapSelisih.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelTitleRekapNonTunai
            // 
            this.labelTitleRekapNonTunai.AutoSize = true;
            this.labelTitleRekapNonTunai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTitleRekapNonTunai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelTitleRekapNonTunai.Location = new System.Drawing.Point(24, 194);
            this.labelTitleRekapNonTunai.Name = "labelTitleRekapNonTunai";
            this.labelTitleRekapNonTunai.Size = new System.Drawing.Size(198, 17);
            this.labelTitleRekapNonTunai.TabIndex = 11;
            this.labelTitleRekapNonTunai.Text = "Total non-tunai (QRIS/transfer)";
            // 
            // labelRekapNonTunai
            // 
            this.labelRekapNonTunai.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelRekapNonTunai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelRekapNonTunai.Location = new System.Drawing.Point(260, 194);
            this.labelRekapNonTunai.Name = "labelRekapNonTunai";
            this.labelRekapNonTunai.Size = new System.Drawing.Size(300, 20);
            this.labelRekapNonTunai.TabIndex = 12;
            this.labelRekapNonTunai.Text = "Rp 0";
            this.labelRekapNonTunai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // buttonCetakRekap
            // 
            this.buttonCetakRekap.BackColor = System.Drawing.Color.White;
            this.buttonCetakRekap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCetakRekap.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonCetakRekap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonCetakRekap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCetakRekap.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonCetakRekap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.buttonCetakRekap.Location = new System.Drawing.Point(24, 238);
            this.buttonCetakRekap.Name = "buttonCetakRekap";
            this.buttonCetakRekap.Size = new System.Drawing.Size(160, 40);
            this.buttonCetakRekap.TabIndex = 13;
            this.buttonCetakRekap.Text = "Cetak Rekap PDF";
            this.buttonCetakRekap.UseVisualStyleBackColor = false;
            this.buttonCetakRekap.Click += new System.EventHandler(this.buttonCetakRekap_Click);
            // 
            // buttonSelesaiRekap
            // 
            this.buttonSelesaiRekap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonSelesaiRekap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSelesaiRekap.FlatAppearance.BorderSize = 0;
            this.buttonSelesaiRekap.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonSelesaiRekap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSelesaiRekap.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSelesaiRekap.ForeColor = System.Drawing.Color.White;
            this.buttonSelesaiRekap.Location = new System.Drawing.Point(196, 238);
            this.buttonSelesaiRekap.Name = "buttonSelesaiRekap";
            this.buttonSelesaiRekap.Size = new System.Drawing.Size(140, 40);
            this.buttonSelesaiRekap.TabIndex = 14;
            this.buttonSelesaiRekap.Text = "Selesai";
            this.buttonSelesaiRekap.UseVisualStyleBackColor = false;
            this.buttonSelesaiRekap.Click += new System.EventHandler(this.buttonSelesaiRekap_Click);
            // 
            // panelJarak
            // 
            this.panelJarak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelJarak.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelJarak.Location = new System.Drawing.Point(0, 304);
            this.panelJarak.Name = "panelJarak";
            this.panelJarak.Size = new System.Drawing.Size(960, 16);
            this.panelJarak.TabIndex = 1;
            // 
            // panelRiwayat
            // 
            this.panelRiwayat.BackColor = System.Drawing.Color.White;
            this.panelRiwayat.Controls.Add(this.dataGridViewRiwayat);
            this.panelRiwayat.Controls.Add(this.labelRiwayatKosong);
            this.panelRiwayat.Controls.Add(this.labelJudulRiwayat);
            this.panelRiwayat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRiwayat.Location = new System.Drawing.Point(0, 320);
            this.panelRiwayat.Name = "panelRiwayat";
            this.panelRiwayat.Padding = new System.Windows.Forms.Padding(20);
            this.panelRiwayat.Size = new System.Drawing.Size(960, 320);
            this.panelRiwayat.TabIndex = 2;
            // 
            // labelJudulRiwayat
            // 
            this.labelJudulRiwayat.AutoSize = false;
            this.labelJudulRiwayat.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelJudulRiwayat.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.labelJudulRiwayat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulRiwayat.Location = new System.Drawing.Point(20, 20);
            this.labelJudulRiwayat.Name = "labelJudulRiwayat";
            this.labelJudulRiwayat.Size = new System.Drawing.Size(920, 30);
            this.labelJudulRiwayat.TabIndex = 0;
            this.labelJudulRiwayat.Text = "Riwayat Shift";
            // 
            // labelRiwayatKosong
            // 
            this.labelRiwayatKosong.AutoSize = false;
            this.labelRiwayatKosong.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelRiwayatKosong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelRiwayatKosong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelRiwayatKosong.Location = new System.Drawing.Point(20, 50);
            this.labelRiwayatKosong.Name = "labelRiwayatKosong";
            this.labelRiwayatKosong.Size = new System.Drawing.Size(920, 28);
            this.labelRiwayatKosong.TabIndex = 1;
            this.labelRiwayatKosong.Text = "Belum ada riwayat shift.";
            this.labelRiwayatKosong.Visible = false;
            // 
            // dataGridViewRiwayat
            // 
            this.dataGridViewRiwayat.AllowUserToAddRows = false;
            this.dataGridViewRiwayat.AllowUserToDeleteRows = false;
            this.dataGridViewRiwayat.AllowUserToResizeRows = false;
            this.dataGridViewRiwayat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewRiwayat.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewRiwayat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewRiwayat.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.dataGridViewRiwayat.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dataGridViewRiwayat.ColumnHeadersHeight = 34;
            this.dataGridViewRiwayat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewRiwayat.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCabang,
            this.colKasir,
            this.colBuka,
            this.colTutup,
            this.colModal,
            this.colSistem,
            this.colFisik,
            this.colSelisih,
            this.colStatus});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dataGridViewRiwayat.DefaultCellStyle = cellStyle;
            this.dataGridViewRiwayat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewRiwayat.EnableHeadersVisualStyles = false;
            this.dataGridViewRiwayat.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewRiwayat.Location = new System.Drawing.Point(20, 78);
            this.dataGridViewRiwayat.MultiSelect = false;
            this.dataGridViewRiwayat.Name = "dataGridViewRiwayat";
            this.dataGridViewRiwayat.ReadOnly = true;
            this.dataGridViewRiwayat.RowHeadersVisible = false;
            this.dataGridViewRiwayat.RowTemplate.Height = 30;
            this.dataGridViewRiwayat.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRiwayat.Size = new System.Drawing.Size(920, 222);
            this.dataGridViewRiwayat.TabIndex = 2;
            // 
            // rightCellStyle
            // 
            rightCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // colCabang
            // 
            this.colCabang.FillWeight = 13F;
            this.colCabang.HeaderText = "Cabang";
            this.colCabang.Name = "colCabang";
            this.colCabang.ReadOnly = true;
            // 
            // colKasir
            // 
            this.colKasir.FillWeight = 14F;
            this.colKasir.HeaderText = "Kasir";
            this.colKasir.Name = "colKasir";
            this.colKasir.ReadOnly = true;
            // 
            // colBuka
            // 
            this.colBuka.FillWeight = 11F;
            this.colBuka.HeaderText = "Buka";
            this.colBuka.Name = "colBuka";
            this.colBuka.ReadOnly = true;
            // 
            // colTutup
            // 
            this.colTutup.FillWeight = 11F;
            this.colTutup.HeaderText = "Tutup";
            this.colTutup.Name = "colTutup";
            this.colTutup.ReadOnly = true;
            // 
            // colModal
            // 
            this.colModal.DefaultCellStyle = rightCellStyle;
            this.colModal.FillWeight = 10F;
            this.colModal.HeaderText = "Modal";
            this.colModal.Name = "colModal";
            this.colModal.ReadOnly = true;
            // 
            // colSistem
            // 
            this.colSistem.DefaultCellStyle = rightCellStyle;
            this.colSistem.FillWeight = 10F;
            this.colSistem.HeaderText = "Sistem";
            this.colSistem.Name = "colSistem";
            this.colSistem.ReadOnly = true;
            // 
            // colFisik
            // 
            this.colFisik.DefaultCellStyle = rightCellStyle;
            this.colFisik.FillWeight = 10F;
            this.colFisik.HeaderText = "Fisik";
            this.colFisik.Name = "colFisik";
            this.colFisik.ReadOnly = true;
            // 
            // colSelisih
            // 
            this.colSelisih.DefaultCellStyle = rightCellStyle;
            this.colSelisih.FillWeight = 11F;
            this.colSelisih.HeaderText = "Selisih";
            this.colSelisih.Name = "colSelisih";
            this.colSelisih.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 8F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // UcShift
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.panelRiwayat);
            this.Controls.Add(this.panelJarak);
            this.Controls.Add(this.panelKartuAtas);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcShift";
            this.Size = new System.Drawing.Size(960, 640);
            this.panelKartuAtas.ResumeLayout(false);
            this.panelBukaShift.ResumeLayout(false);
            this.panelBukaShift.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownModalAwal)).EndInit();
            this.panelShiftAktif.ResumeLayout(false);
            this.panelShiftAktif.PerformLayout();
            this.panelTutupShift.ResumeLayout(false);
            this.panelTutupShift.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownUangFisik)).EndInit();
            this.panelRekapShift.ResumeLayout(false);
            this.panelRekapShift.PerformLayout();
            this.panelRiwayat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRiwayat)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
