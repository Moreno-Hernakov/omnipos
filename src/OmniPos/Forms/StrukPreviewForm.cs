using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Printing;
using System.Windows.Forms;
using OmniPos.Models;

namespace OmniPos.Forms
{
    public partial class StrukPreviewForm : Form
    {
        private readonly StrukPrinter strukPrinter = new StrukPrinter();
        private DataStruk dataStruk;
        private PrintDocument dokumenAktif;
        private bool sedangInisialisasi;

        public StrukPreviewForm()
        {
            InitializeComponent();
        }

        public void AturData(DataStruk dataStruk)
        {
            this.dataStruk = dataStruk;
            sedangInisialisasi = true;

            try
            {
                radioButton58mm.Checked = true;
                comboBoxZoom.SelectedIndex = 1; // 125%

                if (dataStruk != null && dataStruk.Transaksi != null)
                {
                    string info = dataStruk.Transaksi.NomorNota;
                    if (dataStruk.IsCetakUlang)
                    {
                        info += " (Cetak Ulang)";
                    }

                    labelInfoNota.Text = info;
                    buttonCetak.Enabled = true;
                }
                else
                {
                    labelInfoNota.Text = "Data nota tidak tersedia.";
                    buttonCetak.Enabled = false;
                }
            }
            finally
            {
                sedangInisialisasi = false;
            }

            TerapkanZoom();
            MuatUlangPreview();
        }

        private void radioButtonUkuran_CheckedChanged(object sender, EventArgs e)
        {
            if (sedangInisialisasi)
            {
                return;
            }

            RadioButton tombol = sender as RadioButton;
            if (tombol != null && !tombol.Checked)
            {
                return;
            }

            MuatUlangPreview();
        }

        private void comboBoxZoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangInisialisasi)
            {
                return;
            }

            TerapkanZoom();
        }

        private void TerapkanZoom()
        {
            string pilihan = comboBoxZoom.SelectedItem == null ? "125%" : comboBoxZoom.SelectedItem.ToString();

            if (pilihan == "Otomatis")
            {
                printPreviewControlStruk.AutoZoom = true;
                return;
            }

            printPreviewControlStruk.AutoZoom = false;

            if (pilihan == "100%")
            {
                printPreviewControlStruk.Zoom = 1.0D;
            }
            else if (pilihan == "150%")
            {
                printPreviewControlStruk.Zoom = 1.5D;
            }
            else
            {
                printPreviewControlStruk.Zoom = 1.25D;
            }
        }

        private void MuatUlangPreview()
        {
            if (dataStruk == null || dataStruk.Transaksi == null)
            {
                return;
            }

            BersihkanDokumenAktif();

            int lebarMm = radioButton80mm.Checked ? StrukPrinter.Lebar80Mm : StrukPrinter.Lebar58Mm;
            dokumenAktif = strukPrinter.BuatDokumen(dataStruk, lebarMm);
            printPreviewControlStruk.Document = dokumenAktif;
        }

        private void buttonCetak_Click(object sender, EventArgs e)
        {
            if (dokumenAktif == null)
            {
                return;
            }

            using (PrintDialog dialog = new PrintDialog())
            {
                dialog.UseEXDialog = true;
                dialog.Document = dokumenAktif;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                buttonCetak.Enabled = false;
                Cursor = Cursors.WaitCursor;

                try
                {
                    dokumenAktif.Print();
                }
                catch (InvalidPrinterException ex)
                {
                    Debug.WriteLine("Cetak struk gagal (printer tidak valid): " + ex.Message);
                    MessageBox.Show(
                        "Printer tidak ditemukan atau tidak valid. Pastikan printer sudah terpasang.",
                        "Cetak Struk",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                catch (Win32Exception ex)
                {
                    Debug.WriteLine("Cetak struk gagal (Win32): " + ex.Message);
                    MessageBox.Show(
                        "Gagal mengirim struk ke printer. Periksa koneksi printer atau driver Anda.",
                        "Cetak Struk",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                finally
                {
                    buttonCetak.Enabled = true;
                    Cursor = Cursors.Default;
                }
            }
        }

        private void buttonTutup_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void StrukPreviewForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            BersihkanDokumenAktif();
        }

        private void BersihkanDokumenAktif()
        {
            printPreviewControlStruk.Document = null;

            if (dokumenAktif != null)
            {
                dokumenAktif.Dispose();
                dokumenAktif = null;
            }
        }
    }
}
