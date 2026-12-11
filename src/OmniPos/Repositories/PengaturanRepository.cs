using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace OmniPos.Repositories
{
    public class PengaturanRepository
    {
        public Dictionary<string, string> AmbilSemua()
        {
            Dictionary<string, string> hasil = new Dictionary<string, string>();
            const string query = "SELECT setting_key, setting_value FROM app_config";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        string kunci = pembaca.GetString("setting_key");
                        string nilai = pembaca.IsDBNull(pembaca.GetOrdinal("setting_value"))
                            ? ""
                            : pembaca.GetString("setting_value");

                        hasil[kunci] = nilai;
                    }
                }
            }

            return hasil;
        }

        // Menyimpan beberapa kunci sekaligus dalam satu transaksi agar profil toko tidak setengah berubah.
        public void SimpanNilai(Dictionary<string, string> nilai)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    try
                    {
                        SimpanNilai(koneksi, transaksi, nilai);
                        transaksi.Commit();
                    }
                    catch
                    {
                        try
                        {
                            transaksi.Rollback();
                        }
                        catch (MySqlException)
                        {
                            // Rollback gagal tidak boleh menutupi error asli.
                        }

                        throw;
                    }
                }
            }
        }

        // Versi transaksional agar caller bisa menggabungkan validasi otorisasi dan write dalam transaksi yang sama.
        public void SimpanNilai(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            Dictionary<string, string> nilai)
        {
            const string query =
                "INSERT INTO app_config (setting_key, setting_value) VALUES (@kunci, @nilai) " +
                "ON DUPLICATE KEY UPDATE setting_value = VALUES(setting_value)";

            foreach (KeyValuePair<string, string> item in nilai)
            {
                using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@kunci", item.Key);
                    perintah.Parameters.AddWithValue("@nilai", item.Value);
                    perintah.ExecuteNonQuery();
                }
            }
        }

        public Dictionary<string, string> AmbilSemua(MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            Dictionary<string, string> hasil = new Dictionary<string, string>();
            const string query = "SELECT setting_key, setting_value FROM app_config";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            using (MySqlDataReader pembaca = perintah.ExecuteReader())
            {
                while (pembaca.Read())
                {
                    string kunci = pembaca.GetString("setting_key");
                    string nilai = pembaca.IsDBNull(pembaca.GetOrdinal("setting_value"))
                        ? ""
                        : pembaca.GetString("setting_value");

                    hasil[kunci] = nilai;
                }
            }

            return hasil;
        }

        // Kunci baris config agar pembacaan flag konsisten dengan writer lain dalam transaksi.
        public string AmbilNilaiUntukKunci(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            string kunci)
        {
            const string query =
                "SELECT setting_value FROM app_config WHERE setting_key = @kunci LIMIT 1 FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@kunci", kunci);
                object hasil = perintah.ExecuteScalar();
                return hasil == null || hasil == DBNull.Value ? null : hasil.ToString();
            }
        }

        public string AmbilNamaCabang(int branchId)
        {
            const string query = "SELECT nama_cabang FROM branches WHERE id = @id LIMIT 1";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@id", branchId);
                koneksi.Open();

                object hasil = perintah.ExecuteScalar();
                return hasil == null ? "" : hasil.ToString();
            }
        }
    }
}
