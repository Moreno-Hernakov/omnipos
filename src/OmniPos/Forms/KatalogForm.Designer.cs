namespace OmniPos.Forms
{
    partial class KatalogForm
    {
        private System.ComponentModel.IContainer components=null;
        private System.Windows.Forms.DataGridView gridKatalog;
        private System.Windows.Forms.TextBox textBoxSku;
        private System.Windows.Forms.TextBox textBoxNama;
        private System.Windows.Forms.CheckBox checkBoxAktif;
        private System.Windows.Forms.Label labelPesan;
        protected override void Dispose(bool disposing){if(disposing&&components!=null)components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.gridKatalog=new System.Windows.Forms.DataGridView();
            this.textBoxSku=new System.Windows.Forms.TextBox();
            this.textBoxNama=new System.Windows.Forms.TextBox();
            this.checkBoxAktif=new System.Windows.Forms.CheckBox();
            this.labelPesan=new System.Windows.Forms.Label();
            System.Windows.Forms.Label judul=new System.Windows.Forms.Label();
            System.Windows.Forms.Label sku=new System.Windows.Forms.Label();
            System.Windows.Forms.Label nama=new System.Windows.Forms.Label();
            System.Windows.Forms.Panel footer=new System.Windows.Forms.Panel();
            System.Windows.Forms.Button simpan=new System.Windows.Forms.Button();
            System.Windows.Forms.Button baru=new System.Windows.Forms.Button();
            System.Windows.Forms.Button tutup=new System.Windows.Forms.Button();
            this.SuspendLayout();
            judul.Text="Katalog identitas retail — satu barang fisik, satu SKU; satuan pcs";
            judul.SetBounds(20,12,740,30);this.Controls.Add(judul);
            this.gridKatalog.Name="gridKatalog";this.gridKatalog.SetBounds(20,48,740,250);
            this.gridKatalog.Anchor=System.Windows.Forms.AnchorStyles.Top|System.Windows.Forms.AnchorStyles.Left|System.Windows.Forms.AnchorStyles.Right;
            this.gridKatalog.ReadOnly=true;this.gridKatalog.AllowUserToAddRows=false;this.gridKatalog.AllowUserToDeleteRows=false;
            this.gridKatalog.MultiSelect=false;this.gridKatalog.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridKatalog.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridKatalog.SelectionChanged+=new System.EventHandler(this.gridKatalog_SelectionChanged);
            this.Controls.Add(this.gridKatalog);
            sku.Text="SKU global";sku.SetBounds(20,315,120,25);this.Controls.Add(sku);
            this.textBoxSku.Name="textBoxSku";this.textBoxSku.SetBounds(145,312,260,25);this.textBoxSku.MaxLength=50;this.Controls.Add(this.textBoxSku);
            nama.Text="Merek/varian/ukuran";nama.SetBounds(20,355,125,25);this.Controls.Add(nama);
            this.textBoxNama.Name="textBoxNama";this.textBoxNama.SetBounds(145,352,610,25);this.textBoxNama.MaxLength=150;this.Controls.Add(this.textBoxNama);
            this.checkBoxAktif.Name="checkBoxAktif";this.checkBoxAktif.Text="Aktif";this.checkBoxAktif.Checked=true;this.checkBoxAktif.SetBounds(145,389,120,25);this.Controls.Add(this.checkBoxAktif);
            this.labelPesan.SetBounds(20,425,740,40);this.Controls.Add(this.labelPesan);
            footer.Dock=System.Windows.Forms.DockStyle.Bottom;footer.Height=65;footer.BorderStyle=System.Windows.Forms.BorderStyle.FixedSingle;
            baru.Name="buttonBaru";baru.Text="Baru";baru.SetBounds(420,14,100,36);baru.Click+=new System.EventHandler(this.buttonBaru_Click);
            simpan.Name="buttonSimpan";simpan.Text="Simpan";simpan.SetBounds(535,14,100,36);simpan.Click+=new System.EventHandler(this.buttonSimpan_Click);
            tutup.Text="Tutup";tutup.SetBounds(650,14,100,36);tutup.DialogResult=System.Windows.Forms.DialogResult.Cancel;
            footer.Controls.Add(baru);footer.Controls.Add(simpan);footer.Controls.Add(tutup);this.Controls.Add(footer);
            this.Name="KatalogForm";this.Text="Identitas Barang Retail";this.ClientSize=new System.Drawing.Size(780,540);
            this.Font=new System.Drawing.Font("Segoe UI",9F);this.StartPosition=System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle=System.Windows.Forms.FormBorderStyle.FixedDialog;this.MaximizeBox=false;this.MinimizeBox=false;
            this.Load+=new System.EventHandler(this.KatalogForm_Load);this.ResumeLayout(false);this.PerformLayout();
        }
    }
}
