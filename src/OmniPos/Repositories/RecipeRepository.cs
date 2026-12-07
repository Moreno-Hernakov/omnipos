using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace OmniPos.Repositories
{
    // Query minimal untuk rekalkulasi HPP bahan baku. Koneksi/transaksi milik pemanggil.
    public class RecipeRepository
    {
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
