using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class ServisService
    {
        private const string PesanGangguanDatabase = "Terjadi gangguan koneksi database. Silakan coba lagi.";
        private readonly ServisRepository servisRepository;

        public ServisService()
        {
            servisRepository = new ServisRepository();
        }

        public List<ServiceJob> AmbilDaftarAntrean(
            User pengguna,
            int? branchId,
            string status,
            DateTime? tanggal,
            int halaman,
            out string pesanError)
        {
            pesanError = string.Empty;

            if (pengguna == null)
            {
                pesanError = "Pengguna tidak memiliki hak akses antrean servis.";
                return new List<ServiceJob>();
            }

            string statusAman = NormalisasiStatusFilter(status);

            try
            {
                User penggunaLive;
                if (!ValidasiPenggunaLive(pengguna.Id, out penggunaLive, out pesanError))
                {
                    return new List<ServiceJob>();
                }

                int? cabangFilter = branchId;
                if (penggunaLive.Role != "super_admin")
                {
                    if (!penggunaLive.BranchId.HasValue || penggunaLive.BranchId.Value <= 0)
                    {
                        pesanError = "Akun pengguna belum terhubung ke cabang mana pun.";
                        return new List<ServiceJob>();
                    }

                    cabangFilter = penggunaLive.BranchId.Value;
                }

                return servisRepository.AmbilDaftarAntrean(cabangFilter, statusAman, tanggal, halaman);
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarAntrean", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarAntrean", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarAntrean", ex);
            }

            return new List<ServiceJob>();
        }

        public List<TeknisiOption> AmbilDaftarTeknisi(User pengguna, int branchId, out string pesanError)
        {
            pesanError = string.Empty;

            if (pengguna == null)
            {
                pesanError = "Pengguna tidak memiliki hak akses antrean servis.";
                return new List<TeknisiOption>();
            }

            try
            {
                User penggunaLive;
                if (!ValidasiPenggunaLive(pengguna.Id, out penggunaLive, out pesanError))
                {
                    return new List<TeknisiOption>();
                }

                int cabangEfektif = branchId;
                if (penggunaLive.Role != "super_admin")
                {
                    if (!penggunaLive.BranchId.HasValue || penggunaLive.BranchId.Value <= 0)
                    {
                        pesanError = "Akun pengguna belum terhubung ke cabang mana pun.";
                        return new List<TeknisiOption>();
                    }

                    cabangEfektif = penggunaLive.BranchId.Value;
                }

                if (cabangEfektif <= 0)
                {
                    pesanError = "Cabang teknisi tidak valid.";
                    return new List<TeknisiOption>();
                }

                return servisRepository.AmbilDaftarTeknisi(cabangEfektif);
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarTeknisi", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarTeknisi", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarTeknisi", ex);
            }

            return new List<TeknisiOption>();
        }

        public HasilServis SimpanTeknisiDanCatatan(
            User pengguna,
            int jobId,
            int? teknisiUserId,
            string catatan)
        {
            if (!PeranValid(pengguna))
            {
                return Gagal("Pengguna tidak memiliki hak akses antrean servis.");
            }

            if (jobId <= 0)
            {
                return Gagal("Pekerjaan servis tidak valid.");
            }

            if (teknisiUserId.HasValue && teknisiUserId.Value <= 0)
            {
                teknisiUserId = null;
            }

            try
            {
                ServiceJob diperbarui = servisRepository.SimpanTeknisiDanCatatan(
                    jobId,
                    teknisiUserId,
                    catatan,
                    pengguna.Id);

                return Berhasil("Teknisi dan catatan berhasil disimpan.", diperbarui);
            }
            catch (InvalidOperationException ex)
            {
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("SimpanTeknisiDanCatatan", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("SimpanTeknisiDanCatatan", ex));
            }
            catch (ArgumentException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("SimpanTeknisiDanCatatan", ex));
            }
        }

        public HasilServis UbahStatus(User pengguna, int jobId, string statusBaru)
        {
            if (!PeranValid(pengguna))
            {
                return Gagal("Pengguna tidak memiliki hak akses antrean servis.");
            }

            if (jobId <= 0)
            {
                return Gagal("Pekerjaan servis tidak valid.");
            }

            string statusBersih = statusBaru == null ? "" : statusBaru.Trim().ToLowerInvariant();
            if (statusBersih != "dikerjakan"
                && statusBersih != "selesai"
                && statusBersih != "diambil"
                && statusBersih != "batal")
            {
                return Gagal("Status tujuan tidak valid.");
            }

            try
            {
                ServiceJob diperbarui = servisRepository.UbahStatus(
                    jobId,
                    statusBersih,
                    DateTime.Now,
                    pengguna.Id);

                return Berhasil("Status pekerjaan berhasil diubah menjadi '" + statusBersih + "'.", diperbarui);
            }
            catch (InvalidOperationException ex)
            {
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("UbahStatus", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("UbahStatus", ex));
            }
            catch (ArgumentException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("UbahStatus", ex));
            }
        }

        private bool ValidasiPenggunaLive(int userId, out User penggunaLive, out string pesanError)
        {
            pesanError = string.Empty;
            penggunaLive = servisRepository.AmbilPenggunaLive(userId);

            if (penggunaLive == null || !penggunaLive.IsActive)
            {
                pesanError = "Akun pengguna tidak aktif atau tidak ditemukan. Silakan login ulang.";
                return false;
            }

            if (!PeranValid(penggunaLive))
            {
                pesanError = "Pengguna tidak memiliki hak akses antrean servis.";
                return false;
            }

            return true;
        }

        private bool PeranValid(User pengguna)
        {
            if (pengguna == null)
            {
                return false;
            }

            return pengguna.Role == "super_admin"
                || pengguna.Role == "branch_manager"
                || pengguna.Role == "cashier";
        }

        private string NormalisasiStatusFilter(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return "all";
            }

            string bersih = status.Trim().ToLowerInvariant();
            if (bersih == "antri"
                || bersih == "dikerjakan"
                || bersih == "selesai"
                || bersih == "diambil"
                || bersih == "batal"
                || bersih == "all")
            {
                return bersih;
            }

            return "all";
        }

        private HasilServis Berhasil(string pesan, ServiceJob dataJob)
        {
            HasilServis hasil = new HasilServis();
            hasil.Berhasil = true;
            hasil.Pesan = pesan;
            hasil.DataJob = dataJob;
            return hasil;
        }

        private HasilServis Gagal(string pesan)
        {
            HasilServis hasil = new HasilServis();
            hasil.Berhasil = false;
            hasil.Pesan = pesan;
            hasil.DataJob = null;
            return hasil;
        }

        private string CatatDanBentukPesanDatabase(string operasi, Exception ex)
        {
            Debug.WriteLine("ServisService." + operasi + " gagal: " + ex.Message);
            return PesanGangguanDatabase;
        }
    }
}
