using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Forms
{
    public partial class KatalogForm : Form
    {
        public User Pengguna { get; set; }
        public int CabangId { get; set; }
        private readonly ProductCatalogService service=new ProductCatalogService();
        private int? terpilih;
        private bool sedangMemuat;
        public KatalogForm(){InitializeComponent();}
        private void KatalogForm_Load(object sender,EventArgs e){Muat();}
        private void Muat()
        {
            sedangMemuat=true;
            try
            {
                gridKatalog.DataSource=service.AmbilPilihan(Pengguna,CabangId);
                gridKatalog.ClearSelection();
                if(terpilih.HasValue)
                    foreach(DataGridViewRow row in gridKatalog.Rows)
                    {
                        ProdukKatalog p=row.DataBoundItem as ProdukKatalog;
                        if(p==null||p.Id!=terpilih.Value)continue;
                        gridKatalog.CurrentCell=row.Cells[0];row.Selected=true;
                        textBoxSku.Text=p.Sku;textBoxNama.Text=p.NamaBarang;checkBoxAktif.Checked=p.IsActive;
                        break;
                    }
            }
            catch(InvalidOperationException ex){labelPesan.Text=ex.Message;}
            finally{sedangMemuat=false;}
        }
        private void gridKatalog_SelectionChanged(object sender,EventArgs e)
        {
            if(sedangMemuat||gridKatalog.SelectedRows.Count==0)return;
            ProdukKatalog p=gridKatalog.SelectedRows[0].DataBoundItem as ProdukKatalog;
            if(p==null)return;
            terpilih=p.Id;textBoxSku.Text=p.Sku;textBoxNama.Text=p.NamaBarang;checkBoxAktif.Checked=p.IsActive;
        }
        private void buttonBaru_Click(object sender,EventArgs e)
        {
            terpilih=null;gridKatalog.ClearSelection();textBoxSku.Clear();textBoxNama.Clear();checkBoxAktif.Checked=true;labelPesan.Text="";
        }
        private void buttonSimpan_Click(object sender,EventArgs e)
        {
            HasilKatalog hasil=service.Simpan(Pengguna,new PermintaanKatalog {
                Id=terpilih,Sku=textBoxSku.Text,NamaBarang=textBoxNama.Text,IsActive=checkBoxAktif.Checked});
            if(hasil.Berhasil){terpilih=hasil.KatalogId;Muat();}
            labelPesan.Text=hasil.Pesan;
        }
    }
}
