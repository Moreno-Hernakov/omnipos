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
    public class MasterProdukService
    {
        private readonly ProdukRepository produkRepository;
        private readonly KategoriRepository kategoriRepository;

        public MasterProdukService()
        {
            produkRepository = new ProdukRepository();
            kategoriRepository = new KategoriRepository();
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

        public List<Kategori> AmbilDaftarKategori(User pengguna)
        {
            ValidasiHakAkses(pengguna);

            try
            {
                return kategoriRepository.AmbilSemua();
            }
            catch (MySqlException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar kategori.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar kategori.", ex);
            }
        }

        public HasilOperasi SimpanKategori(User pengguna, Kategori kategori)
        {

            if (kategori == null)
            {
                return HasilOperasi.Gagal("Data kategori tidak valid.");
            }

            string nama = kategori.NamaKategori == null ? "" : kategori.NamaKategori.Trim();
            string tipe = kategori.TipeBisnis == null ? "" : kategori.TipeBisnis.Trim();

            if (string.IsNullOrEmpty(nama))
            {
                return HasilOperasi.Gagal("Nama kategori wajib diisi.");
            }

            if (nama.Length > 100)
            {
                return HasilOperasi.Gagal("Nama kategori maksimal 100 karakter.");
            }

            if (!TipeBisnisValid(tipe))
            {
                return HasilOperasi.Gagal("Tipe bisnis harus retail, fnb, atau service.");
            }

            kategori.NamaKategori = nama;
            kategori.TipeBisnis = tipe;

            try
            {
                ValidasiHakAkses(pengguna);
                if (kategoriRepository.CekDuplikatNama(nama, tipe, kategori.Id))
                {
                    return HasilOperasi.Gagal("Kategori dengan nama dan tipe bisnis tersebut sudah ada.");
                }

                if (kategori.Id == 0)
                {
                    int idBaru = kategoriRepository.Tambah(kategori);
                    return HasilOperasi.Sukses("Kategori berhasil ditambahkan.", idBaru);
                }

                kategoriRepository.Ubah(kategori);
                return HasilOperasi.Sukses("Kategori berhasil diperbarui.", kategori.Id);
            }
            catch (InvalidOperationException ex) { return HasilOperasi.Gagal(ex.Message); }
            catch (MySqlException ex)
            {
                return GagalTeknis("Gagal menyimpan kategori ke database.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                return GagalTeknis("Gagal menyimpan kategori ke database.", ex);
            }
            catch (ArgumentException ex)
            {
                return GagalTeknis("Gagal menyimpan kategori ke database.", ex);
            }
        }

        public HasilOperasi HapusKategori(User pengguna, int id)
        {

            if (id <= 0)
            {
                return HasilOperasi.Gagal("Pilih kategori yang ingin dihapus.");
            }

            try
            {
                ValidasiHakAkses(pengguna);
                kategoriRepository.Hapus(id);
                return HasilOperasi.Sukses("Kategori berhasil dihapus.");
            }
            catch (InvalidOperationException ex) { return HasilOperasi.Gagal(ex.Message); }
            catch (MySqlException ex)
            {
                return GagalTeknis("Gagal menghapus kategori dari database.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                return GagalTeknis("Gagal menghapus kategori dari database.", ex);
            }
            catch (ArgumentException ex)
            {
                return GagalTeknis("Gagal menghapus kategori dari database.", ex);
            }
        }

        public List<Produk> AmbilDaftarProduk(
            User pengguna,
            int branchId,
            string kataKunci,
            int? categoryId,
            string tipe,
            bool tampilkanNonaktif)
        {
            ValidasiHakAkses(pengguna);
            int targetBranchId = TentukanBranchValid(pengguna, branchId);

            try
            {
                return produkRepository.AmbilBerdasarkanBranch(
                    targetBranchId,
                    kataKunci,
                    categoryId,
                    tipe,
                    tampilkanNonaktif);
            }
            catch (MySqlException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar produk.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                throw BuatExceptionTeknis("Gagal memuat daftar produk.", ex);
            }
        }

        public HasilOperasi SimpanProduk(User pengguna, Produk produk, bool enableRecipeBom)
        {
            if (produk == null || produk.Id < 0)
                return HasilOperasi.Gagal("Data produk tidak valid.");
            string kode = (produk.KodeItem ?? "").Trim();
            string nama = (produk.NamaProduk ?? "").Trim();
            if (kode.Length == 0 || kode.Length > 50 || nama.Length == 0 || nama.Length > 150)
                return HasilOperasi.Gagal("Kode item wajib 1–50 dan nama produk 1–150 karakter.");
            if (!TipeBisnisValid(produk.Tipe))
                return HasilOperasi.Gagal("Tipe produk harus retail, fnb, atau service.");
            if (!UangValid(produk.HargaJual) || !UangValid(produk.HppManual))
                return HasilOperasi.Gagal("Harga dan HPP harus 0–9.999.999.999,99, maksimal dua desimal.");
            produk.KodeItem = kode;
            produk.NamaProduk = nama;
            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        KonteksInventaris konteks = BukaKonteks(koneksi, transaksi, pengguna);
                        ValidasiCabang(koneksi, transaksi, konteks, produk.BranchId);
                        if (konteks.EnableRecipeBom != enableRecipeBom)
                            throw new InvalidOperationException("Konfigurasi BOM berubah. Muat ulang halaman.");
                        if ((produk.Tipe == "retail" && !konteks.EnableRetail) ||
                            (produk.Tipe == "fnb" && !konteks.EnableFnb))
                            throw new InvalidOperationException("Modul produk ini tidak aktif.");
                        new ProductCatalogService().ValidasiPengaitan(koneksi, transaksi,
                            konteks.Pengguna, produk.BranchId, produk.Id == 0 ? (int?)null : produk.Id,
                            produk.KatalogId, produk.Tipe);
                        Produk lama = null;
                        if (produk.Id != 0)
                        {
                            lama = produkRepository.AmbilById(koneksi, transaksi, produk.Id, true);
                            if (lama == null) throw new InvalidOperationException("Produk tidak ditemukan.");
                            if (lama.BranchId != produk.BranchId)
                                throw new InvalidOperationException("Cabang produk existing tidak dapat dipindahkan.");
                            if (lama.Tipe != produk.Tipe && (lama.Stok != 0m ||
                                produkRepository.SudahDipakai(koneksi, transaksi, produk.Id)))
                                throw new InvalidOperationException("Tipe produk bersaldo atau sudah dipakai tidak dapat diubah.");
                        }
                        if (produkRepository.CekKodeItemAda(koneksi, transaksi, produk.BranchId, kode, produk.Id))
                            throw new InvalidOperationException("Kode item sudah digunakan pada cabang ini.");
                        bool otomatis = produk.Tipe == "fnb" && konteks.EnableRecipeBom;
                        int id;
                        if (lama == null)
                        {
                            if (otomatis) produk.HppManual = 0m;
                            id = produkRepository.Tambah(koneksi, transaksi, produk);
                        }
                        else
                        {
                            produkRepository.Ubah(koneksi, transaksi, produk, otomatis);
                            id = produk.Id;
                        }
                        transaksi.Commit();
                        return HasilOperasi.Sukses("Produk berhasil disimpan.", id);
                    }
                }
            }
            catch (InvalidOperationException ex) { return HasilOperasi.Gagal(ex.Message); }
            catch (MySqlException ex) { return GagalTeknis("Gagal menyimpan produk.", ex); }
            catch (ConfigurationErrorsException ex) { return GagalTeknis("Gagal menyimpan produk.", ex); }
        }

        public HasilOperasi UbahStatusAktifProduk(User pengguna, int produkId, bool aktifBaru)
        {
            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        KonteksInventaris konteks = BukaKonteks(koneksi, transaksi, pengguna);
                        Produk produk = produkRepository.AmbilById(koneksi, transaksi, produkId, false);
                        if (produk == null) throw new InvalidOperationException("Produk tidak ditemukan.");
                        ValidasiCabang(koneksi, transaksi, konteks, produk.BranchId);
                        produkRepository.AmbilById(koneksi, transaksi, produkId, true);
                        produkRepository.UbahStatusAktif(koneksi, transaksi, produkId, aktifBaru);
                        transaksi.Commit();
                        return HasilOperasi.Sukses("Status produk berhasil diperbarui.", produkId);
                    }
                }
            }
            catch (InvalidOperationException ex) { return HasilOperasi.Gagal(ex.Message); }
            catch (MySqlException ex) { return GagalTeknis("Gagal mengubah status produk.", ex); }
            catch (ConfigurationErrorsException ex) { return GagalTeknis("Gagal mengubah status produk.", ex); }
        }


        private void ValidasiHakAkses(User pengguna)
        {
            User aktual = BacaPengguna(pengguna);
            pengguna.Role = aktual.Role;
            pengguna.BranchId = aktual.BranchId;
        }

        private int TentukanBranchValid(User pengguna, int branchDiminta)
        {
            if (pengguna.Role == "branch_manager" && pengguna.BranchId != branchDiminta)
                throw new InvalidOperationException("Anda hanya dapat mengakses cabang sendiri.");
            return branchDiminta;
        }

        internal static User BacaPengguna(User pengguna)
        {
            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    return BukaKonteks(koneksi, null, pengguna).Pengguna;
                }
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine(ex.Message);
                throw new InvalidOperationException("Gagal memuat sesi. Periksa koneksi database dan coba lagi.");
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine(ex.Message);
                throw new InvalidOperationException("Gagal memuat sesi. Periksa koneksi database dan coba lagi.");
            }
        }

        // Gate yang sama dengan writer inventaris; wajib sebelum lock item/harga/resep.
        internal static KonteksInventaris BukaKonteks(MySqlConnection koneksi,
            MySqlTransaction transaksi, User pengguna)
        {
            if (pengguna == null || pengguna.Id <= 0)
                throw new InvalidOperationException("Sesi pengguna tidak valid.");
            KonteksInventaris konteks = new InventoryRepository().AmbilKonteks(
                koneksi, transaksi, pengguna.Id, transaksi != null);
            User aktual = konteks.Pengguna;
            if (!aktual.IsActive || (aktual.Role != "super_admin" && aktual.Role != "branch_manager"))
                throw new InvalidOperationException("Anda tidak memiliki hak akses master data.");
            if (aktual.Role == "branch_manager" && !aktual.BranchId.HasValue)
                throw new InvalidOperationException("Akun belum memiliki cabang yang valid.");
            return konteks;
        }

        internal static void ValidasiCabang(MySqlConnection koneksi, MySqlTransaction transaksi,
            KonteksInventaris konteks, int cabangId)
        {
            InventoryRepository repository = new InventoryRepository();
            if (cabangId <= 0 || (konteks.Pengguna.Role == "branch_manager" &&
                konteks.Pengguna.BranchId != cabangId))
                throw new InvalidOperationException("Anda hanya dapat mengakses cabang yang diizinkan.");
            int? operasional = konteks.Pengguna.BranchId ?? repository.AmbilCabangPusat(koneksi, transaksi);
            if (!konteks.EnableMultiBranch && operasional != cabangId)
                throw new InvalidOperationException("Multi-cabang tidak aktif.");
            if (transaksi != null) repository.KunciCabang(koneksi, transaksi, cabangId);
            else if (!repository.CabangAda(koneksi, null, cabangId))
                throw new InvalidOperationException("Cabang tidak ditemukan.");
        }

        internal static bool UangValid(decimal nilai)
        {
            return nilai >= 0m && nilai <= 9999999999.99m && decimal.Round(nilai, 2) == nilai;
        }

        private bool TipeBisnisValid(string tipe)
        {
            return tipe == "retail" || tipe == "fnb" || tipe == "service";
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
