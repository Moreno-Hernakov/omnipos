using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcStokMasuk : UserControl
    {
        private const decimal BatasStokBahan = 99999999.99m;
        private const decimal BatasStokRetail = 99999999m;
        private const decimal BatasHarga = 9999999999.99m;

        private User pengguna;
        private PengaturanAplikasi pengaturan;
        private InventoryService inventoryService;
        private List<CabangInventaris> daftarCabang = new List<CabangInventaris>();
        private int cabangAktif;
        private bool sedangMemuat;
        private bool sedangMenyimpan;
        private bool siapPakai;

        public UcStokMasuk()
        {
            InitializeComponent();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
            this.pengaturan = pengaturan;
            inventoryService = new InventoryService();
            siapPakai = false;
            cabangAktif = 0;
            AturPermukaanData();

            if (pengguna == null || pengaturan == null)
            {
                labelStatusAtas.Text = "Data pengguna atau pengaturan tidak tersedia.";
                NonaktifkanAksi();
                return;
            }

            sedangMemuat = true;

            try
            {
                radioButtonProdukMasuk.Enabled = pengaturan.EnableRetail;
                radioButtonBahanMasuk.Enabled = pengaturan.EnableFnb;
                if (!pengaturan.EnableRetail && pengaturan.EnableFnb)
                {
                    radioButtonBahanMasuk.Checked = true;
                }
                MuatCabangAwal();
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("cabang", ex);
                NonaktifkanAksi();
                labelStatusAtas.Text += " Buka kembali menu untuk memuat ulang.";
                return;
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("cabang", ex);
                NonaktifkanAksi();
                labelStatusAtas.Text += " Buka kembali menu untuk memuat ulang.";
                return;
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("cabang", ex);
                NonaktifkanAksi();
                labelStatusAtas.Text += " Buka kembali menu untuk memuat ulang.";
                return;
            }
            finally
            {
                sedangMemuat = false;
            }

            siapPakai = true;

            if (cabangAktif > 0)
            {
                MuatDataAktif();
            }
            else
            {
                labelStatusAtas.Text = "Tidak ada cabang operasional yang dapat diakses.";
                NonaktifkanAksi();
            }
        }

        private void AturPermukaanData()
        {
            // Binding properties are applied explicitly: the standalone serializer
            // omits grid auto-generation and can hide unbound columns at design time.
            dataGridViewMasukTerbaru.AutoGenerateColumns = false;
        }

        public bool BolehTinggalkanHalaman()
        {
            if (sedangMenyimpan)
            {
                TampilkanPesan(
                    "Penyimpanan sedang berlangsung. Tunggu sampai proses selesai.",
                    "Inventaris",
                    MessageBoxIcon.Information);
                return false;
            }

            if (!AdaInputBelumTersimpan())
            {
                return true;
            }

            DialogResult jawaban = MessageBox.Show(
                "Masih ada isian stok masuk yang belum disimpan. Tinggalkan halaman dan buang perubahan?",
                "Perubahan Belum Disimpan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            return jawaban == DialogResult.Yes;
        }

        private void MuatCabangAwal()
        {
            daftarCabang = inventoryService.AmbilCabang(pengguna);

            if (daftarCabang == null)
            {
                daftarCabang = new List<CabangInventaris>();
            }

            if (daftarCabang.Count == 0)
            {
                cabangAktif = 0;
                comboBoxCabang.DataSource = null;
                comboBoxCabang.Enabled = false;
                return;
            }

            comboBoxCabang.DisplayMember = "NamaCabang";
            comboBoxCabang.ValueMember = "Id";
            comboBoxCabang.DataSource = daftarCabang;

            int indeks = PilihIndeksCabangAwal();
            comboBoxCabang.SelectedIndex = indeks;
            cabangAktif = daftarCabang[indeks].Id;
            comboBoxCabang.Enabled = daftarCabang.Count > 1;
            labelStatusAtas.Text = "Cabang: " + daftarCabang[indeks].NamaCabang;
            labelStatusAtas.ForeColor = Tema.TeksLembut;
        }

        private int PilihIndeksCabangAwal()
        {
            if (pengguna.BranchId.HasValue)
            {
                for (int i = 0; i < daftarCabang.Count; i++)
                {
                    if (daftarCabang[i].Id == pengguna.BranchId.Value)
                    {
                        return i;
                    }
                }
            }

            for (int i = 0; i < daftarCabang.Count; i++)
            {
                if (daftarCabang[i].IsPusat)
                {
                    return i;
                }
            }

            return 0;
        }

        private void MuatDataAktif()
        {
            if (!siapPakai || inventoryService == null || cabangAktif <= 0 || sedangMemuat)
            {
                return;
            }

            sedangMemuat = true;

            try
            {
                labelStatusAtas.Text = "Cabang: " + NamaCabangAktif();
                labelStatusAtas.ForeColor = Tema.TeksLembut;
                MuatMasukInternal(null);
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("data inventaris", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("data inventaris", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("data inventaris", ex);
            }
            finally
            {
                sedangMemuat = false;
                PerbaruiAksi();
            }
        }

        private void MuatMasukInternal(int? pilihItemId)
        {
            comboBoxItemMasuk.DataSource = null;
            dataGridViewMasukTerbaru.DataSource = null;
            List<ItemInventaris> items = inventoryService.AmbilItem(
                pengguna,
                cabangAktif,
                TipeMasukAktif());

            IsiComboItem(comboBoxItemMasuk, items, pilihItemId);
            AturQtyMasuk(TipeMasukAktif());
            PerbaruiItemMasuk();

            DataTable terbaru = inventoryService.AmbilMutasiTerbaru(pengguna, cabangAktif, "restock");
            dataGridViewMasukTerbaru.DataSource = null;
            dataGridViewMasukTerbaru.DataSource = terbaru;
            dataGridViewMasukTerbaru.ClearSelection();

            if (items.Count == 0)
            {
                labelStatusAtas.Text = "Belum ada item stok masuk yang dapat digunakan.";
            }
        }

        private void IsiComboItem(ComboBox combo, List<ItemInventaris> items, int? pilihId)
        {
            combo.DataSource = null;
            combo.DisplayMember = "Nama";
            combo.ValueMember = "Id";
            combo.DataSource = items ?? new List<ItemInventaris>();
            combo.SelectedIndex = -1;

            if (pilihId.HasValue && items != null)
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].Id == pilihId.Value)
                    {
                        combo.SelectedIndex = i;
                        break;
                    }
                }
            }

            if (combo.Items.Count > 0 && combo.SelectedIndex < 0 && !pilihId.HasValue)
            {
                combo.SelectedIndex = 0;
            }
        }

        private void AturQtyMasuk(string tipe)
        {
            decimal min = tipe == "material" ? 0.01m : 1m;
            decimal max = tipe == "material" ? BatasStokBahan : BatasStokRetail;
            numericUpDownQtyMasuk.DecimalPlaces = tipe == "material" ? 2 : 0;
            numericUpDownQtyMasuk.Minimum = min;
            numericUpDownQtyMasuk.Maximum = max;
            numericUpDownQtyMasuk.Increment = min;
            numericUpDownQtyMasuk.Value = min;

            checkBoxUbahHarga.Enabled = tipe == "material";
            if (tipe != "material")
            {
                checkBoxUbahHarga.Checked = false;
                numericUpDownHargaMasuk.Value = 0m;
            }

            numericUpDownHargaMasuk.DecimalPlaces = 2;
            numericUpDownHargaMasuk.Minimum = 0m;
            numericUpDownHargaMasuk.Maximum = BatasHarga;
            numericUpDownHargaMasuk.Increment = 0.01m;
            numericUpDownHargaMasuk.Enabled = tipe == "material" && checkBoxUbahHarga.Checked;
        }

        private void PerbaruiItemMasuk()
        {
            ItemInventaris item = ItemTerpilih(comboBoxItemMasuk);

            if (item == null)
            {
                labelSatuanMasuk.Text = "Pilih item untuk melihat satuan.";
                labelQtySatuanMasuk.Text = "satuan";
                labelStokMasuk.Text = "Stok: -";
                labelStokMasuk.ForeColor = Tema.TeksLembut;
                checkBoxUbahHarga.Enabled = TipeMasukAktif() == "material";
                numericUpDownHargaMasuk.Enabled = checkBoxUbahHarga.Enabled && checkBoxUbahHarga.Checked;
                return;
            }

            string satuan = string.IsNullOrWhiteSpace(item.Satuan) ? "satuan" : item.Satuan;
            labelSatuanMasuk.Text = "Satuan: " + satuan;
            labelQtySatuanMasuk.Text = satuan;
            labelStokMasuk.Text = TeksStok(item, "Stok: ");
            labelStokMasuk.ForeColor = WarnaStok(item);
            checkBoxUbahHarga.Enabled = item.TipeItem == "material";
            numericUpDownHargaMasuk.Enabled = item.TipeItem == "material" && checkBoxUbahHarga.Checked;
        }

        private string TeksStok(ItemInventaris item, string awalan)
        {
            string satuan = string.IsNullOrWhiteSpace(item.Satuan) ? "satuan" : item.Satuan;
            string teks = awalan + FormatAngka(item.Stok) + " " + satuan;

            if (item.TipeItem == "material")
            {
                bool menipis = item.StokMinimum.HasValue && item.Stok <= item.StokMinimum.Value;
                teks += menipis ? " — Menipis" : " — OK";
            }

            return teks;
        }

        private Color WarnaStok(ItemInventaris item)
        {
            if (item.TipeItem == "material" && item.StokMinimum.HasValue && item.Stok <= item.StokMinimum.Value)
            {
                return Tema.PeringatanTeks;
            }

            if (item.TipeItem == "material")
            {
                return Tema.SuksesTeks;
            }

            return Color.FromArgb(30, 41, 59);
        }

        private string TipeMasukAktif()
        {
            return radioButtonBahanMasuk.Checked ? "material" : "product";
        }

        private static ItemInventaris ItemTerpilih(ComboBox combo)
        {
            return combo.SelectedItem as ItemInventaris;
        }

        private bool AdaInputBelumTersimpan()
        {
            decimal defaultQty = TipeMasukAktif() == "material" ? 0.01m : 1m;
            return numericUpDownQtyMasuk.Value != defaultQty ||
                textBoxDokumenMasuk.TextLength > 0 ||
                textBoxKeteranganMasuk.TextLength > 0 ||
                checkBoxUbahHarga.Checked;
        }

        private void BersihkanInputMasuk()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                numericUpDownQtyMasuk.Value = numericUpDownQtyMasuk.Minimum;
                checkBoxUbahHarga.Checked = false;
                numericUpDownHargaMasuk.Value = 0m;
                numericUpDownHargaMasuk.Enabled = false;
                textBoxDokumenMasuk.Clear();
                textBoxKeteranganMasuk.Clear();
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
        }

        private void ResetInputUntukCabangBaru()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                BersihkanInputMasuk();
                comboBoxItemMasuk.DataSource = null;
                dataGridViewMasukTerbaru.DataSource = null;
                PerbaruiItemMasuk();
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
        }

        private void PerbaruiAksi()
        {
            bool adaCabang = cabangAktif > 0 && inventoryService != null;
            buttonSimpanMasuk.Enabled = !sedangMenyimpan && adaCabang && ItemTerpilih(comboBoxItemMasuk) != null;
        }

        private void NonaktifkanAksi()
        {
            buttonSimpanMasuk.Enabled = false;
        }

        private void SetSedangMenyimpan(bool nilai)
        {
            sedangMenyimpan = nilai;
            UseWaitCursor = nilai;
            Cursor = nilai ? Cursors.WaitCursor : Cursors.Default;
            PerbaruiAksi();
        }

        private void MuatUlangSetelahSimpan(int? pilihItemMasuk)
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;

            try
            {
                MuatMasukInternal(pilihItemMasuk);

                labelStatusAtas.Text = "Cabang: " + NamaCabangAktif();
                labelStatusAtas.ForeColor = Tema.TeksLembut;
            }
            catch (InvalidOperationException ex)
            {
                CatatGagal("Refresh setelah penyimpanan", ex);
                TampilkanPesan("Tersimpan, tetapi tampilan gagal dimuat ulang.", "Inventaris", MessageBoxIcon.Warning);
            }
            catch (MySqlException ex)
            {
                CatatGagal("Refresh setelah penyimpanan", ex);
                TampilkanPesan("Tersimpan, tetapi tampilan gagal dimuat ulang.", "Inventaris", MessageBoxIcon.Warning);
            }
            catch (ConfigurationErrorsException ex)
            {
                CatatGagal("Refresh setelah penyimpanan", ex);
                TampilkanPesan("Tersimpan, tetapi tampilan gagal dimuat ulang.", "Inventaris", MessageBoxIcon.Warning);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

        private void TanganiGagalMuat(string konteks, Exception ex)
        {
            CatatGagal("Memuat " + konteks, ex);
            labelStatusAtas.Text = "Gagal memuat " + konteks + ".";
            labelStatusAtas.ForeColor = Tema.PeringatanTeks;
            KosongkanPilihanAktif();

            string pesan = ex is InvalidOperationException
                ? ex.Message
                : "Data " + konteks + " tidak dapat dimuat. Periksa koneksi database lalu coba lagi.";
            TampilkanPesan(pesan, "Inventaris", MessageBoxIcon.Warning);
        }

        private void KosongkanPilihanAktif()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                comboBoxItemMasuk.DataSource = null;
                dataGridViewMasukTerbaru.DataSource = null;
                PerbaruiItemMasuk();
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

        private static void CatatGagal(string konteks, Exception ex)
        {
            Debug.WriteLine(konteks + ": " + ex.Message);
        }

        private void TampilkanPesan(string pesan, string judul, MessageBoxIcon ikon)
        {
            MessageBox.Show(
                string.IsNullOrWhiteSpace(pesan) ? "Operasi inventaris selesai." : pesan,
                judul,
                MessageBoxButtons.OK,
                ikon);
        }

        private bool KonfirmasiBuangPerubahan(string judul, string pesan)
        {
            DialogResult jawaban = MessageBox.Show(
                pesan,
                judul,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            return jawaban == DialogResult.Yes;
        }

        private string NamaCabangAktif()
        {
            for (int i = 0; i < daftarCabang.Count; i++)
            {
                if (daftarCabang[i].Id == cabangAktif)
                {
                    return daftarCabang[i].NamaCabang;
                }
            }
            return "Cabang tidak tersedia";
        }

        private static string FormatAngka(decimal nilai)
        {
            return nilai.ToString("#,##0.##", CultureInfo.CurrentCulture);
        }

        private void comboBoxCabang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }

            CabangInventaris baru = comboBoxCabang.SelectedItem as CabangInventaris;
            if (baru == null || baru.Id == cabangAktif)
            {
                return;
            }

            if (sedangMenyimpan)
            {
                PulihkanPilihanCabang();
                return;
            }

            if (AdaInputBelumTersimpan() && !KonfirmasiBuangPerubahan(
                "Perubahan Belum Disimpan",
                "Mengganti cabang akan membuang isian stok masuk yang belum disimpan. Lanjutkan?"))
            {
                PulihkanPilihanCabang();
                return;
            }

            cabangAktif = baru.Id;
            ResetInputUntukCabangBaru();
            MuatDataCabangAktif();
        }

        private void PulihkanPilihanCabang()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                for (int i = 0; i < daftarCabang.Count; i++)
                {
                    if (daftarCabang[i].Id == cabangAktif)
                    {
                        comboBoxCabang.SelectedIndex = i;
                        break;
                    }
                }
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
        }

        private void MuatDataCabangAktif()
        {
            labelStatusAtas.Text = "Cabang: " + NamaCabangAktif();
            labelStatusAtas.ForeColor = Tema.TeksLembut;
            MuatDataAktif();
        }

        private void radioButtonProdukMasuk_CheckedChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai || !radioButtonProdukMasuk.Checked)
            {
                return;
            }
            MuatMasukUntukTipeBaru();
        }

        private void radioButtonBahanMasuk_CheckedChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai || !radioButtonBahanMasuk.Checked)
            {
                return;
            }
            MuatMasukUntukTipeBaru();
        }

        private void MuatMasukUntukTipeBaru()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                AturQtyMasuk(TipeMasukAktif());
                MuatMasukInternal(null);
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("daftar item stok masuk", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("daftar item stok masuk", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("daftar item stok masuk", ex);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

        private void comboBoxItemMasuk_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }

            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                AturQtyMasuk(TipeMasukAktif());
                PerbaruiItemMasuk();
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

        private void checkBoxUbahHarga_CheckedChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }

            numericUpDownHargaMasuk.Enabled = checkBoxUbahHarga.Enabled && checkBoxUbahHarga.Checked;
            if (!checkBoxUbahHarga.Checked)
            {
                numericUpDownHargaMasuk.Value = 0m;
            }
            PerbaruiAksi();
        }

        private void buttonSimpanMasuk_Click(object sender, EventArgs e)
        {
            if (sedangMenyimpan || inventoryService == null)
            {
                return;
            }

            ItemInventaris item = ItemTerpilih(comboBoxItemMasuk);
            if (item == null)
            {
                TampilkanPesan("Pilih item stok masuk terlebih dahulu.", "Stok Masuk", MessageBoxIcon.Warning);
                return;
            }

            decimal? hargaBaru = null;
            if (item.TipeItem == "material" && checkBoxUbahHarga.Checked)
            {
                hargaBaru = numericUpDownHargaMasuk.Value;
                if (!item.HargaBeli.HasValue || item.HargaBeli.Value != hargaBaru.Value)
                {
                    DialogResult jawaban = MessageBox.Show(
                        "Harga bahan berlaku untuk semua cabang dan dapat memengaruhi HPP resep. Lanjutkan?",
                        "Konfirmasi Perubahan Harga",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2);
                    if (jawaban != DialogResult.Yes)
                    {
                        return;
                    }
                }
            }

            PermintaanStokMasuk permintaan = new PermintaanStokMasuk();
            permintaan.CabangId = cabangAktif;
            permintaan.TipeItem = item.TipeItem;
            permintaan.ItemId = item.Id;
            permintaan.Qty = numericUpDownQtyMasuk.Value;
            permintaan.HargaBeliBaru = hargaBaru;
            permintaan.NomorDokumen = textBoxDokumenMasuk.Text.Trim();
            permintaan.Keterangan = textBoxKeteranganMasuk.Text.Trim();

            SetSedangMenyimpan(true);
            try
            {
                HasilInventaris hasil = inventoryService.SimpanStokMasuk(pengguna, pengaturan, permintaan);
                if (!hasil.Berhasil)
                {
                    TampilkanPesan(hasil.Pesan, "Stok Masuk", MessageBoxIcon.Warning);
                    return;
                }

                BersihkanInputMasuk();
                TampilkanPesan(hasil.Pesan, "Stok Masuk", MessageBoxIcon.Information);
                MuatUlangSetelahSimpan(item.Id);
            }
            catch (MySqlException ex)
            {
                CatatGagal("Stok masuk", ex);
                TampilkanPesan("Penyimpanan stok masuk gagal atau belum dapat dipastikan. Periksa riwayat mutasi sebelum mencoba kembali.", "Stok Masuk", MessageBoxIcon.Warning);
            }
            catch (ConfigurationErrorsException ex)
            {
                CatatGagal("Stok masuk", ex);
                TampilkanPesan("Konfigurasi database tidak tersedia. Isian dipertahankan; periksa riwayat sebelum mencoba kembali.", "Stok Masuk", MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesan(ex.Message, "Stok Masuk", MessageBoxIcon.Warning);
            }
            finally
            {
                SetSedangMenyimpan(false);
            }
        }
    }
}
