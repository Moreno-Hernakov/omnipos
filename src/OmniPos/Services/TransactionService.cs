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
    public class TransactionService
    {
        private const string PesanGangguanDatabase = "Terjadi gangguan koneksi database. Silakan coba lagi.";
        private readonly TransaksiRepository transaksiRepository;
        private readonly PengaturanRepository pengaturanRepository;

        public TransactionService()
        {
            transaksiRepository = new TransaksiRepository();
            pengaturanRepository = new PengaturanRepository();
        }

        public List<ProdukKasir> AmbilProdukKatalog(
            User pengguna,
            PengaturanAplikasi pengaturan,
            int branchId,
            string kataKunci,
            int? categoryId,
            out string pesanError)
        {
            pesanError = string.Empty;

            if (pengguna == null)
            {
                pesanError = "Pengguna tidak memiliki hak akses kasir.";
                return new List<ProdukKasir>();
            }

            try
            {
                User penggunaLive;
                if (!ValidasiPenggunaLive(pengguna.Id, "kasir", out penggunaLive, out pesanError))
                {
                    return new List<ProdukKasir>();
                }

                int cabangEfektif;
                if (!SelesaikanCabangWajib(penggunaLive, branchId, out cabangEfektif, out pesanError))
                {
                    return new List<ProdukKasir>();
                }

                PengaturanAplikasi aturan = AmbilPengaturanFiturLive();

                return transaksiRepository.AmbilProdukAktif(
                    cabangEfektif,
                    aturan.EnableRetail,
                    aturan.EnableFnb,
                    aturan.EnableService,
                    kataKunci,
                    categoryId);
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilProdukKatalog", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilProdukKatalog", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilProdukKatalog", ex);
            }

            return new List<ProdukKasir>();
        }

        public List<KategoriOption> AmbilKategoriKatalog(PengaturanAplikasi pengaturan, out string pesanError)
        {
            pesanError = string.Empty;

            try
            {
                PengaturanAplikasi aturan = AmbilPengaturanFiturLive();

                return transaksiRepository.AmbilKategoriAktif(
                    aturan.EnableRetail,
                    aturan.EnableFnb,
                    aturan.EnableService);
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilKategoriKatalog", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilKategoriKatalog", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilKategoriKatalog", ex);
            }

            return new List<KategoriOption>();
        }

        public List<PelangganRingkas> AmbilPelangganAktif(User pengguna, int branchId, out string pesanError)
        {
            pesanError = string.Empty;

            if (pengguna == null)
            {
                pesanError = "Pengguna tidak memiliki hak akses pelanggan.";
                return new List<PelangganRingkas>();
            }

            try
            {
                User penggunaLive;
                if (!ValidasiPenggunaLive(pengguna.Id, "pelanggan", out penggunaLive, out pesanError))
                {
                    return new List<PelangganRingkas>();
                }

                int cabangEfektif;
                if (!SelesaikanCabangWajib(penggunaLive, branchId, out cabangEfektif, out pesanError))
                {
                    return new List<PelangganRingkas>();
                }

                return transaksiRepository.AmbilPelangganAktif(cabangEfektif);
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilPelangganAktif", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilPelangganAktif", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilPelangganAktif", ex);
            }

            return new List<PelangganRingkas>();
        }

        public List<Transaksi> AmbilDaftarTransaksi(
            User pengguna,
            int? branchId,
            string status,
            DateTime? tanggal,
            int halaman,
            out string pesanError)
        {
            pesanError = string.Empty;

            if (pengguna == null)
            {
                pesanError = "Pengguna tidak memiliki hak akses transaksi.";
                return new List<Transaksi>();
            }

            string statusAman = NormalisasiStatusFilter(status);

            try
            {
                User penggunaLive;
                if (!ValidasiPenggunaLive(pengguna.Id, "transaksi", out penggunaLive, out pesanError))
                {
                    return new List<Transaksi>();
                }

                int? cabangFilter = branchId;
                if (penggunaLive.Role != "super_admin")
                {
                    if (!penggunaLive.BranchId.HasValue || penggunaLive.BranchId.Value <= 0)
                    {
                        pesanError = "Akun pengguna belum terhubung ke cabang mana pun.";
                        return new List<Transaksi>();
                    }

                    cabangFilter = penggunaLive.BranchId.Value;
                }

                return transaksiRepository.AmbilDaftarTransaksi(cabangFilter, statusAman, tanggal, halaman);
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarTransaksi", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarTransaksi", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDaftarTransaksi", ex);
            }

            return new List<Transaksi>();
        }

        public Transaksi AmbilDetailTransaksi(User pengguna, int transactionId, out string pesanError)
        {
            pesanError = string.Empty;

            if (pengguna == null)
            {
                pesanError = "Pengguna tidak memiliki hak akses transaksi.";
                return null;
            }

            if (transactionId <= 0)
            {
                pesanError = "ID transaksi tidak valid.";
                return null;
            }

            try
            {
                User penggunaLive;
                if (!ValidasiPenggunaLive(pengguna.Id, "transaksi", out penggunaLive, out pesanError))
                {
                    return null;
                }

                Transaksi detail = transaksiRepository.AmbilDetailTransaksi(transactionId);

                if (detail == null)
                {
                    pesanError = "Data transaksi tidak ditemukan.";
                    return null;
                }

                if (penggunaLive.Role != "super_admin")
                {
                    if (!penggunaLive.BranchId.HasValue || detail.BranchId != penggunaLive.BranchId.Value)
                    {
                        pesanError = "Anda tidak memiliki akses ke transaksi cabang lain.";
                        return null;
                    }
                }

                return detail;
            }
            catch (MySqlException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDetailTransaksi", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDetailTransaksi", ex);
            }
            catch (ArgumentException ex)
            {
                pesanError = CatatDanBentukPesanDatabase("AmbilDetailTransaksi", ex);
            }

            return null;
        }

        public HasilTransaksi SimpanTransaksi(
            User pengguna,
            PengaturanAplikasi pengaturan,
            PermintaanTransaksi permintaan)
        {
            if (!PeranValid(pengguna))
            {
                return Gagal("Pengguna tidak memiliki hak akses transaksi kasir.");
            }

            if (permintaan == null)
            {
                return Gagal("Data transaksi tidak valid.");
            }

            int cabangEfektif;
            string pesanCabang;
            if (!SelesaikanCabangWajib(pengguna, permintaan.BranchId, out cabangEfektif, out pesanCabang))
            {
                return Gagal(pesanCabang);
            }

            if (permintaan.Items == null || permintaan.Items.Count == 0)
            {
                return Gagal("Keranjang belanja masih kosong.");
            }

            foreach (ItemKeranjang item in permintaan.Items)
            {
                if (item == null || item.ProductId <= 0)
                {
                    return Gagal("Terdapat item produk yang tidak valid di keranjang.");
                }

                if (item.Qty < 1m)
                {
                    return Gagal("Jumlah item minimal 1.");
                }

                if (item.Qty != Math.Round(item.Qty, 2, MidpointRounding.AwayFromZero))
                {
                    return Gagal("Jumlah item maksimal memiliki 2 angka di belakang koma.");
                }
            }

            if (permintaan.Diskon < 0m)
            {
                return Gagal("Diskon tidak boleh kurang dari 0.");
            }

            if (permintaan.PersenPajak < 0m || permintaan.PersenPajak > 100m)
            {
                return Gagal("Persentase pajak harus berada di antara 0 sampai 100.");
            }

            string labelBersih = permintaan.LabelMejaPelanggan == null
                ? ""
                : permintaan.LabelMejaPelanggan.Trim();

            if (labelBersih.Length > 100)
            {
                return Gagal("Label meja atau pelanggan maksimal 100 karakter.");
            }

            string tipeBayarBersih = "cash";
            if (!permintaan.IsHold)
            {
                if (!ValidasiTipeBayar(permintaan.TipeBayar, out tipeBayarBersih))
                {
                    return Gagal("Metode bayar harus tunai (cash), QRIS, atau transfer.");
                }

                if (permintaan.UangBayar < 0m)
                {
                    return Gagal("Uang bayar tidak boleh kurang dari 0.");
                }
            }

            PermintaanTransaksi permintaanAman = new PermintaanTransaksi();
            permintaanAman.BranchId = cabangEfektif;
            permintaanAman.CustomerId = permintaan.CustomerId;
            permintaanAman.LabelMejaPelanggan = labelBersih;
            permintaanAman.Diskon = permintaan.Diskon;
            permintaanAman.PersenPajak = permintaan.PersenPajak;
            permintaanAman.TipeBayar = tipeBayarBersih;
            permintaanAman.UangBayar = permintaan.UangBayar;
            permintaanAman.IsHold = permintaan.IsHold;
            permintaanAman.Items = permintaan.Items;

            PengaturanAplikasi aturan = pengaturan ?? new PengaturanAplikasi();

            try
            {
                Transaksi hasil = transaksiRepository.SimpanTransaksiBaru(
                    pengguna,
                    aturan,
                    permintaanAman,
                    DateTime.Now);

                string pesanSukses = permintaanAman.IsHold
                    ? "Tagihan berhasil disimpan (Hold)."
                    : "Transaksi berhasil disimpan.";

                return Berhasil(pesanSukses, hasil);
            }
            catch (InvalidOperationException ex)
            {
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("SimpanTransaksi", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("SimpanTransaksi", ex));
            }
            catch (ArgumentException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("SimpanTransaksi", ex));
            }
        }

        public HasilTransaksi LunasiHold(
            User pengguna,
            PengaturanAplikasi pengaturan,
            PermintaanPelunasanHold permintaan)
        {
            if (!PeranValid(pengguna))
            {
                return Gagal("Pengguna tidak memiliki hak akses pelunasan transaksi.");
            }

            if (permintaan == null || permintaan.TransactionId <= 0)
            {
                return Gagal("Nota yang akan dilunasi tidak valid.");
            }

            if (permintaan.Diskon < 0m)
            {
                return Gagal("Diskon tidak boleh kurang dari 0.");
            }

            if (permintaan.PersenPajak < 0m || permintaan.PersenPajak > 100m)
            {
                return Gagal("Persentase pajak harus berada di antara 0 sampai 100.");
            }

            string labelBersih = permintaan.LabelMejaPelanggan == null
                ? ""
                : permintaan.LabelMejaPelanggan.Trim();

            if (labelBersih.Length > 100)
            {
                return Gagal("Label meja atau pelanggan maksimal 100 karakter.");
            }

            string tipeBayarBersih;
            if (!ValidasiTipeBayar(permintaan.TipeBayar, out tipeBayarBersih))
            {
                return Gagal("Metode bayar harus tunai (cash), QRIS, atau transfer.");
            }

            if (permintaan.UangBayar < 0m)
            {
                return Gagal("Uang bayar tidak boleh kurang dari 0.");
            }

            PermintaanPelunasanHold permintaanAman = new PermintaanPelunasanHold();
            permintaanAman.TransactionId = permintaan.TransactionId;
            permintaanAman.CustomerId = permintaan.CustomerId;
            permintaanAman.LabelMejaPelanggan = labelBersih;
            permintaanAman.Diskon = permintaan.Diskon;
            permintaanAman.PersenPajak = permintaan.PersenPajak;
            permintaanAman.TipeBayar = tipeBayarBersih;
            permintaanAman.UangBayar = permintaan.UangBayar;

            PengaturanAplikasi aturan = pengaturan ?? new PengaturanAplikasi();

            try
            {
                Transaksi hasil = transaksiRepository.LunasiHold(pengguna, aturan, permintaanAman);
                return Berhasil("Tagihan hold berhasil dilunasi.", hasil);
            }
            catch (InvalidOperationException ex)
            {
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("LunasiHold", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("LunasiHold", ex));
            }
            catch (ArgumentException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("LunasiHold", ex));
            }
        }

        public HasilTransaksi VoidTransaksi(User pengguna, int transactionId)
        {
            if (!PeranValid(pengguna))
            {
                return Gagal("Pengguna tidak memiliki hak akses pembatalan nota.");
            }

            if (transactionId <= 0)
            {
                return Gagal("Nota yang akan dibatalkan tidak valid.");
            }

            try
            {
                Transaksi hasil = transaksiRepository.VoidTransaksi(pengguna, transactionId, DateTime.Now);
                return Berhasil("Transaksi berhasil dibatalkan (void) dan stok telah dikembalikan.", hasil);
            }
            catch (InvalidOperationException ex)
            {
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("VoidTransaksi", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("VoidTransaksi", ex));
            }
            catch (ArgumentException ex)
            {
                return Gagal(CatatDanBentukPesanDatabase("VoidTransaksi", ex));
            }
        }

        public decimal AmbilPersenPajakDefault()
        {
            try
            {
                Dictionary<string, string> data = pengaturanRepository.AmbilSemua();
                string nilai;

                if (data != null && data.TryGetValue("tax_percentage", out nilai))
                {
                    decimal persen;
                    if (decimal.TryParse(nilai, NumberStyles.Number, CultureInfo.InvariantCulture, out persen)
                        && persen >= 0m && persen <= 100m)
                    {
                        return persen;
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("TransactionService.AmbilPersenPajakDefault gagal: " + ex.Message);
            }
            catch (ConfigurationErrorsException ex)
            {
                Debug.WriteLine("TransactionService.AmbilPersenPajakDefault gagal: " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine("TransactionService.AmbilPersenPajakDefault gagal: " + ex.Message);
            }

            return 10m;
        }

        private bool ValidasiPenggunaLive(
            int userId,
            string namaAkses,
            out User penggunaLive,
            out string pesanError)
        {
            pesanError = string.Empty;
            penggunaLive = transaksiRepository.AmbilPenggunaLive(userId);

            if (penggunaLive == null || !penggunaLive.IsActive)
            {
                pesanError = "Akun pengguna tidak aktif atau tidak ditemukan. Silakan login ulang.";
                return false;
            }

            if (!PeranValid(penggunaLive))
            {
                pesanError = "Pengguna tidak memiliki hak akses " + namaAkses + ".";
                return false;
            }

            return true;
        }

        private PengaturanAplikasi AmbilPengaturanFiturLive()
        {
            Dictionary<string, string> data = pengaturanRepository.AmbilSemua();
            PengaturanAplikasi hasil = new PengaturanAplikasi();
            hasil.EnableRetail = AmbilFlagConfig(data, "enable_retail");
            hasil.EnableFnb = AmbilFlagConfig(data, "enable_fnb");
            hasil.EnableRecipeBom = AmbilFlagConfig(data, "enable_recipe_bom");
            hasil.EnableService = AmbilFlagConfig(data, "enable_service");
            hasil.EnableShift = AmbilFlagConfig(data, "enable_shift");
            return hasil;
        }

        private bool AmbilFlagConfig(Dictionary<string, string> data, string kunci)
        {
            string nilai;
            if (data != null && data.TryGetValue(kunci, out nilai))
            {
                return nilai == "1";
            }

            return true;
        }

        private bool PeranValid(User pengguna)
        {
            if (pengguna == null)
            {
                return false;
            }

            return pengguna.Role == "super_admin"
                || pengguna.Role == "branch_manager"
                || pengguna.Role == "cashier";
        }

        private bool SelesaikanCabangWajib(
            User pengguna,
            int branchIdDiminta,
            out int cabangEfektif,
            out string pesanError)
        {
            pesanError = string.Empty;

            if (pengguna.Role != "super_admin")
            {
                if (!pengguna.BranchId.HasValue || pengguna.BranchId.Value <= 0)
                {
                    cabangEfektif = 0;
                    pesanError = "Akun pengguna belum terhubung ke cabang mana pun.";
                    return false;
                }

                cabangEfektif = pengguna.BranchId.Value;
                return true;
            }

            if (branchIdDiminta > 0)
            {
                cabangEfektif = branchIdDiminta;
                return true;
            }

            if (pengguna.BranchId.HasValue && pengguna.BranchId.Value > 0)
            {
                cabangEfektif = pengguna.BranchId.Value;
                return true;
            }

            cabangEfektif = 0;
            pesanError = "Pilih cabang terlebih dahulu.";
            return false;
        }

        private bool ValidasiTipeBayar(string input, out string tipeBayar)
        {
            tipeBayar = input == null ? "" : input.Trim().ToLowerInvariant();
            return tipeBayar == "cash" || tipeBayar == "qris" || tipeBayar == "transfer";
        }

        private string NormalisasiStatusFilter(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return "all";
            }

            string bersih = status.Trim().ToLowerInvariant();

            if (bersih == "paid" || bersih == "hold" || bersih == "void" || bersih == "all")
            {
                return bersih;
            }

            return "all";
        }

        private HasilTransaksi Berhasil(string pesan, Transaksi dataTransaksi)
        {
            HasilTransaksi hasil = new HasilTransaksi();
            hasil.Berhasil = true;
            hasil.Pesan = pesan;
            hasil.DataTransaksi = dataTransaksi;
            hasil.NomorAntreanServis = dataTransaksi != null ? dataTransaksi.NomorAntreanServis : "";
            return hasil;
        }

        private HasilTransaksi Gagal(string pesan)
        {
            HasilTransaksi hasil = new HasilTransaksi();
            hasil.Berhasil = false;
            hasil.Pesan = pesan;
            hasil.DataTransaksi = null;
            hasil.NomorAntreanServis = "";
            return hasil;
        }

        private string CatatDanBentukPesanDatabase(string operasi, Exception ex)
        {
            Debug.WriteLine("TransactionService." + operasi + " gagal: " + ex.Message);
            return PesanGangguanDatabase;
        }
    }
}
