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

        public BahanBaku Ambil(MySqlConnection koneksi, MySqlTransaction transaksi, int id)
        {
            using (MySqlCommand perintah = new MySqlCommand(
                "SELECT id,nama_bahan,satuan,harga_beli_satuan,stok_minimum FROM raw_materials " +
                "WHERE id=@id FOR UPDATE", koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", id);
                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read()) return null;
                    return new BahanBaku { Id=id, NamaBahan=pembaca.GetString("nama_bahan"),
                        Satuan=pembaca.GetString("satuan"),
                        HargaBeliSatuan=pembaca.GetDecimal("harga_beli_satuan"),
                        StokMinimum=pembaca.GetDecimal("stok_minimum") };
                }
            }
        }

        public bool CekNamaBahanAda(MySqlConnection koneksi, MySqlTransaction transaksi,
            string nama, int excludeId)
        {
            using (MySqlCommand perintah = new MySqlCommand(
                "SELECT COUNT(*) FROM raw_materials WHERE LOWER(nama_bahan)=LOWER(@nama) AND id<>@id",
                koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@nama", nama);
                perintah.Parameters.AddWithValue("@id", excludeId);
                return Convert.ToInt32(perintah.ExecuteScalar()) > 0;
            }
        }

        public int Simpan(MySqlConnection koneksi, MySqlTransaction transaksi, BahanBaku bahan)
        {
            string query = bahan.Id == 0
                ? "INSERT INTO raw_materials(nama_bahan,satuan,harga_beli_satuan,stok_minimum) " +
                  "VALUES(@nama,@satuan,@harga,@minimum); SELECT LAST_INSERT_ID();"
                : "UPDATE raw_materials SET nama_bahan=@nama,satuan=@satuan," +
                  "harga_beli_satuan=@harga,stok_minimum=@minimum WHERE id=@id";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", bahan.Id);
                perintah.Parameters.AddWithValue("@nama", bahan.NamaBahan);
                perintah.Parameters.AddWithValue("@satuan", bahan.Satuan);
                perintah.Parameters.AddWithValue("@harga", bahan.HargaBeliSatuan);
                perintah.Parameters.AddWithValue("@minimum", bahan.StokMinimum);
                if (bahan.Id == 0) return Convert.ToInt32(perintah.ExecuteScalar());
                perintah.ExecuteNonQuery();
                return bahan.Id;
            }
        }

        public bool SudahDipakai(MySqlConnection koneksi, MySqlTransaction transaksi, int id)
        {
            const string query = "SELECT EXISTS(SELECT 1 FROM product_recipes WHERE raw_material_id=@id) " +
                "OR EXISTS(SELECT 1 FROM branch_materials WHERE raw_material_id=@id AND stok<>0) " +
                "OR EXISTS(SELECT 1 FROM stock_movements WHERE tipe_item='material' AND item_id=@id) " +
                "OR EXISTS(SELECT 1 FROM stock_transfer_details WHERE tipe_item='material' AND item_id=@id)";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", id);
                return Convert.ToInt32(perintah.ExecuteScalar()) != 0;
            }
        }

        public void Hapus(MySqlConnection koneksi, MySqlTransaction transaksi, int id)
        {
            using (MySqlCommand perintah = new MySqlCommand(
                "DELETE FROM raw_materials WHERE id=@id", koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", id);
                perintah.ExecuteNonQuery();
            }
        }
    }
}
