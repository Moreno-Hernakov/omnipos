using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class ResepRepository
    {
        public List<ResepItem> AmbilResepProduk(int productId)
        {
            List<ResepItem> hasil = new List<ResepItem>();
            const string query =
                "SELECT pr.id, pr.product_id, pr.raw_material_id, " +
                "rm.nama_bahan, rm.satuan, pr.takaran, rm.harga_beli_satuan " +
                "FROM product_recipes pr " +
                "INNER JOIN raw_materials rm ON rm.id = pr.raw_material_id " +
                "WHERE pr.product_id = @productId " +
                "ORDER BY rm.nama_bahan ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@productId", productId);
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        ResepItem item = new ResepItem();
                        item.Id = pembaca.GetInt32("id");
                        item.ProductId = pembaca.GetInt32("product_id");
                        item.RawMaterialId = pembaca.GetInt32("raw_material_id");
                        item.NamaBahan = pembaca.GetString("nama_bahan");
                        item.Satuan = pembaca.GetString("satuan");
                        item.Takaran = pembaca.GetDecimal("takaran");
                        item.HargaBeliSatuan = pembaca.GetDecimal("harga_beli_satuan");
                        hasil.Add(item);
                    }
                }
            }

            return hasil;
        }

        public void GantiResep(MySqlConnection koneksi, MySqlTransaction transaksi,
            int productId, List<ResepItem> items)
        {
            using (MySqlCommand hapus = new MySqlCommand(
                "DELETE FROM product_recipes WHERE product_id=@id", koneksi, transaksi))
            {
                hapus.Parameters.AddWithValue("@id", productId);
                hapus.ExecuteNonQuery();
            }
            foreach (ResepItem item in items)
            {
                using (MySqlCommand tambah = new MySqlCommand(
                    "INSERT INTO product_recipes(product_id,raw_material_id,takaran) VALUES(@p,@b,@q)",
                    koneksi, transaksi))
                {
                    tambah.Parameters.AddWithValue("@p", productId);
                    tambah.Parameters.AddWithValue("@b", item.RawMaterialId);
                    tambah.Parameters.AddWithValue("@q", item.Takaran);
                    tambah.ExecuteNonQuery();
                }
            }
        }
        // Produk F&B (semua cabang) yang memakai bahan ini, beserta seluruh komponen resepnya.
        public List<int> AmbilProdukMemakaiBahan(MySqlConnection koneksi,
            MySqlTransaction transaksi, int rawMaterialId)
        {
            const string query =
                "SELECT DISTINCT p.id FROM product_recipes pr " +
                "INNER JOIN products p ON p.id = pr.product_id " +
                "WHERE pr.raw_material_id = @bahan AND p.tipe = 'fnb' ORDER BY p.id";

            List<int> hasil = new List<int>();

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@bahan", rawMaterialId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(pembaca.GetInt32(0));
                    }
                }
            }

            return hasil;
        }

        public void KunciProduk(MySqlConnection koneksi, MySqlTransaction transaksi, int produkId)
        {
            const string query = "SELECT id FROM products WHERE id = @id FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", produkId);

                if (perintah.ExecuteScalar() == null)
                {
                    throw new InvalidOperationException(
                        "Produk F&B tidak ditemukan saat menghitung ulang HPP.");
                }
            }
        }

        // SUM(takaran * harga_beli_satuan) presisi DECIMAL, tanpa pembulatan di SQL.
        public decimal HitungHppProduk(MySqlConnection koneksi, MySqlTransaction transaksi,
            int produkId)
        {
            const string query =
                "SELECT CAST(COALESCE(SUM(pr.takaran * r.harga_beli_satuan), 0) AS CHAR) " +
                "FROM product_recipes pr " +
                "INNER JOIN raw_materials r ON r.id = pr.raw_material_id " +
                "WHERE pr.product_id = @produk";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@produk", produkId);
                object hasil = perintah.ExecuteScalar();
                decimal jumlah;
                if (hasil == null || hasil == DBNull.Value ||
                    !decimal.TryParse(Convert.ToString(hasil, System.Globalization.CultureInfo.InvariantCulture),
                        System.Globalization.NumberStyles.Number,
                        System.Globalization.CultureInfo.InvariantCulture, out jumlah))
                {
                    throw new InvalidOperationException("HPP melebihi batas perhitungan yang dapat disimpan.");
                }

                return jumlah;
            }
        }

        public void SimpanHppProduk(MySqlConnection koneksi, MySqlTransaction transaksi,
            int produkId, decimal hpp)
        {
            const string query = "UPDATE products SET hpp_manual = @hpp WHERE id = @id";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@hpp", hpp);
                perintah.Parameters.AddWithValue("@id", produkId);

                // MySQL mengembalikan 0 bila nilai tidak berubah; verifikasi nilai saat itu.
                if (perintah.ExecuteNonQuery() == 1)
                {
                    return;
                }
            }

            const string queryCek = "SELECT hpp_manual FROM products WHERE id = @id";

            using (MySqlCommand perintah = new MySqlCommand(queryCek, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", produkId);
                object nilai = perintah.ExecuteScalar();

                if (nilai == null || nilai == DBNull.Value || Convert.ToDecimal(nilai) != hpp)
                {
                    throw new InvalidOperationException(
                        "Produk F&B tidak ditemukan saat memperbarui HPP.");
                }
            }
        }
    }
}
