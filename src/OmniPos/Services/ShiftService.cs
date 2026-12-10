using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class ShiftService
    {
        private const string PesanGangguanDatabase = "Terjadi gangguan koneksi database. Silakan coba lagi.";
        private readonly ShiftRepository shiftRepository;

        public ShiftService()
        {
            shiftRepository = new ShiftRepository();
        }

        public List<Cabang> AmbilDaftarCabang(out string pesanError)
        {
            pesanError = string.Empty;

            try
            {
                return shiftRepository.AmbilDaftarCabang();
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarCabang", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarCabang", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarCabang", ex);
            }

            return new List<Cabang>();
        }

        public Shift AmbilShiftAktif(int userId, out string pesanError)
        {
            pesanError = string.Empty;

            if (userId <= 0)
            {
                pesanError = "Pengguna tidak valid.";
                return null;
            }

            try
            {
                return shiftRepository.AmbilShiftAktifByUser(userId);
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilShiftAktif", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilShiftAktif", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilShiftAktif", ex);
            }

            return null;
        }

        public List<Shift> AmbilRiwayat(User pengguna, out string pesanError)
        {
            pesanError = string.Empty;

            if (pengguna == null)
            {
                pesanError = "Pengguna tidak memiliki hak akses shift.";
                return new List<Shift>();
            }

            try
            {
                User penggunaLive = shiftRepository.AmbilPenggunaLive(pengguna.Id);
                if (penggunaLive == null || !penggunaLive.IsActive)
                {
                    pesanError = "Akun pengguna tidak aktif atau tidak ditemukan. Silakan login ulang.";
                    return new List<Shift>();
                }

                if (!PeranValid(penggunaLive))
                {
                    pesanError = "Pengguna tidak memiliki hak akses shift.";
                    return new List<Shift>();
                }

                return shiftRepository.AmbilRiwayat(penggunaLive.Role, penggunaLive.Id, penggunaLive.BranchId);
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilRiwayat", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilRiwayat", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilRiwayat", ex);
            }

            return new List<Shift>();
        }

        public HasilShift BukaShift(User pengguna, int branchId, decimal modalAwal)
        {
            if (!PeranValid(pengguna))
            {
                return Gagal("Pengguna tidak memiliki hak akses untuk membuka shift.");
            }

            if (pengguna.Role != "super_admin")
            {
                if (!pengguna.BranchId.HasValue || pengguna.BranchId.Value <= 0)
                {
                    return Gagal("Akun pengguna belum terhubung ke cabang mana pun.");
                }

                if (branchId <= 0)
                {
                    branchId = pengguna.BranchId.Value;
                }
            }

            if (branchId <= 0)
            {
                return Gagal("Pilih cabang terlebih dahulu.");
            }

            if (modalAwal < 0m)
            {
                return Gagal("Modal awal tidak boleh kurang dari 0.");
            }

            try
            {
                Shift shiftBaru = shiftRepository.BukaShift(branchId, pengguna.Id, modalAwal, DateTime.Now);
                return Berhasil("Shift berhasil dibuka.", shiftBaru);
            }
            catch (InvalidOperationException ex)
            {
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("BukaShift", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("BukaShift", ex));
            }
            catch (ArgumentException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("BukaShift", ex));
            }
        }

        public HasilShift TutupShift(User pengguna, int shiftId, decimal uangFisik)
        {
            if (!PeranValid(pengguna))
            {
                return Gagal("Pengguna tidak memiliki hak akses untuk menutup shift.");
            }

            if (shiftId <= 0)
            {
                return Gagal("Data shift tidak valid.");
            }

            if (uangFisik < 0m)
            {
                return Gagal("Nominal uang fisik tidak boleh kurang dari 0.");
            }

            try
            {
                Shift hasilTutup = shiftRepository.TutupShift(
                    shiftId,
                    pengguna.Id,
                    pengguna.Role,
                    pengguna.BranchId,
                    uangFisik,
                    DateTime.Now);

                return Berhasil("Shift berhasil ditutup.", hasilTutup);
            }
            catch (InvalidOperationException ex)
            {
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("TutupShift", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("TutupShift", ex));
            }
            catch (ArgumentException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("TutupShift", ex));
            }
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

        private HasilShift Berhasil(string pesan, Shift dataShift)
        {
            HasilShift hasil = new HasilShift();
            hasil.Berhasil = true;
            hasil.Pesan = pesan;
            hasil.DataShift = dataShift;
            return hasil;
        }

        private HasilShift Gagal(string pesan)
        {
            HasilShift hasil = new HasilShift();
            hasil.Berhasil = false;
            hasil.Pesan = pesan;
            hasil.DataShift = null;
            return hasil;
        }

        private string CatatDanBentukPesanDatabase(string operasi, Exception ex)
        {
            Debug.WriteLine("ShiftService." + operasi + " gagal: " + ex.Message);
            return PesanGangguanDatabase;
        }
    }
}
