using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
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
            if (bahan == null || bahan.Id < 0)
                return HasilOperasi.Gagal("Data bahan tidak valid.");
            bahan.NamaBahan = (bahan.NamaBahan ?? "").Trim();
            bahan.Satuan = (bahan.Satuan ?? "").Trim();
            if (bahan.NamaBahan.Length == 0 || bahan.NamaBahan.Length > 100 ||
                bahan.Satuan.Length == 0 || bahan.Satuan.Length > 20)
                return HasilOperasi.Gagal("Nama bahan dan satuan wajib diisi sesuai batas panjang.");
            if (!MasterProdukService.UangValid(bahan.HargaBeliSatuan) ||
                bahan.StokMinimum < 0m || bahan.StokMinimum > 99999999.99m ||
                decimal.Round(bahan.StokMinimum, 2) != bahan.StokMinimum)
                return HasilOperasi.Gagal("Harga/stok minimum melampaui batas atau presisi dua desimal.");
            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        KonteksInventaris konteks = BukaKonteks(koneksi, transaksi, pengguna, false);
                        BahanBaku lama = bahan.Id == 0 ? null : bahanBakuRepository.Ambil(koneksi, transaksi, bahan.Id);
                        if (bahan.Id != 0 && lama == null)
                            throw new InvalidOperationException("Bahan tidak ditemukan.");
                        if (lama != null && lama.Satuan != bahan.Satuan &&
                            bahanBakuRepository.SudahDipakai(koneksi, transaksi, bahan.Id))
                            throw new InvalidOperationException("Satuan bahan bersaldo atau sudah dipakai tidak dapat diubah.");
                        if (bahanBakuRepository.CekNamaBahanAda(koneksi, transaksi, bahan.NamaBahan, bahan.Id))
                            throw new InvalidOperationException("Nama bahan sudah terdaftar.");
                        int id = bahanBakuRepository.Simpan(koneksi, transaksi, bahan);
                        if (lama != null && lama.HargaBeliSatuan != bahan.HargaBeliSatuan && konteks.EnableRecipeBom)
                            HitungUlangHppBahan(koneksi, transaksi, id);
                        transaksi.Commit();
                        return HasilOperasi.Sukses("Bahan baku berhasil disimpan.", id);
                    }
                }
            }
            catch (InvalidOperationException ex) { return HasilOperasi.Gagal(ex.Message); }
            catch (MySqlException ex) { return GagalTeknis("Gagal menyimpan bahan baku.", ex); }
            catch (ConfigurationErrorsException ex) { return GagalTeknis("Gagal menyimpan bahan baku.", ex); }
        }

        public HasilOperasi HapusBahan(User pengguna, int id)
        {
            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        BukaKonteks(koneksi, transaksi, pengguna, false);
                        if (bahanBakuRepository.Ambil(koneksi, transaksi, id) == null)
                            throw new InvalidOperationException("Bahan tidak ditemukan.");
                        if (bahanBakuRepository.SudahDipakai(koneksi, transaksi, id))
                            throw new InvalidOperationException("Bahan bersaldo, beresep, atau memiliki histori tidak dapat dihapus.");
                        bahanBakuRepository.Hapus(koneksi, transaksi, id);
                        transaksi.Commit();
                        return HasilOperasi.Sukses("Bahan baku berhasil dihapus.");
                    }
                }
            }
            catch (InvalidOperationException ex) { return HasilOperasi.Gagal(ex.Message); }
            catch (MySqlException ex) { return GagalTeknis("Gagal menghapus bahan baku.", ex); }
            catch (ConfigurationErrorsException ex) { return GagalTeknis("Gagal menghapus bahan baku.", ex); }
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
            decimal total = 0m;
            if (items != null)
                foreach (ResepItem item in items)
                {
                    if (item == null || item.Takaran <= 0m || item.HargaBeliSatuan < 0m)
                        throw new InvalidOperationException("Komponen HPP tidak valid.");
                    total += item.Takaran * item.HargaBeliSatuan;
                }
            return BulatkanHpp(total);
        }

        private static decimal BulatkanHpp(decimal total)
        {
            decimal hpp = decimal.Round(total, 2, MidpointRounding.AwayFromZero);
            if (hpp < 0m || hpp > 9999999999.99m)
                throw new InvalidOperationException("HPP melampaui batas penyimpanan.");
            return hpp;
        }

        public HasilOperasi SimpanResep(User pengguna, int productId, List<ResepItem> items)
        {
            if (productId <= 0) return HasilOperasi.Gagal("Pilih menu F&B terlebih dahulu.");
            List<ResepItem> daftar = items ?? new List<ResepItem>();
            List<int> bahanIds = new List<int>();
            foreach (ResepItem item in daftar)
            {
                if (item == null || item.RawMaterialId <= 0 || item.Takaran <= 0m ||
                    item.Takaran > 99999999.99m || decimal.Round(item.Takaran, 2) != item.Takaran)
                    return HasilOperasi.Gagal("Bahan/takaran tidak valid; gunakan maksimal dua desimal.");
                if (bahanIds.Contains(item.RawMaterialId))
                    return HasilOperasi.Gagal("Bahan muncul lebih dari sekali pada resep.");
                bahanIds.Add(item.RawMaterialId);
            }
            bahanIds.Sort();
            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        KonteksInventaris konteks = BukaKonteks(koneksi, transaksi, pengguna, true);
                        Produk produk = produkRepository.AmbilById(koneksi, transaksi, productId, false);
                        if (produk == null || produk.Tipe != "fnb")
                            throw new InvalidOperationException("Menu F&B tidak ditemukan.");
                        MasterProdukService.ValidasiCabang(koneksi, transaksi, konteks, produk.BranchId);
                        foreach (int id in bahanIds)
                            if (bahanBakuRepository.Ambil(koneksi, transaksi, id) == null)
                                throw new InvalidOperationException("Bahan resep tidak ditemukan. Muat ulang halaman.");
                        resepRepository.KunciProduk(koneksi, transaksi, productId);
                        resepRepository.GantiResep(koneksi, transaksi, productId, daftar);
                        decimal hpp = BulatkanHpp(resepRepository.HitungHppProduk(koneksi, transaksi, productId));
                        resepRepository.SimpanHppProduk(koneksi, transaksi, productId, hpp);
                        transaksi.Commit();
                        return HasilOperasi.Sukses("Resep dan HPP berhasil disimpan.", productId, hpp);
                    }
                }
            }
            catch (InvalidOperationException ex) { return HasilOperasi.Gagal(ex.Message); }
            catch (MySqlException ex) { return GagalTeknis("Gagal menyimpan resep.", ex); }
            catch (ConfigurationErrorsException ex) { return GagalTeknis("Gagal menyimpan resep.", ex); }
        }

        // Caller sudah memegang gate konteks dan bahan; tidak membuka koneksi/commit sendiri.
        public void HitungUlangHppBahan(MySqlConnection koneksi, MySqlTransaction transaksi,
            int rawMaterialId)
        {
            if (koneksi == null || transaksi == null || rawMaterialId <= 0)
                throw new InvalidOperationException("Rekalkulasi HPP membutuhkan bahan dan transaksi aktif.");
            foreach (int id in resepRepository.AmbilProdukMemakaiBahan(koneksi, transaksi, rawMaterialId))
            {
                resepRepository.KunciProduk(koneksi, transaksi, id);
                decimal hpp = BulatkanHpp(resepRepository.HitungHppProduk(koneksi, transaksi, id));
                resepRepository.SimpanHppProduk(koneksi, transaksi, id, hpp);
            }
        }

        private static KonteksInventaris BukaKonteks(MySqlConnection koneksi,
            MySqlTransaction transaksi, User pengguna, bool resep)
        {
            KonteksInventaris konteks = MasterProdukService.BukaKonteks(koneksi, transaksi, pengguna);
            if (!konteks.EnableFnb || (resep && !konteks.EnableRecipeBom))
                throw new InvalidOperationException("Modul F&B/resep tidak aktif.");
            return konteks;
        }

        private void ValidasiHakAkses(User pengguna)
        {
            User aktual = MasterProdukService.BacaPengguna(pengguna);
            pengguna.Role = aktual.Role;
            pengguna.BranchId = aktual.BranchId;
        }

        private int TentukanBranchValid(User pengguna, int branchDiminta)
        {
            if (pengguna.Role == "branch_manager" && pengguna.BranchId != branchDiminta)
                throw new InvalidOperationException("Anda hanya dapat mengakses cabang sendiri.");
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
