using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class PengaturanService
    {
        private readonly PengaturanRepository pengaturanRepository;
        private readonly AksesService aksesService;

        public PengaturanService()
        {
            pengaturanRepository = new PengaturanRepository();
            aksesService = new AksesService();
        }

        // Membaca app_config sekali, lalu menggabungkannya dengan nama cabang pengguna.
        public PengaturanAplikasi Ambil(int? branchId)
        {
            Dictionary<string, string> data = pengaturanRepository.AmbilSemua();
            PengaturanAplikasi hasil = new PengaturanAplikasi();

            hasil.NamaToko = AmbilTeks(data, "business_name", hasil.NamaToko);
            hasil.EnableRetail = AmbilFlag(data, "enable_retail");
            hasil.EnableFnb = AmbilFlag(data, "enable_fnb");
            hasil.EnableRecipeBom = AmbilFlag(data, "enable_recipe_bom");
            hasil.EnableService = AmbilFlag(data, "enable_service");
            hasil.EnableShift = AmbilFlag(data, "enable_shift");
            hasil.EnableMultiBranch = AmbilFlag(data, "enable_multi_branch");

            if (branchId.HasValue)
            {
                string namaCabang = pengaturanRepository.AmbilNamaCabang(branchId.Value);

                if (!string.IsNullOrEmpty(namaCabang))
                {
                    hasil.NamaCabang = namaCabang;
                }
            }

            return hasil;
        }

        public bool AmbilIsOnboarded()
        {
            Dictionary<string, string> data = pengaturanRepository.AmbilSemua();
            string nilai;

            if (data.TryGetValue("is_onboarded", out nilai))
            {
                return nilai == "1";
            }

            return false;
        }

        public PengaturanToko AmbilProfilToko()
        {
            Dictionary<string, string> data = pengaturanRepository.AmbilSemua();
            PengaturanToko hasil = new PengaturanToko();

            hasil.NamaToko = AmbilTeks(data, "business_name", hasil.NamaToko);
            hasil.AlamatToko = AmbilTeks(data, "business_address", hasil.AlamatToko);
            hasil.TeleponToko = AmbilTeks(data, "business_phone", hasil.TeleponToko);
            hasil.EnableRetail = AmbilFlag(data, "enable_retail");
            hasil.EnableFnb = AmbilFlag(data, "enable_fnb");
            hasil.EnableRecipeBom = AmbilFlag(data, "enable_recipe_bom");
            hasil.EnableService = AmbilFlag(data, "enable_service");
            hasil.EnableShift = AmbilFlag(data, "enable_shift");
            hasil.EnableMultiBranch = AmbilFlag(data, "enable_multi_branch");
            hasil.TaxPercentage = AmbilPajak(data);
            return hasil;
        }

        public bool SimpanProfilToko(PengaturanToko toko, User penggunaLogin, out string pesan)
        {
            pesan = "";

            if (penggunaLogin == null)
            {
                pesan = PesanAkses.SesiTidakValid;
                return false;
            }

            if (toko == null)
            {
                pesan = "Data profil toko tidak tersedia.";
                return false;
            }

            pesan = ValidasiData.ValidasiNamaToko(toko.NamaToko);

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiAlamat(toko.AlamatToko);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiTelepon(toko.TeleponToko);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiModelBisnis(
                    toko.EnableRetail,
                    toko.EnableFnb,
                    toko.EnableService);
            }

            if (pesan == "")
            {
                pesan = ValidasiData.ValidasiPajak(toko.TaxPercentage);
            }

            if (pesan != "")
            {
                return false;
            }

            if (!toko.EnableFnb)
            {
                toko.EnableRecipeBom = false;
            }

            Dictionary<string, string> nilai = new Dictionary<string, string>();
            nilai["business_name"] = toko.NamaToko.Trim();
            nilai["business_address"] = toko.AlamatToko.Trim();
            nilai["business_phone"] = toko.TeleponToko.Trim();
            nilai["enable_retail"] = KonversiFlag(toko.EnableRetail);
            nilai["enable_fnb"] = KonversiFlag(toko.EnableFnb);
            nilai["enable_recipe_bom"] = KonversiFlag(toko.EnableRecipeBom);
            nilai["enable_service"] = KonversiFlag(toko.EnableService);
            nilai["enable_shift"] = KonversiFlag(toko.EnableShift);
            nilai["enable_multi_branch"] = KonversiFlag(toko.EnableMultiBranch);
            nilai["tax_percentage"] = ValidasiData.FormatAngka(toko.TaxPercentage);

            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                    {
                        pengaturanRepository.KunciKonfigurasi(koneksi, transaksi);
                        if (!aksesService.PastikanSuperAdminAktif(koneksi, transaksi, penggunaLogin, out pesan))
                        {
                            transaksi.Rollback();
                            return false;
                        }

                        pengaturanRepository.SimpanNilai(koneksi, transaksi, nilai);
                        transaksi.Commit();
                    }
                }

                return true;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Simpan profil toko gagal: " + ex.Message);
                pesan = "Profil toko gagal disimpan. Periksa data lalu coba lagi.";
                return false;
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("Simpan profil toko gagal: " + ex.Message);
                pesan = "Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.";
                return false;
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("Simpan profil toko gagal: " + ex.Message);
                pesan = "Tidak dapat terhubung ke database. Coba lagi atau hubungi administrator.";
                return false;
            }
        }

        private decimal AmbilPajak(Dictionary<string, string> data)
        {
            string nilai;
            decimal pajak;

            if (data.TryGetValue("tax_percentage", out nilai)
                && decimal.TryParse(nilai, NumberStyles.Number, CultureInfo.InvariantCulture, out pajak))
            {
                return pajak;
            }

            return 10m;
        }

        private string KonversiFlag(bool aktif)
        {
            return aktif ? "1" : "0";
        }

        private string AmbilTeks(Dictionary<string, string> data, string kunci, string nilaiDefault)
        {
            string nilai;

            if (data.TryGetValue(kunci, out nilai) && !string.IsNullOrEmpty(nilai))
            {
                return nilai;
            }

            return nilaiDefault;
        }

        private bool AmbilFlag(Dictionary<string, string> data, string kunci)
        {
            string nilai;

            if (data.TryGetValue(kunci, out nilai))
            {
                return nilai == "1";
            }

            return true;
        }
    }
}
