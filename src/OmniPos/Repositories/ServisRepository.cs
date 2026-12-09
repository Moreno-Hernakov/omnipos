using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class ServisRepository
    {
        private class InfoJobKunci
        {
            public int Id { get; set; }
            public int BranchId { get; set; }
            public string Status { get; set; }
        }

        private const string BaseSelectQuery =
            "SELECT sj.id, sj.transaction_id, t.nomor_nota, sj.branch_id, b.nama_cabang, " +
            "sj.nomor_antrean, t.label_meja_pelanggan, sj.status, sj.teknisi_user_id, " +
            "u.nama_lengkap AS nama_teknisi, sj.tanggal_masuk, sj.tanggal_selesai, sj.catatan, " +
            "layanan.daftar_layanan " +
            "FROM service_jobs sj " +
            "INNER JOIN transactions t ON t.id = sj.transaction_id " +
            "INNER JOIN branches b ON b.id = sj.branch_id " +
            "LEFT JOIN users u ON u.id = sj.teknisi_user_id " +
            "LEFT JOIN (" +
            "    SELECT td.transaction_id, GROUP_CONCAT(p.nama_produk ORDER BY td.id SEPARATOR ', ') AS daftar_layanan " +
            "    FROM transaction_details td " +
            "    INNER JOIN products p ON p.id = td.product_id " +
            "    WHERE p.tipe = 'service' " +
            "    GROUP BY td.transaction_id" +
            ") layanan ON layanan.transaction_id = sj.transaction_id ";

        public List<ServiceJob> AmbilDaftarAntrean(int? branchId, string status, DateTime? tanggal)
        {
            List<ServiceJob> hasil = new List<ServiceJob>();
            StringBuilder sql = new StringBuilder();
            sql.Append(BaseSelectQuery);
            sql.Append("WHERE 1 = 1 ");

            if (branchId.HasValue && branchId.Value > 0)
            {
                sql.Append("AND sj.branch_id = @branchId ");
            }

            bool filterStatus = !string.IsNullOrWhiteSpace(status) && status != "all";
            if (filterStatus)
            {
                sql.Append("AND sj.status = @status ");
            }

            if (tanggal.HasValue)
            {
                sql.Append("AND sj.tanggal_masuk >= @tanggalMulai AND sj.tanggal_masuk < @tanggalAkhir ");
            }

            sql.Append("ORDER BY sj.tanggal_masuk DESC, sj.id DESC LIMIT 200");

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(sql.ToString(), koneksi))
            {
                if (branchId.HasValue && branchId.Value > 0)
                {
                    perintah.Parameters.AddWithValue("@branchId", branchId.Value);
                }

                if (filterStatus)
                {
                    perintah.Parameters.AddWithValue("@status", status);
                }

                if (tanggal.HasValue)
                {
                    DateTime awalHari = tanggal.Value.Date;
                    perintah.Parameters.AddWithValue("@tanggalMulai", awalHari);
                    perintah.Parameters.AddWithValue("@tanggalAkhir", awalHari.AddDays(1));
                }

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(BacaServiceJob(pembaca));
                    }
                }
            }

            return hasil;
        }

        public List<TeknisiOption> AmbilDaftarTeknisi(int branchId)
        {
            List<TeknisiOption> hasil = new List<TeknisiOption>();
            const string query =
                "SELECT id, nama_lengkap " +
                "FROM users " +
                "WHERE is_active = 1 AND branch_id = @branchId " +
                "ORDER BY nama_lengkap ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        TeknisiOption teknisi = new TeknisiOption();
                        teknisi.Id = pembaca.GetInt32("id");
                        teknisi.NamaLengkap = pembaca.GetString("nama_lengkap");
                        hasil.Add(teknisi);
                    }
                }
            }

            return hasil;
        }

        public ServiceJob AmbilById(int jobId)
        {
            string query = BaseSelectQuery + "WHERE sj.id = @id LIMIT 1";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@id", jobId);
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    return BacaServiceJob(pembaca);
                }
            }
        }

        public ServiceJob SimpanTeknisiDanCatatan(
            int jobId,
            int? teknisiUserId,
            string catatan,
            string role,
            int? userBranchId)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    try
                    {
                        InfoJobKunci info = AmbilDanKunciJob(koneksi, transaksi, jobId);

                        if (info == null)
                        {
                            throw new InvalidOperationException("Data pekerjaan servis tidak ditemukan.");
                        }

                        ValidasiCabang(info.BranchId, role, userBranchId);

                        if (info.Status == "diambil" || info.Status == "batal")
                        {
                            throw new InvalidOperationException(
                                "Pekerjaan dengan status '" + info.Status + "' bersifat final dan tidak dapat diubah.");
                        }

                        if (teknisiUserId.HasValue)
                        {
                            ValidasiTeknisiCabang(koneksi, transaksi, teknisiUserId.Value, info.BranchId);
                        }

                        const string queryUpdate =
                            "UPDATE service_jobs " +
                            "SET teknisi_user_id = @teknisiId, catatan = @catatan " +
                            "WHERE id = @id";

                        using (MySqlCommand perintah = new MySqlCommand(queryUpdate, koneksi, transaksi))
                        {
                            perintah.Parameters.AddWithValue(
                                "@teknisiId",
                                teknisiUserId.HasValue ? (object)teknisiUserId.Value : DBNull.Value);
                            perintah.Parameters.AddWithValue("@catatan", NormalizeNullableText(catatan));
                            perintah.Parameters.AddWithValue("@id", jobId);
                            perintah.ExecuteNonQuery();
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

            return AmbilById(jobId);
        }

        public ServiceJob UbahStatus(
            int jobId,
            string statusBaru,
            DateTime waktu,
            string role,
            int? userBranchId)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                {
                    try
                    {
                        InfoJobKunci info = AmbilDanKunciJob(koneksi, transaksi, jobId);

                        if (info == null)
                        {
                            throw new InvalidOperationException("Data pekerjaan servis tidak ditemukan.");
                        }

                        ValidasiCabang(info.BranchId, role, userBranchId);
                        ValidasiTransisiStatus(info.Status, statusBaru);

                        if (statusBaru == "selesai")
                        {
                            const string querySelesai =
                                "UPDATE service_jobs SET status = @statusBaru, tanggal_selesai = @waktu WHERE id = @id";

                            using (MySqlCommand perintah = new MySqlCommand(querySelesai, koneksi, transaksi))
                            {
                                perintah.Parameters.AddWithValue("@statusBaru", statusBaru);
                                perintah.Parameters.AddWithValue("@waktu", waktu);
                                perintah.Parameters.AddWithValue("@id", jobId);
                                perintah.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            const string queryStatus =
                                "UPDATE service_jobs SET status = @statusBaru WHERE id = @id";

                            using (MySqlCommand perintah = new MySqlCommand(queryStatus, koneksi, transaksi))
                            {
                                perintah.Parameters.AddWithValue("@statusBaru", statusBaru);
                                perintah.Parameters.AddWithValue("@id", jobId);
                                perintah.ExecuteNonQuery();
                            }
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

            return AmbilById(jobId);
        }

        private InfoJobKunci AmbilDanKunciJob(MySqlConnection koneksi, MySqlTransaction transaksi, int jobId)
        {
            const string query = "SELECT id, branch_id, status FROM service_jobs WHERE id = @id FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", jobId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    InfoJobKunci info = new InfoJobKunci();
                    info.Id = pembaca.GetInt32("id");
                    info.BranchId = pembaca.GetInt32("branch_id");
                    info.Status = pembaca.GetString("status");
                    return info;
                }
            }
        }

        private void ValidasiCabang(int jobBranchId, string role, int? userBranchId)
        {
            if (role == "super_admin")
            {
                return;
            }

            if (!userBranchId.HasValue || jobBranchId != userBranchId.Value)
            {
                throw new InvalidOperationException("Anda tidak memiliki akses mengubah antrean servis cabang lain.");
            }
        }

        private void ValidasiTeknisiCabang(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int teknisiId,
            int branchId)
        {
            const string query =
                "SELECT COUNT(*) FROM users " +
                "WHERE id = @teknisiId AND branch_id = @branchId AND is_active = 1";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@teknisiId", teknisiId);
                perintah.Parameters.AddWithValue("@branchId", branchId);
                int jumlah = Convert.ToInt32(perintah.ExecuteScalar());

                if (jumlah == 0)
                {
                    throw new InvalidOperationException("Teknisi yang dipilih tidak aktif atau bukan dari cabang ini.");
                }
            }
        }

        private void ValidasiTransisiStatus(string statusSaatIni, string statusBaru)
        {
            bool sah = false;

            if (statusSaatIni == "antri")
            {
                sah = statusBaru == "dikerjakan" || statusBaru == "batal";
            }
            else if (statusSaatIni == "dikerjakan")
            {
                sah = statusBaru == "selesai" || statusBaru == "batal";
            }
            else if (statusSaatIni == "selesai")
            {
                sah = statusBaru == "diambil";
            }

            if (!sah)
            {
                throw new InvalidOperationException(
                    "Perubahan status dari '" + statusSaatIni + "' ke '" + statusBaru + "' tidak diizinkan.");
            }
        }

        private ServiceJob BacaServiceJob(MySqlDataReader pembaca)
        {
            ServiceJob job = new ServiceJob();
            job.Id = pembaca.GetInt32("id");
            job.TransactionId = pembaca.GetInt32("transaction_id");
            job.NomorNota = pembaca.GetString("nomor_nota");
            job.BranchId = pembaca.GetInt32("branch_id");
            job.NamaCabang = pembaca.GetString("nama_cabang");
            job.NomorAntrean = pembaca.GetString("nomor_antrean");

            int idxLabel = pembaca.GetOrdinal("label_meja_pelanggan");
            job.LabelPelanggan = pembaca.IsDBNull(idxLabel) ? "" : pembaca.GetString(idxLabel);

            job.Status = pembaca.GetString("status");

            int idxTeknisiId = pembaca.GetOrdinal("teknisi_user_id");
            job.TeknisiUserId = pembaca.IsDBNull(idxTeknisiId) ? (int?)null : pembaca.GetInt32(idxTeknisiId);

            int idxNamaTeknisi = pembaca.GetOrdinal("nama_teknisi");
            job.NamaTeknisi = pembaca.IsDBNull(idxNamaTeknisi) ? "" : pembaca.GetString(idxNamaTeknisi);

            job.TanggalMasuk = pembaca.GetDateTime("tanggal_masuk");

            int idxTglSelesai = pembaca.GetOrdinal("tanggal_selesai");
            job.TanggalSelesai = pembaca.IsDBNull(idxTglSelesai)
                ? (DateTime?)null
                : pembaca.GetDateTime(idxTglSelesai);

            int idxCatatan = pembaca.GetOrdinal("catatan");
            job.Catatan = pembaca.IsDBNull(idxCatatan) ? "" : pembaca.GetString(idxCatatan);

            int idxLayanan = pembaca.GetOrdinal("daftar_layanan");
            job.DaftarLayanan = pembaca.IsDBNull(idxLayanan) ? "" : pembaca.GetString(idxLayanan);

            return job;
        }

        private object NormalizeNullableText(string teks)
        {
            if (string.IsNullOrWhiteSpace(teks))
            {
                return DBNull.Value;
            }

            return teks.Trim();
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
