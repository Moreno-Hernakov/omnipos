using System;
using System.Collections.Generic;
using System.Configuration;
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
            if (!BolehKelolaMasterData(pengguna))
            {
                return HasilOperasi.Gagal("Anda tidak memiliki hak akses untuk mengelola kategori.");
            }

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
            if (!BolehKelolaMasterData(pengguna))
            {
                return HasilOperasi.Gagal("Anda tidak memiliki hak akses untuk menghapus kategori.");
            }

            if (id <= 0)
            {
                return HasilOperasi.Gagal("Pilih kategori yang ingin dihapus.");
            }

            try
            {
                kategoriRepository.Hapus(id);
                return HasilOperasi.Sukses("Kategori berhasil dihapus.");
            }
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
            if (!BolehKelolaMasterData(pengguna))
            {
                return HasilOperasi.Gagal("Anda tidak memiliki hak akses untuk mengelola produk.");
            }

            if (produk == null)
            {
                return HasilOperasi.Gagal("Data produk tidak valid.");
            }

            int targetBranchId = TentukanBranchValid(pengguna, produk.BranchId);
            if (targetBranchId <= 0)
            {
                return HasilOperasi.Gagal("Cabang produk wajib dipilih.");
            }

            string kode = produk.KodeItem == null ? "" : produk.KodeItem.Trim();
            string nama = produk.NamaProduk == null ? "" : produk.NamaProduk.Trim();
            string tipe = produk.Tipe == null ? "" : produk.Tipe.Trim();

            if (string.IsNullOrEmpty(kode))
            {
                return HasilOperasi.Gagal("Kode item wajib diisi.");
            }

            if (kode.Length > 50)
            {
                return HasilOperasi.Gagal("Kode item maksimal 50 karakter.");
            }

            if (string.IsNullOrEmpty(nama))
            {
                return HasilOperasi.Gagal("Nama produk wajib diisi.");
            }

            if (nama.Length > 150)
            {
                return HasilOperasi.Gagal("Nama produk maksimal 150 karakter.");
            }

            if (!TipeBisnisValid(tipe))
            {
                return HasilOperasi.Gagal("Tipe produk harus retail, fnb, atau service.");
            }

            if (produk.HargaJual < 0m)
            {
                return HasilOperasi.Gagal("Harga jual tidak boleh bernilai negatif.");
            }

            if (produk.HppManual < 0m)
            {
                return HasilOperasi.Gagal("HPP tidak boleh bernilai negatif.");
            }

            produk.BranchId = targetBranchId;
            produk.KodeItem = kode;
            produk.NamaProduk = nama;
            produk.Tipe = tipe;

            try
            {
                if (produkRepository.CekKodeItemAda(targetBranchId, kode, produk.Id))
                {
                    return HasilOperasi.Gagal("Kode item '" + kode + "' sudah digunakan di cabang ini.");
                }

                if (produk.Id == 0)
                {
                    if (tipe == "fnb" && enableRecipeBom)
                    {
                        produk.HppManual = 0m;
                    }

                    int idBaru = produkRepository.Tambah(produk);
                    return HasilOperasi.Sukses("Produk berhasil ditambahkan.", idBaru);
                }

                Produk dataLama = produkRepository.AmbilById(produk.Id);
                if (dataLama == null)
                {
                    return HasilOperasi.Gagal("Data produk tidak ditemukan.");
                }

                if (pengguna.Role == "branch_manager" && pengguna.BranchId.HasValue && dataLama.BranchId != pengguna.BranchId.Value)
                {
                    return HasilOperasi.Gagal("Anda tidak dapat mengubah produk milik cabang lain.");
                }

                // HPP menu F&B yang memakai BOM tidak ditimpa dari halaman Master Produk.
                if (tipe == "fnb" && enableRecipeBom)
                {
                    produk.HppManual = dataLama.HppManual;
                }

                produkRepository.Ubah(produk);
                return HasilOperasi.Sukses("Produk berhasil diperbarui.", produk.Id);
            }
            catch (MySqlException ex)
            {
                return GagalTeknis("Gagal menyimpan produk ke database.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                return GagalTeknis("Gagal menyimpan produk ke database.", ex);
            }
            catch (ArgumentException ex)
            {
                return GagalTeknis("Gagal menyimpan produk ke database.", ex);
            }
        }

        public HasilOperasi UbahStatusAktifProduk(User pengguna, int produkId, bool aktifBaru)
        {
            if (!BolehKelolaMasterData(pengguna))
            {
                return HasilOperasi.Gagal("Anda tidak memiliki hak akses untuk mengubah status produk.");
            }

            if (produkId <= 0)
            {
                return HasilOperasi.Gagal("Pilih produk terlebih dahulu.");
            }

            try
            {
                Produk dataLama = produkRepository.AmbilById(produkId);
                if (dataLama == null)
                {
                    return HasilOperasi.Gagal("Data produk tidak ditemukan.");
                }

                if (pengguna.Role == "branch_manager" && pengguna.BranchId.HasValue && dataLama.BranchId != pengguna.BranchId.Value)
                {
                    return HasilOperasi.Gagal("Anda tidak dapat mengubah produk milik cabang lain.");
                }

                produkRepository.UbahStatusAktif(produkId, aktifBaru);
                string statusTeks = aktifBaru ? "diaktifkan" : "dinonaktifkan";
                return HasilOperasi.Sukses("Produk berhasil " + statusTeks + ".", produkId);
            }
            catch (MySqlException ex)
            {
                return GagalTeknis("Gagal mengubah status produk.", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                return GagalTeknis("Gagal mengubah status produk.", ex);
            }
            catch (ArgumentException ex)
            {
                return GagalTeknis("Gagal mengubah status produk.", ex);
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
                throw new InvalidOperationException("Anda tidak memiliki hak akses ke modul master data.");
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
