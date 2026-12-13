using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class ProductCatalogRepository
    {
        public ProdukKatalog Ambil(MySqlConnection k, MySqlTransaction t, int id, bool kunci)
        {
            using (MySqlCommand c=new MySqlCommand("SELECT id,sku,nama_barang,satuan,is_active FROM product_catalog WHERE id=@id"+(kunci?" FOR UPDATE":""),k,t))
            {
                c.Parameters.AddWithValue("@id",id);
                using(MySqlDataReader r=c.ExecuteReader()) return r.Read()?Baca(r):null;
            }
        }
        private ProdukKatalog Baca(MySqlDataReader r)
        {
            return new ProdukKatalog {Id=r.GetInt32("id"),Sku=r.GetString("sku"),
                NamaBarang=r.GetString("nama_barang"),Satuan=r.GetString("satuan"),IsActive=r.GetBoolean("is_active")};
        }
        public List<ProdukKatalog> AmbilSemua(MySqlConnection k, MySqlTransaction t)
        {
            List<ProdukKatalog> hasil=new List<ProdukKatalog>();
            using(MySqlCommand c=new MySqlCommand("SELECT id,sku,nama_barang,satuan,is_active FROM product_catalog ORDER BY sku",k,t))
            using(MySqlDataReader r=c.ExecuteReader()) while(r.Read())hasil.Add(Baca(r));
            return hasil;
        }
        public void KunciDaftar(MySqlConnection k,MySqlTransaction t,List<int> ids)
        {
            ids.Sort(); int? lalu=null;
            foreach(int id in ids)
            {
                if(lalu==id)continue;
                if(Ambil(k,t,id,true)==null)throw new InvalidOperationException("Identitas katalog tidak ditemukan.");
                lalu=id;
            }
        }
        public int Simpan(MySqlConnection k,MySqlTransaction t,PermintaanKatalog data)
        {
            string sql=data.Id.HasValue?"UPDATE product_catalog SET sku=@sku,nama_barang=@nama,is_active=@aktif WHERE id=@id":
                "INSERT INTO product_catalog(sku,nama_barang,satuan,is_active) VALUES(@sku,@nama,'pcs',@aktif); SELECT LAST_INSERT_ID();";
            using(MySqlCommand c=new MySqlCommand(sql,k,t))
            {
                c.Parameters.AddWithValue("@sku",data.Sku);c.Parameters.AddWithValue("@nama",data.NamaBarang);
                c.Parameters.AddWithValue("@aktif",data.IsActive?1:0);c.Parameters.AddWithValue("@id",(object)data.Id??DBNull.Value);
                if(!data.Id.HasValue)return Convert.ToInt32(c.ExecuteScalar());
                c.ExecuteNonQuery();return data.Id.Value;
            }
        }
        public TujuanProdukTransfer AmbilTujuan(MySqlConnection k,MySqlTransaction t,int cabang,int katalog)
        {
            const string sql="SELECT p.id,p.nama_produk,c.id AS catalog_id,c.sku,c.nama_barang FROM products p " +
                "JOIN product_catalog c ON c.id=p.catalog_product_id WHERE p.branch_id=@c AND p.catalog_product_id=@k " +
                "AND p.tipe='retail' AND p.is_active=1 AND c.is_active=1";
            using(MySqlCommand c=new MySqlCommand(sql,k,t))
            {
                c.Parameters.AddWithValue("@c",cabang);c.Parameters.AddWithValue("@k",katalog);
                using(MySqlDataReader r=c.ExecuteReader())return r.Read()?new TujuanProdukTransfer {
                    ProdukTujuanId=r.GetInt32("id"),KatalogId=r.GetInt32("catalog_id"),Sku=r.GetString("sku"),
                    NamaBarang=r.GetString("nama_barang"),NamaProdukTujuan=r.GetString("nama_produk")}:null;
            }
        }
        public bool ProdukSudahDipakai(MySqlConnection k,MySqlTransaction t,int id)
        {
            const string sql="SELECT EXISTS(SELECT 1 FROM transaction_details WHERE product_id=@id) OR " +
                "EXISTS(SELECT 1 FROM stock_movements WHERE tipe_item='product' AND item_id=@id) OR " +
                "EXISTS(SELECT 1 FROM stock_transfer_details WHERE tipe_item='product' AND (item_id=@id OR tujuan_product_id=@id))";
            using(MySqlCommand c=new MySqlCommand(sql,k,t)){c.Parameters.AddWithValue("@id",id);return Convert.ToInt32(c.ExecuteScalar())!=0;}
        }
        public bool IdentitasSudahDipakai(MySqlConnection k,MySqlTransaction t,int id)
        {
            const string sql="SELECT EXISTS(SELECT 1 FROM stock_transfer_details WHERE catalog_product_id=@id) OR " +
                "EXISTS(SELECT 1 FROM products p JOIN stock_transfer_details d ON d.tipe_item='product' AND (d.item_id=p.id OR d.tujuan_product_id=p.id) WHERE p.catalog_product_id=@id) OR " +
                "EXISTS(SELECT 1 FROM products p JOIN transaction_details d ON d.product_id=p.id WHERE p.catalog_product_id=@id) OR " +
                "EXISTS(SELECT 1 FROM products p JOIN stock_movements m ON m.tipe_item='product' AND m.item_id=p.id WHERE p.catalog_product_id=@id)";
            using(MySqlCommand c=new MySqlCommand(sql,k,t)){c.Parameters.AddWithValue("@id",id);return Convert.ToInt32(c.ExecuteScalar())!=0;}
        }
        public bool DuplikatCabang(MySqlConnection k,MySqlTransaction t,int cabang,int katalog,int? produk)
        {
            using(MySqlCommand c=new MySqlCommand("SELECT COUNT(*) FROM products WHERE branch_id=@c AND catalog_product_id=@k AND id<>@p",k,t))
            {
                c.Parameters.AddWithValue("@c",cabang);c.Parameters.AddWithValue("@k",katalog);c.Parameters.AddWithValue("@p",produk??0);
                return Convert.ToInt32(c.ExecuteScalar())>0;
            }
        }
    }
}
