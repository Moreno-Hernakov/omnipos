using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class CabangRepository
    {
        public List<Cabang> AmbilSemua()
        {
            List<Cabang> hasil = new List<Cabang>();
            const string query =
                "SELECT id, nama_cabang, alamat, no_telp, is_pusat FROM branches " +
                "ORDER BY is_pusat DESC, nama_cabang ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(BacaCabang(pembaca));
                    }
                }
            }

            return hasil;
        }

        public Cabang CariBerdasarkanId(int id)
        {
            const string query =
                "SELECT id, nama_cabang, alamat, no_telp, is_pusat FROM branches WHERE id = @id LIMIT 1";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@id", id);
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    return BacaCabang(pembaca);
                }
            }
        }

        // Cabang baru selalu bukan pusat; status pusat hanya ditentukan saat onboarding.
        public void Tambah(Cabang cabang)
        {
            const string query =
                "INSERT INTO branches (nama_cabang, alamat, no_telp, is_pusat) " +
                "VALUES (@nama, @alamat, @telepon, 0)";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@nama", cabang.NamaCabang);
                perintah.Parameters.AddWithValue("@alamat", cabang.Alamat);
                perintah.Parameters.AddWithValue("@telepon", cabang.NoTelp);
                koneksi.Open();
                perintah.ExecuteNonQuery();
            }
        }

        public void Tambah(MySqlConnection koneksi, MySqlTransaction transaksi, Cabang cabang)
        {
            const string query =
                "INSERT INTO branches (nama_cabang, alamat, no_telp, is_pusat) " +
                "VALUES (@nama, @alamat, @telepon, 0)";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@nama", cabang.NamaCabang);
                perintah.Parameters.AddWithValue("@alamat", cabang.Alamat);
                perintah.Parameters.AddWithValue("@telepon", cabang.NoTelp);
                perintah.ExecuteNonQuery();
            }
        }

        // is_pusat sengaja tidak diubah dari halaman pengaturan.
        public void Ubah(Cabang cabang)
        {
            const string query =
                "UPDATE branches SET nama_cabang = @nama, alamat = @alamat, no_telp = @telepon WHERE id = @id";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@nama", cabang.NamaCabang);
                perintah.Parameters.AddWithValue("@alamat", cabang.Alamat);
                perintah.Parameters.AddWithValue("@telepon", cabang.NoTelp);
                perintah.Parameters.AddWithValue("@id", cabang.Id);
                koneksi.Open();
                perintah.ExecuteNonQuery();
            }
        }

        public void Ubah(MySqlConnection koneksi, MySqlTransaction transaksi, Cabang cabang)
        {
            const string query =
                "UPDATE branches SET nama_cabang = @nama, alamat = @alamat, no_telp = @telepon WHERE id = @id";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@nama", cabang.NamaCabang);
                perintah.Parameters.AddWithValue("@alamat", cabang.Alamat);
                perintah.Parameters.AddWithValue("@telepon", cabang.NoTelp);
                perintah.Parameters.AddWithValue("@id", cabang.Id);
                perintah.ExecuteNonQuery();
            }
        }

        private Cabang BacaCabang(MySqlDataReader pembaca)
        {
            Cabang cabang = new Cabang();
            cabang.Id = pembaca.GetInt32("id");
            cabang.NamaCabang = pembaca.GetString("nama_cabang");
            cabang.Alamat = pembaca.IsDBNull(pembaca.GetOrdinal("alamat"))
                ? ""
                : pembaca.GetString("alamat");
            cabang.NoTelp = pembaca.IsDBNull(pembaca.GetOrdinal("no_telp"))
                ? ""
                : pembaca.GetString("no_telp");
            cabang.IsPusat = pembaca.GetBoolean("is_pusat");
            return cabang;
        }
    }
}
