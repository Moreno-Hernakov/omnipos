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

        // Menyimpan baris resep dan memperbarui HPP menu dalam satu transaksi database.
        public decimal SimpanResepDanHpp(int productId, List<ResepItem> items)
        {
            const string queryHapus = "DELETE FROM product_recipes WHERE product_id = @productId";
            const string queryInsert =
                "INSERT INTO product_recipes (product_id, raw_material_id, takaran) " +
                "VALUES (@productId, @rawMaterialId, @takaran)";
            const string queryAmbilHarga =
                "SELECT harga_beli_satuan FROM raw_materials WHERE id = @rawMaterialId LIMIT 1";
            const string queryUpdateHpp =
                "UPDATE products SET hpp_manual = @hpp WHERE id = @productId";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    try
                    {
                        using (MySqlCommand perintah = new MySqlCommand(queryHapus, koneksi, transaksi))
                        {
                            perintah.Parameters.AddWithValue("@productId", productId);
                            perintah.ExecuteNonQuery();
                        }

                        decimal totalHpp = 0m;

                        foreach (ResepItem item in items)
                        {
                            decimal hargaSatuan = item.HargaBeliSatuan;

                            using (MySqlCommand perintahHarga = new MySqlCommand(queryAmbilHarga, koneksi, transaksi))
                            {
                                perintahHarga.Parameters.AddWithValue("@rawMaterialId", item.RawMaterialId);
                                object hasilHarga = perintahHarga.ExecuteScalar();
                                if (hasilHarga != null)
                                {
                                    hargaSatuan = System.Convert.ToDecimal(hasilHarga);
                                }
                            }

                            using (MySqlCommand perintahInsert = new MySqlCommand(queryInsert, koneksi, transaksi))
                            {
                                perintahInsert.Parameters.AddWithValue("@productId", productId);
                                perintahInsert.Parameters.AddWithValue("@rawMaterialId", item.RawMaterialId);
                                perintahInsert.Parameters.AddWithValue("@takaran", item.Takaran);
                                perintahInsert.ExecuteNonQuery();
                            }

                            totalHpp += item.Takaran * hargaSatuan;
                        }

                        totalHpp = decimal.Round(totalHpp, 2);

                        using (MySqlCommand perintahUpdate = new MySqlCommand(queryUpdateHpp, koneksi, transaksi))
                        {
                            perintahUpdate.Parameters.AddWithValue("@hpp", totalHpp);
                            perintahUpdate.Parameters.AddWithValue("@productId", productId);
                            perintahUpdate.ExecuteNonQuery();
                        }

                        transaksi.Commit();
                        return totalHpp;
                    }
                    catch
                    {
                        transaksi.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
