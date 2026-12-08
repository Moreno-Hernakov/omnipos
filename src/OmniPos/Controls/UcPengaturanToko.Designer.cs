namespace OmniPos.Controls
{
    partial class UcPengaturanToko
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelIsi;
        private System.Windows.Forms.Panel panelKartu;
        private System.Windows.Forms.Label labelKeterangan;
        private System.Windows.Forms.GroupBox groupIdentitas;
        private System.Windows.Forms.Label labelNamaToko;
        private System.Windows.Forms.TextBox textBoxNamaToko;
        private System.Windows.Forms.Label labelAlamatToko;
        private System.Windows.Forms.TextBox textBoxAlamatToko;
        private System.Windows.Forms.Label labelTeleponToko;
        private System.Windows.Forms.TextBox textBoxTeleponToko;
        private System.Windows.Forms.GroupBox groupFitur;
        private System.Windows.Forms.CheckBox checkBoxRetail;
        private System.Windows.Forms.CheckBox checkBoxFnb;
        private System.Windows.Forms.CheckBox checkBoxService;
        private System.Windows.Forms.CheckBox checkBoxResep;
        private System.Windows.Forms.CheckBox checkBoxShift;
        private System.Windows.Forms.CheckBox checkBoxMulti;
        private System.Windows.Forms.Label labelPajak;
        private System.Windows.Forms.NumericUpDown numericPajak;
        private System.Windows.Forms.Label labelPesan;
        private System.Windows.Forms.Button buttonSimpan;
        private System.Windows.Forms.Button buttonBatal;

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
            this.panelKartu = new System.Windows.Forms.Panel();
            this.buttonBatal = new System.Windows.Forms.Button();
            this.buttonSimpan = new System.Windows.Forms.Button();
            this.labelPesan = new System.Windows.Forms.Label();
            this.groupFitur = new System.Windows.Forms.GroupBox();
            this.labelPajak = new System.Windows.Forms.Label();
            this.numericPajak = new System.Windows.Forms.NumericUpDown();
            this.checkBoxMulti = new System.Windows.Forms.CheckBox();
            this.checkBoxShift = new System.Windows.Forms.CheckBox();
            this.checkBoxResep = new System.Windows.Forms.CheckBox();
            this.checkBoxService = new System.Windows.Forms.CheckBox();
            this.checkBoxFnb = new System.Windows.Forms.CheckBox();
            this.checkBoxRetail = new System.Windows.Forms.CheckBox();
            this.groupIdentitas = new System.Windows.Forms.GroupBox();
            this.labelTeleponToko = new System.Windows.Forms.Label();
            this.textBoxTeleponToko = new System.Windows.Forms.TextBox();
            this.textBoxAlamatToko = new System.Windows.Forms.TextBox();
            this.labelAlamatToko = new System.Windows.Forms.Label();
            this.textBoxNamaToko = new System.Windows.Forms.TextBox();
            this.labelNamaToko = new System.Windows.Forms.Label();
            this.labelKeterangan = new System.Windows.Forms.Label();
            this.panelIsi.SuspendLayout();
            this.panelKartu.SuspendLayout();
            this.groupFitur.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericPajak)).BeginInit();
            this.groupIdentitas.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelIsi
            // 
            this.panelIsi.AutoScroll = true;
            this.panelIsi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.panelIsi.Controls.Add(this.panelKartu);
            this.panelIsi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelIsi.Location = new System.Drawing.Point(0, 0);
            this.panelIsi.Name = "panelIsi";
            this.panelIsi.Padding = new System.Windows.Forms.Padding(24);
            this.panelIsi.Size = new System.Drawing.Size(960, 640);
            this.panelIsi.TabIndex = 0;
            // 
            // panelKartu
            // 
            this.panelKartu.BackColor = System.Drawing.Color.White;
            this.panelKartu.Controls.Add(this.buttonBatal);
            this.panelKartu.Controls.Add(this.buttonSimpan);
            this.panelKartu.Controls.Add(this.labelPesan);
            this.panelKartu.Controls.Add(this.groupFitur);
            this.panelKartu.Controls.Add(this.groupIdentitas);
            this.panelKartu.Controls.Add(this.labelKeterangan);
            this.panelKartu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelKartu.Location = new System.Drawing.Point(24, 24);
            this.panelKartu.Name = "panelKartu";
            this.panelKartu.Size = new System.Drawing.Size(912, 592);
            this.panelKartu.TabIndex = 0;
            // 
            // buttonBatal
            // 
            this.buttonBatal.BackColor = System.Drawing.Color.White;
            this.buttonBatal.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.buttonBatal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBatal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.buttonBatal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.buttonBatal.Location = new System.Drawing.Point(180, 508);
            this.buttonBatal.Name = "buttonBatal";
            this.buttonBatal.Size = new System.Drawing.Size(132, 38);
            this.buttonBatal.TabIndex = 5;
            this.buttonBatal.Text = "Batalkan";
            this.buttonBatal.UseVisualStyleBackColor = false;
            this.buttonBatal.Click += new System.EventHandler(this.buttonBatal_Click);
            // 
            // buttonSimpan
            // 
            this.buttonSimpan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonSimpan.FlatAppearance.BorderSize = 0;
            this.buttonSimpan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonSimpan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonSimpan.ForeColor = System.Drawing.Color.White;
            this.buttonSimpan.Location = new System.Drawing.Point(32, 508);
            this.buttonSimpan.Name = "buttonSimpan";
            this.buttonSimpan.Size = new System.Drawing.Size(140, 38);
            this.buttonSimpan.TabIndex = 4;
            this.buttonSimpan.Text = "Simpan Perubahan";
            this.buttonSimpan.UseVisualStyleBackColor = false;
            this.buttonSimpan.Click += new System.EventHandler(this.buttonSimpan_Click);
            // 
            // labelPesan
            // 
            this.labelPesan.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelPesan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.labelPesan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.labelPesan.Location = new System.Drawing.Point(34, 468);
            this.labelPesan.Name = "labelPesan";
            this.labelPesan.Size = new System.Drawing.Size(844, 30);
            this.labelPesan.TabIndex = 3;
            // 
            // groupFitur
            // 
            this.groupFitur.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupFitur.Controls.Add(this.labelPajak);
            this.groupFitur.Controls.Add(this.numericPajak);
            this.groupFitur.Controls.Add(this.checkBoxMulti);
            this.groupFitur.Controls.Add(this.checkBoxShift);
            this.groupFitur.Controls.Add(this.checkBoxResep);
            this.groupFitur.Controls.Add(this.checkBoxService);
            this.groupFitur.Controls.Add(this.checkBoxFnb);
            this.groupFitur.Controls.Add(this.checkBoxRetail);
            this.groupFitur.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupFitur.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.groupFitur.Location = new System.Drawing.Point(32, 248);
            this.groupFitur.Name = "groupFitur";
            this.groupFitur.Size = new System.Drawing.Size(848, 202);
            this.groupFitur.TabIndex = 2;
            this.groupFitur.TabStop = false;
            this.groupFitur.Text = "Fitur dan operasional";
            // 
            // labelPajak
            // 
            this.labelPajak.AutoSize = true;
            this.labelPajak.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelPajak.Location = new System.Drawing.Point(26, 150);
            this.labelPajak.Name = "labelPajak";
            this.labelPajak.Size = new System.Drawing.Size(115, 15);
            this.labelPajak.TabIndex = 6;
            this.labelPajak.Text = "Pajak default (%) *";
            // 
            // numericPajak
            // 
            this.numericPajak.DecimalPlaces = 2;
            this.numericPajak.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numericPajak.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
            this.numericPajak.Location = new System.Drawing.Point(200, 146);
            this.numericPajak.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericPajak.Name = "numericPajak";
            this.numericPajak.Size = new System.Drawing.Size(130, 24);
            this.numericPajak.TabIndex = 7;
            // 
            // checkBoxMulti
            // 
            this.checkBoxMulti.AutoSize = true;
            this.checkBoxMulti.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxMulti.Location = new System.Drawing.Point(360, 104);
            this.checkBoxMulti.Name = "checkBoxMulti";
            this.checkBoxMulti.Size = new System.Drawing.Size(100, 19);
            this.checkBoxMulti.TabIndex = 5;
            this.checkBoxMulti.Text = "Multi-cabang";
            this.checkBoxMulti.UseVisualStyleBackColor = true;
            // 
            // checkBoxShift
            // 
            this.checkBoxShift.AutoSize = true;
            this.checkBoxShift.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxShift.Location = new System.Drawing.Point(360, 68);
            this.checkBoxShift.Name = "checkBoxShift";
            this.checkBoxShift.Size = new System.Drawing.Size(111, 19);
            this.checkBoxShift.TabIndex = 4;
            this.checkBoxShift.Text = "Wajib buka shift";
            this.checkBoxShift.UseVisualStyleBackColor = true;
            // 
            // checkBoxResep
            // 
            this.checkBoxResep.AutoSize = true;
            this.checkBoxResep.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxResep.Location = new System.Drawing.Point(360, 32);
            this.checkBoxResep.Name = "checkBoxResep";
            this.checkBoxResep.Size = new System.Drawing.Size(90, 19);
            this.checkBoxResep.TabIndex = 3;
            this.checkBoxResep.Text = "Resep & HPP";
            this.checkBoxResep.UseVisualStyleBackColor = true;
            this.checkBoxResep.CheckedChanged += new System.EventHandler(this.checkBoxResep_CheckedChanged);
            // 
            // checkBoxService
            // 
            this.checkBoxService.AutoSize = true;
            this.checkBoxService.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxService.Location = new System.Drawing.Point(26, 104);
            this.checkBoxService.Name = "checkBoxService";
            this.checkBoxService.Size = new System.Drawing.Size(51, 19);
            this.checkBoxService.TabIndex = 2;
            this.checkBoxService.Text = "Jasa";
            this.checkBoxService.UseVisualStyleBackColor = true;
            // 
            // checkBoxFnb
            // 
            this.checkBoxFnb.AutoSize = true;
            this.checkBoxFnb.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxFnb.Location = new System.Drawing.Point(26, 68);
            this.checkBoxFnb.Name = "checkBoxFnb";
            this.checkBoxFnb.Size = new System.Drawing.Size(46, 19);
            this.checkBoxFnb.TabIndex = 1;
            this.checkBoxFnb.Text = "F&B";
            this.checkBoxFnb.UseVisualStyleBackColor = true;
            this.checkBoxFnb.CheckedChanged += new System.EventHandler(this.checkBoxFnb_CheckedChanged);
            // 
            // checkBoxRetail
            // 
            this.checkBoxRetail.AutoSize = true;
            this.checkBoxRetail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.checkBoxRetail.Location = new System.Drawing.Point(26, 32);
            this.checkBoxRetail.Name = "checkBoxRetail";
            this.checkBoxRetail.Size = new System.Drawing.Size(57, 19);
            this.checkBoxRetail.TabIndex = 0;
            this.checkBoxRetail.Text = "Retail";
            this.checkBoxRetail.UseVisualStyleBackColor = true;
            // 
            // groupIdentitas
            // 
            this.groupIdentitas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupIdentitas.Controls.Add(this.labelTeleponToko);
            this.groupIdentitas.Controls.Add(this.textBoxTeleponToko);
            this.groupIdentitas.Controls.Add(this.textBoxAlamatToko);
            this.groupIdentitas.Controls.Add(this.labelAlamatToko);
            this.groupIdentitas.Controls.Add(this.textBoxNamaToko);
            this.groupIdentitas.Controls.Add(this.labelNamaToko);
            this.groupIdentitas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.groupIdentitas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.groupIdentitas.Location = new System.Drawing.Point(32, 62);
            this.groupIdentitas.Name = "groupIdentitas";
            this.groupIdentitas.Size = new System.Drawing.Size(848, 168);
            this.groupIdentitas.TabIndex = 1;
            this.groupIdentitas.TabStop = false;
            this.groupIdentitas.Text = "Identitas toko";
            // 
            // labelTeleponToko
            // 
            this.labelTeleponToko.AutoSize = true;
            this.labelTeleponToko.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelTeleponToko.Location = new System.Drawing.Point(540, 32);
            this.labelTeleponToko.Name = "labelTeleponToko";
            this.labelTeleponToko.Size = new System.Drawing.Size(57, 15);
            this.labelTeleponToko.TabIndex = 2;
            this.labelTeleponToko.Text = "Telepon *";
            // 
            // textBoxTeleponToko
            // 
            this.textBoxTeleponToko.Location = new System.Drawing.Point(542, 54);
            this.textBoxTeleponToko.Name = "textBoxTeleponToko";
            this.textBoxTeleponToko.Size = new System.Drawing.Size(240, 24);
            this.textBoxTeleponToko.TabIndex = 3;
            // 
            // textBoxAlamatToko
            // 
            this.textBoxAlamatToko.Location = new System.Drawing.Point(26, 108);
            this.textBoxAlamatToko.Multiline = true;
            this.textBoxAlamatToko.Name = "textBoxAlamatToko";
            this.textBoxAlamatToko.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxAlamatToko.Size = new System.Drawing.Size(480, 44);
            this.textBoxAlamatToko.TabIndex = 1;
            // 
            // labelAlamatToko
            // 
            this.labelAlamatToko.AutoSize = true;
            this.labelAlamatToko.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelAlamatToko.Location = new System.Drawing.Point(24, 86);
            this.labelAlamatToko.Name = "labelAlamatToko";
            this.labelAlamatToko.Size = new System.Drawing.Size(54, 15);
            this.labelAlamatToko.TabIndex = 0;
            this.labelAlamatToko.Text = "Alamat *";
            // 
            // textBoxNamaToko
            // 
            this.textBoxNamaToko.Location = new System.Drawing.Point(26, 54);
            this.textBoxNamaToko.Name = "textBoxNamaToko";
            this.textBoxNamaToko.Size = new System.Drawing.Size(480, 24);
            this.textBoxNamaToko.TabIndex = 1;
            // 
            // labelNamaToko
            // 
            this.labelNamaToko.AutoSize = true;
            this.labelNamaToko.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelNamaToko.Location = new System.Drawing.Point(24, 32);
            this.labelNamaToko.Name = "labelNamaToko";
            this.labelNamaToko.Size = new System.Drawing.Size(88, 15);
            this.labelNamaToko.TabIndex = 0;
            this.labelNamaToko.Text = "Nama usaha *";
            // 
            // labelKeterangan
            // 
            this.labelKeterangan.AutoSize = true;
            this.labelKeterangan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelKeterangan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelKeterangan.Location = new System.Drawing.Point(34, 24);
            this.labelKeterangan.Name = "labelKeterangan";
            this.labelKeterangan.Size = new System.Drawing.Size(493, 15);
            this.labelKeterangan.TabIndex = 0;
            this.labelKeterangan.Text = "Perubahan fitur hanya menyembunyikan menu; data tidak dihapus. Menu baru berlaku setelah login berikutnya.";
            // 
            // UcPengaturanToko
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.panelIsi);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "UcPengaturanToko";
            this.Size = new System.Drawing.Size(960, 640);
            this.panelIsi.ResumeLayout(false);
            this.panelKartu.ResumeLayout(false);
            this.panelKartu.PerformLayout();
            this.groupFitur.ResumeLayout(false);
            this.groupFitur.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericPajak)).EndInit();
            this.groupIdentitas.ResumeLayout(false);
            this.groupIdentitas.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
