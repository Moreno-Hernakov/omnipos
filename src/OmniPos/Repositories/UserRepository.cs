using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class UserRepository
    {
        public User CariBerdasarkanUsername(string username)
        {
            const string query =
                "SELECT id, branch_id, username, password_hash, nama_lengkap, role, is_active " +
                "FROM users WHERE username = @username LIMIT 1";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@username", username);

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    User pengguna = new User();
                    pengguna.Id = pembaca.GetInt32("id");
                    pengguna.BranchId = pembaca.IsDBNull(pembaca.GetOrdinal("branch_id"))
                        ? (int?)null
                        : pembaca.GetInt32("branch_id");
                    pengguna.Username = pembaca.GetString("username");
                    pengguna.PasswordHash = pembaca.GetString("password_hash");
                    pengguna.NamaLengkap = pembaca.GetString("nama_lengkap");
                    pengguna.Role = pembaca.GetString("role");
                    pengguna.IsActive = pembaca.GetBoolean("is_active");

                    return pengguna;
                }
            }
        }

        public List<User> AmbilSemua()
        {
            List<User> hasil = new List<User>();
            const string query =
                "SELECT u.id, u.branch_id, u.username, u.password_hash, u.nama_lengkap, u.role, u.is_active, " +
                "b.nama_cabang FROM users u LEFT JOIN branches b ON b.id = u.branch_id " +
                "ORDER BY u.id ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        User pengguna = BacaUser(pembaca);
                        hasil.Add(pengguna);
                    }
                }
            }

            return hasil;
        }

        public User CariBerdasarkanId(int id)
        {
            const string query =
                "SELECT u.id, u.branch_id, u.username, u.password_hash, u.nama_lengkap, u.role, u.is_active, " +
                "b.nama_cabang FROM users u LEFT JOIN branches b ON b.id = u.branch_id WHERE u.id = @id LIMIT 1";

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

                    return BacaUser(pembaca);
                }
            }
        }

        // Dipakai oleh validasi otorisasi di dalam transaksi write; kunci baris actor sampai commit/rollback.
        public User CariBerdasarkanIdUntukKunci(MySqlConnection koneksi, MySqlTransaction transaksi, int id)
        {
            const string query =
                "SELECT u.id, u.branch_id, u.username, u.password_hash, u.nama_lengkap, u.role, u.is_active, " +
                "b.nama_cabang FROM users u LEFT JOIN branches b ON b.id = u.branch_id WHERE u.id = @id LIMIT 1 FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", id);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    return BacaUser(pembaca);
                }
            }
        }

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

        public bool UsernameDipakai(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            string username,
            int kecualiUserId)
        {
            const string query = "SELECT COUNT(*) FROM users WHERE username = @username AND id <> @id";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@username", username);
                perintah.Parameters.AddWithValue("@id", kecualiUserId);
                return Convert.ToInt32(perintah.ExecuteScalar()) > 0;
            }
        }

        public int HitungSuperAdminAktif(int kecualiUserId)
        {
            const string query =
                "SELECT COUNT(*) FROM users WHERE role = 'super_admin' AND is_active = 1 AND id <> @id";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@id", kecualiUserId);
                koneksi.Open();

                return Convert.ToInt32(perintah.ExecuteScalar());
            }
        }

        public int Tambah(User pengguna)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    int id = Tambah(koneksi, transaksi, pengguna);
                    transaksi.Commit();
                    return id;
                }
            }
        }

        public int Tambah(MySqlConnection koneksi, MySqlTransaction transaksi, User pengguna)
        {
            const string query =
                "INSERT INTO users (branch_id, username, password_hash, nama_lengkap, role, is_active) " +
                "VALUES (@cabang, @username, @hash, @nama, @role, @aktif)";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@cabang", pengguna.BranchId);
                perintah.Parameters.AddWithValue("@username", pengguna.Username);
                perintah.Parameters.AddWithValue("@hash", pengguna.PasswordHash);
                perintah.Parameters.AddWithValue("@nama", pengguna.NamaLengkap);
                perintah.Parameters.AddWithValue("@role", pengguna.Role);
                perintah.Parameters.AddWithValue("@aktif", pengguna.IsActive);
                perintah.ExecuteNonQuery();
                return Convert.ToInt32(perintah.LastInsertedId);
            }
        }

        // passwordHashBaru null berarti password lama dipertahankan.
        public void Ubah(User pengguna, string passwordHashBaru)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    Ubah(koneksi, transaksi, pengguna, passwordHashBaru);
                    transaksi.Commit();
                }
            }
        }

        // Overload lama dipertahankan untuk kompatibilitas caller; guard dihitung dari state aktual terkunci.
        public void Ubah(User pengguna, string passwordHashBaru, bool guardSuperAdminAktif)
        {
            Ubah(pengguna, passwordHashBaru);
        }

        // Guard dihitung dari state target aktual + proposed state di transaksi yang sama.
        // Ini menutup celah role target basi dan mencegah 0 Super Admin aktif.
        public void Ubah(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            User pengguna,
            string passwordHashBaru)
        {
            bool perluGuard = pengguna.Role != "super_admin" || !pengguna.IsActive;

            if (perluGuard)
            {
                const string queryKunci =
                    "SELECT id FROM users WHERE role = 'super_admin' AND is_active = 1 FOR UPDATE";

                int jumlahSuperAdminAktif = 0;
                bool targetMasihSuperAdminAktif = false;

                using (MySqlCommand perintahKunci = new MySqlCommand(queryKunci, koneksi, transaksi))
                using (MySqlDataReader pembaca = perintahKunci.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        jumlahSuperAdminAktif++;

                        if (pembaca.GetInt32("id") == pengguna.Id)
                        {
                            targetMasihSuperAdminAktif = true;
                        }
                    }
                }

                if (targetMasihSuperAdminAktif && jumlahSuperAdminAktif <= 1)
                {
                    throw new InvalidOperationException("SUPER_ADMIN_TERAKHIR");
                }
            }

            string query =
                "UPDATE users SET username = @username, nama_lengkap = @nama, role = @role, " +
                "branch_id = @cabang, is_active = @aktif";

            if (passwordHashBaru != null)
            {
                query += ", password_hash = @hash";
            }

            query += " WHERE id = @id";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@username", pengguna.Username);
                perintah.Parameters.AddWithValue("@nama", pengguna.NamaLengkap);
                perintah.Parameters.AddWithValue("@role", pengguna.Role);
                perintah.Parameters.AddWithValue("@cabang", pengguna.BranchId);
                perintah.Parameters.AddWithValue("@aktif", pengguna.IsActive);
                perintah.Parameters.AddWithValue("@id", pengguna.Id);

                if (passwordHashBaru != null)
                {
                    perintah.Parameters.AddWithValue("@hash", passwordHashBaru);
                }

                perintah.ExecuteNonQuery();
            }
        }

        private User BacaUser(MySqlDataReader pembaca)
        {
            User pengguna = new User();
            pengguna.Id = pembaca.GetInt32("id");
            pengguna.BranchId = pembaca.IsDBNull(pembaca.GetOrdinal("branch_id"))
                ? (int?)null
                : pembaca.GetInt32("branch_id");
            pengguna.Username = pembaca.GetString("username");
            pengguna.PasswordHash = pembaca.GetString("password_hash");
            pengguna.NamaLengkap = pembaca.GetString("nama_lengkap");
            pengguna.Role = pembaca.GetString("role");
            pengguna.IsActive = pembaca.GetBoolean("is_active");
            pengguna.NamaCabang = pembaca.IsDBNull(pembaca.GetOrdinal("nama_cabang"))
                ? ""
                : pembaca.GetString("nama_cabang");
            return pengguna;
        }
    }
}
