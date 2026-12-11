using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class CabangService
    {
        private readonly CabangRepository cabangRepository;
        private readonly AksesService aksesService;
        private readonly PengaturanRepository pengaturanRepository;

        public CabangService()
        {
            cabangRepository = new CabangRepository();
            aksesService = new AksesService();
            pengaturanRepository = new PengaturanRepository();
        }

        public List<Cabang> AmbilSemua()
        {
            return cabangRepository.AmbilSemua();
        }

        public bool Simpan(Cabang cabang, User penggunaLogin, bool multiBranch, out string pesan)
        {
            pesan = "";

            if (penggunaLogin == null)
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            if (cabang == null)
            {
                pesan = "Data cabang tidak tersedia.";
                return false;
            }

            pesan = ValidasiData.ValidasiNamaCabang(cabang.NamaCabang);

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiAlamat(cabang.Alamat);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiTelepon(cabang.NoTelp);
            }

            if (pesan != "")
            {
                return false;
            }

            cabang.NamaCabang = cabang.NamaCabang.Trim();
            cabang.Alamat = cabang.Alamat.Trim();
            cabang.NoTelp = cabang.NoTelp.Trim();

            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction())
                    {
                        if (!aksesService.PastikanSuperAdminAktif(koneksi, transaksi, penggunaLogin, out pesan))
                        {
                            transaksi.Rollback();
                            return false;
                        }

                        // Cabang tambahan tidak boleh dibuat saat multi-cabang mati; cabang lama masih boleh diubah.
                        // Baca flag aktual dari DB di transaksi yang sama agar tidak ada celah race dengan simpan profil.
                        bool multiBranchAktif = multiBranch;
                        if (cabang.Id == 0)
                        {
                            multiBranchAktif = AmbilMultiBranchAktif(koneksi, transaksi);
                        }

                        if (!multiBranchAktif && cabang.Id == 0)
                        {
                            transaksi.Rollback();
                            pesan = "Multi-cabang sedang dimatikan. Aktifkan dulu di menu Profil Toko.";
                            return false;
                        }

                        if (cabang.Id == 0)
                        {
                            cabangRepository.Tambah(koneksi, transaksi, cabang);
                        }
                        else
                        {
                            cabangRepository.Ubah(koneksi, transaksi, cabang);
                        }

                        transaksi.Commit();
                        return true;
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Simpan cabang gagal: " + ex.Message);
                pesan = "Data cabang gagal disimpan. Periksa data lalu coba lagi.";
                return false;
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("Simpan cabang gagal: " + ex.Message);
                pesan = "Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.";
                return false;
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("Simpan cabang gagal: " + ex.Message);
                pesan = "Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.";
                return false;
            }
        }

        private bool AmbilMultiBranchAktif()
        {
            Dictionary<string, string> data = pengaturanRepository.AmbilSemua();
            return BacaFlagMultiBranch(data);
        }

        private bool AmbilMultiBranchAktif(MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            string nilai = pengaturanRepository.AmbilNilaiUntukKunci(koneksi, transaksi, "enable_multi_branch");

            if (nilai == null)
            {
                // Konsisten dengan pembacaan flag lain: bila kunci tidak ada, anggap aktif.
                return true;
            }

            return nilai == "1";
        }

        private bool BacaFlagMultiBranch(Dictionary<string, string> data)
        {
            string nilai;

            if (data.TryGetValue("enable_multi_branch", out nilai))
            {
                return nilai == "1";
            }

            // Konsisten dengan pembacaan flag lain: bila kunci tidak ada, anggap aktif.
            return true;
        }
    }
}
