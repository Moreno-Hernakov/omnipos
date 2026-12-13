namespace OmniPos.Forms
{
    partial class DaftarNotaForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.Label labelTanggal;
        private System.Windows.Forms.DateTimePicker dateTimePickerTanggal;
        private System.Windows.Forms.Label labelHalaman;
        private System.Windows.Forms.NumericUpDown numericUpDownHalaman;
        private System.Windows.Forms.Button buttonMuat;
        private System.Windows.Forms.Panel panelGarisFilter;
        private System.Windows.Forms.Panel panelDaftar;
        private System.Windows.Forms.Label labelKosong;
        private System.Windows.Forms.DataGridView dataGridViewNota;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNomorNota;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWaktu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPelanggan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.Panel panelBawah;
        private System.Windows.Forms.Panel panelGarisBawah;
        private System.Windows.Forms.Button buttonBukaLunasi;
        private System.Windows.Forms.Button buttonCetakUlang;
        private System.Windows.Forms.Button buttonVoid;
        private System.Windows.Forms.Button buttonTutup;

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
            this.panelFilter = new System.Windows.Forms.Panel();
            this.panelGarisFilter = new System.Windows.Forms.Panel();
            this.numericUpDownHalaman = new System.Windows.Forms.NumericUpDown();
            this.labelHalaman = new System.Windows.Forms.Label();
            this.buttonMuat = new System.Windows.Forms.Button();
            this.dateTimePickerTanggal = new System.Windows.Forms.DateTimePicker();
            this.labelTanggal = new System.Windows.Forms.Label();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.panelDaftar = new System.Windows.Forms.Panel();
            this.dataGridViewNota = new System.Windows.Forms.DataGridView();
            this.colNomorNota = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWaktu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.labelKosong = new System.Windows.Forms.Label();
            this.panelBawah = new System.Windows.Forms.Panel();
            this.buttonTutup = new System.Windows.Forms.Button();
            this.buttonVoid = new System.Windows.Forms.Button();
            this.buttonCetakUlang = new System.Windows.Forms.Button();
            this.buttonBukaLunasi = new System.Windows.Forms.Button();
            this.panelGarisBawah = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHalaman)).BeginInit();
            this.panelFilter.SuspendLayout();
            this.panelDaftar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNota)).BeginInit();
            this.panelBawah.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.BackColor = System.Drawing.Color.White;
            this.panelFilter.Controls.Add(this.numericUpDownHalaman);
            this.panelFilter.Controls.Add(this.labelHalaman);
            this.panelFilter.Controls.Add(this.buttonMuat);
            this.panelFilter.Controls.Add(this.dateTimePickerTanggal);
            this.panelFilter.Controls.Add(this.labelTanggal);
            this.panelFilter.Controls.Add(this.comboBoxStatus);
            this.panelFilter.Controls.Add(this.labelStatus);
            this.panelFilter.Controls.Add(this.panelGarisFilter);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(860, 56);
            this.panelFilter.TabIndex = 0;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelStatus.Location = new System.Drawing.Point(16, 18);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(45, 17);
            this.labelStatus.TabIndex = 0;
            this.labelStatus.Text = "Status";
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Items.AddRange(new object[] {
            "hold",
            "paid",
            "void",
            "Semua"});
            this.comboBoxStatus.Location = new System.Drawing.Point(68, 14);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(130, 24);
            this.comboBoxStatus.TabIndex = 1;
            // 
            // labelTanggal
            // 
            this.labelTanggal.AutoSize = true;
            this.labelTanggal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelTanggal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelTanggal.Location = new System.Drawing.Point(220, 18);
            this.labelTanggal.Name = "labelTanggal";
            this.labelTanggal.Size = new System.Drawing.Size(55, 17);
            this.labelTanggal.TabIndex = 2;
            this.labelTanggal.Text = "Tanggal";
            // 
            // dateTimePickerTanggal
            // 
            this.dateTimePickerTanggal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dateTimePickerTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerTanggal.Location = new System.Drawing.Point(282, 14);
            this.dateTimePickerTanggal.Name = "dateTimePickerTanggal";
            this.dateTimePickerTanggal.ShowCheckBox = true;
            this.dateTimePickerTanggal.Size = new System.Drawing.Size(150, 24);
            this.dateTimePickerTanggal.TabIndex = 3;
            // 
            // buttonMuat
            // 
            this.buttonMuat.BackColor = System.Drawing.Color.White;
            this.buttonMuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonMuat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonMuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonMuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMuat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonMuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonMuat.Location = new System.Drawing.Point(604, 12);
            this.buttonMuat.Name = "buttonMuat";
            this.buttonMuat.Size = new System.Drawing.Size(96, 30);
            this.buttonMuat.TabIndex = 4;
            this.buttonMuat.Text = "Muat";
            this.buttonMuat.UseVisualStyleBackColor = false;
            this.buttonMuat.Click += new System.EventHandler(this.buttonMuat_Click);
            // 
            // labelHalaman
            // 
            this.labelHalaman.AutoSize = true;
            this.labelHalaman.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelHalaman.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelHalaman.Location = new System.Drawing.Point(448, 18);
            this.labelHalaman.Name = "labelHalaman";
            this.labelHalaman.Size = new System.Drawing.Size(58, 17);
            this.labelHalaman.TabIndex = 4;
            this.labelHalaman.Text = "Halaman";
            // 
            // numericUpDownHalaman
            // 
            this.numericUpDownHalaman.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericUpDownHalaman.Location = new System.Drawing.Point(512, 15);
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
            this.numericUpDownHalaman.Size = new System.Drawing.Size(76, 24);
            this.numericUpDownHalaman.TabIndex = 5;
            this.numericUpDownHalaman.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // panelGarisFilter
            // 
            this.panelGarisFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelGarisFilter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelGarisFilter.Location = new System.Drawing.Point(0, 55);
            this.panelGarisFilter.Name = "panelGarisFilter";
            this.panelGarisFilter.Size = new System.Drawing.Size(860, 1);
            this.panelGarisFilter.TabIndex = 5;
            // 
            // panelDaftar
            // 
            this.panelDaftar.BackColor = System.Drawing.Color.White;
            this.panelDaftar.Controls.Add(this.dataGridViewNota);
            this.panelDaftar.Controls.Add(this.labelKosong);
            this.panelDaftar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDaftar.Location = new System.Drawing.Point(0, 56);
            this.panelDaftar.Name = "panelDaftar";
            this.panelDaftar.Padding = new System.Windows.Forms.Padding(16);
            this.panelDaftar.Size = new System.Drawing.Size(860, 424);
            this.panelDaftar.TabIndex = 1;
            // 
            // labelKosong
            // 
            this.labelKosong.AutoSize = false;
            this.labelKosong.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelKosong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelKosong.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelKosong.Location = new System.Drawing.Point(16, 16);
            this.labelKosong.Name = "labelKosong";
            this.labelKosong.Size = new System.Drawing.Size(828, 30);
            this.labelKosong.TabIndex = 0;
            this.labelKosong.Text = "Tidak ada nota untuk filter ini.";
            this.labelKosong.Visible = false;
            // 
            // dataGridViewNota
            // 
            this.dataGridViewNota.AllowUserToAddRows = false;
            this.dataGridViewNota.AllowUserToDeleteRows = false;
            this.dataGridViewNota.AllowUserToResizeRows = false;
            this.dataGridViewNota.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewNota.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewNota.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewNota.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.dataGridViewNota.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dataGridViewNota.ColumnHeadersHeight = 34;
            this.dataGridViewNota.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dataGridViewNota.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNomorNota,
            this.colWaktu,
            this.colLabel,
            this.colPelanggan,
            this.colTotal,
            this.colStatus});
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dataGridViewNota.DefaultCellStyle = cellStyle;
            this.dataGridViewNota.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewNota.EnableHeadersVisualStyles = false;
            this.dataGridViewNota.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewNota.Location = new System.Drawing.Point(16, 46);
            this.dataGridViewNota.MultiSelect = false;
            this.dataGridViewNota.Name = "dataGridViewNota";
            this.dataGridViewNota.ReadOnly = true;
            this.dataGridViewNota.RowHeadersVisible = false;
            this.dataGridViewNota.RowTemplate.Height = 30;
            this.dataGridViewNota.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewNota.Size = new System.Drawing.Size(828, 362);
            this.dataGridViewNota.TabIndex = 1;
            this.dataGridViewNota.SelectionChanged += new System.EventHandler(this.dataGridViewNota_SelectionChanged);
            this.dataGridViewNota.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewNota_CellDoubleClick);
            // 
            // rightCellStyle
            // 
            rightCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            // 
            // colNomorNota
            // 
            this.colNomorNota.FillWeight = 24F;
            this.colNomorNota.HeaderText = "Nomor Nota";
            this.colNomorNota.Name = "colNomorNota";
            this.colNomorNota.ReadOnly = true;
            // 
            // colWaktu
            // 
            this.colWaktu.FillWeight = 14F;
            this.colWaktu.HeaderText = "Waktu";
            this.colWaktu.Name = "colWaktu";
            this.colWaktu.ReadOnly = true;
            // 
            // colLabel
            // 
            this.colLabel.FillWeight = 16F;
            this.colLabel.HeaderText = "Label";
            this.colLabel.Name = "colLabel";
            this.colLabel.ReadOnly = true;
            // 
            // colPelanggan
            // 
            this.colPelanggan.FillWeight = 20F;
            this.colPelanggan.HeaderText = "Pelanggan";
            this.colPelanggan.Name = "colPelanggan";
            this.colPelanggan.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.DefaultCellStyle = rightCellStyle;
            this.colTotal.FillWeight = 14F;
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 10F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // panelBawah
            // 
            this.panelBawah.BackColor = System.Drawing.Color.White;
            this.panelBawah.Controls.Add(this.buttonBukaLunasi);
            this.panelBawah.Controls.Add(this.buttonCetakUlang);
            this.panelBawah.Controls.Add(this.buttonVoid);
            this.panelBawah.Controls.Add(this.buttonTutup);
            this.panelBawah.Controls.Add(this.panelGarisBawah);
            this.panelBawah.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBawah.Location = new System.Drawing.Point(0, 480);
            this.panelBawah.Name = "panelBawah";
            this.panelBawah.Size = new System.Drawing.Size(860, 60);
            this.panelBawah.TabIndex = 2;
            // 
            // panelGarisBawah
            // 
            this.panelGarisBawah.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelGarisBawah.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGarisBawah.Location = new System.Drawing.Point(0, 0);
            this.panelGarisBawah.Name = "panelGarisBawah";
            this.panelGarisBawah.Size = new System.Drawing.Size(860, 1);
            this.panelGarisBawah.TabIndex = 0;
            // 
            // buttonBukaLunasi
            // 
            this.buttonBukaLunasi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonBukaLunasi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBukaLunasi.FlatAppearance.BorderSize = 0;
            this.buttonBukaLunasi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonBukaLunasi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBukaLunasi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonBukaLunasi.ForeColor = System.Drawing.Color.White;
            this.buttonBukaLunasi.Location = new System.Drawing.Point(16, 11);
            this.buttonBukaLunasi.Name = "buttonBukaLunasi";
            this.buttonBukaLunasi.Size = new System.Drawing.Size(140, 38);
            this.buttonBukaLunasi.TabIndex = 1;
            this.buttonBukaLunasi.Text = "Buka & Lunasi";
            this.buttonBukaLunasi.UseVisualStyleBackColor = false;
            this.buttonBukaLunasi.Click += new System.EventHandler(this.buttonBukaLunasi_Click);
            // 
            // buttonCetakUlang
            // 
            this.buttonCetakUlang.BackColor = System.Drawing.Color.White;
            this.buttonCetakUlang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCetakUlang.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonCetakUlang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonCetakUlang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCetakUlang.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonCetakUlang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.buttonCetakUlang.Location = new System.Drawing.Point(168, 11);
            this.buttonCetakUlang.Name = "buttonCetakUlang";
            this.buttonCetakUlang.Size = new System.Drawing.Size(124, 38);
            this.buttonCetakUlang.TabIndex = 2;
            this.buttonCetakUlang.Text = "Cetak Ulang";
            this.buttonCetakUlang.UseVisualStyleBackColor = false;
            this.buttonCetakUlang.Click += new System.EventHandler(this.buttonCetakUlang_Click);
            // 
            // buttonVoid
            // 
            this.buttonVoid.BackColor = System.Drawing.Color.White;
            this.buttonVoid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonVoid.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(202)))), ((int)(((byte)(202)))));
            this.buttonVoid.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.buttonVoid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonVoid.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonVoid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.buttonVoid.Location = new System.Drawing.Point(304, 11);
            this.buttonVoid.Name = "buttonVoid";
            this.buttonVoid.Size = new System.Drawing.Size(96, 38);
            this.buttonVoid.TabIndex = 3;
            this.buttonVoid.Text = "Void";
            this.buttonVoid.UseVisualStyleBackColor = false;
            this.buttonVoid.Click += new System.EventHandler(this.buttonVoid_Click);
            // 
            // buttonTutup
            // 
            this.buttonTutup.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonTutup.BackColor = System.Drawing.Color.White;
            this.buttonTutup.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonTutup.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonTutup.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.buttonTutup.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.buttonTutup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonTutup.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonTutup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.buttonTutup.Location = new System.Drawing.Point(744, 11);
            this.buttonTutup.Name = "buttonTutup";
            this.buttonTutup.Size = new System.Drawing.Size(100, 38);
            this.buttonTutup.TabIndex = 4;
            this.buttonTutup.Text = "Tutup";
            this.buttonTutup.UseVisualStyleBackColor = false;
            this.buttonTutup.Click += new System.EventHandler(this.buttonTutup_Click);
            // 
            // DaftarNotaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.buttonTutup;
            this.ClientSize = new System.Drawing.Size(860, 540);
            this.Controls.Add(this.panelDaftar);
            this.Controls.Add(this.panelBawah);
            this.Controls.Add(this.panelFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(760, 440);
            this.Name = "DaftarNotaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Daftar Nota Transaksi";
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.panelDaftar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewNota)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHalaman)).EndInit();
            this.panelBawah.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
