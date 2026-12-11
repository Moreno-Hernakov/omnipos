using System;
using System.Configuration;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class AksesService
    {
        private readonly UserRepository userRepository;

        public AksesService()
        {
            userRepository = new UserRepository();
        }

        // Memuat ulang status akun dari database agar sesi lama tidak memakai hak yang sudah dicabut.
        public User AmbilPenggunaAktif(int userId)
        {
            User pengguna = userRepository.CariBerdasarkanId(userId);

            if (pengguna == null || !pengguna.IsActive)
            {
                return null;
            }

            return pengguna;
        }

        public bool PastikanSuperAdminAktif(User penggunaLogin, out string pesan)
        {
            pesan = "";

            if (penggunaLogin == null)
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            try
            {
                User penggunaAktual = AmbilPenggunaAktif(penggunaLogin.Id);

                if (penggunaAktual == null)
                {
                    pesan = PesanAkses.SesiTidakValid;
                    return false;
                }

                if (penggunaAktual.Role != "super_admin")
                {
                    // Paksa login ulang karena hak akses sesi ini sudah tidak valid.
                    pesan = PesanAkses.SesiTidakValid;
                    return false;
                }

                penggunaLogin.Username = penggunaAktual.Username;
                penggunaLogin.NamaLengkap = penggunaAktual.NamaLengkap;
                penggunaLogin.BranchId = penggunaAktual.BranchId;
                penggunaLogin.Role = penggunaAktual.Role;
                penggunaLogin.IsActive = penggunaAktual.IsActive;
                penggunaLogin.NamaCabang = penggunaAktual.NamaCabang;
                return true;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Cek sesi gagal: " + ex.Message);
                pesan = "Status akun tidak dapat diverifikasi. Periksa koneksi lalu coba lagi.";
                return false;
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("Cek sesi gagal: " + ex.Message);
                pesan = "Status akun tidak dapat diverifikasi. Periksa koneksi lalu coba lagi.";
                return false;
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("Cek sesi gagal: " + ex.Message);
                pesan = "Status akun tidak dapat diverifikasi. Periksa koneksi lalu coba lagi.";
                return false;
            }
        }

        // Validasi actor di dalam transaksi write yang sama agar pencabutan akses tidak bisa menyelinap.
        public bool PastikanSuperAdminAktif(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            User penggunaLogin,
            out string pesan)
        {
            pesan = "";

            if (penggunaLogin == null)
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            User penggunaAktual = userRepository.CariBerdasarkanIdUntukKunci(koneksi, transaksi, penggunaLogin.Id);

            if (penggunaAktual == null || !penggunaAktual.IsActive || penggunaAktual.Role != "super_admin")
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            penggunaLogin.Username = penggunaAktual.Username;
            penggunaLogin.NamaLengkap = penggunaAktual.NamaLengkap;
            penggunaLogin.BranchId = penggunaAktual.BranchId;
            penggunaLogin.Role = penggunaAktual.Role;
            penggunaLogin.IsActive = penggunaAktual.IsActive;
            penggunaLogin.NamaCabang = penggunaAktual.NamaCabang;
            return true;
        }
    }
}
