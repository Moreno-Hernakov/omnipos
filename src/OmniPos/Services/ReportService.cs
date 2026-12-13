using System;
using System.Collections.Generic;
using System.Data;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    // Aturan bisnis laporan (T-30). Query parameterized di repository; total dihitung di C#.
    public class ReportService
    {
        public const string JENIS_PENJUALAN = "penjualan";
        public const string JENIS_LABA_KOTOR = "laba_kotor";
        public const string JENIS_MUTASI_STOK = "mutasi_stok";
        public const string JENIS_REKAP_SHIFT = "rekap_shift";

        private readonly ReportRepository reportRepository;
        private readonly UserRepository userRepository;

        public ReportService()
        {
            reportRepository = new ReportRepository();
            userRepository = new UserRepository();
        }

        // ---------- Laporan ----------
        public LaporanHasil AmbilPenjualan(LaporanFilter filter, User pengguna)
        {
            User aktif = PastikanBolehLaporan(pengguna);
            LaporanFilter f = Normalisasi(filter, JENIS_PENJUALAN);
            int? branchId = ResolveBranch(f, aktif);
            DateTime dari = f.Dari.Date;
            DateTime sampaiAkhir = f.Sampai.Date.AddDays(1);

            DataTable data = reportRepository.AmbilPenjualan(
                dari, sampaiAkhir, branchId, f.UserId, NullIfSemua(f.Status), NullIfSemua(f.TipeBayar));

            LaporanHasil hasil = new LaporanHasil();
            hasil.Jenis = JENIS_PENJUALAN;
            hasil.Filter = f;
            hasil.Data = data;

            decimal totalSubtotal = 0m;
            decimal totalDiskon = 0m;
            decimal totalPajak = 0m;
            decimal totalAkhir = 0m;

            foreach (DataRow baris in data.Rows)
            {
                totalSubtotal += KeDecimal(baris["subtotal"]);
                totalDiskon += KeDecimal(baris["diskon"]);
                totalPajak += KeDecimal(baris["pajak"]);
                totalAkhir += KeDecimal(baris["total_akhir"]);
            }

            hasil.Totals["jumlah_nota"] = data.Rows.Count;
            hasil.Totals["total_subtotal"] = Bulat(totalSubtotal);
            hasil.Totals["total_diskon"] = Bulat(totalDiskon);
            hasil.Totals["total_pajak"] = Bulat(totalPajak);
            hasil.Totals["total_akhir"] = Bulat(totalAkhir);
            return hasil;
        }

        public LaporanHasil AmbilLabaKotor(LaporanFilter filter, User pengguna)
        {
            User aktif = PastikanBolehLaporan(pengguna);
            LaporanFilter f = Normalisasi(filter, JENIS_LABA_KOTOR);
            int? branchId = ResolveBranch(f, aktif);
            DateTime dari = f.Dari.Date;
            DateTime sampaiAkhir = f.Sampai.Date.AddDays(1);

            DataTable mentah = reportRepository.AmbilLabaKotorBaris(dari, sampaiAkhir, branchId);

            // Group per identitas produk (product_id), bukan nama tampilan. Dua produk
            // dengan nama sama tetapi kode berbeda tetap menjadi baris terpisah (Valen).
            Dictionary<int, string> kode = new Dictionary<int, string>();
            Dictionary<int, string> nama = new Dictionary<int, string>();
            Dictionary<int, string> kategori = new Dictionary<int, string>();
            Dictionary<int, decimal> qty = new Dictionary<int, decimal>();
            Dictionary<int, decimal> omzet = new Dictionary<int, decimal>();
            Dictionary<int, decimal> hpp = new Dictionary<int, decimal>();
            List<int> urutan = new List<int>();

            foreach (DataRow baris in mentah.Rows)
            {
                int productId = Convert.ToInt32(baris["product_id"]);

                if (!qty.ContainsKey(productId))
                {
                    qty[productId] = 0m;
                    omzet[productId] = 0m;
                    hpp[productId] = 0m;
                    nama[productId] = baris["nama_produk"].ToString();
                    kode[productId] = baris["kode_item"].ToString();
                    kategori[productId] = baris["nama_kategori"].ToString();
                    urutan.Add(productId);
                }

                qty[productId] += KeDecimal(baris["qty"]);
                omzet[productId] += KeDecimal(baris["omzet"]);
                hpp[productId] += KeDecimal(baris["hpp"]);
            }

            // Nama yang dipakai lebih dari satu produk diberi kode agar tidak tampak duplikat.
            Dictionary<string, int> jumlahNama = new Dictionary<string, int>();
            foreach (int productId in urutan)
            {
                string namaProduk = nama[productId];
                if (jumlahNama.ContainsKey(namaProduk))
                {
                    jumlahNama[namaProduk]++;
                }
                else
                {
                    jumlahNama[namaProduk] = 1;
                }
            }

            DataTable data = new DataTable();
            data.Columns.Add("nama_produk", typeof(string));
            data.Columns.Add("nama_kategori", typeof(string));
            data.Columns.Add("qty_terjual", typeof(decimal));
            data.Columns.Add("omzet", typeof(decimal));
            data.Columns.Add("hpp", typeof(decimal));
            data.Columns.Add("laba_kotor", typeof(decimal));
            data.Columns.Add("margin_persen", typeof(decimal));

            decimal totalOmzet = 0m;
            decimal totalHpp = 0m;
            decimal totalOmzetMentah = 0m;

            for (int i = 0; i < urutan.Count; i++)
            {
                totalOmzetMentah += omzet[urutan[i]];
            }

            foreach (int productId in urutan)
            {
                decimal nilaiOmzet = Bulat(omzet[productId]);
                decimal nilaiHpp = Bulat(hpp[productId]);
                decimal laba = Bulat(nilaiOmzet - nilaiHpp);
                decimal margin = nilaiOmzet == 0m ? 0m : Bulat(laba / nilaiOmzet * 100m);

                string namaTampil = nama[productId];
                if (jumlahNama[namaTampil] > 1 && !string.IsNullOrEmpty(kode[productId]))
                {
                    namaTampil = namaTampil + " (" + kode[productId] + ")";
                }

                DataRow baris = data.NewRow();
                baris["nama_produk"] = namaTampil;
                baris["nama_kategori"] = kategori[productId];
                baris["qty_terjual"] = Bulat(qty[productId]);
                baris["omzet"] = nilaiOmzet;
                baris["hpp"] = nilaiHpp;
                baris["laba_kotor"] = laba;
                baris["margin_persen"] = margin;
                data.Rows.Add(baris);

                totalOmzet += nilaiOmzet;
                totalHpp += nilaiHpp;
            }

            // Selisih pembulatan per produk dialokasikan ke baris omzet terbesar agar
            // total omzet laporan sama persis dengan dpp header (subtotal - diskon).
            decimal selisihOmzet = Bulat(totalOmzetMentah) - totalOmzet;
            if (data.Rows.Count > 0 && selisihOmzet != 0m)
            {
                int barisTerbesar = 0;
                decimal omzetTerbesar = Convert.ToDecimal(data.Rows[0]["omzet"]);
                for (int i = 1; i < data.Rows.Count; i++)
                {
                    decimal nilai = Convert.ToDecimal(data.Rows[i]["omzet"]);
                    if (nilai > omzetTerbesar)
                    {
                        omzetTerbesar = nilai;
                        barisTerbesar = i;
                    }
                }

                DataRow baris = data.Rows[barisTerbesar];
                decimal omzetBaru = Convert.ToDecimal(baris["omzet"]) + selisihOmzet;
                decimal labaBaru = Bulat(omzetBaru - Convert.ToDecimal(baris["hpp"]));
                baris["omzet"] = omzetBaru;
                baris["laba_kotor"] = labaBaru;
                baris["margin_persen"] = omzetBaru == 0m ? 0m : Bulat(labaBaru / omzetBaru * 100m);
                totalOmzet += selisihOmzet;
            }

            // Urutan produk terlaris omzet seperti contoh; tetap deterministik.
            DataView view = data.DefaultView;
            view.Sort = "omzet DESC, nama_produk ASC";
            DataTable urut = view.ToTable();

            decimal totalLaba = Bulat(totalOmzet - totalHpp);

            LaporanHasil hasil = new LaporanHasil();
            hasil.Jenis = JENIS_LABA_KOTOR;
            hasil.Filter = f;
            hasil.Data = urut;
            hasil.Totals["total_omzet"] = Bulat(totalOmzet);
            hasil.Totals["total_hpp"] = Bulat(totalHpp);
            hasil.Totals["total_laba_kotor"] = totalLaba;
            hasil.Totals["margin_total_persen"] = totalOmzet == 0m ? 0m : Bulat(totalLaba / totalOmzet * 100m);
            return hasil;
        }

        public LaporanHasil AmbilMutasiStok(LaporanFilter filter, User pengguna)
        {
            User aktif = PastikanBolehLaporan(pengguna);
            LaporanFilter f = Normalisasi(filter, JENIS_MUTASI_STOK);
            int? branchId = ResolveBranch(f, aktif);
            DateTime dari = f.Dari.Date;
            DateTime sampaiAkhir = f.Sampai.Date.AddDays(1);

            DataTable data = reportRepository.AmbilMutasiStok(
                dari, sampaiAkhir, branchId, NullIfSemua(f.TipeItem), NullIfSemua(f.Sumber));

            LaporanHasil hasil = new LaporanHasil();
            hasil.Jenis = JENIS_MUTASI_STOK;
            hasil.Filter = f;
            hasil.Data = data;

            decimal totalMasuk = 0m;
            decimal totalKeluar = 0m;

            foreach (DataRow baris in data.Rows)
            {
                totalMasuk += KeDecimal(baris["masuk"]);
                totalKeluar += KeDecimal(baris["keluar"]);
            }

            hasil.Totals["total_masuk"] = Bulat(totalMasuk);
            hasil.Totals["total_keluar"] = Bulat(totalKeluar);
            return hasil;
        }

        public LaporanHasil AmbilRekapShift(LaporanFilter filter, User pengguna)
        {
            User aktif = PastikanBolehRekapShift(pengguna);
            LaporanFilter f = Normalisasi(filter, JENIS_REKAP_SHIFT);
            int? branchId = ResolveBranch(f, aktif);
            int? userId = ResolveKasirRekapShift(f, aktif);
            DateTime dari = f.Dari.Date;
            DateTime sampaiAkhir = f.Sampai.Date.AddDays(1);

            DataTable data = reportRepository.AmbilRekapShift(dari, sampaiAkhir, branchId, userId);
            return BentukHasilRekapShift(f, data);
        }

        public LaporanHasil AmbilRekapShiftById(int shiftId, LaporanFilter filter, User pengguna)
        {
            User aktif = PastikanBolehRekapShift(pengguna);

            if (shiftId <= 0)
            {
                throw new InvalidOperationException("Data shift tidak valid.");
            }

            LaporanFilter f = Normalisasi(filter, JENIS_REKAP_SHIFT);
            int? branchId = ResolveBranch(f, aktif);
            int? userId = ResolveKasirRekapShift(f, aktif);

            DataTable data = reportRepository.AmbilRekapShiftById(shiftId, branchId, userId);
            return BentukHasilRekapShift(f, data);
        }

        private int? ResolveKasirRekapShift(LaporanFilter f, User pengguna)
        {
            if (pengguna.Role == "cashier")
            {
                f.UserId = pengguna.Id;
                if (string.IsNullOrEmpty(f.NamaKasir))
                {
                    f.NamaKasir = pengguna.NamaLengkap;
                }

                return pengguna.Id;
            }

            return f.UserId;
        }

        private LaporanHasil BentukHasilRekapShift(LaporanFilter f, DataTable data)
        {
            LaporanHasil hasil = new LaporanHasil();
            hasil.Jenis = JENIS_REKAP_SHIFT;
            hasil.Filter = f;
            hasil.Data = data;

            decimal totalModal = 0m;
            decimal totalSistem = 0m;
            decimal totalFisik = 0m;

            foreach (DataRow baris in data.Rows)
            {
                totalModal += KeDecimal(baris["modal_awal"]);
                totalSistem += KeDecimal(baris["uang_sistem"]);
                totalFisik += KeDecimal(baris["uang_fisik"]);
            }

            hasil.Totals["total_modal_awal"] = Bulat(totalModal);
            hasil.Totals["total_uang_sistem"] = Bulat(totalSistem);
            hasil.Totals["total_uang_fisik"] = Bulat(totalFisik);
            hasil.Totals["total_selisih"] = Bulat(totalFisik - totalSistem);
            return hasil;
        }

        // Dispatcher tunggal untuk UI.
        public LaporanHasil Ambil(LaporanFilter filter, User pengguna)
        {
            string jenis = filter == null ? "" : (filter.Jenis ?? "");

            switch (jenis)
            {
                case JENIS_LABA_KOTOR:
                    return AmbilLabaKotor(filter, pengguna);
                case JENIS_MUTASI_STOK:
                    return AmbilMutasiStok(filter, pengguna);
                case JENIS_REKAP_SHIFT:
                    return AmbilRekapShift(filter, pengguna);
                default:
                    return AmbilPenjualan(filter, pengguna);
            }
        }

        // ---------- Dashboard (T-33) ----------
        public List<ProdukTerlaris> AmbilDashboardProdukTerlaris(LaporanFilter filter, User pengguna)
        {
            User aktif = PastikanBolehLaporan(pengguna);
            LaporanFilter f = Normalisasi(filter, "dashboard");
            int? branchId = ResolveBranch(f, aktif);
            string urutan = f.UrutanDashboard == "omzet" ? "omzet" : "qty";
            List<ProdukTerlaris> hasil = reportRepository.AmbilProdukTerlaris(
                f.Dari.Date, f.Sampai.Date.AddDays(1), branchId, urutan, 10);

            // Produk berbeda dengan nama sama ditandai kode agar tidak terlihat duplikat.
            Dictionary<string, int> jumlahNama = new Dictionary<string, int>();
            for (int i = 0; i < hasil.Count; i++)
            {
                string nama = hasil[i].NamaProduk ?? "";
                if (jumlahNama.ContainsKey(nama))
                {
                    jumlahNama[nama]++;
                }
                else
                {
                    jumlahNama[nama] = 1;
                }
            }

            for (int i = 0; i < hasil.Count; i++)
            {
                string nama = hasil[i].NamaProduk ?? "";
                if (jumlahNama[nama] > 1 && !string.IsNullOrEmpty(hasil[i].KodeItem))
                {
                    hasil[i].NamaProduk = nama + " (" + hasil[i].KodeItem + ")";
                }
            }

            return hasil;
        }

        // ---------- Pilihan filter ----------
        public List<Cabang> AmbilCabang(User pengguna)
        {
            return reportRepository.AmbilCabang();
        }

        public List<User> AmbilKasir(User pengguna)
        {
            User aktif = PastikanBolehLaporan(pengguna);
            int? branchId = aktif.Role == "super_admin" ? (int?)null : aktif.BranchId;
            return reportRepository.AmbilKasir(branchId);
        }

        // Dipakai UI agar label filter (role/cabang) ikut state DB terbaru saat refresh.
        public User AmbilPenggunaTerkini(User pengguna)
        {
            return AmbilPenggunaAktif(pengguna);
        }

        // Identitas toko untuk header laporan PDF (app_config).
        public TokoInfo AmbilIdentitasToko()
        {
            PengaturanRepository pengaturanRepository = new PengaturanRepository();
            Dictionary<string, string> data = pengaturanRepository.AmbilSemua();

            TokoInfo toko = new TokoInfo();
            toko.NamaToko = AmbilTeks(data, "business_name");
            toko.Alamat = AmbilTeks(data, "business_address");
            toko.Telepon = AmbilTeks(data, "business_phone");
            return toko;
        }

        private static string AmbilTeks(Dictionary<string, string> data, string kunci)
        {
            string nilai;
            if (data.TryGetValue(kunci, out nilai) && nilai != null)
            {
                return nilai;
            }

            return "";
        }

        public bool BolehPilihCabang(User pengguna, bool enableMultiBranch)
        {
            return pengguna != null && pengguna.Role == "super_admin" && enableMultiBranch;
        }

        // ---------- helper ----------
        // Hak akses dibaca ulang dari database setiap laporan dimuat. Sesi lama tidak boleh
        // memakai role/cabang/status aktif yang sudah basi (Valen, penting).
        private User AmbilPenggunaAktif(User pengguna)
        {
            if (pengguna == null)
            {
                throw new InvalidOperationException("Pengguna tidak dikenali.");
            }

            User terbaru = userRepository.CariBerdasarkanId(pengguna.Id);
            if (terbaru == null)
            {
                throw new InvalidOperationException("Akun pengguna tidak ditemukan. Silakan login ulang.");
            }

            if (!terbaru.IsActive)
            {
                throw new InvalidOperationException("Akun Anda sudah dinonaktifkan. Hubungi Super Admin.");
            }

            return terbaru;
        }

        private User PastikanBolehLaporan(User pengguna)
        {
            User aktif = AmbilPenggunaAktif(pengguna);

            if (aktif.Role != "super_admin" && aktif.Role != "branch_manager")
            {
                throw new InvalidOperationException("Anda tidak memiliki hak akses laporan.");
            }

            if (aktif.Role == "branch_manager" && (!aktif.BranchId.HasValue || aktif.BranchId.Value <= 0))
            {
                throw new InvalidOperationException("Cabang pengguna tidak tersedia. Hubungi Super Admin.");
            }

            return aktif;
        }

        private User PastikanBolehRekapShift(User pengguna)
        {
            User aktif = AmbilPenggunaAktif(pengguna);

            if (aktif.Role != "super_admin"
                && aktif.Role != "branch_manager"
                && aktif.Role != "cashier")
            {
                throw new InvalidOperationException("Anda tidak memiliki hak akses rekap shift.");
            }

            if (aktif.Role != "super_admin" && (!aktif.BranchId.HasValue || aktif.BranchId.Value <= 0))
            {
                throw new InvalidOperationException("Cabang pengguna tidak tersedia. Hubungi Super Admin.");
            }

            return aktif;
        }

        private int? ResolveBranch(LaporanFilter filter, User pengguna)
        {
            if (pengguna.Role == "super_admin")
            {
                return filter.BranchId;
            }

            // Branch Manager terkunci ke cabangnya sendiri.
            return pengguna.BranchId;
        }

        private LaporanFilter Normalisasi(LaporanFilter filter, string jenis)
        {
            LaporanFilter hasil = filter ?? new LaporanFilter();
            if (string.IsNullOrEmpty(hasil.Jenis))
            {
                hasil.Jenis = jenis;
            }

            DateTime dari = hasil.Dari;
            DateTime sampai = hasil.Sampai;

            if (sampai < dari)
            {
                hasil.Dari = sampai.Date;
                hasil.Sampai = dari.Date;
            }
            else
            {
                hasil.Dari = dari.Date;
                hasil.Sampai = sampai.Date;
            }

            return hasil;
        }

        private static string NullIfSemua(string nilai)
        {
            if (string.IsNullOrEmpty(nilai) || nilai == "Semua")
            {
                return null;
            }

            return nilai;
        }

        private static decimal KeDecimal(object nilai)
        {
            if (nilai == null || nilai == DBNull.Value)
            {
                return 0m;
            }

            return Convert.ToDecimal(nilai);
        }

        private static decimal Bulat(decimal nilai)
        {
            return Math.Round(nilai, 2, MidpointRounding.AwayFromZero);
        }
    }
}
