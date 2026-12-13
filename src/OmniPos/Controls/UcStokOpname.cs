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
    public partial class UcStokOpname : UserControl
    {
        private const decimal BatasStokBahan = 99999999.99m;
        private const decimal BatasStokRetail = 99999999m;

        private User pengguna;
        private PengaturanAplikasi pengaturan;
        private InventoryService inventoryService;
        private List<CabangInventaris> daftarCabang = new List<CabangInventaris>();
        private int cabangAktif;
        private decimal stokSistemOpname;
        private bool sedangMemuat;
        private bool sedangMenyimpan;
        private bool siapPakai;

        public UcStokOpname()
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
                radioButtonProdukOpname.Enabled = pengaturan.EnableRetail;
                radioButtonBahanOpname.Enabled = pengaturan.EnableFnb;
                if (!pengaturan.EnableRetail && pengaturan.EnableFnb)
                {
                    radioButtonBahanOpname.Checked = true;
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
            dataGridViewOpnameTerbaru.AutoGenerateColumns = false;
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
                "Masih ada isian opname yang belum disimpan. Tinggalkan halaman dan buang perubahan?",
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
                MuatOpnameInternal(null);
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

        private void MuatOpnameInternal(int? pilihItemId)
        {
            comboBoxItemOpname.DataSource = null;
            dataGridViewOpnameTerbaru.DataSource = null;
            List<ItemInventaris> items = inventoryService.AmbilItem(
                pengguna,
                cabangAktif,
                TipeOpnameAktif());

            IsiComboItem(comboBoxItemOpname, items, pilihItemId);
            PerbaruiItemOpname(true);

            DataTable terbaru = inventoryService.AmbilMutasiTerbaru(pengguna, cabangAktif, "opname");

            if (!terbaru.Columns.Contains("selisih"))
            {
                terbaru.Columns.Add("selisih", typeof(decimal), "saldo - stok_sebelum");
            }

            dataGridViewOpnameTerbaru.DataSource = null;
            dataGridViewOpnameTerbaru.DataSource = terbaru;
            dataGridViewOpnameTerbaru.ClearSelection();

            if (items.Count == 0)
            {
                labelStatusAtas.Text = "Belum ada item yang dapat diopname.";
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

        private void AturFisikOpname(string tipe, decimal stok)
        {
            numericUpDownFisikOpname.DecimalPlaces = tipe == "material" ? 2 : 0;
            numericUpDownFisikOpname.Minimum = 0m;
            numericUpDownFisikOpname.Maximum = tipe == "material" ? BatasStokBahan : BatasStokRetail;
            numericUpDownFisikOpname.Increment = tipe == "material" ? 0.01m : 1m;
            decimal nilai = stok;
            if (nilai < numericUpDownFisikOpname.Minimum)
            {
                nilai = numericUpDownFisikOpname.Minimum;
            }
            if (nilai > numericUpDownFisikOpname.Maximum)
            {
                nilai = numericUpDownFisikOpname.Maximum;
            }
            numericUpDownFisikOpname.Value = nilai;
        }

        private void PerbaruiItemOpname(bool resetFisik)
        {
            ItemInventaris item = ItemTerpilih(comboBoxItemOpname);

            if (item == null)
            {
                stokSistemOpname = 0m;
                labelSatuanOpname.Text = "Pilih item untuk melihat satuan.";
                labelSatuanFisikOpname.Text = "satuan";
                labelStokSistemOpname.Text = "Stok sistem: -";
                labelStokSistemOpname.ForeColor = Tema.TeksLembut;
                if (resetFisik)
                {
                    numericUpDownFisikOpname.Value = 0m;
                }
                PerbaruiSelisihOpname();
                return;
            }

            stokSistemOpname = item.Stok;
            string satuan = string.IsNullOrWhiteSpace(item.Satuan) ? "satuan" : item.Satuan;
            labelSatuanOpname.Text = "Satuan: " + satuan;
            labelSatuanFisikOpname.Text = satuan;
            labelStokSistemOpname.Text = TeksStok(item, "Stok sistem: ");
            labelStokSistemOpname.ForeColor = WarnaStok(item);

            if (resetFisik)
            {
                AturFisikOpname(item.TipeItem, item.Stok);
            }

            PerbaruiSelisihOpname();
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

        private void PerbaruiSelisihOpname()
        {
            decimal selisih = numericUpDownFisikOpname.Value - stokSistemOpname;
            string tanda = selisih > 0m ? "+" : "";
            string keterangan = selisih == 0m
                ? " (sama)"
                : (selisih < 0m ? " (kurang dari sistem)" : " (lebih dari sistem)");
            labelNilaiSelisihOpname.Text = tanda + FormatAngka(selisih) + keterangan;
            labelNilaiSelisihOpname.ForeColor = selisih == 0m
                ? Tema.TeksLembut
                : (selisih < 0m ? Tema.PeringatanTeks : Tema.SuksesTeks);
        }

        private string TipeOpnameAktif()
        {
            return radioButtonBahanOpname.Checked ? "material" : "product";
        }

        private static ItemInventaris ItemTerpilih(ComboBox combo)
        {
            return combo.SelectedItem as ItemInventaris;
        }

        private bool AdaInputBelumTersimpan()
        {
            return numericUpDownFisikOpname.Value != stokSistemOpname ||
                textBoxKeteranganOpname.TextLength > 0;
        }

        private void BersihkanInputOpname()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                textBoxKeteranganOpname.Clear();
                ItemInventaris item = ItemTerpilih(comboBoxItemOpname);
                if (item != null)
                {
                    stokSistemOpname = item.Stok;
                    AturFisikOpname(item.TipeItem, item.Stok);
                }
                else
                {
                    numericUpDownFisikOpname.Value = 0m;
                    stokSistemOpname = 0m;
                }
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
            PerbaruiSelisihOpname();
        }

        private void ResetInputUntukCabangBaru()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                BersihkanInputOpname();
                comboBoxItemOpname.DataSource = null;
                dataGridViewOpnameTerbaru.DataSource = null;
                stokSistemOpname = 0m;
                numericUpDownFisikOpname.Value = 0m;
                PerbaruiItemOpname(false);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
        }

        private void PerbaruiAksi()
        {
            bool adaCabang = cabangAktif > 0 && inventoryService != null;
            buttonSimpanOpname.Enabled = !sedangMenyimpan && adaCabang && ItemTerpilih(comboBoxItemOpname) != null;
        }

        private void NonaktifkanAksi()
        {
            buttonSimpanOpname.Enabled = false;
        }

        private void SetSedangMenyimpan(bool nilai)
        {
            sedangMenyimpan = nilai;
            UseWaitCursor = nilai;
            Cursor = nilai ? Cursors.WaitCursor : Cursors.Default;
            PerbaruiAksi();
        }

        private void MuatUlangSetelahSimpan(int? pilihItemOpname)
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;

            try
            {
                MuatOpnameInternal(pilihItemOpname);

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
                comboBoxItemOpname.DataSource = null;
                dataGridViewOpnameTerbaru.DataSource = null;
                PerbaruiItemOpname(false);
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
                "Mengganti cabang akan membuang isian opname yang belum disimpan. Lanjutkan?"))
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

        private void radioButtonProdukOpname_CheckedChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai || !radioButtonProdukOpname.Checked)
            {
                return;
            }
            MuatOpnameUntukTipeBaru();
        }

        private void radioButtonBahanOpname_CheckedChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai || !radioButtonBahanOpname.Checked)
            {
                return;
            }
            MuatOpnameUntukTipeBaru();
        }

        private void MuatOpnameUntukTipeBaru()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                MuatOpnameInternal(null);
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("daftar item opname", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("daftar item opname", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("daftar item opname", ex);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

        private void comboBoxItemOpname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }

            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                PerbaruiItemOpname(true);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

        private void numericUpDownFisikOpname_ValueChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }
            PerbaruiSelisihOpname();
            PerbaruiAksi();
        }

        private void buttonSimpanOpname_Click(object sender, EventArgs e)
        {
            if (sedangMenyimpan || inventoryService == null)
            {
                return;
            }

            ItemInventaris item = ItemTerpilih(comboBoxItemOpname);
            if (item == null)
            {
                TampilkanPesan("Pilih item yang akan diopname.", "Stok Opname", MessageBoxIcon.Warning);
                return;
            }

            decimal selisih = numericUpDownFisikOpname.Value - stokSistemOpname;
            if (selisih != 0m && string.IsNullOrWhiteSpace(textBoxKeteranganOpname.Text))
            {
                TampilkanPesan("Keterangan wajib diisi karena ada selisih stok.", "Stok Opname", MessageBoxIcon.Warning);
                textBoxKeteranganOpname.Focus();
                return;
            }

            PermintaanOpname permintaan = new PermintaanOpname();
            permintaan.CabangId = cabangAktif;
            permintaan.TipeItem = item.TipeItem;
            permintaan.ItemId = item.Id;
            permintaan.StokSistemTerlihat = stokSistemOpname;
            permintaan.StokFisik = numericUpDownFisikOpname.Value;
            permintaan.Keterangan = textBoxKeteranganOpname.Text.Trim();

            SetSedangMenyimpan(true);
            try
            {
                HasilInventaris hasil = inventoryService.SimpanOpname(pengguna, pengaturan, permintaan);
                if (!hasil.Berhasil)
                {
                    TampilkanPesan(hasil.Pesan, "Stok Opname", MessageBoxIcon.Warning);
                    return;
                }

                BersihkanInputOpname();
                TampilkanPesan(hasil.Pesan, "Stok Opname", MessageBoxIcon.Information);
                MuatUlangSetelahSimpan(item.Id);
            }
            catch (MySqlException ex)
            {
                CatatGagal("Opname", ex);
                TampilkanPesan("Penyimpanan opname gagal atau belum dapat dipastikan. Periksa riwayat mutasi sebelum mencoba kembali.", "Stok Opname", MessageBoxIcon.Warning);
            }
            catch (ConfigurationErrorsException ex)
            {
                CatatGagal("Opname", ex);
                TampilkanPesan("Konfigurasi database tidak tersedia. Isian dipertahankan; periksa riwayat sebelum mencoba kembali.", "Stok Opname", MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesan(ex.Message, "Stok Opname", MessageBoxIcon.Warning);
            }
            finally
            {
                SetSedangMenyimpan(false);
            }
        }
    }
}
