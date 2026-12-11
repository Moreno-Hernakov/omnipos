namespace OmniPos.Forms
{
    partial class StrukPreviewForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelAtas;
        private System.Windows.Forms.Label labelUkuranKertas;
        private System.Windows.Forms.RadioButton radioButton58mm;
        private System.Windows.Forms.RadioButton radioButton80mm;
        private System.Windows.Forms.Label labelZoom;
        private System.Windows.Forms.ComboBox comboBoxZoom;
        private System.Windows.Forms.Panel panelGarisAtas;
        private System.Windows.Forms.PrintPreviewControl printPreviewControlStruk;
        private System.Windows.Forms.Panel panelBawah;
        private System.Windows.Forms.Panel panelGarisBawah;
        private System.Windows.Forms.Label labelInfoNota;
        private System.Windows.Forms.Button buttonCetak;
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
            this.panelAtas = new System.Windows.Forms.Panel();
            this.panelGarisAtas = new System.Windows.Forms.Panel();
            this.comboBoxZoom = new System.Windows.Forms.ComboBox();
            this.labelZoom = new System.Windows.Forms.Label();
            this.radioButton80mm = new System.Windows.Forms.RadioButton();
            this.radioButton58mm = new System.Windows.Forms.RadioButton();
            this.labelUkuranKertas = new System.Windows.Forms.Label();
            this.printPreviewControlStruk = new System.Windows.Forms.PrintPreviewControl();
            this.panelBawah = new System.Windows.Forms.Panel();
            this.panelGarisBawah = new System.Windows.Forms.Panel();
            this.buttonTutup = new System.Windows.Forms.Button();
            this.buttonCetak = new System.Windows.Forms.Button();
            this.labelInfoNota = new System.Windows.Forms.Label();
            this.panelAtas.SuspendLayout();
            this.panelBawah.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelAtas
            // 
            this.panelAtas.BackColor = System.Drawing.Color.White;
            this.panelAtas.Controls.Add(this.comboBoxZoom);
            this.panelAtas.Controls.Add(this.labelZoom);
            this.panelAtas.Controls.Add(this.radioButton80mm);
            this.panelAtas.Controls.Add(this.radioButton58mm);
            this.panelAtas.Controls.Add(this.labelUkuranKertas);
            this.panelAtas.Controls.Add(this.panelGarisAtas);
            this.panelAtas.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelAtas.Location = new System.Drawing.Point(0, 0);
            this.panelAtas.Name = "panelAtas";
            this.panelAtas.Size = new System.Drawing.Size(680, 56);
            this.panelAtas.TabIndex = 0;
            // 
            // labelUkuranKertas
            // 
            this.labelUkuranKertas.AutoSize = true;
            this.labelUkuranKertas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.labelUkuranKertas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.labelUkuranKertas.Location = new System.Drawing.Point(20, 19);
            this.labelUkuranKertas.Name = "labelUkuranKertas";
            this.labelUkuranKertas.Size = new System.Drawing.Size(98, 17);
            this.labelUkuranKertas.TabIndex = 0;
            this.labelUkuranKertas.Text = "Ukuran Kertas:";
            // 
            // radioButton58mm
            // 
            this.radioButton58mm.AutoSize = true;
            this.radioButton58mm.Checked = true;
            this.radioButton58mm.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.radioButton58mm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.radioButton58mm.Location = new System.Drawing.Point(132, 17);
            this.radioButton58mm.Name = "radioButton58mm";
            this.radioButton58mm.Size = new System.Drawing.Size(119, 21);
            this.radioButton58mm.TabIndex = 1;
            this.radioButton58mm.TabStop = true;
            this.radioButton58mm.Text = "58 mm (Default)";
            this.radioButton58mm.UseVisualStyleBackColor = true;
            this.radioButton58mm.CheckedChanged += new System.EventHandler(this.radioButtonUkuran_CheckedChanged);
            // 
            // radioButton80mm
            // 
            this.radioButton80mm.AutoSize = true;
            this.radioButton80mm.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.radioButton80mm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.radioButton80mm.Location = new System.Drawing.Point(268, 17);
            this.radioButton80mm.Name = "radioButton80mm";
            this.radioButton80mm.Size = new System.Drawing.Size(65, 21);
            this.radioButton80mm.TabIndex = 2;
            this.radioButton80mm.Text = "80 mm";
            this.radioButton80mm.UseVisualStyleBackColor = true;
            this.radioButton80mm.CheckedChanged += new System.EventHandler(this.radioButtonUkuran_CheckedChanged);
            // 
            // labelZoom
            // 
            this.labelZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelZoom.AutoSize = true;
            this.labelZoom.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.labelZoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.labelZoom.Location = new System.Drawing.Point(496, 19);
            this.labelZoom.Name = "labelZoom";
            this.labelZoom.Size = new System.Drawing.Size(44, 17);
            this.labelZoom.TabIndex = 3;
            this.labelZoom.Text = "Zoom:";
            // 
            // comboBoxZoom
            // 
            this.comboBoxZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBoxZoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxZoom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboBoxZoom.FormattingEnabled = true;
            this.comboBoxZoom.Items.AddRange(new object[] {
            "100%",
            "125%",
            "150%",
            "Otomatis"});
            this.comboBoxZoom.Location = new System.Drawing.Point(550, 15);
            this.comboBoxZoom.Name = "comboBoxZoom";
            this.comboBoxZoom.Size = new System.Drawing.Size(110, 23);
            this.comboBoxZoom.TabIndex = 4;
            this.comboBoxZoom.SelectedIndexChanged += new System.EventHandler(this.comboBoxZoom_SelectedIndexChanged);
            // 
            // panelGarisAtas
            // 
            this.panelGarisAtas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelGarisAtas.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelGarisAtas.Location = new System.Drawing.Point(0, 55);
            this.panelGarisAtas.Name = "panelGarisAtas";
            this.panelGarisAtas.Size = new System.Drawing.Size(680, 1);
            this.panelGarisAtas.TabIndex = 5;
            // 
            // printPreviewControlStruk
            // 
            this.printPreviewControlStruk.AutoZoom = false;
            this.printPreviewControlStruk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.printPreviewControlStruk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.printPreviewControlStruk.Location = new System.Drawing.Point(0, 56);
            this.printPreviewControlStruk.Name = "printPreviewControlStruk";
            this.printPreviewControlStruk.Size = new System.Drawing.Size(680, 544);
            this.printPreviewControlStruk.TabIndex = 1;
            this.printPreviewControlStruk.UseAntiAlias = true;
            this.printPreviewControlStruk.Zoom = 1.25D;
            // 
            // panelBawah
            // 
            this.panelBawah.BackColor = System.Drawing.Color.White;
            this.panelBawah.Controls.Add(this.labelInfoNota);
            this.panelBawah.Controls.Add(this.buttonCetak);
            this.panelBawah.Controls.Add(this.buttonTutup);
            this.panelBawah.Controls.Add(this.panelGarisBawah);
            this.panelBawah.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBawah.Location = new System.Drawing.Point(0, 600);
            this.panelBawah.Name = "panelBawah";
            this.panelBawah.Size = new System.Drawing.Size(680, 60);
            this.panelBawah.TabIndex = 2;
            // 
            // panelGarisBawah
            // 
            this.panelGarisBawah.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.panelGarisBawah.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelGarisBawah.Location = new System.Drawing.Point(0, 0);
            this.panelGarisBawah.Name = "panelGarisBawah";
            this.panelGarisBawah.Size = new System.Drawing.Size(680, 1);
            this.panelGarisBawah.TabIndex = 0;
            // 
            // labelInfoNota
            // 
            this.labelInfoNota.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelInfoNota.AutoEllipsis = true;
            this.labelInfoNota.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.labelInfoNota.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.labelInfoNota.Location = new System.Drawing.Point(20, 20);
            this.labelInfoNota.Name = "labelInfoNota";
            this.labelInfoNota.Size = new System.Drawing.Size(370, 20);
            this.labelInfoNota.TabIndex = 1;
            this.labelInfoNota.Text = "-";
            // 
            // buttonCetak
            // 
            this.buttonCetak.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCetak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.buttonCetak.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonCetak.FlatAppearance.BorderSize = 0;
            this.buttonCetak.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.buttonCetak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonCetak.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.buttonCetak.ForeColor = System.Drawing.Color.White;
            this.buttonCetak.Location = new System.Drawing.Point(412, 11);
            this.buttonCetak.Name = "buttonCetak";
            this.buttonCetak.Size = new System.Drawing.Size(136, 38);
            this.buttonCetak.TabIndex = 2;
            this.buttonCetak.Text = "Cetak Struk";
            this.buttonCetak.UseVisualStyleBackColor = false;
            this.buttonCetak.Click += new System.EventHandler(this.buttonCetak_Click);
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
            this.buttonTutup.Location = new System.Drawing.Point(560, 11);
            this.buttonTutup.Name = "buttonTutup";
            this.buttonTutup.Size = new System.Drawing.Size(100, 38);
            this.buttonTutup.TabIndex = 3;
            this.buttonTutup.Text = "Tutup";
            this.buttonTutup.UseVisualStyleBackColor = false;
            this.buttonTutup.Click += new System.EventHandler(this.buttonTutup_Click);
            // 
            // StrukPreviewForm
            // 
            this.AcceptButton = this.buttonCetak;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.CancelButton = this.buttonTutup;
            this.ClientSize = new System.Drawing.Size(680, 660);
            this.Controls.Add(this.printPreviewControlStruk);
            this.Controls.Add(this.panelBawah);
            this.Controls.Add(this.panelAtas);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(560, 520);
            this.Name = "StrukPreviewForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pratinjau Struk Thermal";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.StrukPreviewForm_FormClosed);
            this.panelAtas.ResumeLayout(false);
            this.panelAtas.PerformLayout();
            this.panelBawah.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
