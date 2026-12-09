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
    // Validasi, transaksi, dan orkestrasi inventaris T-22.
    // UI hanya memanggil service ini; seluruh SQL berada di repository.
    public class InventoryService
    {
        private const decimal BatasStok = 99999999.99m;
        private const decimal BatasStokRetail = 99999999m;
        private const decimal BatasHarga = 9999999999.99m;
        private const int UkuranHalaman = 100;

        private readonly InventoryRepository inventoryRepository;
        private readonly TransferStokRepository transferRepository;
        private readonly RecipeService recipeService;

        public InventoryService()
        {
            inventoryRepository = new InventoryRepository();
            transferRepository = new TransferStokRepository();
            recipeService = new RecipeService();
        }

        // ---------- Baca ----------

        public List<CabangInventaris> AmbilCabang(User pengguna)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                List<CabangInventaris> semua = inventoryRepository.AmbilCabang(koneksi, null);

                if (konteks.Pengguna.Role == "branch_manager")
                {
                    int cabang = ResolveCabangOperasional(konteks, koneksi, null);
                    return SaringCabang(semua, cabang);
                }

                if (!konteks.EnableMultiBranch)
                {
                    int operasional = ResolveCabangOperasional(konteks, koneksi, null);
                    return SaringCabang(semua, operasional);
                }

                return semua;
            }
        }

        public List<ItemInventaris> AmbilItem(User pengguna, int cabangId, string tipeItem)
        {
            string tipe = ValidasiTipe(tipeItem);

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                int cabang = TentukanCabang(konteks, cabangId, koneksi, null);
                ValidasiFlagBaca(konteks, tipe);
                return inventoryRepository.AmbilDaftarItem(koneksi, null, cabang, tipe);
            }
        }

        public List<ItemInventaris> AmbilPilihanRiwayat(User pengguna, int cabangId, string tipeItem)
        {
            string tipe = ValidasiTipe(tipeItem);

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                int cabang = TentukanCabang(konteks, cabangId, koneksi, null);
                return inventoryRepository.AmbilPilihanRiwayat(koneksi, null, cabang, tipe);
            }
        }

        public DataTable AmbilMutasiTerbaru(User pengguna, int cabangId, string sumber)
        {
            string sumberSah = ValidasiSumber(sumber);

            if (sumberSah != "restock" && sumberSah != "opname")
            {
                throw new InvalidOperationException(
                    "Riwayat terbaru hanya tersedia untuk sumber restock atau opname.");
            }

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                int cabang = TentukanCabang(konteks, cabangId, koneksi, null);
                return inventoryRepository.AmbilMutasiTerbaru(koneksi, null, cabang, sumberSah);
            }
        }

        public DataTable AmbilMutasi(User pengguna, FilterMutasi filter, int halaman,
            out int jumlahBaris)
        {
            jumlahBaris = 0;

            if (filter == null)
            {
                throw new InvalidOperationException("Filter riwayat mutasi tidak lengkap.");
            }

            if (halaman < 0 || halaman > int.MaxValue / UkuranHalaman)
            {
                throw new InvalidOperationException("Nomor halaman tidak valid.");
            }

            string tipe = null;

            if (!string.IsNullOrWhiteSpace(filter.TipeItem))
            {
                tipe = ValidasiTipe(filter.TipeItem);
            }

            if (filter.ItemId.HasValue && filter.ItemId.Value <= 0)
            {
                throw new InvalidOperationException("Item filter tidak valid.");
            }

            if (filter.ItemId.HasValue && tipe == null)
            {
                throw new InvalidOperationException(
                    "Pilih tipe item ketika memfilter berdasarkan item.");
            }

            string sumber = string.IsNullOrWhiteSpace(filter.Sumber)
                ? null
                : ValidasiSumber(filter.Sumber);

            DateTime dari = filter.Dari.Date;
            DateTime sampai = filter.Sampai.Date;

            if (sampai > new DateTime(9999, 12, 30))
            {
                throw new InvalidOperationException("Tanggal akhir maksimal 30 Desember 9999.");
            }

            if (dari > sampai)
            {
                throw new InvalidOperationException("Tanggal awal tidak boleh melewati tanggal akhir.");
            }

            DateTime akhirEksklusif = sampai.AddDays(1);

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                int cabang = TentukanCabang(konteks, filter.CabangId, koneksi, null);

                FilterMutasi tervalidasi = new FilterMutasi();
                tervalidasi.CabangId = cabang;
                tervalidasi.TipeItem = tipe;
                tervalidasi.ItemId = filter.ItemId;
                tervalidasi.Sumber = sumber;
                tervalidasi.Dari = dari;
                tervalidasi.Sampai = sampai;

                using (MySqlTransaction transaksi =
                    koneksi.BeginTransaction(IsolationLevel.RepeatableRead))
                {
                    DataTable tabel = inventoryRepository.AmbilMutasi(koneksi, transaksi,
                        tervalidasi, dari, akhirEksklusif, halaman, out jumlahBaris);
                    transaksi.Commit();
                    return tabel;
                }
            }
        }

        public DataTable AmbilDaftarTransfer(User pengguna, int cabangId, int halaman,
            out int jumlahBaris)
        {
            jumlahBaris = 0;

            if (halaman < 0 || halaman > int.MaxValue / UkuranHalaman)
            {
                throw new InvalidOperationException("Nomor halaman tidak valid.");
            }

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                int cabang = TentukanCabang(konteks, cabangId, koneksi, null);

                using (MySqlTransaction transaksi =
                    koneksi.BeginTransaction(IsolationLevel.RepeatableRead))
                {
                    DataTable tabel = inventoryRepository.AmbilDaftarTransfer(koneksi, transaksi,
                        cabang, halaman, out jumlahBaris);
                    transaksi.Commit();
                    return tabel;
                }
            }
        }

        public TransferStok AmbilDetailTransfer(User pengguna, int cabangId, int transferId)
        {
            if (transferId <= 0)
            {
                throw new InvalidOperationException("Transfer tidak valid.");
            }

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                int cabang = TentukanCabang(konteks, cabangId, koneksi, null);

                TransferStok header = transferRepository.AmbilHeader(koneksi, null, transferId, false);

                if (header == null)
                {
                    throw new InvalidOperationException("Transfer tidak ditemukan.");
                }

                if (header.CabangAsalId != cabang && header.CabangTujuanId != cabang)
                {
                    throw new InvalidOperationException(
                        "Anda tidak memiliki akses ke transfer cabang lain.");
                }

                header.Detail = transferRepository.AmbilDetail(koneksi, null, transferId);
                return header;
            }
        }

        public List<CabangInventaris> AmbilTujuanTransfer(User pengguna, int asalId)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                int asal = TentukanCabang(konteks, asalId, koneksi, null);
                ValidasiMultiCabang(konteks);
                return inventoryRepository.AmbilTujuanTransfer(koneksi, null, asal);
            }
        }

        public TujuanProdukTransfer AmbilTujuanProdukTransfer(User pengguna, int asalId,
            int tujuanId, int itemAsalId)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                KonteksInventaris konteks = BukaKonteks(koneksi, null, pengguna, false);
                int asal = TentukanCabang(konteks, asalId, koneksi, null);
                ValidasiMultiCabang(konteks);
                ValidasiFlagBaca(konteks, "product");
                if (tujuanId <= 0 || tujuanId == asal || !inventoryRepository.CabangAda(koneksi, null, tujuanId))
                    throw new InvalidOperationException("Cabang tujuan transfer tidak valid.");
                ItemInventaris item = inventoryRepository.AmbilItem(koneksi, null, asal, "product", itemAsalId, false, false);
                if (item == null || !item.IsActive || !item.KatalogId.HasValue)
                    throw new InvalidOperationException("Barang belum memiliki identitas aktif. Lengkapi master produk.");
                TujuanProdukTransfer target = new ProductCatalogRepository().AmbilTujuan(koneksi, null, tujuanId, item.KatalogId.Value);
                if (target == null)
                    throw new InvalidOperationException("Barang yang sama belum tersedia aktif di cabang penerima. Lengkapi master produk.");
                return target;
            }
        }

        // ---------- Stok masuk ----------

        public HasilInventaris SimpanStokMasuk(User pengguna, PengaturanAplikasi modeLayar,
            PermintaanStokMasuk permintaan)
        {
            if (permintaan == null)
            {
                return Gagal("Permintaan stok masuk tidak lengkap.");
            }

            return JalankanTulis("Stok masuk", delegate (MySqlConnection koneksi,
                MySqlTransaction transaksi)
            {
                return ProsesStokMasuk(koneksi, transaksi, pengguna, modeLayar, permintaan);
            });
        }

        private HasilInventaris ProsesStokMasuk(MySqlConnection koneksi, MySqlTransaction transaksi,
            User pengguna, PengaturanAplikasi modeLayar, PermintaanStokMasuk permintaan)
        {
            KonteksInventaris konteks = BukaKonteks(koneksi, transaksi, pengguna, true);
            string tipe = ValidasiTipe(permintaan.TipeItem);
            ValidasiModeLayar(konteks, modeLayar, tipe);
            ValidasiFlagTulis(konteks, tipe);
            int cabang = TentukanCabang(konteks, permintaan.CabangId, koneksi, transaksi);

            if (permintaan.ItemId <= 0)
            {
                throw new InvalidOperationException("Item stok masuk tidak valid.");
            }

            ValidasiQty(permintaan.Qty, tipe, "Qty masuk");
            if (tipe == "product" && permintaan.HargaBeliBaru.HasValue)
            {
                throw new InvalidOperationException("Harga beli hanya dapat diubah untuk bahan baku.");
            }
            string dokumen = ValidasiTeks(permintaan.NomorDokumen, 50, "Nomor dokumen");
            string keterangan = ValidasiTeks(permintaan.Keterangan, 255, "Keterangan");

            inventoryRepository.KunciCabang(koneksi, transaksi, cabang);
            DateTime waktu = inventoryRepository.AmbilWaktuServer(koneksi, transaksi);
            ItemInventaris item = inventoryRepository.AmbilItem(koneksi, transaksi, cabang, tipe,
                permintaan.ItemId, true, tipe == "material");

            if (item == null)
            {
                throw new InvalidOperationException(
                    "Item tidak ditemukan pada cabang ini atau bukan item yang dapat diinventaris.");
            }

            if (tipe == "product" && !item.IsActive)
            {
                throw new InvalidOperationException("Produk tidak aktif sehingga tidak dapat diisi stok.");
            }

            if (item.CabangId != cabang)
            {
                throw new InvalidOperationException("Item bukan milik cabang operasional.");
            }

            decimal sesudah = item.Stok + permintaan.Qty;
            ValidasiBatasStok(sesudah, tipe);

            if (tipe == "material" && permintaan.HargaBeliBaru.HasValue)
            {
                decimal harga = permintaan.HargaBeliBaru.Value;
                ValidasiHarga(harga);

                if (!item.HargaBeli.HasValue || harga != item.HargaBeli.Value)
                {
                    if (modeLayar == null || modeLayar.EnableRecipeBom != konteks.EnableRecipeBom)
                    {
                        throw new InvalidOperationException(
                            "Konfigurasi BOM berubah. Silakan login ulang sebelum mengubah harga bahan.");
                    }

                    inventoryRepository.SimpanHargaBahan(koneksi, transaksi, item.Id, harga);

                    if (konteks.EnableFnb && konteks.EnableRecipeBom)
                    {
                        recipeService.HitungUlangHppBahan(koneksi, transaksi, item.Id);
                    }
                }
            }

            inventoryRepository.SimpanSaldo(koneksi, transaksi, cabang, tipe, item.Id,
                item.Stok, sesudah);

            MutasiInventaris mutasi = new MutasiInventaris();
            mutasi.CabangId = cabang;
            mutasi.TipeItem = tipe;
            mutasi.ItemId = item.Id;
            mutasi.Arah = "in";
            mutasi.Qty = permintaan.Qty;
            mutasi.StokSebelum = item.Stok;
            mutasi.StokSesudah = sesudah;
            mutasi.Sumber = "restock";
            mutasi.RefId = null;
            mutasi.NomorDokumen = string.IsNullOrEmpty(dokumen) ? null : dokumen;
            mutasi.Keterangan = string.IsNullOrEmpty(keterangan) ? null : keterangan;
            mutasi.UserId = konteks.Pengguna.Id;
            mutasi.Waktu = waktu;
            inventoryRepository.SimpanMutasi(koneksi, transaksi, mutasi);

            return Sukses("Stok masuk tersimpan.", null,
                string.IsNullOrEmpty(dokumen) ? null : dokumen);
        }

        // ---------- Opname ----------

        public HasilInventaris SimpanOpname(User pengguna, PengaturanAplikasi modeLayar,
            PermintaanOpname permintaan)
        {
            if (permintaan == null)
            {
                return Gagal("Permintaan opname tidak lengkap.");
            }

            return JalankanTulis("Opname", delegate (MySqlConnection koneksi,
                MySqlTransaction transaksi)
            {
                return ProsesOpname(koneksi, transaksi, pengguna, modeLayar, permintaan);
            });
        }

        private HasilInventaris ProsesOpname(MySqlConnection koneksi, MySqlTransaction transaksi,
            User pengguna, PengaturanAplikasi modeLayar, PermintaanOpname permintaan)
        {
            KonteksInventaris konteks = BukaKonteks(koneksi, transaksi, pengguna, true);
            string tipe = ValidasiTipe(permintaan.TipeItem);
            ValidasiModeLayar(konteks, modeLayar, tipe);
            ValidasiFlagTulis(konteks, tipe);
            int cabang = TentukanCabang(konteks, permintaan.CabangId, koneksi, transaksi);

            if (permintaan.ItemId <= 0)
            {
                throw new InvalidOperationException("Item opname tidak valid.");
            }

            ValidasiStokFisik(permintaan.StokFisik, tipe);
            ValidasiStokSistem(permintaan.StokSistemTerlihat, tipe);
            string keterangan = ValidasiTeks(permintaan.Keterangan, 255, "Keterangan");

            inventoryRepository.KunciCabang(koneksi, transaksi, cabang);
            DateTime waktu = inventoryRepository.AmbilWaktuServer(koneksi, transaksi);
            ItemInventaris item = inventoryRepository.AmbilItem(koneksi, transaksi, cabang, tipe,
                permintaan.ItemId, true, tipe == "material");

            if (item == null)
            {
                throw new InvalidOperationException(
                    "Item tidak ditemukan pada cabang ini atau bukan item yang dapat diinventaris.");
            }

            if (tipe == "product" && !item.IsActive)
            {
                throw new InvalidOperationException("Produk tidak aktif sehingga tidak dapat diopname.");
            }

            if (item.Stok != permintaan.StokSistemTerlihat)
            {
                throw new InvalidOperationException(
                    "Stok sistem sudah berubah sejak layar dimuat. Muat ulang data lalu ulangi opname.");
            }

            decimal selisih = permintaan.StokFisik - item.Stok;

            if (selisih == 0m)
            {
                return Sukses("Tidak ada penyesuaian stok.", null, null);
            }

            if (string.IsNullOrEmpty(keterangan))
            {
                throw new InvalidOperationException(
                    "Keterangan wajib diisi karena ada selisih stok.");
            }

            ValidasiBatasStok(permintaan.StokFisik, tipe);

            inventoryRepository.SimpanSaldo(koneksi, transaksi, cabang, tipe, item.Id,
                item.Stok, permintaan.StokFisik);

            MutasiInventaris mutasi = new MutasiInventaris();
            mutasi.CabangId = cabang;
            mutasi.TipeItem = tipe;
            mutasi.ItemId = item.Id;
            mutasi.Arah = selisih > 0m ? "in" : "out";
            mutasi.Qty = Math.Abs(selisih);
            mutasi.StokSebelum = item.Stok;
            mutasi.StokSesudah = permintaan.StokFisik;
            mutasi.Sumber = "opname";
            mutasi.RefId = null;
            mutasi.NomorDokumen = null;
            mutasi.Keterangan = keterangan;
            mutasi.UserId = konteks.Pengguna.Id;
            mutasi.Waktu = waktu;
            inventoryRepository.SimpanMutasi(koneksi, transaksi, mutasi);

            return Sukses("Penyesuaian stok tersimpan.", null, null);
        }

        // ---------- Transfer ----------

        public HasilInventaris KirimTransfer(User pengguna, PengaturanAplikasi modeLayar,
            PermintaanTransfer permintaan)
        {
            if (permintaan == null)
            {
                return Gagal("Permintaan transfer tidak lengkap.");
            }

            return JalankanTulis("Kirim transfer", delegate (MySqlConnection koneksi,
                MySqlTransaction transaksi)
            {
                return ProsesKirimTransfer(koneksi, transaksi, pengguna, modeLayar, permintaan);
            });
        }

        private HasilInventaris ProsesKirimTransfer(MySqlConnection koneksi,
            MySqlTransaction transaksi, User pengguna, PengaturanAplikasi modeLayar,
            PermintaanTransfer permintaan)
        {
            KonteksInventaris konteks = BukaKonteks(koneksi, transaksi, pengguna, true);

            if (modeLayar != null && modeLayar.EnableMultiBranch != konteks.EnableMultiBranch)
            {
                throw new InvalidOperationException(
                    "Konfigurasi aplikasi berubah. Silakan login ulang sebelum transfer.");
            }

            ValidasiMultiCabang(konteks);
            int asal = TentukanCabang(konteks, permintaan.CabangAsalId, koneksi, transaksi);
            int tujuan = permintaan.CabangTujuanId;

            if (tujuan <= 0)
            {
                throw new InvalidOperationException("Cabang tujuan transfer wajib dipilih.");
            }

            if (tujuan == asal)
            {
                throw new InvalidOperationException("Cabang asal dan tujuan tidak boleh sama.");
            }

            if (!inventoryRepository.CabangAda(koneksi, transaksi, tujuan))
            {
                throw new InvalidOperationException("Cabang tujuan transfer tidak ditemukan.");
            }

            if (permintaan.Detail == null || permintaan.Detail.Count == 0)
            {
                throw new InvalidOperationException("Draft transfer masih kosong.");
            }

            List<BarisTransferStok> normal = NormalisasiDetail(permintaan.Detail);
            Dictionary<string, ItemInventaris> saldoSumber =
                new Dictionary<string, ItemInventaris>();

            foreach (BarisTransferStok baris in normal)
            {
                ValidasiFlagTulis(konteks, baris.TipeItem);
                ValidasiModeLayar(konteks, modeLayar, baris.TipeItem);
            }

            KunciDuaCabang(koneksi, transaksi, asal, tujuan);
            ProductCatalogRepository katalogRepository = new ProductCatalogRepository();
            Dictionary<int, int> identitasAwal = new Dictionary<int, int>();
            List<int> katalogIds = new List<int>();
            foreach (BarisTransferStok baris in normal)
            {
                if (baris.TipeItem != "product") continue;
                ItemInventaris kandidat = inventoryRepository.AmbilItem(koneksi, transaksi, asal,
                    "product", baris.ItemAsalId, false, false);
                if (kandidat == null || !kandidat.KatalogId.HasValue)
                    throw new InvalidOperationException("Barang belum memiliki identitas katalog. Lengkapi master produk.");
                identitasAwal[baris.ItemAsalId] = kandidat.KatalogId.Value;
                katalogIds.Add(kandidat.KatalogId.Value);
            }
            katalogRepository.KunciDaftar(koneksi, transaksi, katalogIds);
            DateTime waktu = inventoryRepository.AmbilWaktuServer(koneksi, transaksi);

            // Validasi seluruh saldo sumber sebelum menulis apa pun.
            foreach (BarisTransferStok baris in normal)
            {
                ItemInventaris item = inventoryRepository.AmbilItem(koneksi, transaksi, asal,
                    baris.TipeItem, baris.ItemAsalId, true, false);

                if (item == null)
                {
                    throw new InvalidOperationException(
                        "Item asal transfer tidak ditemukan atau bukan item inventaris cabang asal.");
                }

                if (baris.TipeItem == "product" && !item.IsActive)
                {
                    throw new InvalidOperationException(
                        "Produk asal '" + item.Nama + "' tidak aktif sehingga tidak dapat dikirim.");
                }

                if (item.Stok < baris.Qty)
                {
                    throw new InvalidOperationException(
                        "Stok '" + item.Nama + "' tidak cukup. Tersedia " +
                        item.Stok.ToString("0.##") + ", diminta " + baris.Qty.ToString("0.##") + ".");
                }

                if (baris.TipeItem == "product")
                {
                    if (item.KatalogId != identitasAwal[baris.ItemAsalId])
                        throw new InvalidOperationException("Identitas barang berubah. Muat ulang draft transfer.");
                    TujuanProdukTransfer target = katalogRepository.AmbilTujuan(koneksi, transaksi,
                        tujuan, item.KatalogId.Value);
                    if (target == null)
                        throw new InvalidOperationException("Barang yang sama belum tersedia aktif di cabang penerima. Lengkapi master produk.");
                    ItemInventaris terkunci = inventoryRepository.AmbilItem(koneksi, transaksi,
                        tujuan, "product", target.ProdukTujuanId, true, false);
                    if (terkunci == null || terkunci.KatalogId != item.KatalogId || !terkunci.IsActive)
                        throw new InvalidOperationException("Identitas tujuan berubah. Muat ulang draft transfer.");
                    baris.ProdukTujuanId = target.ProdukTujuanId;
                    baris.KatalogId = item.KatalogId;
                    baris.SkuKatalog = target.Sku;
                    baris.IdentitasTerverifikasi = true;
                }

                saldoSumber[KunciItem(baris.TipeItem, baris.ItemAsalId)] = item;
            }

            string nomor = transferRepository.AmbilNomorBerikut(koneksi, transaksi, asal, waktu);
            int transferId = transferRepository.SimpanTransfer(koneksi, transaksi, nomor,
                asal, tujuan, normal, konteks.Pengguna.Id, waktu);

            // Kurangi saldo asal dan catat satu transfer_out per sumber ternormalisasi.
            foreach (BarisTransferStok baris in normal)
            {
                ItemInventaris item = saldoSumber[KunciItem(baris.TipeItem, baris.ItemAsalId)];
                decimal sesudah = item.Stok - baris.Qty;
                inventoryRepository.SimpanSaldo(koneksi, transaksi, asal, baris.TipeItem,
                    baris.ItemAsalId, item.Stok, sesudah);

                MutasiInventaris mutasi = new MutasiInventaris();
                mutasi.CabangId = asal;
                mutasi.TipeItem = baris.TipeItem;
                mutasi.ItemId = baris.ItemAsalId;
                mutasi.Arah = "out";
                mutasi.Qty = baris.Qty;
                mutasi.StokSebelum = item.Stok;
                mutasi.StokSesudah = sesudah;
                mutasi.Sumber = "transfer_out";
                mutasi.RefId = transferId;
                mutasi.NomorDokumen = nomor;
                mutasi.Keterangan = null;
                mutasi.UserId = konteks.Pengguna.Id;
                mutasi.Waktu = waktu;
                inventoryRepository.SimpanMutasi(koneksi, transaksi, mutasi);
            }

            HasilInventaris hasil = Sukses("Transfer dikirim dan menunggu penerimaan.", transferId, nomor);
            return hasil;
        }

        public HasilInventaris TerimaTransfer(User pengguna, int cabangOperasionalId, int transferId)
        {
            if (transferId <= 0)
            {
                return Gagal("Transfer tidak valid.");
            }

            return JalankanTulis("Terima transfer", delegate (MySqlConnection koneksi,
                MySqlTransaction transaksi)
            {
                return ProsesFinalisasiTransfer(koneksi, transaksi, pengguna,
                    cabangOperasionalId, transferId, true);
            });
        }

        public HasilInventaris BatalkanTransfer(User pengguna, int cabangOperasionalId, int transferId)
        {
            if (transferId <= 0)
            {
                return Gagal("Transfer tidak valid.");
            }

            return JalankanTulis("Batal transfer", delegate (MySqlConnection koneksi,
                MySqlTransaction transaksi)
            {
                return ProsesFinalisasiTransfer(koneksi, transaksi, pengguna,
                    cabangOperasionalId, transferId, false);
            });
        }

        private HasilInventaris ProsesFinalisasiTransfer(MySqlConnection koneksi,
            MySqlTransaction transaksi, User pengguna, int cabangOperasionalId, int transferId,
            bool terima)
        {
            KonteksInventaris konteks = BukaKonteks(koneksi, transaksi, pengguna, true);
            // Finalisasi hanya tersedia saat multi-cabang aktif, sama seperti menu transfer.
            ValidasiMultiCabang(konteks);
            int cabang = TentukanCabang(konteks, cabangOperasionalId, koneksi, transaksi);

            // Baca header awal tanpa lock hanya untuk mengetahui cabang; lock cabang dahulu.
            TransferStok awal = transferRepository.AmbilHeader(koneksi, transaksi, transferId, false);

            if (awal == null)
            {
                throw new InvalidOperationException("Transfer tidak ditemukan.");
            }

            if (awal.CabangAsalId == awal.CabangTujuanId)
            {
                throw new InvalidOperationException(
                    "Data transfer tidak konsisten: cabang asal dan tujuan sama.");
            }

            if (terima && awal.CabangTujuanId != cabang)
            {
                throw new InvalidOperationException(
                    "Penerimaan hanya dapat dilakukan dengan konteks cabang tujuan.");
            }

            if (!terima && awal.CabangAsalId != cabang)
            {
                throw new InvalidOperationException(
                    "Pembatalan hanya dapat dilakukan dengan konteks cabang asal.");
            }

            KunciDuaCabang(koneksi, transaksi, awal.CabangAsalId, awal.CabangTujuanId);

            TransferStok header = transferRepository.AmbilHeader(koneksi, transaksi, transferId, true);

            if (header == null)
            {
                throw new InvalidOperationException("Transfer tidak ditemukan.");
            }

            if (header.CabangAsalId != awal.CabangAsalId || header.CabangTujuanId != awal.CabangTujuanId)
            {
                throw new InvalidOperationException("Data transfer berubah saat diproses. Muat ulang data.");
            }

            if (header.Status != "pending")
            {
                throw new InvalidOperationException(
                    "Transfer berstatus '" + header.Status + "' sehingga tidak dapat difinalisasi lagi.");
            }

            List<BarisTransferStok> detail = transferRepository.AmbilDetail(koneksi, transaksi,
                transferId);

            if (detail == null || detail.Count == 0)
            {
                throw new InvalidOperationException("Transfer tidak memiliki rincian item.");
            }

            if (terima)
            {
                ValidasiIdentitasTransfer(koneksi, transaksi, header, detail);
            }

            List<MutasiInventaris> ledgerKirim = transferRepository.AmbilMutasiKirim(koneksi,
                transaksi, transferId);
            ValidasiLedgerKirim(header, detail, ledgerKirim);

            DateTime waktu = inventoryRepository.AmbilWaktuServer(koneksi, transaksi);

            if (terima)
            {
                ProsesPenerimaan(koneksi, transaksi, konteks, header, detail, waktu);
                transferRepository.UbahStatusPending(koneksi, transaksi, transferId, "completed");
                return Sukses("Transfer diterima dan stok tujuan ditambahkan.", transferId,
                    header.NomorTransfer);
            }

            ProsesPembatalan(koneksi, transaksi, konteks, header, ledgerKirim, waktu);
            transferRepository.UbahStatusPending(koneksi, transaksi, transferId, "cancelled");
            return Sukses("Transfer dibatalkan dan stok asal dipulihkan.", transferId,
                header.NomorTransfer);
        }

        private void ProsesPenerimaan(MySqlConnection koneksi, MySqlTransaction transaksi,
            KonteksInventaris konteks, TransferStok header, List<BarisTransferStok> detail,
            DateTime waktu)
        {
            List<BarisTransferStok> agregat = AgregasiTujuan(detail);

            foreach (BarisTransferStok baris in agregat)
            {
                ItemInventaris target = inventoryRepository.AmbilItem(koneksi, transaksi,
                    header.CabangTujuanId, baris.TipeItem, baris.ItemAsalId, true,
                    baris.TipeItem == "material");

                if (target == null)
                {
                    throw new InvalidOperationException(
                        "Item tujuan transfer tidak ditemukan. Identitas item/cabang berubah.");
                }

                decimal sesudah = target.Stok + baris.Qty;
                ValidasiBatasStok(sesudah, baris.TipeItem);

                inventoryRepository.SimpanSaldo(koneksi, transaksi, header.CabangTujuanId,
                    baris.TipeItem, baris.ItemAsalId, target.Stok, sesudah);

                MutasiInventaris mutasi = new MutasiInventaris();
                mutasi.CabangId = header.CabangTujuanId;
                mutasi.TipeItem = baris.TipeItem;
                mutasi.ItemId = baris.ItemAsalId;
                mutasi.Arah = "in";
                mutasi.Qty = baris.Qty;
                mutasi.StokSebelum = target.Stok;
                mutasi.StokSesudah = sesudah;
                mutasi.Sumber = "transfer_in";
                mutasi.RefId = header.Id;
                mutasi.NomorDokumen = header.NomorTransfer;
                mutasi.Keterangan = null;
                mutasi.UserId = konteks.Pengguna.Id;
                mutasi.Waktu = waktu;
                inventoryRepository.SimpanMutasi(koneksi, transaksi, mutasi);
            }
        }

        private void ProsesPembatalan(MySqlConnection koneksi, MySqlTransaction transaksi,
            KonteksInventaris konteks, TransferStok header, List<MutasiInventaris> ledgerKirim,
            DateTime waktu)
        {
            // Pemulihan memakai jumlah ledger kirim asli, bukan stok_sebelum kirim.
            List<BarisTransferStok> pulih = AgregasiPemulihan(ledgerKirim);

            foreach (BarisTransferStok baris in pulih)
            {
                ItemInventaris item = inventoryRepository.AmbilItem(koneksi, transaksi,
                    header.CabangAsalId, baris.TipeItem, baris.ItemAsalId, true,
                    baris.TipeItem == "material");

                if (item == null)
                {
                    throw new InvalidOperationException(
                        "Item asal transfer tidak ditemukan. Identitas item/cabang berubah.");
                }

                decimal sesudah = item.Stok + baris.Qty;
                ValidasiBatasStok(sesudah, baris.TipeItem);

                inventoryRepository.SimpanSaldo(koneksi, transaksi, header.CabangAsalId,
                    baris.TipeItem, baris.ItemAsalId, item.Stok, sesudah);

                MutasiInventaris mutasi = new MutasiInventaris();
                mutasi.CabangId = header.CabangAsalId;
                mutasi.TipeItem = baris.TipeItem;
                mutasi.ItemId = baris.ItemAsalId;
                mutasi.Arah = "in";
                mutasi.Qty = baris.Qty;
                mutasi.StokSebelum = item.Stok;
                mutasi.StokSesudah = sesudah;
                mutasi.Sumber = "transfer_cancel";
                mutasi.RefId = header.Id;
                mutasi.NomorDokumen = header.NomorTransfer;
                mutasi.Keterangan = null;
                mutasi.UserId = konteks.Pengguna.Id;
                mutasi.Waktu = waktu;
                inventoryRepository.SimpanMutasi(koneksi, transaksi, mutasi);
            }
        }

        private static List<BarisTransferStok> NormalisasiDetail(List<BarisKirimTransfer> detail)
        {
            List<BarisTransferStok> hasil = new List<BarisTransferStok>();
            Dictionary<string, BarisTransferStok> peta = new Dictionary<string, BarisTransferStok>();

            foreach (BarisKirimTransfer baris in detail)
            {
                if (baris == null)
                {
                    throw new InvalidOperationException("Baris transfer tidak valid.");
                }

                string tipe = ValidasiTipe(baris.TipeItem);

                if (baris.ItemAsalId <= 0)
                {
                    throw new InvalidOperationException("Item asal transfer tidak valid.");
                }

                ValidasiQty(baris.Qty, tipe, "Qty transfer");


                string kunci = tipe + "|" + baris.ItemAsalId;
                BarisTransferStok ada;

                if (peta.TryGetValue(kunci, out ada))
                {
                    decimal total = ada.Qty + baris.Qty;
                    ValidasiQty(total, tipe, "Qty gabungan");
                    ada.Qty = total;
                }
                else
                {
                    BarisTransferStok baru = new BarisTransferStok();
                    baru.TipeItem = tipe;
                    baru.ItemAsalId = baris.ItemAsalId;
                    baru.Qty = baris.Qty;
                    peta[kunci] = baru;
                    hasil.Add(baru);
                }
            }

            hasil.Sort(delegate (BarisTransferStok kiri, BarisTransferStok kanan)
            {
                int banding = string.CompareOrdinal(kiri.TipeItem, kanan.TipeItem);

                if (banding != 0)
                {
                    return banding;
                }

                return kiri.ItemAsalId.CompareTo(kanan.ItemAsalId);
            });

            return hasil;
        }

        private static List<BarisTransferStok> AgregasiTujuan(List<BarisTransferStok> detail)
        {
            List<BarisTransferStok> hasil = new List<BarisTransferStok>();
            Dictionary<string, BarisTransferStok> peta = new Dictionary<string, BarisTransferStok>();

            foreach (BarisTransferStok baris in detail)
            {
                if (baris == null)
                {
                    throw new InvalidOperationException("Rincian transfer tidak valid.");
                }

                string tipe = ValidasiTipe(baris.TipeItem);
                int itemTujuan;

                if (tipe == "product")
                {
                    if (!baris.ProdukTujuanId.HasValue || baris.ProdukTujuanId.Value <= 0)
                    {
                        throw new InvalidOperationException(
                            "Detail transfer lama belum memiliki produk tujuan sehingga tidak dapat diterima.");
                    }

                    itemTujuan = baris.ProdukTujuanId.Value;
                }
                else
                {
                    itemTujuan = baris.ItemAsalId;
                }

                string kunci = tipe + "|" + itemTujuan;
                BarisTransferStok ada;

                if (peta.TryGetValue(kunci, out ada))
                {
                    decimal total = ada.Qty + baris.Qty;
                    ValidasiQty(total, tipe, "Qty tujuan gabungan");
                    ada.Qty = total;
                }
                else
                {
                    BarisTransferStok baru = new BarisTransferStok();
                    baru.TipeItem = tipe;
                    baru.ItemAsalId = itemTujuan;
                    baru.ProdukTujuanId = tipe == "product" ? (int?)itemTujuan : null;
                    baru.Qty = baris.Qty;
                    peta[kunci] = baru;
                    hasil.Add(baru);
                }
            }

            UrutkanSaldo(hasil);
            return hasil;
        }

        private static List<BarisTransferStok> AgregasiPemulihan(List<MutasiInventaris> ledger)
        {
            List<BarisTransferStok> hasil = new List<BarisTransferStok>();
            Dictionary<string, BarisTransferStok> peta = new Dictionary<string, BarisTransferStok>();

            foreach (MutasiInventaris mutasi in ledger)
            {
                string kunci = mutasi.TipeItem + "|" + mutasi.ItemId;
                BarisTransferStok ada;

                if (peta.TryGetValue(kunci, out ada))
                {
                    ada.Qty += mutasi.Qty;
                }
                else
                {
                    BarisTransferStok baru = new BarisTransferStok();
                    baru.TipeItem = mutasi.TipeItem;
                    baru.ItemAsalId = mutasi.ItemId;
                    baru.Qty = mutasi.Qty;
                    peta[kunci] = baru;
                    hasil.Add(baru);
                }
            }

            UrutkanSaldo(hasil);
            return hasil;
        }

        private static string KunciItem(string tipe, int itemId)
        {
            return tipe + "|" + itemId.ToString(System.Globalization.CultureInfo.InvariantCulture);
        }

        private static void UrutkanSaldo(List<BarisTransferStok> daftar)
        {
            daftar.Sort(delegate (BarisTransferStok kiri, BarisTransferStok kanan)
            {
                int banding = string.CompareOrdinal(kiri.TipeItem, kanan.TipeItem);

                if (banding != 0)
                {
                    return banding;
                }

                return kiri.ItemAsalId.CompareTo(kanan.ItemAsalId);
            });
        }

        private void ValidasiIdentitasTransfer(MySqlConnection koneksi,
            MySqlTransaction transaksi, TransferStok header, List<BarisTransferStok> detail)
        {
            List<int> katalogIds = new List<int>();
            foreach (BarisTransferStok baris in detail)
                if (baris.KatalogId.HasValue) katalogIds.Add(baris.KatalogId.Value);
            new ProductCatalogRepository().KunciDaftar(koneksi, transaksi, katalogIds);
            foreach (BarisTransferStok baris in detail)
            {
                string tipe = ValidasiTipe(baris.TipeItem);

                if (tipe == "product")
                {
                    if (!baris.ProdukTujuanId.HasValue || baris.ProdukTujuanId.Value <= 0 || !baris.KatalogId.HasValue)
                    {
                        throw new InvalidOperationException(
                            "Detail transfer produk belum memiliki mapping tujuan yang valid.");
                    }

                    ItemInventaris asal = inventoryRepository.AmbilItem(koneksi, transaksi,
                        header.CabangAsalId, "product", baris.ItemAsalId, false, false);
                    ItemInventaris tujuan = inventoryRepository.AmbilItem(koneksi, transaksi,
                        header.CabangTujuanId, "product", baris.ProdukTujuanId.Value, false, false);

                    if (asal == null || tujuan == null || asal.KatalogId != baris.KatalogId || tujuan.KatalogId != baris.KatalogId)
                    {
                        throw new InvalidOperationException(
                            "Produk asal atau tujuan transfer tidak ditemukan pada cabang yang tercatat.");
                    }
                }
                else
                {
                    if (baris.ProdukTujuanId.HasValue || baris.KatalogId.HasValue)
                    {
                        throw new InvalidOperationException(
                            "Detail bahan baku tidak boleh memiliki mapping produk tujuan.");
                    }

                    ItemInventaris bahan = inventoryRepository.AmbilItem(koneksi, transaksi,
                        header.CabangAsalId, "material", baris.ItemAsalId, false, false);

                    if (bahan == null)
                    {
                        throw new InvalidOperationException(
                            "Bahan baku transfer tidak ditemukan. Identitas item berubah.");
                    }
                }
            }
        }

        private static void ValidasiLedgerKirim(TransferStok header,
            List<BarisTransferStok> detail, List<MutasiInventaris> ledger)
        {
            Dictionary<string, decimal> jumlahDetail = new Dictionary<string, decimal>();

            foreach (BarisTransferStok baris in detail)
            {
                if (baris == null || baris.ItemAsalId <= 0)
                {
                    throw new InvalidOperationException("Rincian transfer tidak valid.");
                }

                string tipe = ValidasiTipe(baris.TipeItem);
                ValidasiQty(baris.Qty, tipe, "Qty rincian transfer");
                string kunci = KunciItem(tipe, baris.ItemAsalId);
                decimal ada;
                jumlahDetail.TryGetValue(kunci, out ada);
                jumlahDetail[kunci] = ada + baris.Qty;
            }

            Dictionary<string, decimal> jumlahLedger = new Dictionary<string, decimal>();

            foreach (MutasiInventaris mutasi in ledger)
            {
                if (mutasi.CabangId != header.CabangAsalId ||
                    mutasi.Arah != "out" || mutasi.Sumber != "transfer_out" ||
                    !mutasi.RefId.HasValue || mutasi.RefId.Value != header.Id ||
                    mutasi.NomorDokumen != header.NomorTransfer || mutasi.ItemId <= 0)
                {
                    throw new InvalidOperationException(
                        "Ledger pengiriman tidak konsisten sehingga transfer tidak dapat difinalisasi.");
                }

                string tipe = ValidasiTipe(mutasi.TipeItem);
                ValidasiQty(mutasi.Qty, tipe, "Qty ledger pengiriman");
                ValidasiStokSistem(mutasi.StokSebelum, tipe);
                ValidasiStokSistem(mutasi.StokSesudah, tipe);
                ValidasiBatasStok(mutasi.StokSebelum, tipe);
                ValidasiBatasStok(mutasi.StokSesudah, tipe);

                if (mutasi.StokSesudah != mutasi.StokSebelum - mutasi.Qty)
                {
                    throw new InvalidOperationException(
                        "Snapshot ledger pengiriman tidak konsisten. Finalisasi dibatalkan.");
                }

                string kunci = KunciItem(tipe, mutasi.ItemId);
                decimal ada;
                jumlahLedger.TryGetValue(kunci, out ada);
                jumlahLedger[kunci] = ada + mutasi.Qty;
            }

            if (jumlahDetail.Count != jumlahLedger.Count)
            {
                throw new InvalidOperationException(
                    "Ledger pengiriman tidak cocok dengan rincian transfer. Finalisasi dibatalkan.");
            }

            foreach (KeyValuePair<string, decimal> pasangan in jumlahDetail)
            {
                decimal nilai;

                if (!jumlahLedger.TryGetValue(pasangan.Key, out nilai) || nilai != pasangan.Value)
                {
                    throw new InvalidOperationException(
                        "Ledger pengiriman tidak cocok dengan rincian transfer. Finalisasi dibatalkan.");
                }
            }
        }

        private void KunciDuaCabang(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangA, int cabangB)
        {
            int kecil = Math.Min(cabangA, cabangB);
            int besar = Math.Max(cabangA, cabangB);
            inventoryRepository.KunciCabang(koneksi, transaksi, kecil);

            if (besar != kecil)
            {
                inventoryRepository.KunciCabang(koneksi, transaksi, besar);
            }
        }

        // ---------- Konteks dan otorisasi ----------

        private KonteksInventaris BukaKonteks(MySqlConnection koneksi, MySqlTransaction transaksi,
            User pengguna, bool kunci)
        {
            if (pengguna == null || pengguna.Id <= 0)
            {
                throw new InvalidOperationException("Sesi pengguna tidak valid. Silakan login ulang.");
            }

            KonteksInventaris konteks = inventoryRepository.AmbilKonteks(koneksi, transaksi,
                pengguna.Id, kunci);

            if (!konteks.Pengguna.IsActive)
            {
                throw new InvalidOperationException(
                    "Akun ini sedang tidak aktif sehingga tidak dapat mengakses inventaris.");
            }

            if (konteks.Pengguna.Role != "super_admin" &&
                konteks.Pengguna.Role != "branch_manager")
            {
                throw new InvalidOperationException(
                    "Anda tidak memiliki hak akses ke menu inventaris.");
            }

            return konteks;
        }

        private int TentukanCabang(KonteksInventaris konteks, int cabangId,
            MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            if (cabangId <= 0)
            {
                throw new InvalidOperationException("Cabang operasional wajib dipilih.");
            }

            if (konteks.Pengguna.Role == "branch_manager")
            {
                int operasional = ResolveCabangOperasional(konteks, koneksi, transaksi);

                if (cabangId != operasional)
                {
                    throw new InvalidOperationException(
                        "Anda hanya dapat mengakses cabang sendiri.");
                }

                return operasional;
            }

            if (!konteks.EnableMultiBranch)
            {
                int operasional = ResolveCabangOperasional(konteks, koneksi, transaksi);

                if (cabangId != operasional)
                {
                    throw new InvalidOperationException(
                        "Multi-cabang tidak aktif. Gunakan cabang operasional yang tersedia.");
                }

                return operasional;
            }

            if (!inventoryRepository.CabangAda(koneksi, transaksi, cabangId))
            {
                throw new InvalidOperationException("Cabang tidak ditemukan.");
            }

            return cabangId;
        }

        private int ResolveCabangOperasional(KonteksInventaris konteks,
            MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            User pengguna = konteks.Pengguna;

            if (pengguna.BranchId.HasValue && pengguna.BranchId.Value > 0 &&
                inventoryRepository.CabangAda(koneksi, transaksi, pengguna.BranchId.Value))
            {
                return pengguna.BranchId.Value;
            }

            if (pengguna.Role != "super_admin")
            {
                throw new InvalidOperationException(
                    "Akun ini belum memiliki cabang yang valid. Hubungi administrator.");
            }

            int? pusat = inventoryRepository.AmbilCabangPusat(koneksi, transaksi);

            if (pusat.HasValue)
            {
                return pusat.Value;
            }

            throw new InvalidOperationException(
                "Cabang operasional belum tersedia untuk akun ini. Hubungi administrator.");
        }

        private static List<CabangInventaris> SaringCabang(List<CabangInventaris> semua, int cabangId)
        {
            List<CabangInventaris> hasil = new List<CabangInventaris>();

            foreach (CabangInventaris cabang in semua)
            {
                if (cabang.Id == cabangId)
                {
                    hasil.Add(cabang);
                }
            }

            return hasil;
        }

        private static void ValidasiFlagBaca(KonteksInventaris konteks, string tipe)
        {
            if (tipe == "product" && !konteks.EnableRetail)
            {
                throw new InvalidOperationException("Modul retail tidak aktif pada konfigurasi ini.");
            }

            if (tipe == "material" && !konteks.EnableFnb)
            {
                throw new InvalidOperationException("Modul F&B tidak aktif pada konfigurasi ini.");
            }
        }

        private static void ValidasiFlagTulis(KonteksInventaris konteks, string tipe)
        {
            ValidasiFlagBaca(konteks, tipe);
        }

        private static void ValidasiModeLayar(KonteksInventaris konteks,
            PengaturanAplikasi modeLayar, string tipe)
        {
            if (modeLayar == null)
            {
                return;
            }

            bool layar = tipe == "product" ? modeLayar.EnableRetail : modeLayar.EnableFnb;
            bool tersimpan = tipe == "product" ? konteks.EnableRetail : konteks.EnableFnb;

            if (layar != tersimpan)
            {
                throw new InvalidOperationException(
                    "Konfigurasi aplikasi berubah. Silakan login ulang sebelum menyimpan stok.");
            }
        }

        private static void ValidasiMultiCabang(KonteksInventaris konteks)
        {
            if (!konteks.EnableMultiBranch)
            {
                throw new InvalidOperationException(
                    "Fitur multi-cabang tidak aktif. Silakan login ulang.");
            }
        }

        // ---------- Validasi nilai ----------

        private static string ValidasiTipe(string tipeItem)
        {
            string tipe = tipeItem == null ? "" : tipeItem.Trim();

            if (tipe != "product" && tipe != "material")
            {
                throw new InvalidOperationException("Tipe item harus product atau material.");
            }

            return tipe;
        }

        private static string ValidasiSumber(string sumber)
        {
            string nilai = sumber == null ? "" : sumber.Trim();

            if (nilai != "sale" && nilai != "restock" && nilai != "opname" &&
                nilai != "transfer_in" && nilai != "transfer_out" && nilai != "void" &&
                nilai != "transfer_cancel")
            {
                throw new InvalidOperationException("Sumber mutasi tidak dikenal.");
            }

            return nilai;
        }

        private static string ValidasiTeks(string teks, int batas, string label)
        {
            string nilai = teks == null ? "" : teks.Trim();

            if (nilai.Length > batas)
            {
                throw new InvalidOperationException(
                    label + " maksimal " + batas + " karakter.");
            }

            return nilai;
        }

        private static void ValidasiQty(decimal qty, string tipe, string label)
        {
            if (qty <= 0m)
            {
                throw new InvalidOperationException(label + " harus lebih dari 0.");
            }

            if (qty > BatasStok)
            {
                throw new InvalidOperationException(label + " melampaui batas stok yang dapat disimpan.");
            }

            if (tipe == "product" && decimal.Truncate(qty) != qty)
            {
                throw new InvalidOperationException(label + " produk harus bilangan bulat.");
            }

            if (tipe == "material" && decimal.Round(qty, 2) != qty)
            {
                throw new InvalidOperationException(label + " bahan maksimal 2 desimal.");
            }
        }

        private static void ValidasiStokFisik(decimal fisik, string tipe)
        {
            if (fisik < 0m)
            {
                throw new InvalidOperationException("Stok fisik tidak boleh negatif.");
            }

            if (fisik > BatasStok)
            {
                throw new InvalidOperationException("Stok fisik melampaui batas yang dapat disimpan.");
            }

            if (tipe == "product" && decimal.Truncate(fisik) != fisik)
            {
                throw new InvalidOperationException("Stok fisik produk harus bilangan bulat.");
            }

            if (tipe == "material" && decimal.Round(fisik, 2) != fisik)
            {
                throw new InvalidOperationException("Stok fisik bahan maksimal 2 desimal.");
            }
        }

        private static void ValidasiStokSistem(decimal stok, string tipe)
        {
            if (stok < 0m)
            {
                throw new InvalidOperationException("Stok sistem yang terlihat tidak valid.");
            }

            if (tipe == "product" && decimal.Truncate(stok) != stok)
            {
                throw new InvalidOperationException("Stok sistem produk harus bilangan bulat.");
            }

            if (tipe == "material" && decimal.Round(stok, 2) != stok)
            {
                throw new InvalidOperationException("Stok sistem bahan maksimal 2 desimal.");
            }
        }

        private static void ValidasiBatasStok(decimal stok, string tipe)
        {
            if (stok < 0m)
            {
                throw new InvalidOperationException("Saldo akhir tidak boleh negatif.");
            }

            if (stok > BatasStok)
            {
                throw new InvalidOperationException(
                    "Saldo akhir melampaui batas 99.999.999,99.");
            }

            if (tipe == "product" && stok > BatasStokRetail)
            {
                throw new InvalidOperationException(
                    "Saldo produk retail maksimal 99.999.999.");
            }
        }

        private static void ValidasiHarga(decimal harga)
        {
            if (harga < 0m || harga > BatasHarga)
            {
                throw new InvalidOperationException(
                    "Harga beli harus antara 0 dan 9.999.999.999,99.");
            }

            if (decimal.Round(harga, 2) != harga)
            {
                throw new InvalidOperationException("Harga beli maksimal 2 desimal.");
            }
        }

        // ---------- Hasil dan transaksi ----------

        private static HasilInventaris Sukses(string pesan, int? transferId, string nomorDokumen)
        {
            HasilInventaris hasil = new HasilInventaris();
            hasil.Berhasil = true;
            hasil.Pesan = pesan;
            hasil.TransferId = transferId;
            hasil.NomorDokumen = nomorDokumen;
            return hasil;
        }

        private static HasilInventaris Gagal(string pesan)
        {
            HasilInventaris hasil = new HasilInventaris();
            hasil.Berhasil = false;
            hasil.Pesan = pesan;
            return hasil;
        }

        private static HasilInventaris GagalDatabase()
        {
            return Gagal("Terjadi kesalahan database saat menyimpan. " +
                "Periksa riwayat sebelum mencoba lagi.");
        }

        // Satu koneksi + satu transaksi per aksi tulis, termasuk penanganan error terpilih.
        private HasilInventaris JalankanTulis(string label,
            Func<MySqlConnection, MySqlTransaction, HasilInventaris> proses)
        {
            MySqlConnection koneksi = null;
            MySqlTransaction transaksi = null;

            try
            {
                koneksi = KoneksiDB.GetConnection();
                koneksi.Open();
                transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted);

                HasilInventaris hasil = proses(koneksi, transaksi);

                if (!hasil.Berhasil)
                {
                    RollbackAman(transaksi);
                    return hasil;
                }

                return CommitAman(transaksi, hasil);
            }
            catch (InvalidOperationException ex)
            {
                RollbackAman(transaksi);
                Debug.WriteLine(label + " ditolak: " + ex.Message);
                return Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                RollbackAman(transaksi);
                Debug.WriteLine(label + " gagal (SQL): " + ex.Message);
                return GagalDatabase();
            }
            catch (ConfigurationErrorsException ex)
            {
                RollbackAman(transaksi);
                Debug.WriteLine(label + " gagal (konfigurasi): " + ex.Message);
                return Gagal("Konfigurasi database tidak ditemukan. Hubungi administrator.");
            }
            finally
            {
                if (transaksi != null)
                {
                    transaksi.Dispose();
                }

                if (koneksi != null)
                {
                    koneksi.Dispose();
                }
            }
        }

        private static HasilInventaris CommitAman(MySqlTransaction transaksi,
            HasilInventaris hasil)
        {
            try
            {
                transaksi.Commit();
                return hasil;
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Commit tidak pasti: " + ex.Message);
                return Gagal("Koneksi terputus saat menyimpan. Hasil belum pasti; " +
                    "periksa riwayat atau daftar transfer sebelum mengulang.");
            }
        }

        private static void RollbackAman(MySqlTransaction transaksi)
        {
            if (transaksi == null)
            {
                return;
            }

            try
            {
                transaksi.Rollback();
            }
            catch (MySqlException ex)
            {
                Debug.WriteLine("Rollback gagal (SQL): " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Debug.WriteLine("Rollback gagal (state): " + ex.Message);
            }
        }
    }
}
