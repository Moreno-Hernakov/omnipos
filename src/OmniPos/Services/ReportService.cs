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

        public ReportService()
        {
            reportRepository = new ReportRepository();
        }

        // ---------- Laporan ----------
        public LaporanHasil AmbilPenjualan(LaporanFilter filter, User pengguna)
        {
            PastikanBolehLaporan(pengguna);
            LaporanFilter f = Normalisasi(filter, JENIS_PENJUALAN);
            int? branchId = ResolveBranch(f, pengguna);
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
            PastikanBolehLaporan(pengguna);
            LaporanFilter f = Normalisasi(filter, JENIS_LABA_KOTOR);
            int? branchId = ResolveBranch(f, pengguna);
            DateTime dari = f.Dari.Date;
            DateTime sampaiAkhir = f.Sampai.Date.AddDays(1);

            DataTable mentah = reportRepository.AmbilLabaKotorBaris(dari, sampaiAkhir, branchId);

            // Group per produk (kontrak kolom 06 §9.2). Total dihitung di C#.
            Dictionary<string, string> kategori = new Dictionary<string, string>();
            Dictionary<string, decimal> qty = new Dictionary<string, decimal>();
            Dictionary<string, decimal> omzet = new Dictionary<string, decimal>();
            Dictionary<string, decimal> hpp = new Dictionary<string, decimal>();
            List<string> urutan = new List<string>();

            foreach (DataRow baris in mentah.Rows)
            {
                string nama = baris["nama_produk"].ToString();
                string kat = baris["nama_kategori"].ToString();

                if (!qty.ContainsKey(nama))
                {
                    qty[nama] = 0m;
                    omzet[nama] = 0m;
                    hpp[nama] = 0m;
                    kategori[nama] = kat;
                    urutan.Add(nama);
                }

                qty[nama] += KeDecimal(baris["qty"]);
                omzet[nama] += KeDecimal(baris["omzet"]);
                hpp[nama] += KeDecimal(baris["hpp"]);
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

            foreach (string nama in urutan)
            {
                decimal nilaiOmzet = Bulat(omzet[nama]);
                decimal nilaiHpp = Bulat(hpp[nama]);
                decimal laba = Bulat(nilaiOmzet - nilaiHpp);
                decimal margin = nilaiOmzet == 0m ? 0m : Bulat(laba / nilaiOmzet * 100m);

                DataRow baris = data.NewRow();
                baris["nama_produk"] = nama;
                baris["nama_kategori"] = kategori[nama];
                baris["qty_terjual"] = Bulat(qty[nama]);
                baris["omzet"] = nilaiOmzet;
                baris["hpp"] = nilaiHpp;
                baris["laba_kotor"] = laba;
                baris["margin_persen"] = margin;
                data.Rows.Add(baris);

                totalOmzet += nilaiOmzet;
                totalHpp += nilaiHpp;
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
            PastikanBolehLaporan(pengguna);
            LaporanFilter f = Normalisasi(filter, JENIS_MUTASI_STOK);
            int? branchId = ResolveBranch(f, pengguna);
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
            PastikanBolehRekapShift(pengguna);
            LaporanFilter f = Normalisasi(filter, JENIS_REKAP_SHIFT);
            int? branchId = ResolveBranch(f, pengguna);
            int? userId = ResolveKasirRekapShift(f, pengguna);
            DateTime dari = f.Dari.Date;
            DateTime sampaiAkhir = f.Sampai.Date.AddDays(1);

            DataTable data = reportRepository.AmbilRekapShift(dari, sampaiAkhir, branchId, userId);
            return BentukHasilRekapShift(f, data);
        }

        public LaporanHasil AmbilRekapShiftById(int shiftId, LaporanFilter filter, User pengguna)
        {
            PastikanBolehRekapShift(pengguna);

            if (shiftId <= 0)
            {
                throw new InvalidOperationException("Data shift tidak valid.");
            }

            LaporanFilter f = Normalisasi(filter, JENIS_REKAP_SHIFT);
            int? branchId = ResolveBranch(f, pengguna);
            int? userId = ResolveKasirRekapShift(f, pengguna);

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
            PastikanBolehLaporan(pengguna);
            LaporanFilter f = Normalisasi(filter, "dashboard");
            int? branchId = ResolveBranch(f, pengguna);
            string urutan = f.UrutanDashboard == "omzet" ? "omzet" : "qty";
            return reportRepository.AmbilProdukTerlaris(f.Dari.Date, f.Sampai.Date.AddDays(1), branchId, urutan, 10);
        }

        // ---------- Pilihan filter ----------
        public List<Cabang> AmbilCabang(User pengguna)
        {
            return reportRepository.AmbilCabang();
        }

        public List<User> AmbilKasir(User pengguna)
        {
            PastikanBolehLaporan(pengguna);
            int? branchId = pengguna.Role == "super_admin" ? (int?)null : pengguna.BranchId;
            return reportRepository.AmbilKasir(branchId);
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
        private void PastikanBolehLaporan(User pengguna)
        {
            if (pengguna == null)
            {
                throw new InvalidOperationException("Pengguna tidak dikenali.");
            }

            if (pengguna.Role != "super_admin" && pengguna.Role != "branch_manager")
            {
                throw new InvalidOperationException("Anda tidak memiliki hak akses laporan.");
            }

            if (pengguna.Role == "branch_manager" && (!pengguna.BranchId.HasValue || pengguna.BranchId.Value <= 0))
            {
                throw new InvalidOperationException("Cabang pengguna tidak tersedia. Hubungi Super Admin.");
            }
        }

        private void PastikanBolehRekapShift(User pengguna)
        {
            if (pengguna == null)
            {
                throw new InvalidOperationException("Pengguna tidak dikenali.");
            }

            if (pengguna.Role != "super_admin"
                && pengguna.Role != "branch_manager"
                && pengguna.Role != "cashier")
            {
                throw new InvalidOperationException("Anda tidak memiliki hak akses rekap shift.");
            }

            if (pengguna.Role != "super_admin" && (!pengguna.BranchId.HasValue || pengguna.BranchId.Value <= 0))
            {
                throw new InvalidOperationException("Cabang pengguna tidak tersedia. Hubungi Super Admin.");
            }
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
