using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class KategoriRepository
    {
        public List<Kategori> AmbilSemua()
        {
            List<Kategori> hasil = new List<Kategori>();
            const string query =
                "SELECT id, nama_kategori, tipe_bisnis " +
                "FROM categories " +
                "ORDER BY tipe_bisnis ASC, nama_kategori ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        Kategori item = new Kategori();
                        item.Id = pembaca.GetInt32("id");
                        item.NamaKategori = pembaca.GetString("nama_kategori");
                        item.TipeBisnis = pembaca.GetString("tipe_bisnis");
                        hasil.Add(item);
                    }
                }
            }

            return hasil;
        }

        public bool CekDuplikatNama(string namaKategori, string tipeBisnis, int excludeId)
        {
            const string query =
                "SELECT COUNT(*) FROM categories " +
                "WHERE LOWER(nama_kategori) = LOWER(@nama) AND tipe_bisnis = @tipe AND id <> @excludeId";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@nama", namaKategori);
                perintah.Parameters.AddWithValue("@tipe", tipeBisnis);
                perintah.Parameters.AddWithValue("@excludeId", excludeId);
                koneksi.Open();

                long jumlah = (long)perintah.ExecuteScalar();
                return jumlah > 0;
            }
        }

        public int Tambah(Kategori kategori)
        {
            const string query =
                "INSERT INTO categories (nama_kategori, tipe_bisnis) " +
                "VALUES (@nama, @tipe); " +
                "SELECT LAST_INSERT_ID();";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@nama", kategori.NamaKategori);
                perintah.Parameters.AddWithValue("@tipe", kategori.TipeBisnis);
                koneksi.Open();

                object hasil = perintah.ExecuteScalar();
                return System.Convert.ToInt32(hasil);
            }
        }

        public void Ubah(Kategori kategori)
        {
            const string query =
                "UPDATE categories SET nama_kategori = @nama, tipe_bisnis = @tipe " +
                "WHERE id = @id";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@id", kategori.Id);
                perintah.Parameters.AddWithValue("@nama", kategori.NamaKategori);
                perintah.Parameters.AddWithValue("@tipe", kategori.TipeBisnis);
                koneksi.Open();
                perintah.ExecuteNonQuery();
            }
        }

        public void Hapus(int id)
        {
            const string query = "DELETE FROM categories WHERE id = @id";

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
