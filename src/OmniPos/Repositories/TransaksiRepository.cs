using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class TransaksiRepository
    {
        private class ItemDiproses
        {
            public ProdukKasir Produk { get; set; }
            public decimal Qty { get; set; }
            public decimal HppSatuan { get; set; }
            public decimal Subtotal { get; set; }
            public List<ResepItem> Resep { get; set; }
        }

        private class ResepItem
        {
            public int RawMaterialId { get; set; }
            public string NamaBahan { get; set; }
            public decimal Takaran { get; set; }
            public decimal HargaBeliSatuan { get; set; }
        }

        private class MutasiKeluar
        {
            public string TipeItem { get; set; }
            public int ItemId { get; set; }
            public decimal Qty { get; set; }
        }

        private class InfoHeaderHold
        {
            public int Id { get; set; }
            public string NomorNota { get; set; }
            public int BranchId { get; set; }
            public int UserId { get; set; }
            public DateTime Waktu { get; set; }
            public decimal Subtotal { get; set; }
            public string Status { get; set; }
        }

        private class InfoHeaderVoid
        {
            public int Id { get; set; }
            public string NomorNota { get; set; }
            public int BranchId { get; set; }
            public int UserId { get; set; }
            public int? CustomerId { get; set; }
            public int? ShiftId { get; set; }
            public DateTime Waktu { get; set; }
            public decimal Subtotal { get; set; }
            public decimal Diskon { get; set; }
            public decimal Pajak { get; set; }
            public decimal TotalAkhir { get; set; }
            public decimal UangBayar { get; set; }
            public decimal Kembalian { get; set; }
            public string TipeBayar { get; set; }
            public string Status { get; set; }
            public string LabelMejaPelanggan { get; set; }
        }

        public User AmbilPenggunaLive(int userId)
        {
            if (userId <= 0)
            {
                return null;
            }

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                return AmbilPenggunaLive(koneksi, null, userId);
            }
        }

        public List<ProdukKasir> AmbilProdukAktif(
            int branchId,
            bool enableRetail,
            bool enableFnb,
            bool enableService,
            string kataKunci,
            int? categoryId)
        {
            List<ProdukKasir> hasil = new List<ProdukKasir>();
            string klausaTipe = BangunKlausaTipe(enableRetail, enableFnb, enableService);

            if (string.IsNullOrEmpty(klausaTipe))
            {
                return hasil;
            }

            StringBuilder sql = new StringBuilder();
            sql.Append(
                "SELECT p.id, p.branch_id, p.category_id, c.nama_kategori, p.kode_item, " +
                "p.nama_produk, p.tipe, p.harga_jual, p.hpp_manual, p.stok, p.is_active " +
                "FROM products p " +
                "LEFT JOIN categories c ON c.id = p.category_id " +
                "WHERE p.branch_id = @branchId AND p.is_active = 1 " +
                "AND p.tipe IN (" + klausaTipe + ") ");

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                sql.Append("AND p.category_id = @categoryId ");
            }

            bool adaKataKunci = !string.IsNullOrWhiteSpace(kataKunci);
            if (adaKataKunci)
            {
                sql.Append("AND (p.kode_item LIKE @kataKunci OR p.nama_produk LIKE @kataKunci) ");
            }

            sql.Append("ORDER BY p.nama_produk ASC");

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(sql.ToString(), koneksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);

                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    perintah.Parameters.AddWithValue("@categoryId", categoryId.Value);
                }

                if (adaKataKunci)
                {
                    perintah.Parameters.AddWithValue("@kataKunci", "%" + kataKunci.Trim() + "%");
                }

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    int idxCategory = pembaca.GetOrdinal("category_id");
                    int idxNamaKategori = pembaca.GetOrdinal("nama_kategori");

                    while (pembaca.Read())
                    {
                        ProdukKasir produk = new ProdukKasir();
                        produk.Id = pembaca.GetInt32("id");
                        produk.BranchId = pembaca.GetInt32("branch_id");
                        produk.CategoryId = pembaca.IsDBNull(idxCategory) ? (int?)null : pembaca.GetInt32(idxCategory);
                        produk.NamaKategori = pembaca.IsDBNull(idxNamaKategori) ? "" : pembaca.GetString(idxNamaKategori);
                        produk.KodeItem = pembaca.GetString("kode_item");
                        produk.NamaProduk = pembaca.GetString("nama_produk");
                        produk.Tipe = pembaca.GetString("tipe");
                        produk.HargaJual = pembaca.GetDecimal("harga_jual");
                        produk.HppManual = pembaca.GetDecimal("hpp_manual");
                        produk.Stok = pembaca.GetDecimal("stok");
                        produk.IsActive = pembaca.GetBoolean("is_active");
                        hasil.Add(produk);
                    }
                }
            }

            return hasil;
        }

        public List<KategoriOption> AmbilKategoriAktif(bool enableRetail, bool enableFnb, bool enableService)
        {
            List<KategoriOption> hasil = new List<KategoriOption>();
            string klausaTipe = BangunKlausaTipe(enableRetail, enableFnb, enableService);

            if (string.IsNullOrEmpty(klausaTipe))
            {
                return hasil;
            }

            string query =
                "SELECT id, nama_kategori, tipe_bisnis " +
                "FROM categories " +
                "WHERE tipe_bisnis IN (" + klausaTipe + ") " +
                "ORDER BY nama_kategori ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        KategoriOption kategori = new KategoriOption();
                        kategori.Id = pembaca.GetInt32("id");
                        kategori.NamaKategori = pembaca.GetString("nama_kategori");
                        kategori.TipeBisnis = pembaca.GetString("tipe_bisnis");
                        hasil.Add(kategori);
                    }
                }
            }

            return hasil;
        }

        public List<PelangganRingkas> AmbilPelangganAktif(int branchId)
        {
            List<PelangganRingkas> hasil = new List<PelangganRingkas>();
            const string query =
                "SELECT id, nama, no_telp, poin " +
                "FROM customers " +
                "WHERE branch_id = @branchId AND is_active = 1 " +
                "ORDER BY nama ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    int idxTelp = pembaca.GetOrdinal("no_telp");

                    while (pembaca.Read())
                    {
                        PelangganRingkas pelanggan = new PelangganRingkas();
                        pelanggan.Id = pembaca.GetInt32("id");
                        pelanggan.Nama = pembaca.GetString("nama");
                        pelanggan.NoTelp = pembaca.IsDBNull(idxTelp) ? "" : pembaca.GetString(idxTelp);
                        pelanggan.Poin = pembaca.GetInt32("poin");
                        hasil.Add(pelanggan);
                    }
                }
            }

            return hasil;
        }

        public List<Transaksi> AmbilDaftarTransaksi(int? branchId, string status, DateTime? tanggal, int halaman)
        {
            List<Transaksi> hasil = new List<Transaksi>();
            StringBuilder sql = new StringBuilder();
            sql.Append(
                "SELECT t.id, t.nomor_nota, t.branch_id, b.nama_cabang, t.user_id, u.nama_lengkap, " +
                "t.customer_id, c.nama AS nama_pelanggan, t.shift_id, t.waktu, t.subtotal, t.diskon, " +
                "t.pajak, t.total_akhir, t.uang_bayar, t.kembalian, t.tipe_bayar, t.status, " +
                "t.label_meja_pelanggan, sj.nomor_antrean " +
                "FROM transactions t " +
                "INNER JOIN branches b ON b.id = t.branch_id " +
                "INNER JOIN users u ON u.id = t.user_id " +
                "LEFT JOIN customers c ON c.id = t.customer_id " +
                "LEFT JOIN service_jobs sj ON sj.transaction_id = t.id " +
                "WHERE 1 = 1 ");

            if (branchId.HasValue && branchId.Value > 0)
            {
                sql.Append("AND t.branch_id = @branchId ");
            }

            bool filterStatus = !string.IsNullOrWhiteSpace(status) && status != "all";
            if (filterStatus)
            {
                sql.Append("AND t.status = @status ");
            }

            if (tanggal.HasValue)
            {
                sql.Append("AND t.waktu >= @tanggalMulai AND t.waktu < @tanggalAkhir ");
            }

            sql.Append("ORDER BY t.waktu DESC, t.id DESC LIMIT 200 OFFSET @offset");

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(sql.ToString(), koneksi))
            {
                perintah.Parameters.AddWithValue("@offset", (Math.Max(1, halaman) - 1) * 200);
                if (branchId.HasValue && branchId.Value > 0)
                {
                    perintah.Parameters.AddWithValue("@branchId", branchId.Value);
                }

                if (filterStatus)
                {
                    perintah.Parameters.AddWithValue("@status", status);
                }

                if (tanggal.HasValue)
                {
                    DateTime awalHari = tanggal.Value.Date;
                    perintah.Parameters.AddWithValue("@tanggalMulai", awalHari);
                    perintah.Parameters.AddWithValue("@tanggalAkhir", awalHari.AddDays(1));
                }

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(BacaHeaderTransaksi(pembaca));
                    }
                }
            }

            return hasil;
        }

        public Transaksi AmbilDetailTransaksi(int transactionId)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                return AmbilDetailTransaksi(koneksi, null, transactionId);
            }
        }

        private Transaksi AmbilDetailTransaksi(MySqlConnection koneksi, MySqlTransaction transaksiDb, int transactionId)
        {
            const string queryHeader =
                "SELECT t.id, t.nomor_nota, t.branch_id, b.nama_cabang, t.user_id, u.nama_lengkap, " +
                "t.customer_id, c.nama AS nama_pelanggan, t.shift_id, t.waktu, t.subtotal, t.diskon, " +
                "t.pajak, t.total_akhir, t.uang_bayar, t.kembalian, t.tipe_bayar, t.status, " +
                "t.label_meja_pelanggan, sj.nomor_antrean " +
                "FROM transactions t " +
                "INNER JOIN branches b ON b.id = t.branch_id " +
                "INNER JOIN users u ON u.id = t.user_id " +
                "LEFT JOIN customers c ON c.id = t.customer_id " +
                "LEFT JOIN service_jobs sj ON sj.transaction_id = t.id " +
                "WHERE t.id = @id " +
                "LIMIT 1";

            const string queryDetail =
                "SELECT td.id, td.transaction_id, td.product_id, p.kode_item, p.nama_produk, " +
                "p.tipe, td.qty, td.harga_satuan, td.hpp_satuan, td.subtotal " +
                "FROM transaction_details td " +
                "INNER JOIN products p ON p.id = td.product_id " +
                "WHERE td.transaction_id = @transactionId " +
                "ORDER BY td.id ASC";

            Transaksi transaksi = null;

                using (MySqlCommand perintahHeader = new MySqlCommand(queryHeader, koneksi, transaksiDb))
                {
                    perintahHeader.Parameters.AddWithValue("@id", transactionId);

                    using (MySqlDataReader pembaca = perintahHeader.ExecuteReader())
                    {
                        if (pembaca.Read())
                        {
                            transaksi = BacaHeaderTransaksi(pembaca);
                        }
                    }
                }

                if (transaksi == null)
                {
                    return null;
                }

                using (MySqlCommand perintahDetail = new MySqlCommand(queryDetail, koneksi, transaksiDb))
                {
                    perintahDetail.Parameters.AddWithValue("@transactionId", transactionId);

                    using (MySqlDataReader pembaca = perintahDetail.ExecuteReader())
                    {
                        while (pembaca.Read())
                        {
                            TransaksiDetail detail = new TransaksiDetail();
                            detail.Id = pembaca.GetInt32("id");
                            detail.TransactionId = pembaca.GetInt32("transaction_id");
                            detail.ProductId = pembaca.GetInt32("product_id");
                            detail.KodeItem = pembaca.GetString("kode_item");
                            detail.NamaProduk = pembaca.GetString("nama_produk");
                            detail.Tipe = pembaca.GetString("tipe");
                            detail.Qty = pembaca.GetDecimal("qty");
                            detail.HargaSatuan = pembaca.GetDecimal("harga_satuan");
                            detail.HppSatuan = pembaca.GetDecimal("hpp_satuan");
                            detail.Subtotal = pembaca.GetDecimal("subtotal");
                            transaksi.Details.Add(detail);
                        }
                    }
                }

            return transaksi;
        }

        public Transaksi SimpanTransaksiBaru(
            User pengguna,
            PengaturanAplikasi pengaturan,
            PermintaanTransaksi permintaan,
            DateTime waktu)
        {
            int transactionId;
            Transaksi fallback = null;

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        User penggunaLive = ValidasiPenggunaLive(koneksi, transaksi, pengguna != null ? pengguna.Id : 0);

                        int cabangEfektif;
                        if (penggunaLive.Role != "super_admin")
                        {
                            if (!penggunaLive.BranchId.HasValue || penggunaLive.BranchId.Value <= 0)
                            {
                                throw new InvalidOperationException("Akun pengguna belum terhubung ke cabang mana pun.");
                            }

                            if (permintaan.BranchId > 0 && permintaan.BranchId != penggunaLive.BranchId.Value)
                            {
                                throw new InvalidOperationException("Akun Anda tidak memiliki akses ke cabang transaksi ini.");
                            }

                            cabangEfektif = penggunaLive.BranchId.Value;
                        }
                        else
                        {
                            cabangEfektif = permintaan.BranchId;
                            if (cabangEfektif <= 0)
                            {
                                throw new InvalidOperationException("Pilih cabang terlebih dahulu.");
                            }
                        }

                        PengaturanAplikasi aturanLive = AmbilPengaturanLive(koneksi, transaksi);
                        string namaCabang = KunciCabangShared(koneksi, transaksi, cabangEfektif);

                        int? shiftId = AmbilShiftAktifId(koneksi, transaksi, penggunaLive.Id, cabangEfektif);

                        if (aturanLive.EnableShift && !shiftId.HasValue)
                        {
                            throw new InvalidOperationException(
                                "Anda belum membuka shift kasir. Silakan buka shift terlebih dahulu di menu Shift Kasir.");
                        }


                        string namaPelanggan = "";
                        if (permintaan.CustomerId.HasValue)
                        {
                            namaPelanggan = ValidasiPelangganAktif(koneksi, transaksi, permintaan.CustomerId.Value, cabangEfektif);
                        }

                        List<ItemKeranjang> itemGabungan = GabungkanItemDuplikat(permintaan.Items);
                        List<ItemDiproses> daftarItemDiproses = new List<ItemDiproses>();
                        decimal subtotal = 0m;
                        bool adaItemServis = false;

                        foreach (ItemKeranjang item in itemGabungan)
                        {
                            if (item.Qty < 1m)
                            {
                                throw new InvalidOperationException("Jumlah item minimal 1.");
                            }

                            if (item.Qty != Math.Round(item.Qty, 2, MidpointRounding.AwayFromZero))
                            {
                                throw new InvalidOperationException("Jumlah item maksimal memiliki 2 angka di belakang koma.");
                            }

                            ProdukKasir produk = AmbilDanKunciProduk(koneksi, transaksi, item.ProductId);

                            if (produk == null)
                            {
                                throw new InvalidOperationException("Produk dengan ID " + item.ProductId + " tidak ditemukan.");
                            }

                            if (!produk.IsActive)
                            {
                                throw new InvalidOperationException("Produk '" + produk.NamaProduk + "' sedang tidak aktif.");
                            }

                            if (produk.BranchId != cabangEfektif)
                            {
                                throw new InvalidOperationException(
                                    "Produk '" + produk.NamaProduk + "' bukan milik cabang transaksi ini.");
                            }

                            ValidasiFiturProdukAktif(aturanLive, produk);

                            if (produk.Tipe == "retail" && item.Qty != decimal.Truncate(item.Qty))
                            {
                                throw new InvalidOperationException(
                                    "Jumlah produk retail '" + produk.NamaProduk + "' harus berupa bilangan bulat.");
                            }

                            List<ResepItem> resep = new List<ResepItem>();
                            decimal hppSatuan = produk.HppManual;

                            if (produk.Tipe == "fnb" && aturanLive.EnableRecipeBom)
                            {
                                resep = AmbilResepProduk(koneksi, transaksi, produk.Id);

                                if (resep.Count > 0)
                                {
                                    decimal totalModal = 0m;

                                    foreach (ResepItem bahan in resep)
                                    {
                                        totalModal += bahan.Takaran * bahan.HargaBeliSatuan;
                                    }

                                    hppSatuan = Math.Round(totalModal, 2, MidpointRounding.AwayFromZero);
                                }
                            }

                            decimal detailSubtotal = Math.Round(item.Qty * produk.HargaJual, 2, MidpointRounding.AwayFromZero);
                            subtotal += detailSubtotal;

                            if (produk.Tipe == "service")
                            {
                                adaItemServis = true;
                            }

                            ItemDiproses diproses = new ItemDiproses();
                            diproses.Produk = produk;
                            diproses.Qty = item.Qty;
                            diproses.HppSatuan = hppSatuan;
                            diproses.Subtotal = detailSubtotal;
                            diproses.Resep = resep;
                            daftarItemDiproses.Add(diproses);
                        }

                        decimal diskon = Math.Round(permintaan.Diskon, 2, MidpointRounding.AwayFromZero);

                        if (diskon < 0m || diskon > subtotal)
                        {
                            throw new InvalidOperationException("Diskon tidak boleh negatif atau melebihi subtotal.");
                        }

                        decimal dpp = subtotal - diskon;
                        decimal pajak = Math.Round(dpp * permintaan.PersenPajak / 100m, 2, MidpointRounding.AwayFromZero);
                        decimal totalAkhir = dpp + pajak;

                        string statusNota;
                        string tipeBayar;
                        decimal uangBayar;
                        decimal kembalian;

                        if (permintaan.IsHold)
                        {
                            statusNota = "hold";
                            tipeBayar = "cash";
                            uangBayar = 0m;
                            kembalian = 0m;
                        }
                        else
                        {
                            statusNota = "paid";
                            tipeBayar = permintaan.TipeBayar;

                            if (tipeBayar == "cash")
                            {
                                decimal uangBayarInput = Math.Round(permintaan.UangBayar, 2, MidpointRounding.AwayFromZero);

                                if (uangBayarInput < totalAkhir)
                                {
                                    throw new InvalidOperationException("Uang bayar kurang dari total tagihan.");
                                }

                                uangBayar = uangBayarInput;
                                kembalian = uangBayar - totalAkhir;
                            }
                            else
                            {
                                uangBayar = totalAkhir;
                                kembalian = 0m;
                            }
                        }

                        string nomorNota = BuatNomorNotaBaru(koneksi, transaksi, cabangEfektif, waktu);

                        transactionId = InsertHeaderTransaksi(
                            koneksi,
                            transaksi,
                            nomorNota,
                            cabangEfektif,
                            penggunaLive.Id,
                            permintaan.CustomerId,
                            shiftId,
                            waktu,
                            subtotal,
                            diskon,
                            pajak,
                            totalAkhir,
                            uangBayar,
                            kembalian,
                            tipeBayar,
                            statusNota,
                            permintaan.LabelMejaPelanggan);

                        foreach (ItemDiproses item in daftarItemDiproses)
                        {
                            InsertDetailTransaksi(koneksi, transaksi, transactionId, item);
                            PotongStokItem(
                                koneksi,
                                transaksi,
                                cabangEfektif,
                                penggunaLive.Id,
                                transactionId,
                                nomorNota,
                                waktu,
                                aturanLive.EnableRecipeBom,
                                item);
                        }

                        string nomorAntreanServis = "";
                        if (aturanLive.EnableService && adaItemServis)
                        {
                            nomorAntreanServis = BuatNomorAntreanServis(koneksi, transaksi, cabangEfektif, waktu);
                            InsertServiceJob(koneksi, transaksi, transactionId, cabangEfektif, nomorAntreanServis, waktu);
                        }

                        fallback = BangunTransaksiFallback(
                            transactionId,
                            nomorNota,
                            cabangEfektif,
                            namaCabang,
                            penggunaLive.Id,
                            penggunaLive.NamaLengkap,
                            permintaan.CustomerId,
                            namaPelanggan,
                            shiftId,
                            waktu,
                            subtotal,
                            diskon,
                            pajak,
                            totalAkhir,
                            uangBayar,
                            kembalian,
                            tipeBayar,
                            statusNota,
                            permintaan.LabelMejaPelanggan,
                            nomorAntreanServis,
                            daftarItemDiproses);
                        transaksi.Commit();
                    }
                    catch
                    {
                        CobaRollback(transaksi);
                        throw;
                    }
                }
            }

            try
            {
                Transaksi lengkap = AmbilDetailTransaksi(transactionId);
                if (lengkap != null)
                {
                    return lengkap;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Post-commit AmbilDetailTransaksi gagal: " + ex.Message);
            }

            return fallback;
        }

        public Transaksi LunasiHold(
            User pengguna,
            PengaturanAplikasi pengaturan,
            PermintaanPelunasanHold permintaan)
        {
            Transaksi fallback = null;

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        User penggunaLive = ValidasiPenggunaLive(koneksi, transaksi, pengguna != null ? pengguna.Id : 0);
                        PengaturanAplikasi aturanLive = AmbilPengaturanLive(koneksi, transaksi);

                        int branchId = AmbilCabangNota(koneksi, transaksi, permintaan.TransactionId);
                        KunciCabangShared(koneksi, transaksi, branchId);
                        int? shiftId = AmbilShiftAktifId(koneksi, transaksi, penggunaLive.Id, branchId);
                        InfoHeaderHold header = AmbilDanKunciHeaderHold(koneksi, transaksi, permintaan.TransactionId);

                        if (header == null)
                        {
                            throw new InvalidOperationException("Nota tidak ditemukan.");
                        }

                        if (header.Status != "hold")
                        {
                            throw new InvalidOperationException("Nota ini bukan berstatus hold sehingga tidak bisa dilunasi.");
                        }

                        if (penggunaLive.Role != "super_admin")
                        {
                            if (!penggunaLive.BranchId.HasValue || header.BranchId != penggunaLive.BranchId.Value)
                            {
                                throw new InvalidOperationException("Anda tidak memiliki akses melunasi nota cabang lain.");
                            }
                        }


                        if (aturanLive.EnableShift && !shiftId.HasValue)
                        {
                            throw new InvalidOperationException(
                                "Anda belum membuka shift kasir. Silakan buka shift terlebih dahulu di menu Shift Kasir.");
                        }

                        string namaCabang = KunciCabangShared(koneksi, transaksi, header.BranchId);
                        fallback = AmbilDetailTransaksi(koneksi, transaksi, header.Id);

                        string namaPelanggan = "";
                        if (permintaan.CustomerId.HasValue)
                        {
                            namaPelanggan = ValidasiPelangganAktif(koneksi, transaksi, permintaan.CustomerId.Value, header.BranchId);
                        }

                        decimal diskon = Math.Round(permintaan.Diskon, 2, MidpointRounding.AwayFromZero);

                        if (diskon < 0m || diskon > header.Subtotal)
                        {
                            throw new InvalidOperationException("Diskon tidak boleh negatif atau melebihi subtotal.");
                        }

                        decimal dpp = header.Subtotal - diskon;
                        decimal pajak = Math.Round(dpp * permintaan.PersenPajak / 100m, 2, MidpointRounding.AwayFromZero);
                        decimal totalAkhir = dpp + pajak;

                        decimal uangBayar;
                        decimal kembalian;

                        if (permintaan.TipeBayar == "cash")
                        {
                            decimal uangBayarInput = Math.Round(permintaan.UangBayar, 2, MidpointRounding.AwayFromZero);

                            if (uangBayarInput < totalAkhir)
                            {
                                throw new InvalidOperationException("Uang bayar kurang dari total tagihan.");
                            }

                            uangBayar = uangBayarInput;
                            kembalian = uangBayar - totalAkhir;
                        }
                        else
                        {
                            uangBayar = totalAkhir;
                            kembalian = 0m;
                        }

                        const string queryUpdate =
                            "UPDATE transactions " +
                            "SET status = 'paid', shift_id = @shiftId, customer_id = @customerId, " +
                            "label_meja_pelanggan = @label, diskon = @diskon, pajak = @pajak, " +
                            "total_akhir = @totalAkhir, tipe_bayar = @tipeBayar, " +
                            "uang_bayar = @uangBayar, kembalian = @kembalian " +
                            "WHERE id = @id AND status = 'hold'";

                        using (MySqlCommand perintah = new MySqlCommand(queryUpdate, koneksi, transaksi))
                        {
                            perintah.Parameters.AddWithValue("@shiftId", shiftId.HasValue ? (object)shiftId.Value : DBNull.Value);
                            perintah.Parameters.AddWithValue("@customerId", permintaan.CustomerId.HasValue ? (object)permintaan.CustomerId.Value : DBNull.Value);
                            perintah.Parameters.AddWithValue("@label", NormalizeNullableText(permintaan.LabelMejaPelanggan));
                            perintah.Parameters.AddWithValue("@diskon", diskon);
                            perintah.Parameters.AddWithValue("@pajak", pajak);
                            perintah.Parameters.AddWithValue("@totalAkhir", totalAkhir);
                            perintah.Parameters.AddWithValue("@tipeBayar", permintaan.TipeBayar);
                            perintah.Parameters.AddWithValue("@uangBayar", uangBayar);
                            perintah.Parameters.AddWithValue("@kembalian", kembalian);
                            perintah.Parameters.AddWithValue("@id", permintaan.TransactionId);
                            perintah.ExecuteNonQuery();
                        }

                        fallback.CustomerId = permintaan.CustomerId;
                        fallback.NamaPelanggan = namaPelanggan;
                        fallback.ShiftId = shiftId;
                        fallback.Diskon = diskon;
                        fallback.Pajak = pajak;
                        fallback.TotalAkhir = totalAkhir;
                        fallback.UangBayar = uangBayar;
                        fallback.Kembalian = kembalian;
                        fallback.TipeBayar = permintaan.TipeBayar;
                        fallback.LabelMejaPelanggan = permintaan.LabelMejaPelanggan;
                        fallback.Status = "paid";
                        transaksi.Commit();
                    }
                    catch
                    {
                        CobaRollback(transaksi);
                        throw;
                    }
                }
            }

            try
            {
                Transaksi lengkap = AmbilDetailTransaksi(permintaan.TransactionId);
                if (lengkap != null)
                {
                    return lengkap;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Post-commit AmbilDetailTransaksi gagal: " + ex.Message);
            }

            return fallback;
        }

        public Transaksi VoidTransaksi(User pengguna, int transactionId, DateTime waktu)
        {
            Transaksi fallback = null;

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();

                using (MySqlTransaction transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    try
                    {
                        User penggunaLive = ValidasiPenggunaLive(koneksi, transaksi, pengguna != null ? pengguna.Id : 0);

                        int branchId = AmbilCabangNota(koneksi, transaksi, transactionId);
                        KunciCabangShared(koneksi, transaksi, branchId);
                        // Shift sebelum header, sama seperti checkout dan pelunasan.
                        using (MySqlCommand shift = new MySqlCommand("SELECT shift_id FROM transactions WHERE id=@id", koneksi, transaksi))
                        {
                            shift.Parameters.AddWithValue("@id", transactionId);
                            object id = shift.ExecuteScalar();
                            if (id != null && id != DBNull.Value)
                                AmbilStatusShiftTerkunci(koneksi, transaksi, Convert.ToInt32(id));
                        }
                        InfoHeaderVoid header = AmbilDanKunciHeaderVoid(koneksi, transaksi, transactionId);

                        if (header == null)
                        {
                            throw new InvalidOperationException("Nota tidak ditemukan.");
                        }

                        if (header.Status == "void")
                        {
                            throw new InvalidOperationException("Transaksi ini sudah berstatus void.");
                        }

                        if (penggunaLive.Role != "super_admin")
                        {
                            if (!penggunaLive.BranchId.HasValue || header.BranchId != penggunaLive.BranchId.Value)
                            {
                                throw new InvalidOperationException(
                                    "Anda tidak memiliki akses untuk membatalkan transaksi cabang lain.");
                            }
                        }

                        if (header.Status == "paid" && penggunaLive.Role == "cashier")
                        {
                            throw new InvalidOperationException(
                                "Kasir tidak memiliki izin untuk membatalkan (void) nota yang sudah lunas. Hubungi Branch Manager atau Super Admin.");
                        }

                        if (header.Status == "paid" && header.ShiftId.HasValue)
                        {
                            string statusShift = AmbilStatusShiftTerkunci(koneksi, transaksi, header.ShiftId.Value);
                            if (statusShift == "closed")
                            {
                                throw new InvalidOperationException(
                                    "Transaksi lunas pada shift yang sudah ditutup tidak dapat dibatalkan (void) karena snapshot rekonsiliasi shift sudah final.");
                            }
                        }

                        string namaCabang = KunciCabangShared(koneksi, transaksi, header.BranchId);
                        fallback = AmbilDetailTransaksi(koneksi, transaksi, header.Id);

                        List<MutasiKeluar> mutasiAsli = AmbilMutasiPenjualan(koneksi, transaksi, transactionId);
                        mutasiAsli.Sort(delegate (MutasiKeluar kiri, MutasiKeluar kanan)
                        {
                            if (kiri.TipeItem != kanan.TipeItem)
                            {
                                return kiri.TipeItem == "product" ? -1 : 1;
                            }

                            return kiri.ItemId.CompareTo(kanan.ItemId);
                        });

                        foreach (MutasiKeluar mutasi in mutasiAsli)
                        {
                            KembalikanStokVoid(
                                koneksi,
                                transaksi,
                                header.BranchId,
                                penggunaLive.Id,
                                transactionId,
                                header.NomorNota,
                                waktu,
                                mutasi);
                        }

                        const string queryUpdate = "UPDATE transactions SET status = 'void' WHERE id = @id";

                        using (MySqlCommand perintah = new MySqlCommand(queryUpdate, koneksi, transaksi))
                        {
                            perintah.Parameters.AddWithValue("@id", transactionId);
                            perintah.ExecuteNonQuery();
                        }

                        const string queryBatalServis =
                            "UPDATE service_jobs SET status = 'batal' " +
                            "WHERE transaction_id = @transactionId AND status NOT IN ('diambil', 'batal')";

                        using (MySqlCommand perintahServis = new MySqlCommand(queryBatalServis, koneksi, transaksi))
                        {
                            perintahServis.Parameters.AddWithValue("@transactionId", transactionId);
                            perintahServis.ExecuteNonQuery();
                        }

                        fallback.Status = "void";
                        transaksi.Commit();
                    }
                    catch
                    {
                        CobaRollback(transaksi);
                        throw;
                    }
                }
            }

            try
            {
                Transaksi lengkap = AmbilDetailTransaksi(transactionId);
                if (lengkap != null)
                {
                    return lengkap;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Post-commit AmbilDetailTransaksi gagal: " + ex.Message);
            }

            return fallback;
        }

        private string BangunKlausaTipe(bool enableRetail, bool enableFnb, bool enableService)
        {
            List<string> daftarTipe = new List<string>();

            if (enableRetail)
            {
                daftarTipe.Add("'retail'");
            }

            if (enableFnb)
            {
                daftarTipe.Add("'fnb'");
            }

            if (enableService)
            {
                daftarTipe.Add("'service'");
            }

            return string.Join(", ", daftarTipe.ToArray());
        }

        private Transaksi BacaHeaderTransaksi(MySqlDataReader pembaca)
        {
            Transaksi t = new Transaksi();
            t.Id = pembaca.GetInt32("id");
            t.NomorNota = pembaca.GetString("nomor_nota");
            t.BranchId = pembaca.GetInt32("branch_id");
            t.NamaCabang = pembaca.GetString("nama_cabang");
            t.UserId = pembaca.GetInt32("user_id");
            t.NamaKasir = pembaca.GetString("nama_lengkap");

            int idxCustomer = pembaca.GetOrdinal("customer_id");
            t.CustomerId = pembaca.IsDBNull(idxCustomer) ? (int?)null : pembaca.GetInt32(idxCustomer);

            int idxNamaPelanggan = pembaca.GetOrdinal("nama_pelanggan");
            t.NamaPelanggan = pembaca.IsDBNull(idxNamaPelanggan) ? "" : pembaca.GetString(idxNamaPelanggan);

            int idxShift = pembaca.GetOrdinal("shift_id");
            t.ShiftId = pembaca.IsDBNull(idxShift) ? (int?)null : pembaca.GetInt32(idxShift);

            t.Waktu = pembaca.GetDateTime("waktu");
            t.Subtotal = pembaca.GetDecimal("subtotal");
            t.Diskon = pembaca.GetDecimal("diskon");
            t.Pajak = pembaca.GetDecimal("pajak");
            t.TotalAkhir = pembaca.GetDecimal("total_akhir");
            t.UangBayar = pembaca.GetDecimal("uang_bayar");
            t.Kembalian = pembaca.GetDecimal("kembalian");
            t.TipeBayar = pembaca.GetString("tipe_bayar");
            t.Status = pembaca.GetString("status");

            int idxLabel = pembaca.GetOrdinal("label_meja_pelanggan");
            t.LabelMejaPelanggan = pembaca.IsDBNull(idxLabel) ? "" : pembaca.GetString(idxLabel);

            int idxAntrean = pembaca.GetOrdinal("nomor_antrean");
            t.NomorAntreanServis = pembaca.IsDBNull(idxAntrean) ? "" : pembaca.GetString(idxAntrean);

            return t;
        }

        private User AmbilPenggunaLive(MySqlConnection koneksi, MySqlTransaction transaksi, int userId)
        {
            const string query =
                "SELECT id, branch_id, nama_lengkap, role, is_active " +
                "FROM users WHERE id = @userId LIMIT 1";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@userId", userId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    User pengguna = new User();
                    pengguna.Id = pembaca.GetInt32("id");
                    int idxBranch = pembaca.GetOrdinal("branch_id");
                    pengguna.BranchId = pembaca.IsDBNull(idxBranch) ? (int?)null : pembaca.GetInt32(idxBranch);
                    pengguna.NamaLengkap = pembaca.GetString("nama_lengkap");
                    pengguna.Role = pembaca.GetString("role");
                    pengguna.IsActive = pembaca.GetBoolean("is_active");
                    return pengguna;
                }
            }
        }

        private User ValidasiPenggunaLive(MySqlConnection koneksi, MySqlTransaction transaksi, int userId)
        {
            User live = AmbilPenggunaLive(koneksi, transaksi, userId);

            if (live == null || !live.IsActive)
            {
                throw new InvalidOperationException("Akun pengguna tidak aktif atau tidak ditemukan. Silakan login ulang.");
            }

            if (live.Role != "super_admin" && live.Role != "branch_manager" && live.Role != "cashier")
            {
                throw new InvalidOperationException("Pengguna tidak memiliki hak akses transaksi kasir.");
            }

            return live;
        }

        private PengaturanAplikasi AmbilPengaturanLive(MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            const string query =
                "SELECT setting_key, setting_value FROM app_config " +
                "WHERE setting_key IN ('enable_retail', 'enable_fnb', 'enable_recipe_bom', 'enable_service', 'enable_shift')";

            Dictionary<string, string> nilai = new Dictionary<string, string>();

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            using (MySqlDataReader pembaca = perintah.ExecuteReader())
            {
                while (pembaca.Read())
                {
                    string kunci = pembaca.GetString("setting_key");
                    int idxVal = pembaca.GetOrdinal("setting_value");
                    nilai[kunci] = pembaca.IsDBNull(idxVal) ? "" : pembaca.GetString(idxVal);
                }
            }

            PengaturanAplikasi aturan = new PengaturanAplikasi();
            aturan.EnableRetail = BacaFlagConfig(nilai, "enable_retail");
            aturan.EnableFnb = BacaFlagConfig(nilai, "enable_fnb");
            aturan.EnableRecipeBom = BacaFlagConfig(nilai, "enable_recipe_bom");
            aturan.EnableService = BacaFlagConfig(nilai, "enable_service");
            aturan.EnableShift = BacaFlagConfig(nilai, "enable_shift");
            return aturan;
        }

        private bool BacaFlagConfig(Dictionary<string, string> nilai, string kunci)
        {
            string isi;
            if (nilai.TryGetValue(kunci, out isi))
            {
                return isi == "1";
            }

            return true;
        }

        private void ValidasiFiturProdukAktif(PengaturanAplikasi aturan, ProdukKasir produk)
        {
            if (produk.Tipe == "retail" && !aturan.EnableRetail)
            {
                throw new InvalidOperationException(
                    "Fitur Retail sedang dinonaktifkan sehingga produk '" + produk.NamaProduk + "' tidak dapat dijual.");
            }

            if (produk.Tipe == "fnb" && !aturan.EnableFnb)
            {
                throw new InvalidOperationException(
                    "Fitur F&B sedang dinonaktifkan sehingga produk '" + produk.NamaProduk + "' tidak dapat dijual.");
            }

            if (produk.Tipe == "service" && !aturan.EnableService)
            {
                throw new InvalidOperationException(
                    "Fitur Jasa/Servis sedang dinonaktifkan sehingga layanan '" + produk.NamaProduk + "' tidak dapat dijual.");
            }
        }

        private int AmbilCabangNota(MySqlConnection koneksi, MySqlTransaction transaksi, int transactionId)
        {
            using (MySqlCommand perintah = new MySqlCommand("SELECT branch_id FROM transactions WHERE id=@id", koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", transactionId);
                object id = perintah.ExecuteScalar();
                if (id == null || id == DBNull.Value)
                    throw new InvalidOperationException("Nota tidak ditemukan.");
                return Convert.ToInt32(id);
            }
        }

        private string KunciCabangShared(MySqlConnection koneksi, MySqlTransaction transaksi, int branchId)
        {
            const string query = "SELECT nama_cabang FROM branches WHERE id = @branchId LIMIT 1 FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);
                object hasil = perintah.ExecuteScalar();

                if (hasil == null || hasil == DBNull.Value)
                {
                    throw new InvalidOperationException("Cabang transaksi tidak ditemukan.");
                }

                return hasil.ToString();
            }
        }

        private string AmbilStatusShiftTerkunci(MySqlConnection koneksi, MySqlTransaction transaksi, int shiftId)
        {
            const string query = "SELECT status FROM shifts WHERE id = @shiftId LIMIT 1 FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@shiftId", shiftId);
                object hasil = perintah.ExecuteScalar();
                return hasil == null || hasil == DBNull.Value ? "" : hasil.ToString();
            }
        }

        private int? AmbilShiftAktifId(MySqlConnection koneksi, MySqlTransaction transaksi, int userId, int branchId)
        {
            const string query =
                "SELECT id FROM shifts " +
                "WHERE user_id = @userId AND branch_id = @branchId AND status = 'open' " +
                "ORDER BY waktu_buka DESC LIMIT 1 FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@userId", userId);
                perintah.Parameters.AddWithValue("@branchId", branchId);
                object hasil = perintah.ExecuteScalar();

                if (hasil == null || hasil == DBNull.Value)
                {
                    return null;
                }

                return Convert.ToInt32(hasil);
            }
        }

        private string ValidasiPelangganAktif(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int customerId,
            int branchId)
        {
            const string query =
                "SELECT nama FROM customers " +
                "WHERE id = @customerId AND branch_id = @branchId AND is_active = 1 LIMIT 1";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@customerId", customerId);
                perintah.Parameters.AddWithValue("@branchId", branchId);
                object hasil = perintah.ExecuteScalar();

                if (hasil == null || hasil == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "Pelanggan yang dipilih tidak ditemukan atau tidak aktif di cabang ini.");
                }

                return hasil.ToString();
            }
        }

        private List<ItemKeranjang> GabungkanItemDuplikat(List<ItemKeranjang> items)
        {
            List<ItemKeranjang> hasil = new List<ItemKeranjang>();
            Dictionary<int, ItemKeranjang> indeks = new Dictionary<int, ItemKeranjang>();

            foreach (ItemKeranjang item in items)
            {
                ItemKeranjang ada;
                if (indeks.TryGetValue(item.ProductId, out ada))
                {
                    ada.Qty += item.Qty;
                }
                else
                {
                    ItemKeranjang salinan = new ItemKeranjang();
                    salinan.ProductId = item.ProductId;
                    salinan.KodeItem = item.KodeItem;
                    salinan.NamaProduk = item.NamaProduk;
                    salinan.Tipe = item.Tipe;
                    salinan.Qty = item.Qty;
                    salinan.HargaSatuan = item.HargaSatuan;
                    salinan.Subtotal = item.Subtotal;
                    indeks[item.ProductId] = salinan;
                    hasil.Add(salinan);
                }
            }

            hasil.Sort(delegate (ItemKeranjang kiri, ItemKeranjang kanan)
            {
                return kiri.ProductId.CompareTo(kanan.ProductId);
            });

            return hasil;
        }

        private Transaksi BangunTransaksiFallback(
            int id,
            string nomorNota,
            int branchId,
            string namaCabang,
            int userId,
            string namaKasir,
            int? customerId,
            string namaPelanggan,
            int? shiftId,
            DateTime waktu,
            decimal subtotal,
            decimal diskon,
            decimal pajak,
            decimal totalAkhir,
            decimal uangBayar,
            decimal kembalian,
            string tipeBayar,
            string status,
            string labelMejaPelanggan,
            string nomorAntreanServis,
            List<ItemDiproses> daftarItem)
        {
            Transaksi hasil = new Transaksi();
            hasil.Id = id;
            hasil.NomorNota = nomorNota ?? "";
            hasil.BranchId = branchId;
            hasil.NamaCabang = namaCabang ?? "";
            hasil.UserId = userId;
            hasil.NamaKasir = namaKasir ?? "";
            hasil.CustomerId = customerId;
            hasil.NamaPelanggan = namaPelanggan ?? "";
            hasil.ShiftId = shiftId;
            hasil.Waktu = waktu;
            hasil.Subtotal = subtotal;
            hasil.Diskon = diskon;
            hasil.Pajak = pajak;
            hasil.TotalAkhir = totalAkhir;
            hasil.UangBayar = uangBayar;
            hasil.Kembalian = kembalian;
            hasil.TipeBayar = tipeBayar ?? "cash";
            hasil.Status = status ?? "";
            hasil.LabelMejaPelanggan = string.IsNullOrWhiteSpace(labelMejaPelanggan) ? "" : labelMejaPelanggan.Trim();
            hasil.NomorAntreanServis = nomorAntreanServis ?? "";

            if (daftarItem != null)
            {
                foreach (ItemDiproses item in daftarItem)
                {
                    TransaksiDetail d = new TransaksiDetail();
                    d.TransactionId = id;
                    d.ProductId = item.Produk.Id;
                    d.KodeItem = item.Produk.KodeItem;
                    d.NamaProduk = item.Produk.NamaProduk;
                    d.Tipe = item.Produk.Tipe;
                    d.Qty = item.Qty;
                    d.HargaSatuan = item.Produk.HargaJual;
                    d.HppSatuan = item.HppSatuan;
                    d.Subtotal = item.Subtotal;
                    hasil.Details.Add(d);
                }
            }

            return hasil;
        }

        private ProdukKasir AmbilDanKunciProduk(MySqlConnection koneksi, MySqlTransaction transaksi, int productId)
        {
            const string query =
                "SELECT id, branch_id, kode_item, nama_produk, tipe, harga_jual, hpp_manual, stok, is_active " +
                "FROM products " +
                "WHERE id = @id " +
                "FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", productId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    ProdukKasir produk = new ProdukKasir();
                    produk.Id = pembaca.GetInt32("id");
                    produk.BranchId = pembaca.GetInt32("branch_id");
                    produk.KodeItem = pembaca.GetString("kode_item");
                    produk.NamaProduk = pembaca.GetString("nama_produk");
                    produk.Tipe = pembaca.GetString("tipe");
                    produk.HargaJual = pembaca.GetDecimal("harga_jual");
                    produk.HppManual = pembaca.GetDecimal("hpp_manual");
                    produk.Stok = pembaca.GetDecimal("stok");
                    produk.IsActive = pembaca.GetBoolean("is_active");
                    return produk;
                }
            }
        }

        private List<ResepItem> AmbilResepProduk(MySqlConnection koneksi, MySqlTransaction transaksi, int productId)
        {
            List<ResepItem> hasil = new List<ResepItem>();
            const string query =
                "SELECT pr.raw_material_id, rm.nama_bahan, pr.takaran, rm.harga_beli_satuan " +
                "FROM product_recipes pr " +
                "INNER JOIN raw_materials rm ON rm.id = pr.raw_material_id " +
                "WHERE pr.product_id = @productId " +
                "ORDER BY pr.raw_material_id ASC";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@productId", productId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        ResepItem item = new ResepItem();
                        item.RawMaterialId = pembaca.GetInt32("raw_material_id");
                        item.NamaBahan = pembaca.GetString("nama_bahan");
                        item.Takaran = pembaca.GetDecimal("takaran");
                        item.HargaBeliSatuan = pembaca.GetDecimal("harga_beli_satuan");
                        hasil.Add(item);
                    }
                }
            }

            return hasil;
        }

        private string BuatNomorNotaBaru(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int branchId,
            DateTime waktu)
        {
            string prefix = "INV-" + branchId.ToString("D2") + "-" + waktu.ToString("yyyyMMdd") + "-";
            const string query =
                "SELECT nomor_nota FROM transactions " +
                "WHERE nomor_nota LIKE @prefix " +
                "ORDER BY CAST(SUBSTRING_INDEX(nomor_nota, '-', -1) AS UNSIGNED) DESC LIMIT 1 FOR UPDATE";

            int urut = 1;

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@prefix", prefix + "%");
                object hasil = perintah.ExecuteScalar();

                if (hasil != null && hasil != DBNull.Value)
                {
                    string terakhir = hasil.ToString();
                    int posisiStrip = terakhir.LastIndexOf('-');

                    if (posisiStrip >= 0 && posisiStrip < terakhir.Length - 1)
                    {
                        int angka;
                        if (int.TryParse(terakhir.Substring(posisiStrip + 1), out angka))
                        {
                            urut = angka + 1;
                        }
                    }
                }
            }

            return prefix + urut.ToString("D4");
        }

        private int InsertHeaderTransaksi(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            string nomorNota,
            int branchId,
            int userId,
            int? customerId,
            int? shiftId,
            DateTime waktu,
            decimal subtotal,
            decimal diskon,
            decimal pajak,
            decimal totalAkhir,
            decimal uangBayar,
            decimal kembalian,
            string tipeBayar,
            string status,
            string labelMejaPelanggan)
        {
            const string query =
                "INSERT INTO transactions " +
                "(nomor_nota, branch_id, user_id, customer_id, shift_id, waktu, subtotal, diskon, pajak, " +
                "total_akhir, uang_bayar, kembalian, tipe_bayar, status, label_meja_pelanggan) " +
                "VALUES " +
                "(@nomorNota, @branchId, @userId, @customerId, @shiftId, @waktu, @subtotal, @diskon, @pajak, " +
                "@totalAkhir, @uangBayar, @kembalian, @tipeBayar, @status, @label); " +
                "SELECT LAST_INSERT_ID();";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@nomorNota", nomorNota);
                perintah.Parameters.AddWithValue("@branchId", branchId);
                perintah.Parameters.AddWithValue("@userId", userId);
                perintah.Parameters.AddWithValue("@customerId", customerId.HasValue ? (object)customerId.Value : DBNull.Value);
                perintah.Parameters.AddWithValue("@shiftId", shiftId.HasValue ? (object)shiftId.Value : DBNull.Value);
                perintah.Parameters.AddWithValue("@waktu", waktu);
                perintah.Parameters.AddWithValue("@subtotal", subtotal);
                perintah.Parameters.AddWithValue("@diskon", diskon);
                perintah.Parameters.AddWithValue("@pajak", pajak);
                perintah.Parameters.AddWithValue("@totalAkhir", totalAkhir);
                perintah.Parameters.AddWithValue("@uangBayar", uangBayar);
                perintah.Parameters.AddWithValue("@kembalian", kembalian);
                perintah.Parameters.AddWithValue("@tipeBayar", tipeBayar);
                perintah.Parameters.AddWithValue("@status", status);
                perintah.Parameters.AddWithValue("@label", NormalizeNullableText(labelMejaPelanggan));

                return Convert.ToInt32(perintah.ExecuteScalar());
            }
        }

        private void InsertDetailTransaksi(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int transactionId,
            ItemDiproses item)
        {
            const string query =
                "INSERT INTO transaction_details " +
                "(transaction_id, product_id, qty, harga_satuan, hpp_satuan, subtotal) " +
                "VALUES (@transactionId, @productId, @qty, @hargaSatuan, @hppSatuan, @subtotal)";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@transactionId", transactionId);
                perintah.Parameters.AddWithValue("@productId", item.Produk.Id);
                perintah.Parameters.AddWithValue("@qty", item.Qty);
                perintah.Parameters.AddWithValue("@hargaSatuan", item.Produk.HargaJual);
                perintah.Parameters.AddWithValue("@hppSatuan", item.HppSatuan);
                perintah.Parameters.AddWithValue("@subtotal", item.Subtotal);
                perintah.ExecuteNonQuery();
            }
        }

        private void PotongStokItem(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int branchId,
            int userId,
            int transactionId,
            string nomorNota,
            DateTime waktu,
            bool enableRecipeBom,
            ItemDiproses item)
        {
            if (item.Produk.Tipe == "service")
            {
                return;
            }

            if (item.Produk.Tipe == "retail")
            {
                decimal stokSebelum = item.Produk.Stok;

                if (stokSebelum < item.Qty)
                {
                    throw new InvalidOperationException(
                        "Stok produk '" + item.Produk.NamaProduk + "' tidak mencukupi (tersedia: " +
                        stokSebelum.ToString("N0") + ", diminta: " + item.Qty.ToString("N0") + ").");
                }

                decimal stokSesudah = stokSebelum - item.Qty;

                const string queryUpdate = "UPDATE products SET stok = @stokSesudah WHERE id = @productId";

                using (MySqlCommand perintah = new MySqlCommand(queryUpdate, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@stokSesudah", stokSesudah);
                    perintah.Parameters.AddWithValue("@productId", item.Produk.Id);
                    perintah.ExecuteNonQuery();
                }

                InsertStockMovement(
                    koneksi,
                    transaksi,
                    branchId,
                    "product",
                    item.Produk.Id,
                    "out",
                    item.Qty,
                    stokSebelum,
                    stokSesudah,
                    "sale",
                    transactionId,
                    nomorNota,
                    "Penjualan " + nomorNota,
                    userId,
                    waktu);

                return;
            }

            if (item.Produk.Tipe == "fnb" && enableRecipeBom && item.Resep.Count > 0)
            {
                foreach (ResepItem bahan in item.Resep)
                {
                    decimal kebutuhan = Math.Round(bahan.Takaran * item.Qty, 2, MidpointRounding.AwayFromZero);

                    if (kebutuhan <= 0m)
                    {
                        continue;
                    }

                    int branchMaterialId;
                    decimal stokSebelum;
                    bool ditemukan = AmbilDanKunciStokBahan(
                        koneksi,
                        transaksi,
                        branchId,
                        bahan.RawMaterialId,
                        out branchMaterialId,
                        out stokSebelum);

                    if (!ditemukan || stokSebelum < kebutuhan)
                    {
                        throw new InvalidOperationException(
                            "Stok bahan '" + bahan.NamaBahan + "' untuk menu '" + item.Produk.NamaProduk +
                            "' tidak mencukupi (tersedia: " + stokSebelum.ToString("N2") +
                            ", dibutuhkan: " + kebutuhan.ToString("N2") + ").");
                    }

                    decimal stokSesudah = stokSebelum - kebutuhan;

                    const string queryUpdateBahan = "UPDATE branch_materials SET stok = @stokSesudah WHERE id = @bmId";

                    using (MySqlCommand perintah = new MySqlCommand(queryUpdateBahan, koneksi, transaksi))
                    {
                        perintah.Parameters.AddWithValue("@stokSesudah", stokSesudah);
                        perintah.Parameters.AddWithValue("@bmId", branchMaterialId);
                        perintah.ExecuteNonQuery();
                    }

                    InsertStockMovement(
                        koneksi,
                        transaksi,
                        branchId,
                        "material",
                        bahan.RawMaterialId,
                        "out",
                        kebutuhan,
                        stokSebelum,
                        stokSesudah,
                        "sale",
                        transactionId,
                        nomorNota,
                        "Penjualan " + item.Produk.NamaProduk + " (" + nomorNota + ")",
                        userId,
                        waktu);
                }
            }
        }

        private bool AmbilDanKunciStokBahan(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int branchId,
            int rawMaterialId,
            out int branchMaterialId,
            out decimal stok)
        {
            branchMaterialId = 0;
            stok = 0m;

            const string query =
                "SELECT id, stok FROM branch_materials " +
                "WHERE branch_id = @branchId AND raw_material_id = @materialId " +
                "FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);
                perintah.Parameters.AddWithValue("@materialId", rawMaterialId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return false;
                    }

                    branchMaterialId = pembaca.GetInt32("id");
                    stok = pembaca.GetDecimal("stok");
                    return true;
                }
            }
        }

        private string BuatNomorAntreanServis(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int branchId,
            DateTime waktu)
        {
            const string query =
                "SELECT nomor_antrean FROM service_jobs " +
                "WHERE branch_id = @branchId AND DATE(tanggal_masuk) = DATE(@waktu) " +
                "ORDER BY id DESC LIMIT 1 FOR UPDATE";

            int urut = 1;

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);
                perintah.Parameters.AddWithValue("@waktu", waktu);
                object hasil = perintah.ExecuteScalar();

                if (hasil != null && hasil != DBNull.Value)
                {
                    string terakhir = hasil.ToString();

                    if (terakhir.StartsWith("S-") && terakhir.Length > 2)
                    {
                        int angka;
                        if (int.TryParse(terakhir.Substring(2), out angka))
                        {
                            urut = angka + 1;
                        }
                    }
                }
            }

            return "S-" + urut.ToString("D3");
        }

        private void InsertServiceJob(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int transactionId,
            int branchId,
            string nomorAntrean,
            DateTime tanggalMasuk)
        {
            const string query =
                "INSERT INTO service_jobs " +
                "(transaction_id, branch_id, nomor_antrean, status, teknisi_user_id, tanggal_masuk, tanggal_selesai, catatan) " +
                "VALUES (@transactionId, @branchId, @nomorAntrean, 'antri', NULL, @tanggalMasuk, NULL, NULL)";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@transactionId", transactionId);
                perintah.Parameters.AddWithValue("@branchId", branchId);
                perintah.Parameters.AddWithValue("@nomorAntrean", nomorAntrean);
                perintah.Parameters.AddWithValue("@tanggalMasuk", tanggalMasuk);
                perintah.ExecuteNonQuery();
            }
        }

        private InfoHeaderHold AmbilDanKunciHeaderHold(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int transactionId)
        {
            const string query =
                "SELECT id, nomor_nota, branch_id, user_id, waktu, subtotal, status " +
                "FROM transactions WHERE id = @id FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", transactionId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    InfoHeaderHold info = new InfoHeaderHold();
                    info.Id = pembaca.GetInt32("id");
                    info.NomorNota = pembaca.GetString("nomor_nota");
                    info.BranchId = pembaca.GetInt32("branch_id");
                    info.UserId = pembaca.GetInt32("user_id");
                    info.Waktu = pembaca.GetDateTime("waktu");
                    info.Subtotal = pembaca.GetDecimal("subtotal");
                    info.Status = pembaca.GetString("status");
                    return info;
                }
            }
        }

        private InfoHeaderVoid AmbilDanKunciHeaderVoid(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int transactionId)
        {
            const string query =
                "SELECT id, nomor_nota, branch_id, user_id, customer_id, shift_id, waktu, " +
                "subtotal, diskon, pajak, total_akhir, uang_bayar, kembalian, tipe_bayar, " +
                "status, label_meja_pelanggan " +
                "FROM transactions WHERE id = @id FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", transactionId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    InfoHeaderVoid info = new InfoHeaderVoid();
                    info.Id = pembaca.GetInt32("id");
                    info.NomorNota = pembaca.GetString("nomor_nota");
                    info.BranchId = pembaca.GetInt32("branch_id");
                    info.UserId = pembaca.GetInt32("user_id");

                    int idxCust = pembaca.GetOrdinal("customer_id");
                    info.CustomerId = pembaca.IsDBNull(idxCust) ? (int?)null : pembaca.GetInt32(idxCust);

                    int idxShift = pembaca.GetOrdinal("shift_id");
                    info.ShiftId = pembaca.IsDBNull(idxShift) ? (int?)null : pembaca.GetInt32(idxShift);

                    info.Waktu = pembaca.GetDateTime("waktu");
                    info.Subtotal = pembaca.GetDecimal("subtotal");
                    info.Diskon = pembaca.GetDecimal("diskon");
                    info.Pajak = pembaca.GetDecimal("pajak");
                    info.TotalAkhir = pembaca.GetDecimal("total_akhir");
                    info.UangBayar = pembaca.GetDecimal("uang_bayar");
                    info.Kembalian = pembaca.GetDecimal("kembalian");
                    info.TipeBayar = pembaca.GetString("tipe_bayar");
                    info.Status = pembaca.GetString("status");

                    int idxLabel = pembaca.GetOrdinal("label_meja_pelanggan");
                    info.LabelMejaPelanggan = pembaca.IsDBNull(idxLabel) ? "" : pembaca.GetString(idxLabel);

                    return info;
                }
            }
        }

        private List<MutasiKeluar> AmbilMutasiPenjualan(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int transactionId)
        {
            List<MutasiKeluar> hasil = new List<MutasiKeluar>();
            const string query =
                "SELECT tipe_item, item_id, qty " +
                "FROM stock_movements " +
                "WHERE sumber = 'sale' AND ref_id = @transactionId AND arah = 'out' " +
                "ORDER BY id ASC";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@transactionId", transactionId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        MutasiKeluar m = new MutasiKeluar();
                        m.TipeItem = pembaca.GetString("tipe_item");
                        m.ItemId = pembaca.GetInt32("item_id");
                        m.Qty = pembaca.GetDecimal("qty");
                        hasil.Add(m);
                    }
                }
            }

            return hasil;
        }

        private void KembalikanStokVoid(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int branchId,
            int userId,
            int transactionId,
            string nomorNota,
            DateTime waktu,
            MutasiKeluar mutasi)
        {
            if (mutasi.TipeItem == "product")
            {
                decimal? stokSebelum = AmbilDanKunciStokProduk(koneksi, transaksi, mutasi.ItemId);

                if (!stokSebelum.HasValue)
                {
                    throw new InvalidOperationException(
                        "Produk untuk pengembalian stok (ID " + mutasi.ItemId + ") tidak ditemukan.");
                }

                decimal stokSesudah = stokSebelum.Value + mutasi.Qty;

                const string queryUpdate = "UPDATE products SET stok = @stokSesudah WHERE id = @productId";

                using (MySqlCommand perintah = new MySqlCommand(queryUpdate, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@stokSesudah", stokSesudah);
                    perintah.Parameters.AddWithValue("@productId", mutasi.ItemId);
                    perintah.ExecuteNonQuery();
                }

                InsertStockMovement(
                    koneksi,
                    transaksi,
                    branchId,
                    "product",
                    mutasi.ItemId,
                    "in",
                    mutasi.Qty,
                    stokSebelum.Value,
                    stokSesudah,
                    "void",
                    transactionId,
                    nomorNota,
                    "Void transaksi " + nomorNota,
                    userId,
                    waktu);

                return;
            }

            if (mutasi.TipeItem == "material")
            {
                int branchMaterialId;
                decimal stokSebelum;
                bool ditemukan = AmbilDanKunciStokBahan(
                    koneksi,
                    transaksi,
                    branchId,
                    mutasi.ItemId,
                    out branchMaterialId,
                    out stokSebelum);

                if (!ditemukan)
                {
                    throw new InvalidOperationException(
                        "Stok bahan cabang untuk pengembalian void (ID bahan " + mutasi.ItemId + ") tidak ditemukan.");
                }

                decimal stokSesudah = stokSebelum + mutasi.Qty;

                const string queryUpdateBahan = "UPDATE branch_materials SET stok = @stokSesudah WHERE id = @bmId";

                using (MySqlCommand perintah = new MySqlCommand(queryUpdateBahan, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@stokSesudah", stokSesudah);
                    perintah.Parameters.AddWithValue("@bmId", branchMaterialId);
                    perintah.ExecuteNonQuery();
                }

                InsertStockMovement(
                    koneksi,
                    transaksi,
                    branchId,
                    "material",
                    mutasi.ItemId,
                    "in",
                    mutasi.Qty,
                    stokSebelum,
                    stokSesudah,
                    "void",
                    transactionId,
                    nomorNota,
                    "Void transaksi " + nomorNota,
                    userId,
                    waktu);
            }
        }

        private decimal? AmbilDanKunciStokProduk(MySqlConnection koneksi, MySqlTransaction transaksi, int productId)
        {
            const string query = "SELECT stok FROM products WHERE id = @id FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", productId);
                object hasil = perintah.ExecuteScalar();

                if (hasil == null || hasil == DBNull.Value)
                {
                    return null;
                }

                return Convert.ToDecimal(hasil);
            }
        }

        private void InsertStockMovement(
            MySqlConnection koneksi,
            MySqlTransaction transaksi,
            int branchId,
            string tipeItem,
            int itemId,
            string arah,
            decimal qty,
            decimal stokSebelum,
            decimal stokSesudah,
            string sumber,
            int refId,
            string nomorDokumen,
            string keterangan,
            int userId,
            DateTime waktu)
        {
            const string query =
                "INSERT INTO stock_movements " +
                "(branch_id, tipe_item, item_id, arah, qty, stok_sebelum, stok_sesudah, " +
                "sumber, ref_id, nomor_dokumen, keterangan, user_id, waktu) " +
                "VALUES " +
                "(@branchId, @tipeItem, @itemId, @arah, @qty, @stokSebelum, @stokSesudah, " +
                "@sumber, @refId, @nomorDokumen, @keterangan, @userId, @waktu)";

            string keteranganAman = string.IsNullOrEmpty(keterangan)
                ? string.Empty
                : (keterangan.Length > 255 ? keterangan.Substring(0, 255) : keterangan);

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);
                perintah.Parameters.AddWithValue("@tipeItem", tipeItem);
                perintah.Parameters.AddWithValue("@itemId", itemId);
                perintah.Parameters.AddWithValue("@arah", arah);
                perintah.Parameters.AddWithValue("@qty", qty);
                perintah.Parameters.AddWithValue("@stokSebelum", stokSebelum);
                perintah.Parameters.AddWithValue("@stokSesudah", stokSesudah);
                perintah.Parameters.AddWithValue("@sumber", sumber);
                perintah.Parameters.AddWithValue("@refId", refId);
                perintah.Parameters.AddWithValue("@nomorDokumen", nomorDokumen);
                perintah.Parameters.AddWithValue("@keterangan", keteranganAman);
                perintah.Parameters.AddWithValue("@userId", userId);
                perintah.Parameters.AddWithValue("@waktu", waktu);
                perintah.ExecuteNonQuery();
            }
        }

        private object NormalizeNullableText(string teks)
        {
            if (string.IsNullOrWhiteSpace(teks))
            {
                return DBNull.Value;
            }

            return teks.Trim();
        }

        private void CobaRollback(MySqlTransaction transaksi)
        {
            try
            {
                transaksi.Rollback();
            }
            catch (MySqlException)
            {
                // Abaikan error rollback sekunder agar exception asli tetap diteruskan.
            }
            catch (InvalidOperationException)
            {
                // Transaksi sudah selesai atau koneksi terputus.
            }
        }
    }
}
