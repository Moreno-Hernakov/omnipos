using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class PenggunaService
    {
        private readonly UserRepository userRepository;
        private readonly AksesService aksesService;
        private readonly PengaturanRepository pengaturanRepository = new PengaturanRepository();
        private readonly CabangRepository cabangRepository = new CabangRepository();

        public PenggunaService()
        {
            userRepository = new UserRepository();
            aksesService = new AksesService();
        }

        public List<User> AmbilSemua()
        {
            return userRepository.AmbilSemua();
        }

        public bool Simpan(
            User calon,
            string password,
            string konfirmasiPassword,
            User penggunaLogin,
            out string pesan)
        {
            pesan = "";

            if (penggunaLogin == null)
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            if (calon == null)
            {
                pesan = "Data pengguna tidak tersedia.";
                return false;
            }

            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                    {
                        pengaturanRepository.KunciKonfigurasi(koneksi, transaksi);
                        if (calon.BranchId.HasValue && calon.BranchId.Value > 0)
                            cabangRepository.Kunci(koneksi, transaksi, calon.BranchId.Value);
                        if (!aksesService.PastikanSuperAdminAktif(koneksi, transaksi, penggunaLogin, out pesan))
                        {
                            transaksi.Rollback();
                            return false;
                        }

                        bool berhasil = SimpanDalamTransaksi(
                            koneksi,
                            transaksi,
                            calon,
                            password,
                            konfirmasiPassword,
                            penggunaLogin,
                            out pesan);

                        if (!berhasil)
                        {
                            transaksi.Rollback();
                            return false;
                        }

                        transaksi.Commit();
                        return true;
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message == "SUPER_ADMIN_TERAKHIR")
                {
                    pesan = "Harus ada minimal satu Super Admin aktif. Perubahan dibatalkan.";
                    return false;
                }

                Debug.WriteLine("Simpan pengguna gagal: " + ex.Message);
                pesan = "Data pengguna gagal disimpan. Periksa data lalu coba lagi.";
                return false;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Simpan pengguna gagal: " + ex.Message);
                pesan = "Data pengguna gagal disimpan. Periksa data lalu coba lagi.";
                return false;
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("Simpan pengguna gagal: " + ex.Message);
                pesan = "Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.";
                return false;
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("Simpan pengguna gagal: " + ex.Message);
                pesan = "Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.";
                return false;
            }
        }

        public bool Nonaktifkan(int userId, User penggunaLogin, out string pesan)
        {
            pesan = "";

            if (penggunaLogin == null)
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                    {
                        pengaturanRepository.KunciKonfigurasi(koneksi, transaksi);
                        User awal = userRepository.CariBerdasarkanId(koneksi, transaksi, userId);
                        if (awal != null && awal.BranchId.HasValue && awal.BranchId.Value > 0)
                            cabangRepository.Kunci(koneksi, transaksi, awal.BranchId.Value);
                        if (!aksesService.PastikanSuperAdminAktif(koneksi, transaksi, penggunaLogin, out pesan))
                        {
                            transaksi.Rollback();
                            return false;
                        }

                        User pengguna = userRepository.CariBerdasarkanIdUntukKunci(koneksi, transaksi, userId);

                        if (pengguna == null)
                        {
                            transaksi.Rollback();
                            pesan = "Pengguna yang dipilih tidak ditemukan.";
                            return false;
                        }

                        pengguna.IsActive = false;

                        bool berhasil = SimpanDalamTransaksi(
                            koneksi,
                            transaksi,
                            pengguna,
                            "",
                            "",
                            penggunaLogin,
                            out pesan);

                        if (!berhasil)
                        {
                            transaksi.Rollback();
                            return false;
                        }

                        transaksi.Commit();
                        return true;
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                if (ex.Message == "SUPER_ADMIN_TERAKHIR")
                {
                    pesan = "Harus ada minimal satu Super Admin aktif. Perubahan dibatalkan.";
                    return false;
                }

                Debug.WriteLine("Nonaktifkan pengguna gagal: " + ex.Message);
                pesan = "Data pengguna gagal disimpan. Periksa data lalu coba lagi.";
                return false;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Nonaktifkan pengguna gagal: " + ex.Message);
                pesan = "Data pengguna tidak dapat dimuat.";
                return false;
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("Nonaktifkan pengguna gagal: " + ex.Message);
                pesan = "Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.";
                return false;
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("Nonaktifkan pengguna gagal: " + ex.Message);
                pesan = "Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.";
                return false;
            }
        }

        // Actor sudah divalidasi dan dikunci oleh caller dalam transaksi yang sama.
        private bool SimpanDalamTransaksi(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            User calon,
            string password,
            string konfirmasiPassword,
            User penggunaLogin,
            out string pesan)
        {
            pesan = "";
            bool baru = calon.Id == 0;
            User lama = null;

            if (!baru)
            {
                lama = userRepository.CariBerdasarkanIdUntukKunci(koneksi, transaksi, calon.Id);

                if (lama == null)
                {
                    pesan = "Pengguna yang dipilih tidak ditemukan.";
                    return false;
                }

                // Username tidak boleh diubah saat edit; pakai nilai yang tersimpan.
                calon.Username = lama.Username;
            }

            pesan = ValidasiSemua(calon, password, konfirmasiPassword, baru);

            if (pesan != "")
            {
                return false;
            }

            if (baru && userRepository.UsernameDipakai(koneksi, transaksi, calon.Username, 0))
            {
                pesan = "Username sudah dipakai pengguna lain.";
                return false;
            }

            if (!baru)
            {
                pesan = ValidasiPerubahanAman(calon, lama, penggunaLogin);

                if (pesan != "")
                {
                    return false;
                }
            }

            if (baru)
            {
                calon.PasswordHash = AuthService.HitungSha256(password);
                userRepository.Tambah(koneksi, transaksi, calon);
            }
            else
            {
                string hashBaru = string.IsNullOrEmpty(password)
                    ? null
                    : AuthService.HitungSha256(password);
                userRepository.Ubah(koneksi, transaksi, calon, hashBaru);
            }

            return true;
        }

        private string ValidasiSemua(User calon, string password, string konfirmasiPassword, bool baru)
        {
            calon.NamaLengkap = (calon.NamaLengkap == null ? "" : calon.NamaLengkap.Trim());
            calon.Username = (calon.Username == null ? "" : calon.Username.Trim());

            string pesan = ValidasiData.ValidasiUsername(calon.Username);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiNamaLengkap(calon.NamaLengkap);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiRole(calon.Role);

            if (pesan != "")
            {
                return pesan;
            }

            if (!calon.BranchId.HasValue || calon.BranchId.Value <= 0)
            {
                return "Cabang wajib dipilih untuk pengguna.";
            }

            return ValidasiData.ValidasiPassword(password, konfirmasiPassword, baru);
        }

        private string ValidasiPerubahanAman(User calon, User lama, User penggunaLogin)
        {
            bool menonaktifkanDiri = calon.Id == penggunaLogin.Id && !calon.IsActive;
            bool mengubahPeranDiri = calon.Id == penggunaLogin.Id && calon.Role != lama.Role;

            if (menonaktifkanDiri || mengubahPeranDiri)
            {
                return "Tidak dapat menonaktifkan atau mengubah peran akun yang sedang login.";
            }

            // Guard "minimal satu Super Admin aktif" ditegakkan atomik di repository
            // berdasarkan state aktual terkunci + proposed state, bukan hitung terpisah.
            return "";
        }

        private string ValidasiRole(string role)
        {
            if (role == "super_admin" || role == "branch_manager" || role == "cashier")
            {
                return "";
            }

            return "Peran pengguna tidak valid.";
        }
    }
}
