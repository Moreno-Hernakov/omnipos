using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class BahanBakuRepository
    {
        public List<BahanBaku> AmbilSemuaDenganStokCabang(int branchId, string kataKunci, bool hanyaStokMenipis)
        {
            List<BahanBaku> hasil = new List<BahanBaku>();
            string query =
                "SELECT rm.id, rm.nama_bahan, rm.satuan, rm.harga_beli_satuan, rm.stok_minimum, " +
                "COALESCE(bm.stok, 0.00) AS stok_cabang " +
                "FROM raw_materials rm " +
                "LEFT JOIN branch_materials bm ON bm.raw_material_id = rm.id AND bm.branch_id = @branchId " +
                "WHERE 1 = 1 ";

            if (!string.IsNullOrWhiteSpace(kataKunci))
            {
                query += "AND rm.nama_bahan LIKE @kata ";
            }

            if (hanyaStokMenipis)
            {
                query += "AND COALESCE(bm.stok, 0.00) <= rm.stok_minimum ";
            }

            query += "ORDER BY rm.nama_bahan ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);

                if (!string.IsNullOrWhiteSpace(kataKunci))
                {
                    perintah.Parameters.AddWithValue("@kata", "%" + kataKunci.Trim() + "%");
                }

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        BahanBaku item = new BahanBaku();
                        item.Id = pembaca.GetInt32("id");
                        item.NamaBahan = pembaca.GetString("nama_bahan");
                        item.Satuan = pembaca.GetString("satuan");
                        item.HargaBeliSatuan = pembaca.GetDecimal("harga_beli_satuan");
                        item.StokMinimum = pembaca.GetDecimal("stok_minimum");
                        item.StokCabang = pembaca.GetDecimal("stok_cabang");
                        hasil.Add(item);
                    }
                }
            }

            return hasil;
        }

        public List<BahanBaku> AmbilSemuaMaster()
        {
            List<BahanBaku> hasil = new List<BahanBaku>();
            const string query =
                "SELECT id, nama_bahan, satuan, harga_beli_satuan, stok_minimum " +
                "FROM raw_materials " +
                "ORDER BY nama_bahan ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        BahanBaku item = new BahanBaku();
                        item.Id = pembaca.GetInt32("id");
                        item.NamaBahan = pembaca.GetString("nama_bahan");
                        item.Satuan = pembaca.GetString("satuan");
                        item.HargaBeliSatuan = pembaca.GetDecimal("harga_beli_satuan");
                        item.StokMinimum = pembaca.GetDecimal("stok_minimum");
                        item.StokCabang = 0m;
                        hasil.Add(item);
                    }
                }
            }

            return hasil;
        }

        public bool CekNamaBahanAda(string namaBahan, int excludeId)
        {
            const string query =
                "SELECT COUNT(*) FROM raw_materials " +
                "WHERE LOWER(nama_bahan) = LOWER(@nama) AND id <> @excludeId";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@nama", namaBahan);
                perintah.Parameters.AddWithValue("@excludeId", excludeId);
                koneksi.Open();

                long jumlah = (long)perintah.ExecuteScalar();
                return jumlah > 0;
            }
        }

        public int Tambah(BahanBaku bahan)
        {
            const string query =
                "INSERT INTO raw_materials (nama_bahan, satuan, harga_beli_satuan, stok_minimum) " +
                "VALUES (@nama, @satuan, @harga, @stokMin); " +
                "SELECT LAST_INSERT_ID();";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@nama", bahan.NamaBahan);
                perintah.Parameters.AddWithValue("@satuan", bahan.Satuan);
                perintah.Parameters.AddWithValue("@harga", bahan.HargaBeliSatuan);
                perintah.Parameters.AddWithValue("@stokMin", bahan.StokMinimum);
                koneksi.Open();

                object hasil = perintah.ExecuteScalar();
                return Convert.ToInt32(hasil);
            }
        }

        // Memperbarui bahan dan menghitung ulang HPP seluruh menu yang memakainya dalam satu transaksi.
        public int UbahDanHitungUlangHpp(BahanBaku bahan)
        {
            const string queryUpdateBahan =
                "UPDATE raw_materials SET " +
                "nama_bahan = @nama, " +
                "satuan = @satuan, " +
                "harga_beli_satuan = @harga, " +
                "stok_minimum = @stokMin " +
                "WHERE id = @id";

            const string queryProdukTerkait =
                "SELECT DISTINCT product_id FROM product_recipes WHERE raw_material_id = @id";

            const string queryResepProduk =
                "SELECT pr.takaran, rm.harga_beli_satuan " +
                "FROM product_recipes pr " +
                "INNER JOIN raw_materials rm ON rm.id = pr.raw_material_id " +
                "WHERE pr.product_id = @productId";

            const string queryUpdateHpp =
                "UPDATE products SET hpp_manual = @hpp WHERE id = @productId";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    try
                    {
                        using (MySqlCommand perintah = new MySqlCommand(queryUpdateBahan, koneksi, transaksi))
                        {
                            perintah.Parameters.AddWithValue("@id", bahan.Id);
                            perintah.Parameters.AddWithValue("@nama", bahan.NamaBahan);
                            perintah.Parameters.AddWithValue("@satuan", bahan.Satuan);
                            perintah.Parameters.AddWithValue("@harga", bahan.HargaBeliSatuan);
                            perintah.Parameters.AddWithValue("@stokMin", bahan.StokMinimum);
                            perintah.ExecuteNonQuery();
                        }

                        List<int> produkIds = new List<int>();

                        using (MySqlCommand perintah = new MySqlCommand(queryProdukTerkait, koneksi, transaksi))
                        {
                            perintah.Parameters.AddWithValue("@id", bahan.Id);

                            using (MySqlDataReader pembaca = perintah.ExecuteReader())
                            {
                                while (pembaca.Read())
                                {
                                    produkIds.Add(pembaca.GetInt32("product_id"));
                                }
                            }
                        }

                        foreach (int productId in produkIds)
                        {
                            decimal totalHpp = 0m;

                            using (MySqlCommand perintah = new MySqlCommand(queryResepProduk, koneksi, transaksi))
                            {
                                perintah.Parameters.AddWithValue("@productId", productId);

                                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                                {
                                    while (pembaca.Read())
                                    {
                                        decimal takaran = pembaca.GetDecimal("takaran");
                                        decimal harga = pembaca.GetDecimal("harga_beli_satuan");
                                        totalHpp += takaran * harga;
                                    }
                                }
                            }

                            totalHpp = decimal.Round(totalHpp, 2);

                            using (MySqlCommand perintah = new MySqlCommand(queryUpdateHpp, koneksi, transaksi))
                            {
                                perintah.Parameters.AddWithValue("@hpp", totalHpp);
                                perintah.Parameters.AddWithValue("@productId", productId);
                                perintah.ExecuteNonQuery();
                            }
                        }

                        transaksi.Commit();
                        return produkIds.Count;
                    }
                    catch
                    {
                        transaksi.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool SedangDipakaiResep(int rawMaterialId)
        {
            const string query = "SELECT COUNT(*) FROM product_recipes WHERE raw_material_id = @id";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@id", rawMaterialId);
                koneksi.Open();

                long jumlah = (long)perintah.ExecuteScalar();
                return jumlah > 0;
            }
        }

        public void Hapus(int id)
        {
            const string query = "DELETE FROM raw_materials WHERE id = @id";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@id", id);
                koneksi.Open();
                perintah.ExecuteNonQuery();
            }
        }
    }
}
