using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class PelangganRepository
    {
        public List<Pelanggan> AmbilDaftar(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int branchId,
            bool tampilkanNonaktif,
            string kataKunci)
        {
            List<Pelanggan> hasil = new List<Pelanggan>();
            const string query =
                "SELECT c.id, c.branch_id, c.nama, c.no_telp, c.email, c.poin, c.is_active, b.nama_cabang " +
                "FROM customers c INNER JOIN branches b ON b.id = c.branch_id " +
                "WHERE c.branch_id = @branchId " +
                "AND (@tampilkanNonaktif = 1 OR c.is_active = 1) " +
                "AND (@kataKunci = '' OR c.nama LIKE @pola OR c.no_telp LIKE @pola) " +
                "ORDER BY c.nama ASC, c.id ASC";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                string cari = kataKunci == null ? "" : kataKunci.Trim();
                perintah.Parameters.AddWithValue("@branchId", branchId);
                perintah.Parameters.AddWithValue("@tampilkanNonaktif", tampilkanNonaktif ? 1 : 0);
                perintah.Parameters.AddWithValue("@kataKunci", cari);
                perintah.Parameters.AddWithValue("@pola", "%" + cari + "%");

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    int idxTelepon = pembaca.GetOrdinal("no_telp");
                    int idxEmail = pembaca.GetOrdinal("email");

                    while (pembaca.Read())
                    {
                        Pelanggan pelanggan = new Pelanggan();
                        pelanggan.Id = pembaca.GetInt32("id");
                        pelanggan.BranchId = pembaca.GetInt32("branch_id");
                        pelanggan.Nama = pembaca.GetString("nama");
                        pelanggan.NoTelp = pembaca.IsDBNull(idxTelepon) ? "" : pembaca.GetString(idxTelepon);
                        pelanggan.Email = pembaca.IsDBNull(idxEmail) ? "" : pembaca.GetString(idxEmail);
                        pelanggan.Poin = pembaca.GetInt32("poin");
                        pelanggan.IsActive = pembaca.GetBoolean("is_active");
                        pelanggan.NamaCabang = pembaca.GetString("nama_cabang");
                        hasil.Add(pelanggan);
                    }
                }
            }

            return hasil;
        }

        public Pelanggan Ambil(MySqlConnection koneksi, MySqlTransaction transaksi, int pelangganId)
        {
            return AmbilInternal(koneksi, transaksi, pelangganId, false);
        }

        public Pelanggan AmbilUntukKunci(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int pelangganId)
        {
            return AmbilInternal(koneksi, transaksi, pelangganId, true);
        }

        private Pelanggan AmbilInternal(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int pelangganId,
            bool kunci)
        {
            string query =
                "SELECT id, branch_id, nama, no_telp, email, poin, is_active, '' AS nama_cabang " +
                "FROM customers WHERE id = @id LIMIT 1" + (kunci ? " FOR UPDATE" : "");

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", pelangganId);
                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read()) return null;
                    int idxTelepon = pembaca.GetOrdinal("no_telp");
                    int idxEmail = pembaca.GetOrdinal("email");
                    return new Pelanggan
                    {
                        Id = pembaca.GetInt32("id"),
                        BranchId = pembaca.GetInt32("branch_id"),
                        Nama = pembaca.GetString("nama"),
                        NoTelp = pembaca.IsDBNull(idxTelepon) ? "" : pembaca.GetString(idxTelepon),
                        Email = pembaca.IsDBNull(idxEmail) ? "" : pembaca.GetString(idxEmail),
                        Poin = pembaca.GetInt32("poin"),
                        IsActive = pembaca.GetBoolean("is_active")
                    };
                }
            }
        }

        public int Tambah(MySqlConnection koneksi, MySqlTransaction transaksi, Pelanggan pelanggan)
        {
            const string query =
                "INSERT INTO customers (branch_id, nama, no_telp, email, poin, is_active) " +
                "VALUES (@branchId, @nama, @telepon, @email, @poin, @aktif)";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                IsiParameter(perintah, pelanggan);
                perintah.ExecuteNonQuery();
                return Convert.ToInt32(perintah.LastInsertedId);
            }
        }

        public bool Ubah(MySqlConnection koneksi, MySqlTransaction transaksi, Pelanggan pelanggan)
        {
            const string query =
                "UPDATE customers SET nama=@nama, no_telp=@telepon, email=@email, poin=@poin, is_active=@aktif " +
                "WHERE id=@id AND branch_id=@branchId";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                IsiParameter(perintah, pelanggan);
                perintah.Parameters.AddWithValue("@id", pelanggan.Id);
                return perintah.ExecuteNonQuery() == 1;
            }
        }

        public bool Nonaktifkan(MySqlConnection koneksi, MySqlTransaction transaksi, int pelangganId)
        {
            const string query = "UPDATE customers SET is_active=0 WHERE id=@id";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", pelangganId);
                return perintah.ExecuteNonQuery() == 1;
            }
        }

        public bool Hapus(MySqlConnection koneksi, MySqlTransaction transaksi, int pelangganId)
        {
            const string query = "DELETE FROM customers WHERE id=@id";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", pelangganId);
                return perintah.ExecuteNonQuery() == 1;
            }
        }

        public bool CabangAda(MySqlConnection koneksi, MySqlTransaction transaksi, int branchId)
        {
            const string query = "SELECT COUNT(*) FROM branches WHERE id=@id";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", branchId);
                return Convert.ToInt32(perintah.ExecuteScalar()) == 1;
            }
        }

        public List<Cabang> AmbilDaftarCabang(MySqlConnection koneksi, MySqlTransaction transaksi, int? branchId)
        {
            List<Cabang> hasil = new List<Cabang>();
            const string query =
                "SELECT id, nama_cabang, alamat, no_telp, is_pusat FROM branches " +
                "WHERE (@branchId IS NULL OR id=@branchId) ORDER BY is_pusat DESC, nama_cabang ASC";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId.HasValue ? (object)branchId.Value : DBNull.Value);
                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(new Cabang
                        {
                            Id = pembaca.GetInt32("id"),
                            NamaCabang = pembaca.GetString("nama_cabang"),
                            Alamat = pembaca.IsDBNull(pembaca.GetOrdinal("alamat")) ? "" : pembaca.GetString("alamat"),
                            NoTelp = pembaca.IsDBNull(pembaca.GetOrdinal("no_telp")) ? "" : pembaca.GetString("no_telp"),
                            IsPusat = pembaca.GetBoolean("is_pusat")
                        });
                    }
                }
            }
            return hasil;
        }

        private void IsiParameter(MySqlCommand perintah, Pelanggan pelanggan)
        {
            perintah.Parameters.AddWithValue("@branchId", pelanggan.BranchId);
            perintah.Parameters.AddWithValue("@nama", pelanggan.Nama);
            perintah.Parameters.AddWithValue("@telepon", NilaiOpsional(pelanggan.NoTelp));
            perintah.Parameters.AddWithValue("@email", NilaiOpsional(pelanggan.Email));
            perintah.Parameters.AddWithValue("@poin", pelanggan.Poin);
            perintah.Parameters.AddWithValue("@aktif", pelanggan.IsActive);
        }

        private object NilaiOpsional(string nilai)
        {
            return string.IsNullOrWhiteSpace(nilai) ? (object)DBNull.Value : nilai;
        }
    }
}
