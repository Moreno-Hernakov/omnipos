using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class RecipeService
    {
        private readonly BahanBakuRepository bahanBakuRepository;
        private readonly ResepRepository resepRepository;
        private readonly ProdukRepository produkRepository;

        public RecipeService()
        {
            bahanBakuRepository = new BahanBakuRepository();
            resepRepository = new ResepRepository();
            produkRepository = new ProdukRepository();
        }

        public List<Branch> AmbilDaftarCabang(User pengguna)
        {
            ValidasiHakAkses(pengguna);

            try
            {
                List<Branch> semua = produkRepository.AmbilSemuaCabang();

                if (pengguna.Role == "branch_manager" && pengguna.BranchId.HasValue)
                {
                    List<Branch> khusus = new List<Branch>();
                    foreach (Branch cabang in semua)
                    {
                        if (cabang.Id == pengguna.BranchId.Value)
                        {
                            khusus.Add(cabang);
                        }
                    }
                    return khusus;
                }

                return semua;
            }
            catch (MySqlException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar cabang.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar cabang.", ex);
            }
        }

        public List<BahanBaku> AmbilDaftarBahan(
            User pengguna,
            int branchId,
            string kataKunci,
            bool hanyaStokMenipis)
        {
            ValidasiHakAkses(pengguna);
            int targetBranchId = TentukanBranchValid(pengguna, branchId);

            try
            {
                return bahanBakuRepository.AmbilSemuaDenganStokCabang(targetBranchId, kataKunci, hanyaStokMenipis);
            }
            catch (MySqlException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar bahan baku.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar bahan baku.", ex);
            }
        }

        public List<BahanBaku> AmbilSemuaMasterBahan(User pengguna)
        {
            ValidasiHakAkses(pengguna);

            try
            {
                return bahanBakuRepository.AmbilSemuaMaster();
            }
            catch (MySqlException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat master bahan baku.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat master bahan baku.", ex);
            }
        }

        public HasilOperasi SimpanBahan(User pengguna, BahanBaku bahan)
        {
            if (!BolehKelolaMasterData(pengguna))
            {
                return HasilOperasi.Gagal("Anda tidak memiliki hak akses untuk mengelola bahan baku.");
            }

            if (bahan == null)
            {
                return HasilOperasi.Gagal("Data bahan baku tidak valid.");
            }

            string nama = bahan.NamaBahan == null ? "" : bahan.NamaBahan.Trim();
            string satuan = bahan.Satuan == null ? "" : bahan.Satuan.Trim();

            if (string.IsNullOrEmpty(nama))
            {
                return HasilOperasi.Gagal("Nama bahan baku wajib diisi.");
            }

            if (nama.Length > 100)
            {
                return HasilOperasi.Gagal("Nama bahan baku maksimal 100 karakter.");
            }

            if (string.IsNullOrEmpty(satuan))
            {
                return HasilOperasi.Gagal("Satuan bahan baku wajib dipilih.");
            }

            if (satuan.Length > 20)
            {
                return HasilOperasi.Gagal("Satuan maksimal 20 karakter.");
            }

            if (bahan.HargaBeliSatuan < 0m)
            {
                return HasilOperasi.Gagal("Harga beli satuan tidak boleh bernilai negatif.");
            }

            if (bahan.StokMinimum < 0m)
            {
                return HasilOperasi.Gagal("Stok minimum tidak boleh bernilai negatif.");
            }

            bahan.NamaBahan = nama;
            bahan.Satuan = satuan;

            try
            {
                if (bahanBakuRepository.CekNamaBahanAda(nama, bahan.Id))
                {
                    return HasilOperasi.Gagal("Bahan baku dengan nama '" + nama + "' sudah terdaftar.");
                }

                if (bahan.Id == 0)
                {
                    int idBaru = bahanBakuRepository.Tambah(bahan);
                    return HasilOperasi.Sukses("Bahan baku berhasil ditambahkan.", idBaru);
                }

                int jumlahMenuTerdampak = bahanBakuRepository.UbahDanHitungUlangHpp(bahan);
                if (jumlahMenuTerdampak > 0)
                {
                    return HasilOperasi.Sukses(
                        "Bahan baku diperbarui dan HPP " + jumlahMenuTerdampak + " menu terkait ikut dihitung ulang.",
                        bahan.Id);
                }

                return HasilOperasi.Sukses("Bahan baku berhasil diperbarui.", bahan.Id);
            }
            catch (MySqlException ex)
            {
                return GagalTeknis("Gagal menyimpan bahan baku ke database.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                return GagalTeknis("Gagal menyimpan bahan baku ke database.", ex);
            }
            catch (ArgumentException ex)
            {
                return GagalTeknis("Gagal menyimpan bahan baku ke database.", ex);
            }
        }

        public HasilOperasi HapusBahan(User pengguna, int id)
        {
            if (!BolehKelolaMasterData(pengguna))
            {
                return HasilOperasi.Gagal("Anda tidak memiliki hak akses untuk menghapus bahan baku.");
            }

            if (id <= 0)
            {
                return HasilOperasi.Gagal("Pilih bahan baku yang ingin dihapus.");
            }

            try
            {
                if (bahanBakuRepository.SedangDipakaiResep(id))
                {
                    return HasilOperasi.Gagal(
                        "Bahan baku tidak dapat dihapus karena masih digunakan pada resep menu.");
                }

                bahanBakuRepository.Hapus(id);
                return HasilOperasi.Sukses("Bahan baku berhasil dihapus.");
            }
            catch (MySqlException ex)
            {
                return GagalTeknis("Gagal menghapus bahan baku.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                return GagalTeknis("Gagal menghapus bahan baku.", ex);
            }
            catch (ArgumentException ex)
            {
                return GagalTeknis("Gagal menghapus bahan baku.", ex);
            }
        }

        public List<Produk> AmbilDaftarMenuFnb(User pengguna, int branchId)
        {
            ValidasiHakAkses(pengguna);
            int targetBranchId = TentukanBranchValid(pengguna, branchId);

            try
            {
                return produkRepository.AmbilMenuFnbBerdasarkanBranch(targetBranchId);
            }
            catch (MySqlException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar menu F&B.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar menu F&B.", ex);
            }
        }

        public List<ResepItem> AmbilResepProduk(User pengguna, int productId)
        {
            ValidasiHakAkses(pengguna);

            if (productId <= 0)
            {
                return new List<ResepItem>();
            }

            try
            {
                Produk produk = produkRepository.AmbilById(productId);
                if (produk == null)
                {
                    return new List<ResepItem>();
                }

                if (pengguna.Role == "branch_manager" && pengguna.BranchId.HasValue && produk.BranchId != pengguna.BranchId.Value)
                {
                    throw new InvalidOperationException("Anda tidak dapat mengakses resep cabang lain.");
                }

                return resepRepository.AmbilResepProduk(productId);
            }
            catch (MySqlException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat resep menu.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat resep menu.", ex);
            }
        }

        public decimal HitungHpp(List<ResepItem> items)
        {
            if (items == null || items.Count == 0)
            {
                return 0m;
            }

            decimal total = 0m;

            foreach (ResepItem item in items)
            {
                if (item != null && item.Takaran > 0m && item.HargaBeliSatuan >= 0m)
                {
                    total += item.Takaran * item.HargaBeliSatuan;
                }
            }

            return decimal.Round(total, 2);
        }

        public HasilOperasi SimpanResep(User pengguna, int productId, List<ResepItem> items)
        {
            if (!BolehKelolaMasterData(pengguna))
            {
                return HasilOperasi.Gagal("Anda tidak memiliki hak akses untuk menyimpan resep.");
            }

            if (productId <= 0)
            {
                return HasilOperasi.Gagal("Pilih menu F&B terlebih dahulu.");
            }

            List<ResepItem> daftarBersih = items ?? new List<ResepItem>();
            HashSet<int> bahanTerpakai = new HashSet<int>();

            foreach (ResepItem item in daftarBersih)
            {
                if (item == null || item.RawMaterialId <= 0)
                {
                    return HasilOperasi.Gagal("Item bahan pada resep tidak valid.");
                }

                if (item.Takaran <= 0m)
                {
                    return HasilOperasi.Gagal("Takaran untuk '" + item.NamaBahan + "' harus lebih dari 0.");
                }

                if (!bahanTerpakai.Add(item.RawMaterialId))
                {
                    return HasilOperasi.Gagal("Bahan '" + item.NamaBahan + "' muncul lebih dari sekali di resep.");
                }
            }

            try
            {
                Produk produk = produkRepository.AmbilById(productId);
                if (produk == null)
                {
                    return HasilOperasi.Gagal("Menu F&B tidak ditemukan.");
                }

                if (produk.Tipe != "fnb")
                {
                    return HasilOperasi.Gagal("Hanya produk bertipe F&B yang dapat memiliki resep.");
                }

                if (pengguna.Role == "branch_manager" && pengguna.BranchId.HasValue && produk.BranchId != pengguna.BranchId.Value)
                {
                    return HasilOperasi.Gagal("Anda tidak dapat mengubah resep milik cabang lain.");
                }

                decimal hppBaru = resepRepository.SimpanResepDanHpp(productId, daftarBersih);
                return HasilOperasi.Sukses("Resep dan HPP berhasil disimpan.", productId, hppBaru);
            }
            catch (MySqlException ex)
            {
                return GagalTeknis("Gagal menyimpan resep ke database.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                return GagalTeknis("Gagal menyimpan resep ke database.", ex);
            }
            catch (ArgumentException ex)
            {
                return GagalTeknis("Gagal menyimpan resep ke database.", ex);
            }
        }

        private bool BolehKelolaMasterData(User pengguna)
        {
            if (pengguna == null)
            {
                return false;
            }

            return pengguna.Role == "super_admin" || pengguna.Role == "branch_manager";
        }

        private void ValidasiHakAkses(User pengguna)
        {
            if (!BolehKelolaMasterData(pengguna))
            {
                throw new InvalidOperationException("Anda tidak memiliki hak akses ke modul bahan baku dan resep.");
            }
        }

        private int TentukanBranchValid(User pengguna, int branchDiminta)
        {
            if (pengguna.Role == "branch_manager" && pengguna.BranchId.HasValue)
            {
                return pengguna.BranchId.Value;
            }

            return branchDiminta;
        }

        private HasilOperasi GagalTeknis(string pesanUmum, Exception ex)
        {
            Debug.WriteLine(pesanUmum + " Detail: " + ex.Message);
            return HasilOperasi.Gagal(pesanUmum + " Periksa koneksi database dan coba lagi.");
        }

        private InvalidOperationException BuatExceptionTeknis(string pesanUmum, Exception ex)
        {
            Debug.WriteLine(pesanUmum + " Detail: " + ex.Message);
            return new InvalidOperationException(pesanUmum + " Periksa koneksi database.");
        }
    }
}
