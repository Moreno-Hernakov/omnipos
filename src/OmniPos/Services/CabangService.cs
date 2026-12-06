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

        public CabangService()
        {
            cabangRepository = new CabangRepository();
        }

        public List<Cabang> AmbilSemua()
        {
            return cabangRepository.AmbilSemua();
        }

        public bool Simpan(Cabang cabang, User penggunaLogin, bool multiBranch, out string pesan)
        {
            pesan = "";

            if (penggunaLogin == null || penggunaLogin.Role != "super_admin")
            {
                pesan = "Hanya Super Admin yang dapat mengubah data cabang.";
                return false;
            }

            if (cabang == null)
            {
                pesan = "Data cabang tidak tersedia.";
                return false;
            }

            // Cabang tambahan tidak boleh dibuat saat multi-cabang mati; cabang lama masih boleh diubah.
            if (!multiBranch && cabang.Id == 0)
            {
                pesan = "Multi-cabang sedang dimatikan. Aktifkan dulu di menu Profil Toko.";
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
                if (cabang.Id == 0)
                {
                    cabangRepository.Tambah(cabang);
                }
                else
                {
                    cabangRepository.Ubah(cabang);
                }

                return true;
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
    }
}
