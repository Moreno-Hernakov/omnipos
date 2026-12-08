using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class ShiftRepository
    {
        public List<Cabang> AmbilDaftarCabang()
        {
            List<Cabang> hasil = new List<Cabang>();
            const string query =
                "SELECT id, nama_cabang, is_pusat " +
                "FROM branches " +
                "ORDER BY is_pusat DESC, nama_cabang ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        Cabang cabang = new Cabang();
                        cabang.Id = pembaca.GetInt32("id");
                        cabang.NamaCabang = pembaca.GetString("nama_cabang");
                        cabang.IsPusat = pembaca.GetBoolean("is_pusat");
                        hasil.Add(cabang);
                    }
                }
            }

            return hasil;
        }

        public Shift AmbilShiftAktifByUser(int userId)
        {
            const string query =
                "SELECT s.id, s.branch_id, b.nama_cabang, s.user_id, u.nama_lengkap, " +
                "s.waktu_buka, s.waktu_tutup, s.modal_awal, s.uang_sistem, s.uang_fisik, s.selisih, s.status " +
                "FROM shifts s " +
                "INNER JOIN branches b ON b.id = s.branch_id " +
                "INNER JOIN users u ON u.id = s.user_id " +
                "WHERE s.user_id = @userId AND s.status = 'open' " +
                "ORDER BY s.waktu_buka DESC " +
                "LIMIT 1";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@userId", userId);
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    return BacaShift(pembaca);
                }
            }
        }

        public Shift BukaShift(int branchId, int userId, decimal modalAwal, DateTime waktuBuka)
        {
            int idBaru;

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    try
                    {
                        const string queryCek =
                            "SELECT COUNT(*) FROM shifts WHERE user_id = @userId AND status = 'open' FOR UPDATE";

                        using (MySqlCommand perintahCek = new MySqlCommand(queryCek, koneksi, transaksi))
                        {
                            perintahCek.Parameters.AddWithValue("@userId", userId);
                            int jumlahAktif = Convert.ToInt32(perintahCek.ExecuteScalar());

                            if (jumlahAktif > 0)
                            {
                                throw new InvalidOperationException("Anda sudah memiliki shift yang masih terbuka.");
                            }
                        }

                        const string queryInsert =
                            "INSERT INTO shifts " +
                            "(branch_id, user_id, waktu_buka, modal_awal, uang_sistem, uang_fisik, selisih, status) " +
                            "VALUES (@branchId, @userId, @waktuBuka, @modalAwal, 0.00, 0.00, 0.00, 'open'); " +
                            "SELECT LAST_INSERT_ID();";

                        using (MySqlCommand perintahInsert = new MySqlCommand(queryInsert, koneksi, transaksi))
                        {
                            perintahInsert.Parameters.AddWithValue("@branchId", branchId);
                            perintahInsert.Parameters.AddWithValue("@userId", userId);
                            perintahInsert.Parameters.AddWithValue("@waktuBuka", waktuBuka);
                            perintahInsert.Parameters.AddWithValue("@modalAwal", modalAwal);

                            idBaru = Convert.ToInt32(perintahInsert.ExecuteScalar());
                        }

                        transaksi.Commit();
                    }
                    catch
                    {
                        CobaRollback(transaksi);
                        throw;
                    }
                }
            }

            return AmbilById(idBaru);
        }

        public Shift TutupShift(int shiftId, int userId, string role, int? userBranchId, decimal uangFisik, DateTime waktuTutup)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    try
                    {
                        Shift shift = AmbilShiftUntukDitutup(koneksi, transaksi, shiftId);

                        if (shift == null)
                        {
                            throw new InvalidOperationException("Data shift tidak ditemukan.");
                        }

                        if (shift.Status != "open")
                        {
                            throw new InvalidOperationException("Shift ini sudah ditutup sebelumnya.");
                        }

                        ValidasiHakTutupShift(shift, userId, role, userBranchId);

                        decimal totalTunai = HitungTotalPembayaran(
                            koneksi,
                            transaksi,
                            shiftId,
                            "SELECT COALESCE(SUM(total_akhir), 0) FROM transactions " +
                            "WHERE shift_id = @shiftId AND status = 'paid' AND tipe_bayar = 'cash'");

                        decimal totalNonTunai = HitungTotalPembayaran(
                            koneksi,
                            transaksi,
                            shiftId,
                            "SELECT COALESCE(SUM(total_akhir), 0) FROM transactions " +
                            "WHERE shift_id = @shiftId AND status = 'paid' AND tipe_bayar IN ('qris', 'transfer')");

                        decimal uangSistem = shift.ModalAwal + totalTunai;
                        decimal selisih = uangFisik - uangSistem;

                        const string queryUpdate =
                            "UPDATE shifts " +
                            "SET waktu_tutup = @waktuTutup, uang_sistem = @uangSistem, " +
                            "uang_fisik = @uangFisik, selisih = @selisih, status = 'closed' " +
                            "WHERE id = @id AND status = 'open'";

                        using (MySqlCommand perintahUpdate = new MySqlCommand(queryUpdate, koneksi, transaksi))
                        {
                            perintahUpdate.Parameters.AddWithValue("@waktuTutup", waktuTutup);
                            perintahUpdate.Parameters.AddWithValue("@uangSistem", uangSistem);
                            perintahUpdate.Parameters.AddWithValue("@uangFisik", uangFisik);
                            perintahUpdate.Parameters.AddWithValue("@selisih", selisih);
                            perintahUpdate.Parameters.AddWithValue("@id", shiftId);
                            perintahUpdate.ExecuteNonQuery();
                        }

                        transaksi.Commit();

                        shift.WaktuTutup = waktuTutup;
                        shift.UangSistem = uangSistem;
                        shift.UangFisik = uangFisik;
                        shift.Selisih = selisih;
                        shift.Status = "closed";
                        shift.TotalTunai = totalTunai;
                        shift.TotalNonTunai = totalNonTunai;

                        return shift;
                    }
                    catch
                    {
                        CobaRollback(transaksi);
                        throw;
                    }
                }
            }
        }

        public List<Shift> AmbilRiwayat(string role, int userId, int? branchId)
        {
            List<Shift> hasil = new List<Shift>();

            if (role == "branch_manager" && !branchId.HasValue)
            {
                return hasil;
            }

            string kondisiWhere;
            if (role == "super_admin")
            {
                kondisiWhere = "";
            }
            else if (role == "branch_manager")
            {
                kondisiWhere = "WHERE s.branch_id = @branchId ";
            }
            else
            {
                kondisiWhere = "WHERE s.user_id = @userId ";
            }

            string query =
                "SELECT s.id, s.branch_id, b.nama_cabang, s.user_id, u.nama_lengkap, " +
                "s.waktu_buka, s.waktu_tutup, s.modal_awal, s.uang_sistem, s.uang_fisik, s.selisih, s.status " +
                "FROM shifts s " +
                "INNER JOIN branches b ON b.id = s.branch_id " +
                "INNER JOIN users u ON u.id = s.user_id " +
                kondisiWhere +
                "ORDER BY s.waktu_buka DESC, s.id DESC " +
                "LIMIT 100";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                if (role == "branch_manager")
                {
                    perintah.Parameters.AddWithValue("@branchId", branchId.Value);
                }
                else if (role != "super_admin")
                {
                    perintah.Parameters.AddWithValue("@userId", userId);
                }

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(BacaShift(pembaca));
                    }
                }
            }

            return hasil;
        }

        private Shift AmbilById(int id)
        {
            const string query =
                "SELECT s.id, s.branch_id, b.nama_cabang, s.user_id, u.nama_lengkap, " +
                "s.waktu_buka, s.waktu_tutup, s.modal_awal, s.uang_sistem, s.uang_fisik, s.selisih, s.status " +
                "FROM shifts s " +
                "INNER JOIN branches b ON b.id = s.branch_id " +
                "INNER JOIN users u ON u.id = s.user_id " +
                "WHERE s.id = @id " +
                "LIMIT 1";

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

                    return BacaShift(pembaca);
                }
            }
        }

        private Shift AmbilShiftUntukDitutup(MySqlConnection koneksi, MySqlTransaction transaksi, int shiftId)
        {
            const string query =
                "SELECT s.id, s.branch_id, b.nama_cabang, s.user_id, u.nama_lengkap, " +
                "s.waktu_buka, s.modal_awal, s.status " +
                "FROM shifts s " +
                "INNER JOIN branches b ON b.id = s.branch_id " +
                "INNER JOIN users u ON u.id = s.user_id " +
                "WHERE s.id = @id " +
                "FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", shiftId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    Shift shift = new Shift();
                    shift.Id = pembaca.GetInt32("id");
                    shift.BranchId = pembaca.GetInt32("branch_id");
                    shift.NamaCabang = pembaca.GetString("nama_cabang");
                    shift.UserId = pembaca.GetInt32("user_id");
                    shift.NamaKasir = pembaca.GetString("nama_lengkap");
                    shift.WaktuBuka = pembaca.GetDateTime("waktu_buka");
                    shift.ModalAwal = pembaca.GetDecimal("modal_awal");
                    shift.Status = pembaca.GetString("status");
                    return shift;
                }
            }
        }

        private void ValidasiHakTutupShift(Shift shift, int userId, string role, int? userBranchId)
        {
            if (role == "super_admin")
            {
                return;
            }

            if (role == "branch_manager")
            {
                if (!userBranchId.HasValue || shift.BranchId != userBranchId.Value)
                {
                    throw new InvalidOperationException("Branch Manager hanya boleh menutup shift di cabangnya sendiri.");
                }

                return;
            }

            if (shift.UserId != userId)
            {
                throw new InvalidOperationException("Kasir hanya boleh menutup shift miliknya sendiri.");
            }
        }

        private decimal HitungTotalPembayaran(MySqlConnection koneksi, MySqlTransaction transaksi, int shiftId, string query)
        {
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@shiftId", shiftId);
                object hasil = perintah.ExecuteScalar();
                return hasil == null || hasil == DBNull.Value ? 0m : Convert.ToDecimal(hasil);
            }
        }

        private Shift BacaShift(MySqlDataReader pembaca)
        {
            Shift shift = new Shift();
            shift.Id = pembaca.GetInt32("id");
            shift.BranchId = pembaca.GetInt32("branch_id");
            shift.NamaCabang = pembaca.GetString("nama_cabang");
            shift.UserId = pembaca.GetInt32("user_id");
            shift.NamaKasir = pembaca.GetString("nama_lengkap");
            shift.WaktuBuka = pembaca.GetDateTime("waktu_buka");

            int indeksWaktuTutup = pembaca.GetOrdinal("waktu_tutup");
            shift.WaktuTutup = pembaca.IsDBNull(indeksWaktuTutup)
                ? (DateTime?)null
                : pembaca.GetDateTime(indeksWaktuTutup);

            shift.ModalAwal = pembaca.GetDecimal("modal_awal");
            shift.UangSistem = pembaca.GetDecimal("uang_sistem");
            shift.UangFisik = pembaca.GetDecimal("uang_fisik");
            shift.Selisih = pembaca.GetDecimal("selisih");
            shift.Status = pembaca.GetString("status");
            return shift;
        }

        private void CobaRollback(MySqlTransaction transaksi)
        {
            try
            {
                transaksi.Rollback();
            }
            catch (MySqlException)
            {
                // Abaikan error rollback sekunder agar exception asli tetap diteruskan.
            }
            catch (InvalidOperationException)
            {
                // Transaksi sudah selesai atau koneksi terputus.
            }
        }
    }
}
