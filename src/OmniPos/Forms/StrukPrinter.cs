using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using OmniPos.Models;

namespace OmniPos.Forms
{
    public class StrukPrinter
    {
        public const int Lebar58Mm = 58;
        public const int Lebar80Mm = 80;

        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");

        public PrintDocument BuatDokumen(DataStruk dataStruk, int lebarMm)
        {
            if (dataStruk == null || dataStruk.Transaksi == null)
            {
                throw new ArgumentNullException("dataStruk");
            }

            bool pakai80Mm = lebarMm == Lebar80Mm;
            int lebarKertas = pakai80Mm ? 315 : 228;
            int marginSamping = pakai80Mm ? 12 : 10;
            int tinggiKertas = HitungTinggiKertas(dataStruk, pakai80Mm, lebarKertas, marginSamping);

            PrintDocument dokumen = new PrintDocument();
            dokumen.DocumentName = "Struk " + dataStruk.Transaksi.NomorNota;
            dokumen.DefaultPageSettings.PaperSize = new PaperSize("Thermal", lebarKertas, tinggiKertas);
            dokumen.DefaultPageSettings.Margins = new Margins(marginSamping, marginSamping, 12, 12);

            dokumen.PrintPage += delegate(object sender, PrintPageEventArgs e)
            {
                RenderAtauUkurStruk(e.Graphics, e.MarginBounds, dataStruk, pakai80Mm, false);
                e.HasMorePages = false;
            };

            return dokumen;
        }

        private int HitungTinggiKertas(DataStruk dataStruk, bool pakai80Mm, int lebarKertas, int marginSamping)
        {
            int lebarArea = lebarKertas - (marginSamping * 2);
            float yAkhir;

            using (Bitmap bmp = new Bitmap(1, 1))
            {
                bmp.SetResolution(100F, 100F);

                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.PageUnit = GraphicsUnit.Pixel;
                    Rectangle areaUkur = new Rectangle(marginSamping, 12, lebarArea, 100000);
                    yAkhir = RenderAtauUkurStruk(g, areaUkur, dataStruk, pakai80Mm, true);
                }
            }

            int estimasi = (int)Math.Ceiling(yAkhir) + 12 + 30;
            return estimasi < 350 ? 350 : estimasi;
        }

        private float RenderAtauUkurStruk(Graphics g, Rectangle areaCetak, DataStruk dataStruk, bool pakai80Mm, bool hanyaUkur)
        {
            Transaksi t = dataStruk.Transaksi;
            float ukuranJudul = pakai80Mm ? 10.5F : 9.5F;
            float ukuranIsi = pakai80Mm ? 8.5F : 7.5F;
            float kiri = areaCetak.Left;
            float lebar = areaCetak.Width;
            float y = areaCetak.Top;

            using (Font fontJudul = new Font("Consolas", ukuranJudul, FontStyle.Bold))
            using (Font fontBold = new Font("Consolas", ukuranIsi, FontStyle.Bold))
            using (Font fontReguler = new Font("Consolas", ukuranIsi, FontStyle.Regular))
            using (SolidBrush kuasHitam = new SolidBrush(Color.Black))
            using (Pen penaPutus = new Pen(Color.Black, 1F))
            using (StringFormat formatTengah = new StringFormat())
            using (StringFormat formatKiri = new StringFormat())
            using (StringFormat formatKanan = new StringFormat())
            {
                penaPutus.DashStyle = DashStyle.Dash;
                formatTengah.Alignment = StringAlignment.Center;
                formatKiri.Alignment = StringAlignment.Near;
                formatKanan.Alignment = StringAlignment.Far;

                y = GambarTeksWrap(g, dataStruk.NamaToko, fontJudul, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);

                if (!string.IsNullOrWhiteSpace(t.NamaCabang))
                {
                    y = GambarTeksWrap(g, t.NamaCabang, fontReguler, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);
                }

                if (!string.IsNullOrWhiteSpace(dataStruk.AlamatToko))
                {
                    y = GambarTeksWrap(g, dataStruk.AlamatToko, fontReguler, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);
                }

                if (!string.IsNullOrWhiteSpace(dataStruk.TeleponToko))
                {
                    y = GambarTeksWrap(g, "Telp: " + dataStruk.TeleponToko, fontReguler, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);
                }

                if (dataStruk.IsCetakUlang)
                {
                    y += 4F;
                    y = GambarTeksWrap(g, "*** CETAK ULANG ***", fontBold, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);
                }

                if (t.Status == "hold")
                {
                    y += 2F;
                    y = GambarTeksWrap(g, "[TAGIHAN DITAHAN / HOLD]", fontBold, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);
                }
                else if (t.Status == "void")
                {
                    y += 2F;
                    y = GambarTeksWrap(g, "[TRANSAKSI VOID]", fontBold, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);
                }

                y = GambarGarisPemisah(g, penaPutus, kiri, y, lebar, hanyaUkur);

                y = GambarKiriKanan(g, "No. Nota", t.NomorNota, fontReguler, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);
                y = GambarKiriKanan(
                    g,
                    "Waktu",
                    t.Waktu.ToString("dd/MM/yyyy HH:mm", BudayaIndonesia),
                    fontReguler,
                    kuasHitam,
                    kiri,
                    y,
                    lebar,
                    formatKiri,
                    formatKanan,
                    hanyaUkur);
                y = GambarKiriKanan(g, "Kasir", t.NamaKasir, fontReguler, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);

                string namaPelanggan = string.IsNullOrWhiteSpace(t.NamaPelanggan) ? "Umum" : t.NamaPelanggan;
                y = GambarKiriKanan(g, "Pelanggan", namaPelanggan, fontReguler, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);

                if (!string.IsNullOrWhiteSpace(t.LabelMejaPelanggan))
                {
                    y = GambarKiriKanan(g, "Label", t.LabelMejaPelanggan, fontReguler, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);
                }

                if (!string.IsNullOrWhiteSpace(t.NomorAntreanServis))
                {
                    y = GambarKiriKanan(g, "Antrean", t.NomorAntreanServis, fontBold, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);
                }

                y = GambarGarisPemisah(g, penaPutus, kiri, y, lebar, hanyaUkur);

                if (t.Details != null)
                {
                    foreach (TransaksiDetail item in t.Details)
                    {
                        y = GambarTeksWrap(g, item.NamaProduk, fontReguler, kuasHitam, kiri, y, lebar, formatKiri, hanyaUkur);

                        string rincianQty = FormatQty(item.Qty) + " x " + FormatAngka(item.HargaSatuan);
                        string subtotalItem = FormatAngka(item.Subtotal);
                        y = GambarKiriKanan(g, rincianQty, subtotalItem, fontReguler, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);
                        y += 2F;
                    }
                }

                y = GambarGarisPemisah(g, penaPutus, kiri, y, lebar, hanyaUkur);

                y = GambarKiriKanan(g, "Subtotal", FormatAngka(t.Subtotal), fontReguler, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);

                string teksDiskon = t.Diskon > 0m ? "- " + FormatAngka(t.Diskon) : "0";
                y = GambarKiriKanan(g, "Diskon", teksDiskon, fontReguler, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);
                y = GambarKiriKanan(g, "Pajak", FormatAngka(t.Pajak), fontReguler, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);
                y = GambarKiriKanan(g, "TOTAL", "Rp " + FormatAngka(t.TotalAkhir), fontBold, kuasHitam, kiri, y, lebar, formatKiri, formatKanan, hanyaUkur);

                y = GambarGarisPemisah(g, penaPutus, kiri, y, lebar, hanyaUkur);

                if (t.Status == "hold")
                {
                    y = GambarTeksWrap(g, "Status: BELUM LUNAS (HOLD)", fontBold, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);
                }
                else
                {
                    y = GambarKiriKanan(
                        g,
                        "Bayar",
                        NamaMetodeBayar(t.TipeBayar),
                        fontReguler,
                        kuasHitam,
                        kiri,
                        y,
                        lebar,
                        formatKiri,
                        formatKanan,
                        hanyaUkur);
                    y = GambarKiriKanan(
                        g,
                        "Uang Bayar",
                        FormatAngka(t.UangBayar),
                        fontReguler,
                        kuasHitam,
                        kiri,
                        y,
                        lebar,
                        formatKiri,
                        formatKanan,
                        hanyaUkur);
                    y = GambarKiriKanan(
                        g,
                        "Kembalian",
                        FormatAngka(t.Kembalian),
                        fontReguler,
                        kuasHitam,
                        kiri,
                        y,
                        lebar,
                        formatKiri,
                        formatKanan,
                        hanyaUkur);
                }

                y = GambarGarisPemisah(g, penaPutus, kiri, y, lebar, hanyaUkur);
                y += 4F;
                y = GambarTeksWrap(g, "Terima kasih atas kunjungan Anda", fontReguler, kuasHitam, kiri, y, lebar, formatTengah, hanyaUkur);
            }

            return y;
        }

        private float GambarTeksWrap(
            Graphics g,
            string teks,
            Font font,
            Brush kuas,
            float kiri,
            float y,
            float lebar,
            StringFormat format,
            bool hanyaUkur)
        {
            string isi = teks ?? string.Empty;
            SizeF ukuran = g.MeasureString(isi, font, new SizeF(lebar, 100000F), format);
            float tinggi = (float)Math.Ceiling(Math.Max(font.GetHeight(g), ukuran.Height));

            if (!hanyaUkur)
            {
                RectangleF area = new RectangleF(kiri, y, lebar, tinggi + 2F);
                g.DrawString(isi, font, kuas, area, format);
            }

            return y + tinggi + 2F;
        }

        private float GambarKiriKanan(
            Graphics g,
            string teksKiri,
            string teksKanan,
            Font font,
            Brush kuas,
            float kiri,
            float y,
            float lebar,
            StringFormat formatKiri,
            StringFormat formatKanan,
            bool hanyaUkur)
        {
            string kiriAman = teksKiri ?? string.Empty;
            string kananAman = teksKanan ?? string.Empty;

            SizeF ukuranKiri = g.MeasureString(kiriAman, font);
            SizeF ukuranKanan = g.MeasureString(kananAman, font);
            float tinggiBaris = font.GetHeight(g) + 2F;

            if (ukuranKiri.Width + ukuranKanan.Width + 6F <= lebar)
            {
                if (!hanyaUkur)
                {
                    RectangleF area = new RectangleF(kiri, y, lebar, tinggiBaris);
                    g.DrawString(kiriAman, font, kuas, area, formatKiri);
                    g.DrawString(kananAman, font, kuas, area, formatKanan);
                }

                return y + tinggiBaris;
            }

            y = GambarTeksWrap(g, kiriAman, font, kuas, kiri, y, lebar, formatKiri, hanyaUkur);
            return GambarTeksWrap(g, kananAman, font, kuas, kiri, y, lebar, formatKanan, hanyaUkur);
        }

        private float GambarGarisPemisah(Graphics g, Pen pena, float kiri, float y, float lebar, bool hanyaUkur)
        {
            float yGaris = y + 4F;
            if (!hanyaUkur)
            {
                g.DrawLine(pena, kiri, yGaris, kiri + lebar, yGaris);
            }

            return yGaris + 5F;
        }

        private string FormatAngka(decimal nilai)
        {
            return nilai.ToString("N0", BudayaIndonesia);
        }

        private string FormatQty(decimal qty)
        {
            if (qty == decimal.Truncate(qty))
            {
                return qty.ToString("N0", BudayaIndonesia);
            }

            return qty.ToString("0.##", BudayaIndonesia);
        }

        private string NamaMetodeBayar(string tipeBayar)
        {
            if (tipeBayar == "qris")
            {
                return "QRIS";
            }

            if (tipeBayar == "transfer")
            {
                return "Transfer";
            }

            return "Tunai";
        }
    }
}
