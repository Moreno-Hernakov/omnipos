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

        // Gate yang sama dengan inventaris/master, sebelum lock akun atau cabang.
        public void KunciKonfigurasi(MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            const string query =
                "SELECT setting_key, setting_value FROM app_config " +
                "WHERE setting_key IN ('enable_fnb', 'enable_multi_branch', 'enable_recipe_bom', 'enable_retail') " +
                "ORDER BY setting_key FOR UPDATE";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            using (MySqlDataReader pembaca = perintah.ExecuteReader())
            {
                while (pembaca.Read()) { }
            }
        }

        // Semua tulisan memakai transaksi yang juga memegang lock validasi actor.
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
