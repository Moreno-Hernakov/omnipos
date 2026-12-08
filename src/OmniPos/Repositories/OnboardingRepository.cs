using System;
using System.Globalization;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class OnboardingRepository
    {
        public bool UsernameDipakai(string username, int kecualiUserId)
        {
            const string query = "SELECT COUNT(*) FROM users WHERE username = @username AND id <> @id";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@username", username);
                perintah.Parameters.AddWithValue("@id", kecualiUserId);
                koneksi.Open();

                return Convert.ToInt32(perintah.ExecuteScalar()) > 0;
            }
        }

        // Semua tulisan onboarding memakai satu transaksi: app_config, branches, users, is_onboarded.
        public void Simpan(DataOnboarding data)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    try
                    {
                        const string cekOnboarding =
                            "SELECT setting_value FROM app_config WHERE setting_key = 'is_onboarded' FOR UPDATE";
                        using (MySqlCommand perintah = new MySqlCommand(cekOnboarding, koneksi, transaksi))
                        {
                            object nilai = perintah.ExecuteScalar();
                            if (nilai == null || nilai == DBNull.Value || nilai.ToString() != "0")
                            {
                                throw new InvalidOperationException(
                                    "Toko sudah atau sedang disiapkan. Muat ulang aplikasi sebelum mencoba lagi.");
                            }
                        }

                        // Kunci baris onboarding sampai commit agar sesi pertama saja dapat menyimpan.
                        SimpanKonfigurasi(koneksi, transaksi, "business_name", data.NamaUsaha.Trim());
                        SimpanKonfigurasi(koneksi, transaksi, "business_address", data.AlamatUsaha.Trim());
                        SimpanKonfigurasi(koneksi, transaksi, "business_phone", data.TeleponUsaha.Trim());
                        SimpanKonfigurasi(koneksi, transaksi, "enable_retail", KonversiFlag(data.EnableRetail));
                        SimpanKonfigurasi(koneksi, transaksi, "enable_fnb", KonversiFlag(data.EnableFnb));
                        SimpanKonfigurasi(koneksi, transaksi, "enable_recipe_bom", KonversiFlag(data.EnableRecipeBom));
                        SimpanKonfigurasi(koneksi, transaksi, "enable_service", KonversiFlag(data.EnableService));
                        SimpanKonfigurasi(koneksi, transaksi, "enable_shift", KonversiFlag(data.EnableShift));
                        SimpanKonfigurasi(koneksi, transaksi, "enable_multi_branch", KonversiFlag(data.EnableMultiBranch));
                        SimpanKonfigurasi(
                            koneksi,
                            transaksi,
                            "tax_percentage",
                            data.TaxPercentage.ToString("0.##", CultureInfo.InvariantCulture));

                        int cabangPusatId = SimpanCabangPusat(koneksi, transaksi, data);
                        SimpanAkunAdmin(koneksi, transaksi, data, cabangPusatId);

                        // Ditulis paling akhir agar wizard baru dianggap selesai setelah semua data sukses.
                        SimpanKonfigurasi(koneksi, transaksi, "is_onboarded", "1");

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

        private void SimpanKonfigurasi(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            string kunci,
            string nilai)
        {
            const string query =
                "INSERT INTO app_config (setting_key, setting_value) VALUES (@kunci, @nilai) " +
                "ON DUPLICATE KEY UPDATE setting_value = VALUES(setting_value)";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@kunci", kunci);
                perintah.Parameters.AddWithValue("@nilai", nilai);
                perintah.ExecuteNonQuery();
            }
        }

        private int SimpanCabangPusat(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            DataOnboarding data)
        {
            int cabangId = 1;
            int jumlah;

            using (MySqlCommand cek = new MySqlCommand(
                "SELECT COUNT(*) FROM branches WHERE id = 1", koneksi, transaksi))
            {
                jumlah = Convert.ToInt32(cek.ExecuteScalar());
            }

            if (jumlah > 0)
            {
                const string update =
                    "UPDATE branches SET nama_cabang = @nama, alamat = @alamat, no_telp = @telepon, is_pusat = 1 " +
                    "WHERE id = 1";

                using (MySqlCommand perintah = new MySqlCommand(update, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@nama", data.NamaCabang.Trim());
                    perintah.Parameters.AddWithValue("@alamat", data.AlamatCabang.Trim());
                    perintah.Parameters.AddWithValue("@telepon", data.TeleponCabang.Trim());
                    perintah.ExecuteNonQuery();
                }
            }
            else
            {
                const string insert =
                    "INSERT INTO branches (id, nama_cabang, alamat, no_telp, is_pusat) " +
                    "VALUES (1, @nama, @alamat, @telepon, 1)";

                using (MySqlCommand perintah = new MySqlCommand(insert, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@nama", data.NamaCabang.Trim());
                    perintah.Parameters.AddWithValue("@alamat", data.AlamatCabang.Trim());
                    perintah.Parameters.AddWithValue("@telepon", data.TeleponCabang.Trim());
                    perintah.ExecuteNonQuery();
                }
            }

            // Hanya satu cabang pusat.
            using (MySqlCommand reset = new MySqlCommand(
                "UPDATE branches SET is_pusat = 0 WHERE id <> 1", koneksi, transaksi))
            {
                reset.ExecuteNonQuery();
            }

            return cabangId;
        }

        private void SimpanAkunAdmin(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            DataOnboarding data,
            int cabangId)
        {
            int jumlah;

            using (MySqlCommand cek = new MySqlCommand(
                "SELECT COUNT(*) FROM users WHERE id = 1", koneksi, transaksi))
            {
                jumlah = Convert.ToInt32(cek.ExecuteScalar());
            }

            if (jumlah > 0)
            {
                const string update =
                    "UPDATE users SET username = @username, password_hash = @hash, nama_lengkap = @nama, " +
                    "branch_id = @cabang, role = 'super_admin', is_active = 1 WHERE id = 1";

                using (MySqlCommand perintah = new MySqlCommand(update, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@username", data.UsernameAdmin.Trim());
                    perintah.Parameters.AddWithValue("@hash", data.PasswordHash);
                    perintah.Parameters.AddWithValue("@nama", data.NamaLengkapAdmin.Trim());
                    perintah.Parameters.AddWithValue("@cabang", cabangId);
                    perintah.ExecuteNonQuery();
                }
            }
            else
            {
                const string insert =
                    "INSERT INTO users (id, branch_id, username, password_hash, nama_lengkap, role, is_active) " +
                    "VALUES (1, @cabang, @username, @hash, @nama, 'super_admin', 1)";

                using (MySqlCommand perintah = new MySqlCommand(insert, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@cabang", cabangId);
                    perintah.Parameters.AddWithValue("@username", data.UsernameAdmin.Trim());
                    perintah.Parameters.AddWithValue("@hash", data.PasswordHash);
                    perintah.Parameters.AddWithValue("@nama", data.NamaLengkapAdmin.Trim());
                    perintah.ExecuteNonQuery();
                }
            }
        }

        private string KonversiFlag(bool aktif)
        {
            return aktif ? "1" : "0";
        }
    }
}
