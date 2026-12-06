using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using FastReport;
using FastReport.Export.PdfSimple;
using FastReport.Utils;
using OmniPos.Models;

namespace OmniPos.Reports
{
    // T-31: empat template .frx (dibuat dari kode) + PDF A4 FastReport. Tanpa designer.
    // Kontrak kolom & parameter total: 06-SPESIFIKASI.md lampiran 9.2.
    public static class Laporan
    {
        public const string JENIS_PENJUALAN = "penjualan";
        public const string JENIS_LABA_KOTOR = "laba_kotor";
        public const string JENIS_MUTASI_STOK = "mutasi_stok";
        public const string JENIS_REKAP_SHIFT = "rekap_shift";

        private const float KERTAS_LEBAR = 210f;
        private const float KERTAS_TINGGI = 297f;
        private const float MARGIN = 15f;

        // Koordinat objek FastReport memakai piksel (96 dpi), bukan mm. PaperWidth/margin tetap mm.
        private static readonly float MM = Units.Millimeters;
        private static readonly float LEBAR_ISI = (KERTAS_LEBAR - (MARGIN * 2f)) * MM;

        private static readonly Font FONT_JUDUL = new Font("Segoe UI", 12f, FontStyle.Bold);
        private static readonly Font FONT_HEADER = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        private static readonly Font FONT_ISI = new Font("Segoe UI", 7f, FontStyle.Regular);
        private static readonly Font FONT_KECIL = new Font("Segoe UI", 7f, FontStyle.Regular);

        // Tinggi baris kerangka header (mm -> piksel), total 21 mm (mockup 08 §11.2).
        private static readonly float TINGGI_BARIS1 = 7f * MM;
        private static readonly float TINGGI_BARIS2 = 4.5f * MM;
        private static readonly float TINGGI_BARIS3 = 4.5f * MM;
        private static readonly float TINGGI_FILTER = 5f * MM;
        private static readonly float TINGGI_HEADER = TINGGI_BARIS1 + TINGGI_BARIS2 + TINGGI_BARIS3 + TINGGI_FILTER;

        // ---------- API utama ----------
        public static string Cetak(LaporanHasil hasil, TokoInfo toko)
        {
            if (hasil == null)
            {
                throw new ArgumentNullException("hasil");
            }

            string jenis = hasil.Jenis ?? JENIS_PENJUALAN;
            string templatePath = PastikanTemplate(jenis);
            string folder = FolderLaporan();
            string namaFile = "Laporan_" + jenis + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
            string outputPath = Path.Combine(folder, namaFile);

            DataTable tabelPdf = BuatTabelPdf(hasil);
            string judul = JudulLaporan(jenis);
            string periode = PeriodeTeks(hasil.Filter);
            string filter = FilterTeks(jenis, hasil.Filter);
            string dicetak = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            string barisTotal = BarisTotal(jenis, hasil);

            using (Report report = new Report())
            {
                SiapkanAssemblyFastReport(report);
                report.Load(templatePath);
                report.RegisterData(tabelPdf, jenis);

                // RegisterData membuat data source nonaktif; DataBand hanya mencetak 1 baris
                // (atau nol) kalau tidak diaktifkan. Ini wajib sebelum Prepare.
                FastReport.Data.DataSourceBase sumber = report.GetDataSource(jenis);
                if (sumber != null)
                {
                    sumber.Enabled = true;
                }

                DataBand dataBand = (DataBand)report.FindObject("Data1");
                if (dataBand != null)
                {
                    dataBand.DataSource = sumber;
                }

                // Header/footer lewat parameter.
                report.SetParameterValue("p_nama_toko", toko == null ? "" : toko.NamaToko);
                report.SetParameterValue("p_alamat_toko", toko == null ? "" : toko.Alamat);
                report.SetParameterValue("p_telepon_toko", toko == null ? "" : toko.Telepon);
                report.SetParameterValue("p_judul", judul);
                report.SetParameterValue("p_periode", periode);
                report.SetParameterValue("p_filter", filter);
                report.SetParameterValue("p_dicetak", dicetak);
                report.SetParameterValue("p_total", barisTotal);

                // TotalPages butuh dua pass (FastReport); tanpa ini footer menulis 0.
                report.DoublePass = true;
                report.Prepare();

                PDFSimpleExport export = new PDFSimpleExport();
                report.Export(export, outputPath);
            }

            try
            {
                Process.Start(outputPath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Gagal membuka PDF otomatis: " + ex.Message);
            }

            return outputPath;
        }

        // ---------- Template .frx ----------
        public static string PastikanTemplate(string jenis)
        {
            string folder = FolderTemplates();
            string path = Path.Combine(folder, jenis + ".frx");
            BuatTemplate(jenis, path);
            return path;
        }

        private static string FolderTemplates()
        {
            string folder = Path.Combine(Application.StartupPath, "Reports");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            return folder;
        }

        private static string FolderLaporan()
        {
            string folder = Path.Combine(Application.StartupPath, "Laporan");
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            return folder;
        }

        public static void BuatTemplate(string jenis, string path)
        {
            string[] kolom = KolomKontrak(jenis);
            float[] lebar = NormalisasiLebar(LebarKolom(jenis), LEBAR_ISI);
            bool[] kanan = RataKanan(jenis);

            using (Report report = new Report())
            {
                SiapkanAssemblyFastReport(report);
                ReportPage page = new ReportPage();
                page.Name = "Page1";
                page.PaperWidth = KERTAS_LEBAR;
                page.PaperHeight = KERTAS_TINGGI;
                page.LeftMargin = MARGIN; page.RightMargin = MARGIN; page.TopMargin = MARGIN; page.BottomMargin = MARGIN;
                report.Pages.Add(page);

                // --- PageHeaderBand: identitas toko, judul, periode, filter (berulang tiap halaman) ---
                PageHeaderBand pageHeader = new PageHeaderBand();
                pageHeader.Name = "PageHeader1";
                pageHeader.Height = TINGGI_HEADER;
                pageHeader.PrintOnBottom = false;
                BuatHeader(pageHeader, LEBAR_ISI);
                page.Bands.Add(pageHeader);

                // --- DataHeaderBand + DataBand ---
                // Tinggi baris tetap: CanGrow pada DataBand membuat FastReport tidak
                // memindahkan baris terakhir ke halaman berikutnya sehingga menimpa footer.
                float tinggiBaris = TinggiBaris(jenis) * MM;

                DataBand data = new DataBand();
                data.Name = "Data1";
                data.Height = tinggiBaris;

                DataHeaderBand dataHeader = new DataHeaderBand();
                dataHeader.Name = "DataHeader1";
                dataHeader.Height = 9f * MM;
                dataHeader.Repeated = true;
                dataHeader.CanGrow = false;
                BuatKolom(dataHeader, kolom, lebar, kanan, LEBAR_ISI);
                data.Header = dataHeader;

                // Baris data: satu TextObject per kolom.
                float x = 0f;
                for (int i = 0; i < kolom.Length; i++)
                {
                    TextObject sel = new TextObject();
                    sel.Name = "data_" + i;
                    sel.Text = "[" + jenis + "." + kolom[i] + "]";
                    sel.Bounds = new RectangleF(x, 0f, lebar[i], tinggiBaris);
                    sel.Font = FONT_ISI;
                    sel.Border.Lines = BorderLines.All;
                    sel.Border.Width = 0.5f;
                    // Bungkus di dalam tinggi baris tetap; kelebihan teks dipotong,
                    // bukan menembus sel atau footer.
                    sel.WordWrap = true;
                    sel.CanGrow = false;
                    sel.CanShrink = false;
                    sel.Clip = true;
                    sel.Trimming = System.Drawing.StringTrimming.None;
                    sel.VertAlign = VertAlign.Center;
                    if (kanan[i])
                    {
                        sel.HorzAlign = HorzAlign.Right;
                    }

                    data.AddChild(sel);
                    x += lebar[i];
                }

                data.CanGrow = false;
                data.CanShrink = false;

                page.Bands.Add(data);

                // --- ReportSummaryBand (baris total) ---
                ReportSummaryBand summary = new ReportSummaryBand();
                summary.Name = "ReportSummary1";
                summary.Height = 9f * MM;
                summary.CanGrow = true;
                BuatTotal(summary, "[p_total]", LEBAR_ISI);
                page.Bands.Add(summary);

                // --- PageFooterBand (nomor halaman, berbingkai seperti mockup) ---
                PageFooterBand footer = new PageFooterBand();
                footer.Name = "PageFooter1";
                footer.Height = 7f * MM;
                footer.PrintOnBottom = true;

                TextObject bingkaiFooter = new TextObject();
                bingkaiFooter.Name = "bingkaiFooter";
                bingkaiFooter.Text = "";
                bingkaiFooter.Bounds = new RectangleF(0f, 0f, LEBAR_ISI, 7f * MM);
                bingkaiFooter.Border.Lines = BorderLines.All;
                bingkaiFooter.Border.Width = 0.5f;
                footer.AddChild(bingkaiFooter);

                TextObject halaman = new TextObject();
                halaman.Name = "halaman";
                halaman.Text = "Halaman [Page#] dari [TotalPages]";
                halaman.Bounds = new RectangleF(0f, 0f, LEBAR_ISI - (2f * MM), 7f * MM);
                halaman.Font = FONT_KECIL;
                halaman.HorzAlign = HorzAlign.Right;
                halaman.VertAlign = VertAlign.Center;
                footer.AddChild(halaman);
                page.Bands.Add(footer);

                TambahParameter(report, "p_nama_toko");
                TambahParameter(report, "p_alamat_toko");
                TambahParameter(report, "p_telepon_toko");
                TambahParameter(report, "p_judul");
                TambahParameter(report, "p_periode");
                TambahParameter(report, "p_filter");
                TambahParameter(report, "p_dicetak");
                TambahParameter(report, "p_total");

                report.Save(path);
            }
        }

        // Header identitas toko + judul + periode + waktu cetak + filter (mockup 08 §11.2).
        // Dipakai PageHeaderBand supaya berulang utuh di setiap halaman.
        public static void BuatHeader(BandBase band, float lebar)
        {
            float y = 0f;

            // Baris 1: nama toko (kiri) | judul laporan (kanan).
            TambahTeksHeader(band, "namaToko", "[p_nama_toko]", 0f, y,
                lebar * 0.62f, TINGGI_BARIS1, FONT_JUDUL, false, BorderLines.Bottom);
            TambahTeksHeader(band, "judul", "[p_judul]", lebar * 0.62f, y,
                lebar * 0.38f, TINGGI_BARIS1, FONT_JUDUL, true, BorderLines.Bottom);
            y += TINGGI_BARIS1;

            // Baris 2: alamat (kiri) | periode (kanan).
            TambahTeksHeader(band, "alamatToko", "[p_alamat_toko]", 0f, y,
                lebar * 0.62f, TINGGI_BARIS2, FONT_KECIL, false, BorderLines.Bottom);
            TambahTeksHeader(band, "periode", "[p_periode]", lebar * 0.62f, y,
                lebar * 0.38f, TINGGI_BARIS2, FONT_KECIL, true, BorderLines.Bottom);
            y += TINGGI_BARIS2;

            // Baris 3: telepon (kiri) | waktu cetak (kanan).
            TambahTeksHeader(band, "teleponToko", "[p_telepon_toko]", 0f, y,
                lebar * 0.62f, TINGGI_BARIS3, FONT_KECIL, false, BorderLines.Bottom);
            TambahTeksHeader(band, "dicetak", "Dicetak [p_dicetak]", lebar * 0.62f, y,
                lebar * 0.38f, TINGGI_BARIS3, FONT_KECIL, true, BorderLines.Bottom);
            y += TINGGI_BARIS3;

            // Baris 4: filter aktif, selebar area cetak.
            TambahTeksHeader(band, "filter", "[p_filter]", 0f, y,
                lebar, TINGGI_FILTER, FONT_KECIL, false, BorderLines.Bottom);

            // Bingkai tepi area cetak; sisi bawah ditutup baris filter.
            TextObject bingkai = new TextObject();
            bingkai.Name = "bingkaiHeader";
            bingkai.Text = "";
            bingkai.Bounds = new RectangleF(0f, 0f, lebar, TINGGI_HEADER);
            bingkai.Border.Lines = BorderLines.Left | BorderLines.Right | BorderLines.Top;
            bingkai.Border.Width = 0.5f;
            band.AddChild(bingkai);
        }

        private static void TambahTeksHeader(BandBase band, string nama, string teks, float x, float y,
            float lebar, float tinggi, Font font, bool rataKanan, BorderLines garis)
        {
            TextObject sel = new TextObject();
            sel.Name = nama;
            sel.Text = teks;
            sel.Bounds = new RectangleF(x, y, lebar, tinggi);
            sel.Font = font;
            sel.Border.Lines = garis;
            sel.Border.Width = 0.5f;
            // Header tidak membungkus; alamat panjang dipotong satu baris (08 §11.2).
            sel.WordWrap = false;
            sel.Clip = true;
            sel.VertAlign = VertAlign.Center;
            if (rataKanan)
            {
                sel.HorzAlign = HorzAlign.Right;
            }

            band.AddChild(sel);
        }

        // Baris judul kolom.
        public static void BuatKolom(DataHeaderBand band, string[] kolom, float[] lebar, bool[] kanan, float totalLebar)
        {
            float x = 0f;
            for (int i = 0; i < kolom.Length; i++)
            {
                TextObject sel = new TextObject();
                sel.Name = "header_" + i;
                sel.Text = JudulKolom(kolom[i]);
                sel.Bounds = new RectangleF(x, 0f, lebar[i], 9f * MM);
                sel.Font = FONT_HEADER;
                sel.Border.Lines = BorderLines.All;
                sel.Border.Width = 0.5f;
                sel.WordWrap = true;
                sel.CanGrow = false;
                sel.CanShrink = false;
                sel.Clip = true;
                sel.VertAlign = VertAlign.Center;
                if (kanan[i])
                {
                    sel.HorzAlign = HorzAlign.Right;
                }

                band.AddChild(sel);
                x += lebar[i];
            }
        }

        // Baris total (ReportSummaryBand). total dihitung di C#.
        public static void BuatTotal(ReportSummaryBand band, string teks, float lebar)
        {
            TextObject total = new TextObject();
            total.Name = "total";
            total.Text = teks;
            total.Bounds = new RectangleF(0f, 0f, lebar, 9f * MM);
            total.Font = FONT_HEADER;
            total.Border.Lines = BorderLines.All;
            total.Border.Width = 0.5f;
            total.VertAlign = VertAlign.Center;
            total.WordWrap = true;
            total.CanGrow = true;
            total.Clip = false;
            total.Trimming = System.Drawing.StringTrimming.None;
            band.AddChild(total);
        }

        // ---------- Kontrak kolom 06 §9.2 ----------
        public static string[] KolomKontrak(string jenis)
        {
            switch (jenis)
            {
                case JENIS_LABA_KOTOR:
                    return new string[] { "nama_produk", "nama_kategori", "qty_terjual", "omzet", "hpp", "laba_kotor", "margin_persen" };
                case JENIS_MUTASI_STOK:
                    return new string[] { "waktu", "nomor_dokumen", "nama_item", "tipe_item", "satuan", "masuk", "keluar", "saldo", "sumber", "keterangan", "nama_user" };
                case JENIS_REKAP_SHIFT:
                    return new string[] { "nama_cabang", "nama_kasir", "waktu_buka", "waktu_tutup", "modal_awal", "total_tunai", "total_non_tunai", "uang_sistem", "uang_fisik", "selisih", "status" };
                default:
                    return new string[] { "nomor_nota", "waktu", "nama_cabang", "nama_kasir", "nama_pelanggan", "tipe_bayar", "status", "subtotal", "diskon", "pajak", "total_akhir" };
            }
        }

        // ---------- DataTable PDF (format C# sebelum masuk template; 04 §10) ----------
        private static DataTable BuatTabelPdf(LaporanHasil hasil)
        {
            string jenis = hasil.Jenis ?? JENIS_PENJUALAN;
            string[] kolom = KolomKontrak(jenis);

            DataTable hasilTabel = new DataTable();
            for (int i = 0; i < kolom.Length; i++)
            {
                hasilTabel.Columns.Add(kolom[i], typeof(string));
            }

            if (hasil.Data != null && hasil.Data.Rows.Count > 0)
            {
                foreach (DataRow sumber in hasil.Data.Rows)
                {
                    DataRow baris = hasilTabel.NewRow();
                    for (int i = 0; i < kolom.Length; i++)
                    {
                        baris[kolom[i]] = FormatSel(kolom[i], sumber, hasil.Data.Columns.Contains(kolom[i]));
                    }

                    hasilTabel.Rows.Add(baris);
                }
            }
            else
            {
                // Filter tanpa data: satu baris pesan di dalam DataBand, bukan halaman kosong.
                DataRow baris = hasilTabel.NewRow();
                baris[kolom[0]] = "Tidak ada data untuk filter ini.";
                for (int i = 1; i < kolom.Length; i++)
                {
                    baris[kolom[i]] = "";
                }

                hasilTabel.Rows.Add(baris);
            }

            return hasilTabel;
        }

        private static string FormatSel(string kolom, DataRow sumber, bool ada)
        {
            if (!ada)
            {
                return "";
            }

            object nilai = sumber[kolom];
            if (nilai == null || nilai == DBNull.Value)
            {
                return "";
            }

            if (nilai is DateTime)
            {
                return ((DateTime)nilai).ToString("dd/MM/yyyy HH:mm");
            }

            if (KolomUang(kolom))
            {
                return FormatUang(Convert.ToDecimal(nilai));
            }

            if (KolomAngka(kolom))
            {
                decimal angka = Convert.ToDecimal(nilai);
                if (kolom == "margin_persen")
                {
                    return angka.ToString("N1", System.Globalization.CultureInfo.GetCultureInfo("id-ID"));
                }

                return angka.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"));
            }

            string teks = nilai.ToString();
            if (kolom == "nama_pelanggan" && string.IsNullOrEmpty(teks))
            {
                return "Umum";
            }

            return teks;
        }

        private static bool KolomUang(string kolom)
        {
            switch (kolom)
            {
                case "subtotal":
                case "diskon":
                case "pajak":
                case "total_akhir":
                case "omzet":
                case "hpp":
                case "laba_kotor":
                case "modal_awal":
                case "total_tunai":
                case "total_non_tunai":
                case "uang_sistem":
                case "uang_fisik":
                case "selisih":
                    return true;
                default:
                    return false;
            }
        }

        private static bool KolomAngka(string kolom)
        {
            switch (kolom)
            {
                case "qty_terjual":
                case "masuk":
                case "keluar":
                case "saldo":
                case "margin_persen":
                    return true;
                default:
                    return false;
            }
        }

        public static string FormatUang(decimal nilai)
        {
            return nilai.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"));
        }

        // ---------- Baris total ----------
        private static string BarisTotal(string jenis, LaporanHasil hasil)
        {
            Dictionary<string, decimal> t = hasil.Totals ?? new Dictionary<string, decimal>();

            switch (jenis)
            {
                case JENIS_LABA_KOTOR:
                    return "Total omzet " + FormatUang(Ambil(t, "total_omzet"))
                        + "   HPP " + FormatUang(Ambil(t, "total_hpp"))
                        + "   Laba kotor " + FormatUang(Ambil(t, "total_laba_kotor"))
                        + "   Margin " + Ambil(t, "margin_total_persen").ToString("N1", System.Globalization.CultureInfo.GetCultureInfo("id-ID")) + "%";
                case JENIS_MUTASI_STOK:
                    return "Total masuk " + Ambil(t, "total_masuk").ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"))
                        + "   Total keluar " + Ambil(t, "total_keluar").ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"))
                        + "   Saldo akhir " + SaldoAkhir(hasil).ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"));
                case JENIS_REKAP_SHIFT:
                    return "Total modal " + FormatUang(Ambil(t, "total_modal_awal"))
                        + "   Uang sistem " + FormatUang(Ambil(t, "total_uang_sistem"))
                        + "   Fisik " + FormatUang(Ambil(t, "total_uang_fisik"))
                        + "   Selisih " + FormatUang(Ambil(t, "total_selisih"));
                default:
                    return "Subtotal " + FormatUang(Ambil(t, "total_subtotal"))
                        + "   Diskon " + FormatUang(Ambil(t, "total_diskon"))
                        + "   Pajak " + FormatUang(Ambil(t, "total_pajak"))
                        + "   Total " + FormatUang(Ambil(t, "total_akhir"))
                        + "   Jumlah nota " + Ambil(t, "jumlah_nota").ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("id-ID"));
            }
        }

        private static decimal Ambil(Dictionary<string, decimal> t, string kunci)
        {
            decimal nilai;
            if (t.TryGetValue(kunci, out nilai))
            {
                return nilai;
            }

            return 0m;
        }

        // Saldo akhir = saldo baris terbaru (repository sudah ORDER BY waktu DESC).
        private static decimal SaldoAkhir(LaporanHasil hasil)
        {
            if (hasil.Data == null || hasil.Data.Rows.Count == 0 || !hasil.Data.Columns.Contains("saldo"))
            {
                return 0m;
            }

            object nilai = hasil.Data.Rows[0]["saldo"];
            if (nilai == null || nilai == DBNull.Value)
            {
                return 0m;
            }

            return Convert.ToDecimal(nilai);
        }

        // ---------- Teks header ----------
        public static string JudulLaporan(string jenis)
        {
            switch (jenis)
            {
                case JENIS_LABA_KOTOR:
                    return "LAPORAN LABA KOTOR";
                case JENIS_MUTASI_STOK:
                    return "LAPORAN MUTASI STOK";
                case JENIS_REKAP_SHIFT:
                    return "REKAP SHIFT KASIR";
                default:
                    return "LAPORAN PENJUALAN";
            }
        }

        private static string PeriodeTeks(LaporanFilter filter)
        {
            if (filter == null)
            {
                return "";
            }

            return "Periode " + filter.Dari.ToString("dd/MM/yyyy") + " - " + filter.Sampai.ToString("dd/MM/yyyy");
        }

        private static string FilterTeks(string jenis, LaporanFilter filter)
        {
            if (filter == null)
            {
                return "";
            }

            string cabang = CabangTeks(filter);
            string kasir = KasirTeks(filter);

            switch (jenis)
            {
                case JENIS_LABA_KOTOR:
                    return "Cabang: " + cabang + "   (hanya transaksi paid)";
                case JENIS_MUTASI_STOK:
                    return "Cabang: " + cabang
                        + "   Tipe item: " + (string.IsNullOrEmpty(filter.TipeItem) ? "Semua" : filter.TipeItem)
                        + "   Sumber: " + (string.IsNullOrEmpty(filter.Sumber) ? "Semua" : filter.Sumber);
                case JENIS_REKAP_SHIFT:
                    return "Cabang: " + cabang + "   Kasir: " + kasir;
                default:
                    return "Cabang: " + cabang
                        + "   Kasir: " + kasir
                        + "   Metode bayar: " + (string.IsNullOrEmpty(filter.TipeBayar) ? "Semua" : filter.TipeBayar)
                        + "   Status: " + (string.IsNullOrEmpty(filter.Status) ? "Semua" : filter.Status);
            }
        }

        private static string CabangTeks(LaporanFilter filter)
        {
            if (!string.IsNullOrEmpty(filter.NamaCabang))
            {
                return filter.NamaCabang;
            }

            return filter.BranchId.HasValue ? filter.BranchId.Value.ToString() : "Semua";
        }

        private static string KasirTeks(LaporanFilter filter)
        {
            if (!string.IsNullOrEmpty(filter.NamaKasir))
            {
                return filter.NamaKasir;
            }

            return filter.UserId.HasValue ? filter.UserId.Value.ToString() : "Semua";
        }

        // ---------- FastReport helper ----------
        private static void TambahParameter(Report report, string nama)
        {
            FastReport.Data.Parameter parameter = new FastReport.Data.Parameter(nama);
            parameter.Value = "";
            report.Parameters.Add(parameter);
        }

        private static void SiapkanAssemblyFastReport(Report report)
        {
            // FastReport membutuhkan Microsoft.CSharp + System.Linq sebelum Prepare (04 §10).
            try
            {
                Assembly csharp = typeof(Microsoft.CSharp.RuntimeBinder.Binder).Assembly;
                report.AddReferencedAssembly(csharp.Location);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Referensi Microsoft.CSharp dilewati: " + ex.Message);
            }

            try
            {
                Assembly linq = typeof(System.Linq.Enumerable).Assembly;
                report.AddReferencedAssembly(linq.Location);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Referensi System.Linq dilewati: " + ex.Message);
            }
        }

        private static string JudulKolom(string kolom)
        {
            switch (kolom)
            {
                case "nomor_nota": return "Nomor nota";
                case "waktu": return "Waktu";
                case "nama_cabang": return "Cabang";
                case "nama_kasir": return "Kasir";
                case "nama_pelanggan": return "Pelanggan";
                case "tipe_bayar": return "Bayar";
                case "status": return "Status";
                case "subtotal": return "Subtotal";
                case "diskon": return "Diskon";
                case "pajak": return "Pajak";
                case "total_akhir": return "Total";
                case "nama_produk": return "Produk";
                case "nama_kategori": return "Kategori";
                case "qty_terjual": return "Qty";
                case "omzet": return "Omzet";
                case "hpp": return "HPP";
                case "laba_kotor": return "Laba kotor";
                case "margin_persen": return "Margin %";
                case "nomor_dokumen": return "Dokumen";
                case "nama_item": return "Item";
                case "tipe_item": return "Tipe";
                case "satuan": return "Satuan";
                case "masuk": return "Masuk";
                case "keluar": return "Keluar";
                case "saldo": return "Saldo";
                case "sumber": return "Sumber";
                case "keterangan": return "Keterangan";
                case "nama_user": return "User";
                case "waktu_buka": return "Buka";
                case "waktu_tutup": return "Tutup";
                case "modal_awal": return "Modal awal";
                case "total_tunai": return "Tunai";
                case "total_non_tunai": return "Non-tunai";
                case "uang_sistem": return "Uang sistem";
                case "uang_fisik": return "Fisik";
                case "selisih": return "Selisih";
                default: return kolom;
            }
        }

        private static float[] LebarKolom(string jenis)
        {
            switch (jenis)
            {
                case JENIS_LABA_KOTOR:
                    // Produk & Kategori lebar; angka cukup satu baris.
                    return new float[] { 50f, 28f, 14f, 24f, 24f, 24f, 16f };
                case JENIS_MUTASI_STOK:
                    // Keterangan/User bisa dua-tiga baris; tinggi baris 11 mm.
                    return new float[] { 22f, 23f, 17f, 11f, 12f, 11f, 11f, 10f, 17f, 28f, 18f };
                case JENIS_REKAP_SHIFT:
                    return new float[] { 15f, 20f, 23f, 23f, 15f, 15f, 15f, 15f, 15f, 13f, 11f };
                default:
                    return new float[] { 31f, 23f, 14f, 22f, 18f, 12f, 11f, 13f, 11f, 12f, 13f };
            }
        }

        // Tinggi baris data (mm). Mutasi butuh ruang untuk keterangan yang membungkus.
        private static float TinggiBaris(string jenis)
        {
            return jenis == JENIS_MUTASI_STOK ? 11f : 7f;
        }

        // Pastikan total lebar kolom = lebar isi halaman agar tidak terpotong keluar A4.
        private static float[] NormalisasiLebar(float[] lebar, float totalLebar)
        {
            float total = 0f;
            for (int i = 0; i < lebar.Length; i++)
            {
                total += lebar[i];
            }

            float[] hasil = new float[lebar.Length];
            if (total <= 0f)
            {
                float sama = totalLebar / lebar.Length;
                for (int i = 0; i < lebar.Length; i++)
                {
                    hasil[i] = sama;
                }

                return hasil;
            }

            float faktor = totalLebar / total;
            float akum = 0f;
            for (int i = 0; i < lebar.Length; i++)
            {
                hasil[i] = lebar[i] * faktor;
                akum += hasil[i];
            }

            // kompensasi pembulatan pada kolom terakhir
            hasil[hasil.Length - 1] += totalLebar - akum;
            return hasil;
        }

        private static bool[] RataKanan(string jenis)
        {
            int n = KolomKontrak(jenis).Length;
            bool[] kanan = new bool[n];

            switch (jenis)
            {
                case JENIS_LABA_KOTOR:
                    kanan[2] = true; kanan[3] = true; kanan[4] = true; kanan[5] = true; kanan[6] = true;
                    break;
                case JENIS_MUTASI_STOK:
                    kanan[5] = true; kanan[6] = true; kanan[7] = true;
                    break;
                case JENIS_REKAP_SHIFT:
                    for (int i = 4; i <= 9; i++) kanan[i] = true;
                    break;
                default:
                    for (int i = 7; i <= 10; i++) kanan[i] = true;
                    break;
            }

            return kanan;
        }
    }
}
