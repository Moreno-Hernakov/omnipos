namespace OmniPos.Controls
{
    partial class UcKategori
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayoutUtama;
        private System.Windows.Forms.Panel panelDaftar;
        private System.Windows.Forms.Label labelJudulDaftar;
        private System.Windows.Forms.DataGridView dataGridViewKategori;
        private System.Windows.Forms.Panel panelDetail;
        private System.Windows.Forms.Label labelJudulDetail;
        private System.Windows.Forms.Label labelNamaKategori;
        private System.Windows.Forms.TextBox textBoxNamaKategori;
        private System.Windows.Forms.Label labelTipeBisnis;
        private System.Windows.Forms.ComboBox comboBoxTipeBisnis;
        private System.Windows.Forms.Panel panelGarisDetail;
        private System.Windows.Forms.Button buttonSimpan;
        private System.Windows.Forms.Button buttonHapus;
        private System.Windows.Forms.Button buttonBaru;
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.tableLayoutUtama = new System.Windows.Forms.TableLayoutPanel();
            this.panelDaftar = new System.Windows.Forms.Panel();
            this.dataGridViewKategori = new System.Windows.Forms.DataGridView();
            this.labelJudulDaftar = new System.Windows.Forms.Label();
            this.panelDetail = new System.Windows.Forms.Panel();
            this.labelPesan = new System.Windows.Forms.Label();
            this.buttonBaru = new System.Windows.Forms.Button();
            this.buttonHapus = new System.Windows.Forms.Button();
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.panelGarisDetail = new System.Windows.Forms.Panel();
            this.comboBoxTipeBisnis = new System.Windows.Forms.ComboBox();
            this.labelTipeBisnis = new System.Windows.Forms.Label();
            this.textBoxNamaKategori = new System.Windows.Forms.TextBox();
            this.labelNamaKategori = new System.Windows.Forms.Label();
            this.labelJudulDetail = new System.Windows.Forms.Label();
            this.tableLayoutUtama.SuspendLayout();
            this.panelDaftar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKategori)).BeginInit();
            this.panelDetail.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutUtama
            // 
            this.tableLayoutUtama.ColumnCount = 2;
            this.tableLayoutUtama.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tableLayoutUtama.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tableLayoutUtama.Controls.Add(this.panelDaftar, 0, 0);
            this.tableLayoutUtama.Controls.Add(this.panelDetail, 1, 0);
            this.tableLayoutUtama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutUtama.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutUtama.Name = "tableLayoutUtama";
            this.tableLayoutUtama.Padding = new System.Windows.Forms.Padding(8);
            this.tableLayoutUtama.RowCount = 1;
            this.tableLayoutUtama.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutUtama.Size = new System.Drawing.Size(920, 540);
            this.tableLayoutUtama.TabIndex = 0;
            // 
            // panelDaftar
            // 
            this.panelDaftar.BackColor = System.Drawing.Color.White;
            this.panelDaftar.Controls.Add(this.dataGridViewKategori);
            this.panelDaftar.Controls.Add(this.labelJudulDaftar);
            this.panelDaftar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDaftar.Location = new System.Drawing.Point(8, 8);
            this.panelDaftar.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panelDaftar.Name = "panelDaftar";
            this.panelDaftar.Padding = new System.Windows.Forms.Padding(16);
            this.panelDaftar.Size = new System.Drawing.Size(498, 524);
            this.panelDaftar.TabIndex = 0;
            // 
            // dataGridViewKategori
            // 
            this.dataGridViewKategori.AllowUserToAddRows = false;
            this.dataGridViewKategori.AllowUserToDeleteRows = false;
            this.dataGridViewKategori.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewKategori.BackgroundColor = System.Drawing.Color.White;
            this.dataGridViewKategori.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataGridViewKategori.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            headerStyle.Padding = new System.Windows.Forms.Padding(6, 8, 6, 8);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewKategori.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dataGridViewKategori.ColumnHeadersHeight = 36;
            this.dataGridViewKategori.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            cellStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewKategori.DefaultCellStyle = cellStyle;
            this.dataGridViewKategori.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewKategori.EnableHeadersVisualStyles = false;
            this.dataGridViewKategori.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dataGridViewKategori.Location = new System.Drawing.Point(16, 48);
            this.dataGridViewKategori.MultiSelect = false;
            this.dataGridViewKategori.Name = "dataGridViewKategori";
            this.dataGridViewKategori.ReadOnly = true;
            this.dataGridViewKategori.RowHeadersVisible = false;
            this.dataGridViewKategori.RowTemplate.Height = 32;
            this.dataGridViewKategori.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewKategori.Size = new System.Drawing.Size(466, 460);
            this.dataGridViewKategori.TabIndex = 1;
            this.dataGridViewKategori.SelectionChanged += new System.EventHandler(this.dataGridViewKategori_SelectionChanged);
            // 
            // labelJudulDaftar
            // 
            this.labelJudulDaftar.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelJudulDaftar.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.labelJudulDaftar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulDaftar.Location = new System.Drawing.Point(16, 16);
            this.labelJudulDaftar.Name = "labelJudulDaftar";
            this.labelJudulDaftar.Size = new System.Drawing.Size(466, 32);
            this.labelJudulDaftar.TabIndex = 0;
            this.labelJudulDaftar.Text = "Daftar kategori";
            // 
            // panelDetail
            // 
            this.panelDetail.BackColor = System.Drawing.Color.White;
            this.panelDetail.Controls.Add(this.labelPesan);
            this.panelDetail.Controls.Add(this.buttonBaru);
            this.panelDetail.Controls.Add(this.buttonHapus);
            this.panelDetail.Controls.Add(this.buttonSimpan);
            this.panelDetail.Controls.Add(this.panelGarisDetail);
            this.panelDetail.Controls.Add(this.comboBoxTipeBisnis);
            this.panelDetail.Controls.Add(this.labelTipeBisnis);
            this.panelDetail.Controls.Add(this.textBoxNamaKategori);
            this.panelDetail.Controls.Add(this.labelNamaKategori);
            this.panelDetail.Controls.Add(this.labelJudulDetail);
            this.panelDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDetail.Location = new System.Drawing.Point(522, 8);
            this.panelDetail.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.panelDetail.Name = "panelDetail";
            this.panelDetail.Padding = new System.Windows.Forms.Padding(20);
            this.panelDetail.Size = new System.Drawing.Size(390, 524);
            this.panelDetail.TabIndex = 1;
            // 
            // labelPesan
            // 
            this.labelPesan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPesan.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.labelPesan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.labelPesan.Location = new System.Drawing.Point(20, 294);
            this.labelPesan.Name = "labelPesan";
            this.labelPesan.Size = new System.Drawing.Size(350, 42);
            this.labelPesan.TabIndex = 8;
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
            this.buttonBaru.Location = new System.Drawing.Point(20, 244);
            this.buttonBaru.Name = "buttonBaru";
            this.buttonBaru.Size = new System.Drawing.Size(96, 36);
            this.buttonBaru.TabIndex = 7;
            this.buttonBaru.Text = "Baru";
            this.buttonBaru.UseVisualStyleBackColor = false;
            this.buttonBaru.Click += new System.EventHandler(this.buttonBaru_Click);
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
            this.buttonHapus.Location = new System.Drawing.Point(132, 196);
            this.buttonHapus.Name = "buttonHapus";
            this.buttonHapus.Size = new System.Drawing.Size(104, 36);
            this.buttonHapus.TabIndex = 6;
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
            this.buttonSimpan.Location = new System.Drawing.Point(20, 196);
            this.buttonSimpan.Name = "buttonSimpan";
            this.buttonSimpan.Size = new System.Drawing.Size(104, 36);
            this.buttonSimpan.TabIndex = 5;
            this.buttonSimpan.Text = "Simpan";
            this.buttonSimpan.UseVisualStyleBackColor = false;
            this.buttonSimpan.Click += new System.EventHandler(this.buttonSimpan_Click);
            // 
            // panelGarisDetail
            // 
            this.panelGarisDetail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelGarisDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelGarisDetail.Location = new System.Drawing.Point(20, 178);
            this.panelGarisDetail.Name = "panelGarisDetail";
            this.panelGarisDetail.Size = new System.Drawing.Size(350, 1);
            this.panelGarisDetail.TabIndex = 9;
            // 
            // comboBoxTipeBisnis
            // 
            this.comboBoxTipeBisnis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxTipeBisnis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTipeBisnis.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.comboBoxTipeBisnis.FormattingEnabled = true;
            this.comboBoxTipeBisnis.Items.AddRange(new object[] {
            "retail",
            "fnb",
            "service"});
            this.comboBoxTipeBisnis.Location = new System.Drawing.Point(20, 134);
            this.comboBoxTipeBisnis.Name = "comboBoxTipeBisnis";
            this.comboBoxTipeBisnis.Size = new System.Drawing.Size(350, 24);
            this.comboBoxTipeBisnis.TabIndex = 4;
            // 
            // labelTipeBisnis
            // 
            this.labelTipeBisnis.AutoSize = true;
            this.labelTipeBisnis.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelTipeBisnis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelTipeBisnis.Location = new System.Drawing.Point(20, 112);
            this.labelTipeBisnis.Name = "labelTipeBisnis";
            this.labelTipeBisnis.Size = new System.Drawing.Size(71, 15);
            this.labelTipeBisnis.TabIndex = 3;
            this.labelTipeBisnis.Text = "Tipe bisnis";
            // 
            // textBoxNamaKategori
            // 
            this.textBoxNamaKategori.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNamaKategori.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.textBoxNamaKategori.Location = new System.Drawing.Point(20, 74);
            this.textBoxNamaKategori.MaxLength = 100;
            this.textBoxNamaKategori.Name = "textBoxNamaKategori";
            this.textBoxNamaKategori.Size = new System.Drawing.Size(350, 24);
            this.textBoxNamaKategori.TabIndex = 2;
            // 
            // labelNamaKategori
            // 
            this.labelNamaKategori.AutoSize = true;
            this.labelNamaKategori.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelNamaKategori.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.labelNamaKategori.Location = new System.Drawing.Point(20, 52);
            this.labelNamaKategori.Name = "labelNamaKategori";
            this.labelNamaKategori.Size = new System.Drawing.Size(96, 15);
            this.labelNamaKategori.TabIndex = 1;
            this.labelNamaKategori.Text = "Nama kategori *";
            // 
            // labelJudulDetail
            // 
            this.labelJudulDetail.AutoSize = true;
            this.labelJudulDetail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.labelJudulDetail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelJudulDetail.Location = new System.Drawing.Point(17, 16);
            this.labelJudulDetail.Name = "labelJudulDetail";
            this.labelJudulDetail.Size = new System.Drawing.Size(112, 19);
            this.labelJudulDetail.TabIndex = 0;
            this.labelJudulDetail.Text = "Detail kategori";
            // 
            // UcKategori
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.tableLayoutUtama);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcKategori";
            this.Size = new System.Drawing.Size(920, 540);
            this.tableLayoutUtama.ResumeLayout(false);
            this.panelDaftar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewKategori)).EndInit();
            this.panelDetail.ResumeLayout(false);
            this.panelDetail.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
