using System;
using System.Configuration;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class HasilOnboarding
    {
        public bool Berhasil { get; set; }
        public string Pesan { get; set; }
    }

    public class OnboardingService
    {
        private readonly OnboardingRepository onboardingRepository;

        public OnboardingService()
        {
            onboardingRepository = new OnboardingRepository();
        }

        public HasilOnboarding Simpan(DataOnboarding data)
        {
            if (data == null)
            {
                return Gagal("Data onboarding tidak tersedia.");
            }

            string pesan = ValidasiSemua(data);

            if (pesan != "")
            {
                return Gagal(pesan);
            }

            data.UsernameAdmin = data.UsernameAdmin.Trim();
            data.NamaLengkapAdmin = data.NamaLengkapAdmin.Trim();
            data.NamaCabang = data.NamaCabang.Trim();
            data.AlamatCabang = data.AlamatCabang.Trim();
            data.TeleponCabang = data.TeleponCabang.Trim();
            data.NamaUsaha = data.NamaUsaha.Trim();
            data.AlamatUsaha = data.AlamatUsaha.Trim();
            data.TeleponUsaha = data.TeleponUsaha.Trim();

            if (!data.EnableFnb)
            {
                data.EnableRecipeBom = false;
            }

            try
            {
                // Akun admin pertama memakai baris id = 1, jadi akun lain tidak boleh memakai username itu.
                if (onboardingRepository.UsernameDipakai(data.UsernameAdmin, 1))
                {
                    return Gagal("Username sudah dipakai akun lain. Pilih username yang berbeda.");
                }

                data.PasswordHash = AuthService.HitungSha256(data.Password);
                onboardingRepository.Simpan(data);

                HasilOnboarding berhasil = new HasilOnboarding();
                berhasil.Berhasil = true;
                berhasil.Pesan = "Penyiapan toko berhasil.";
                return berhasil;
            }
            catch (InvalidOperationException ex)
            {
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Onboarding gagal: " + ex.Message);
                return Gagal("Penyiapan toko gagal disimpan. Periksa data lalu coba lagi.");
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("Onboarding gagal: " + ex.Message);
                return Gagal("Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.");
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("Onboarding gagal: " + ex.Message);
                return Gagal("Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.");
            }
        }

        private string ValidasiSemua(DataOnboarding data)
        {
            string pesan = ValidasiData.ValidasiNamaToko(data.NamaUsaha);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiAlamat(data.AlamatUsaha);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiTelepon(data.TeleponUsaha);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiModelBisnis(data.EnableRetail, data.EnableFnb, data.EnableService);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiPajak(data.TaxPercentage);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiNamaCabang(data.NamaCabang);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiAlamat(data.AlamatCabang);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiTelepon(data.TeleponCabang);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiUsername(data.UsernameAdmin);

            if (pesan != "")
            {
                return pesan;
            }

            pesan = ValidasiData.ValidasiNamaLengkap(data.NamaLengkapAdmin);

            if (pesan != "")
            {
                return pesan;
            }

            return ValidasiData.ValidasiPassword(data.Password, data.KonfirmasiPassword, true);
        }

        private HasilOnboarding Gagal(string pesan)
        {
            HasilOnboarding hasil = new HasilOnboarding();
            hasil.Berhasil = false;
            hasil.Pesan = pesan;
            return hasil;
        }
    }
}
