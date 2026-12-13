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
    public partial class UcTransferStok : UserControl
    {
        private const int UkuranHalaman = 100;
        private const decimal BatasStokBahan = 99999999.99m;
        private const decimal BatasStokRetail = 99999999m;

        private User pengguna;
        private PengaturanAplikasi pengaturan;
        private InventoryService inventoryService;
        private List<CabangInventaris> daftarCabang = new List<CabangInventaris>();
        private List<BarisTransferStok> draftTransfer = new List<BarisTransferStok>();
        private TujuanProdukTransfer tujuanProduk;
        private int cabangAktif;
        private int? cabangTujuanAktif;
        private int? transferTerpilihId;
        private TransferStok detailTransferTerpilih;
        private int halamanTransfer;
        private int totalTransfer;
        private bool sedangMemuat;
        private bool sedangMenyimpan;
        private bool siapPakai;

        public UcTransferStok()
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
                radioButtonProdukTransfer.Enabled = pengaturan.EnableRetail;
                radioButtonBahanTransfer.Enabled = pengaturan.EnableFnb;
                if (!pengaturan.EnableRetail && pengaturan.EnableFnb)
                {
                    radioButtonBahanTransfer.Checked = true;
                }

                if (!pengaturan.EnableMultiBranch)
                {
                    // Tanpa multi-cabang tidak ada cabang tujuan: jangan buka query transfer
                    // sama sekali, cukup muat header cabang, nonaktifkan aksi, dan jelaskan alasannya.
                    MuatCabangAwal();
                    comboBoxCabang.Enabled = false;
                    NonaktifkanAksi();
                    labelStatusAtas.Text = "Transfer stok tidak tersedia karena multi-cabang dinonaktifkan.";
                    labelStatusAtas.ForeColor = Tema.PeringatanTeks;
                    TampilkanPesan(
                        "Transfer stok tidak tersedia karena multi-cabang dinonaktifkan.",
                        "Akses Ditolak",
                        MessageBoxIcon.Warning);
                    return;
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
                MuatDataTransfer();
            }
            else
            {
                labelStatusAtas.Text = "Tidak ada cabang operasional yang dapat diakses.";
                NonaktifkanAksi();
            }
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

            if (draftTransfer.Count == 0)
            {
                return true;
            }

            DialogResult jawaban = MessageBox.Show(
                "Masih ada draft transfer yang belum dikirim. Tinggalkan halaman dan buang draft?",
                "Perubahan Belum Disimpan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            return jawaban == DialogResult.Yes;
        }

        private void AturPermukaanData()
        {
            // Binding properties are applied explicitly: the standalone serializer
            // omits grid auto-generation and can hide unbound columns at design time.
            dataGridViewDraft.AutoGenerateColumns = false;
            dataGridViewTransfer.AutoGenerateColumns = false;
            dataGridViewDetailTransfer.AutoGenerateColumns = false;

            // Satu-satunya scroller halaman ini: grup anaknya berlebar tetap, jadi bar
            // horizontal tetap terjangkau saat shell menyempit. Panel isi sengaja tidak
            // ikut AutoScroll supaya tidak muncul dua bar vertikal.
            panelTransferIsi.AutoScroll = true;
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

        private void MuatDataTransfer()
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
                MuatTransferInternal();
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("data transfer", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("data transfer", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("data transfer", ex);
            }
            finally
            {
                sedangMemuat = false;
                PerbaruiAksi();
            }
        }

        private void MuatTransferInternal()
        {
            int? tujuanLama = cabangTujuanAktif;
            List<CabangInventaris> tujuan = inventoryService.AmbilTujuanTransfer(pengguna, cabangAktif);

            comboBoxTujuanTransfer.DataSource = null;
            comboBoxTujuanTransfer.DisplayMember = "NamaCabang";
            comboBoxTujuanTransfer.ValueMember = "Id";
            comboBoxTujuanTransfer.DataSource = tujuan;
            cabangTujuanAktif = PilihTujuanAwal(tujuan, tujuanLama);
            PilihTujuanCombo(cabangTujuanAktif);
            comboBoxTujuanTransfer.Enabled = tujuan.Count > 0;
            labelNilaiAsalTransfer.Text = NamaCabangAktif();

            comboBoxItemTransfer.DataSource = null;
            tujuanProduk = null;
            List<ItemInventaris> items = inventoryService.AmbilItem(
                pengguna,
                cabangAktif,
                TipeTransferAktif());
            IsiComboItem(comboBoxItemTransfer, items, null);
            AturQtyTransfer(TipeTransferAktif());
            PerbaruiItemTransfer();
            MuatProdukTujuanInternal();
            MuatDaftarTransferInternal();
            PerbaruiDraftGrid();

            if (tujuan.Count == 0)
            {
                labelStatusAtas.Text = "Tidak ada cabang tujuan transfer yang tersedia.";
            }
        }

        private int? PilihTujuanAwal(List<CabangInventaris> tujuan, int? tujuanLama)
        {
            if (tujuan == null || tujuan.Count == 0)
            {
                return null;
            }

            if (tujuanLama.HasValue)
            {
                for (int i = 0; i < tujuan.Count; i++)
                {
                    if (tujuan[i].Id == tujuanLama.Value)
                    {
                        return tujuan[i].Id;
                    }
                }
            }

            return tujuan[0].Id;
        }

        private void PilihTujuanCombo(int? id)
        {
            if (!id.HasValue)
            {
                comboBoxTujuanTransfer.SelectedIndex = -1;
                return;
            }

            for (int i = 0; i < comboBoxTujuanTransfer.Items.Count; i++)
            {
                CabangInventaris cabang = comboBoxTujuanTransfer.Items[i] as CabangInventaris;
                if (cabang != null && cabang.Id == id.Value)
                {
                    comboBoxTujuanTransfer.SelectedIndex = i;
                    return;
                }
            }

            comboBoxTujuanTransfer.SelectedIndex = -1;
        }

        private void MuatProdukTujuanInternal()
        {
            tujuanProduk = null;
            labelBarangTujuanTransfer.Text = "Belum tersedia";
            labelProdukTujuanInfo.Text = "Barang yang sama harus terdaftar di cabang penerima.";
            ItemInventaris item = ItemTerpilih(comboBoxItemTransfer);
            if (TipeTransferAktif() != "product")
            {
                labelBarangTujuanTransfer.Text = "Bahan baku yang sama (identitas global)";
                return;
            }
            if (!cabangTujuanAktif.HasValue || item == null) return;
            try
            {
                tujuanProduk = inventoryService.AmbilTujuanProdukTransfer(pengguna, cabangAktif,
                    cabangTujuanAktif.Value, item.Id);
                labelBarangTujuanTransfer.Text = tujuanProduk.Sku + " — " + tujuanProduk.NamaProdukTujuan;
                labelProdukTujuanInfo.Text = "Tujuan otomatis berdasarkan identitas katalog.";
            }
            catch (InvalidOperationException ex) { labelProdukTujuanInfo.Text = ex.Message; }
            catch (MySqlException ex) { CatatGagal("Pratinjau tujuan", ex); labelProdukTujuanInfo.Text = "Gagal memuat tujuan. Periksa koneksi database."; }
            catch (ConfigurationErrorsException ex) { CatatGagal("Pratinjau tujuan", ex); labelProdukTujuanInfo.Text = "Konfigurasi koneksi tidak valid."; }
        }

        private void MuatDaftarTransferInternal()
        {
            MuatDaftarTransferInternal(transferTerpilihId);
        }

        private void MuatDaftarTransferInternal(int? pilihTransferId)
        {
            ClearTransferSelection();
            int jumlah;
            DataTable tabel = inventoryService.AmbilDaftarTransfer(
                pengguna,
                cabangAktif,
                halamanTransfer,
                out jumlah);

            totalTransfer = jumlah;
            int halamanMaks = HalamanTerakhir(totalTransfer);

            if (halamanTransfer > halamanMaks)
            {
                halamanTransfer = halamanMaks;
                tabel = inventoryService.AmbilDaftarTransfer(
                    pengguna,
                    cabangAktif,
                    halamanTransfer,
                    out jumlah);
                totalTransfer = jumlah;
            }

            dataGridViewTransfer.DataSource = null;
            dataGridViewTransfer.DataSource = tabel;
            dataGridViewTransfer.ClearSelection();
            PerbaruiNavigasiTransfer();
            PerbaruiAksiTransfer();

            if (totalTransfer == 0)
            {
                labelPetunjukTransfer.Text = "Belum ada transfer untuk cabang ini.";
            }
            else if (pilihTransferId.HasValue)
            {
                PilihTransferPadaDaftar(pilihTransferId.Value);
            }
        }

        // Memilih kembali transfer yang sama setelah daftar dimuat ulang (ganti cabang/muat ulang).
        private void PilihTransferPadaDaftar(int id)
        {
            for (int i = 0; i < dataGridViewTransfer.Rows.Count; i++)
            {
                DataRowView baris = dataGridViewTransfer.Rows[i].DataBoundItem as DataRowView;
                if (baris == null || baris.Row == null || !baris.Row.Table.Columns.Contains("id"))
                {
                    continue;
                }
                if (Convert.ToInt32(baris["id"], CultureInfo.InvariantCulture) != id)
                {
                    continue;
                }

                dataGridViewTransfer.ClearSelection();
                dataGridViewTransfer.Rows[i].Selected = true;
                dataGridViewTransfer.CurrentCell = dataGridViewTransfer.Rows[i].Cells["kolomTransferNomor"];
                MuatDetailTransferTerpilih(id);
                return;
            }
        }

        private void ClearTransferSelection()
        {
            transferTerpilihId = null;
            detailTransferTerpilih = null;
            dataGridViewDetailTransfer.DataSource = null;
            dataGridViewTransfer.ClearSelection();
            labelPetunjukTransfer.Text = "Pilih transfer pending pada daftar untuk melihat rincian.";
            PerbaruiAksiTransfer();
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

        private void AturQtyTransfer(string tipe)
        {
            decimal min = tipe == "material" ? 0.01m : 1m;
            numericUpDownQtyTransfer.DecimalPlaces = tipe == "material" ? 2 : 0;
            numericUpDownQtyTransfer.Minimum = min;
            numericUpDownQtyTransfer.Maximum = tipe == "material" ? BatasStokBahan : BatasStokRetail;
            numericUpDownQtyTransfer.Increment = min;
            numericUpDownQtyTransfer.Value = min;
        }

        private void PerbaruiItemTransfer()
        {
            ItemInventaris item = ItemTerpilih(comboBoxItemTransfer);

            if (item == null)
            {
                labelSatuanTransfer.Text = "satuan";
                labelStokAsalTransfer.Text = "Stok asal: -";
                labelStokAsalTransfer.ForeColor = Tema.TeksLembut;
                return;
            }

            string satuan = string.IsNullOrWhiteSpace(item.Satuan) ? "satuan" : item.Satuan;
            labelSatuanTransfer.Text = satuan;
            labelStokAsalTransfer.Text = TeksStok(item, "Stok asal: ");
            labelStokAsalTransfer.ForeColor = WarnaStok(item);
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

        private string TipeTransferAktif()
        {
            return radioButtonBahanTransfer.Checked ? "material" : "product";
        }

        private static ItemInventaris ItemTerpilih(ComboBox combo)
        {
            return combo.SelectedItem as ItemInventaris;
        }

        private int? IdTujuanTerpilih()
        {
            CabangInventaris cabang = comboBoxTujuanTransfer.SelectedItem as CabangInventaris;
            return cabang == null ? (int?)null : cabang.Id;
        }

        private int? IdProdukTujuanTerpilih()
        {
            return tujuanProduk == null ? (int?)null : tujuanProduk.ProdukTujuanId;
        }

        private string NamaProdukTujuanTerpilih()
        {
            return tujuanProduk == null ? null : tujuanProduk.Sku + " — " + tujuanProduk.NamaProdukTujuan;
        }

        private void BersihkanDraftTransfer()
        {
            draftTransfer.Clear();
            PerbaruiDraftGrid();
            numericUpDownQtyTransfer.Value = numericUpDownQtyTransfer.Minimum;
        }

        private void ResetInputUntukCabangBaru()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                draftTransfer.Clear();
                dataGridViewDraft.DataSource = null;
                dataGridViewDraft.DataSource = draftTransfer;
                cabangTujuanAktif = null;
                tujuanProduk = null;
                dataGridViewDetailTransfer.DataSource = null;
                halamanTransfer = 0;
                comboBoxItemTransfer.DataSource = null;
                comboBoxTujuanTransfer.DataSource = null;
                dataGridViewTransfer.DataSource = null;
                PerbaruiItemTransfer();
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
        }

        private void PerbaruiDraftGrid()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                dataGridViewDraft.DataSource = null;
                dataGridViewDraft.DataSource = draftTransfer;
                dataGridViewDraft.ClearSelection();
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
        }

        private void PerbaruiAksi()
        {
            bool adaCabang = cabangAktif > 0 && inventoryService != null;
            bool transferAktif = adaCabang && pengaturan != null && pengaturan.EnableMultiBranch;

            buttonTambahTransfer.Enabled = !sedangMenyimpan && transferAktif &&
                cabangTujuanAktif.HasValue &&
                ItemTerpilih(comboBoxItemTransfer) != null &&
                (TipeTransferAktif() == "material" || IdProdukTujuanTerpilih().HasValue);
            buttonHapusBarisTransfer.Enabled = !sedangMenyimpan && transferAktif &&
                draftTransfer.Count > 0;
            buttonKirimTransfer.Enabled = !sedangMenyimpan && transferAktif &&
                draftTransfer.Count > 0 && cabangTujuanAktif.HasValue;
            PerbaruiNavigasiTransfer();
            PerbaruiAksiTransfer();
        }

        private void PerbaruiNavigasiTransfer()
        {
            int terakhir = HalamanTerakhir(totalTransfer);
            buttonSebelumnyaTransfer.Enabled = !sedangMenyimpan && halamanTransfer > 0;
            buttonBerikutnyaTransfer.Enabled = !sedangMenyimpan && halamanTransfer < terakhir;
            labelHalamanTransfer.Text = "Halaman " + (halamanTransfer + 1) + " dari " + (terakhir + 1) +
                " (" + totalTransfer + " transfer)";
        }

        private void PerbaruiAksiTransfer()
        {
            bool pending = detailTransferTerpilih != null &&
                string.Equals(detailTransferTerpilih.Status, "pending", StringComparison.OrdinalIgnoreCase);
            buttonTerimaTransfer.Enabled = !sedangMenyimpan && pending &&
                detailTransferTerpilih.CabangTujuanId == cabangAktif;
            buttonBatalkanTransfer.Enabled = !sedangMenyimpan && pending &&
                detailTransferTerpilih.CabangAsalId == cabangAktif;
            buttonMuatUlangTransfer.Enabled = !sedangMenyimpan &&
                pengaturan != null && pengaturan.EnableMultiBranch;
        }

        private void NonaktifkanAksi()
        {
            buttonTambahTransfer.Enabled = false;
            buttonHapusBarisTransfer.Enabled = false;
            buttonKirimTransfer.Enabled = false;
            buttonTerimaTransfer.Enabled = false;
            buttonBatalkanTransfer.Enabled = false;
            buttonMuatUlangTransfer.Enabled = false;
            buttonSebelumnyaTransfer.Enabled = false;
            buttonBerikutnyaTransfer.Enabled = false;
        }

        private void SetSedangMenyimpan(bool nilai)
        {
            sedangMenyimpan = nilai;
            UseWaitCursor = nilai;
            Cursor = nilai ? Cursors.WaitCursor : Cursors.Default;
            PerbaruiAksi();
        }

        private void MuatUlangSetelahSimpan()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;

            try
            {
                MuatTransferInternal();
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
            KosongkanPilihanTransfer();

            string pesan = ex is InvalidOperationException
                ? ex.Message
                : "Data " + konteks + " tidak dapat dimuat. Periksa koneksi database lalu coba lagi.";
            TampilkanPesan(pesan, "Inventaris", MessageBoxIcon.Warning);
        }

        private void KosongkanPilihanTransfer()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                comboBoxItemTransfer.DataSource = null;
                tujuanProduk = null;
                dataGridViewTransfer.DataSource = null;
                ClearTransferSelection();
                PerbaruiItemTransfer();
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

        private void TampilkanPesan(string pesan)
        {
            TampilkanPesan(pesan, "Inventaris", MessageBoxIcon.Information);
        }

        private void TampilkanPesan(string pesan, string judul, MessageBoxIcon ikon)
        {
            MessageBox.Show(
                string.IsNullOrWhiteSpace(pesan) ? "Operasi transfer stok selesai." : pesan,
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

        private static int HalamanTerakhir(int total)
        {
            if (total <= 0)
            {
                return 0;
            }
            return (total - 1) / UkuranHalaman;
        }

        private static string FormatAngka(decimal nilai)
        {
            return nilai.ToString("#,##0.##", CultureInfo.CurrentCulture);
        }

        private static decimal BatasQty(string tipe)
        {
            return tipe == "material" ? BatasStokBahan : BatasStokRetail;
        }

        private void PerbaruiDraftDanPerubahan()
        {
            PerbaruiAksi();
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

            if (draftTransfer.Count > 0 && !KonfirmasiBuangPerubahan(
                "Perubahan Belum Disimpan",
                "Mengganti cabang akan membuang seluruh draft transfer. Lanjutkan?"))
            {
                PulihkanPilihanCabang();
                return;
            }

            cabangAktif = baru.Id;
            ResetInputUntukCabangBaru();
            labelNilaiAsalTransfer.Text = NamaCabangAktif();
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
            halamanTransfer = 0;
            labelStatusAtas.Text = "Cabang: " + NamaCabangAktif();
            labelStatusAtas.ForeColor = Tema.TeksLembut;
            MuatDataTransfer();
        }

        private void comboBoxTujuanTransfer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }

            int? tujuanBaru = IdTujuanTerpilih();
            if (tujuanBaru == cabangTujuanAktif)
            {
                return;
            }

            if (draftTransfer.Count > 0 && !KonfirmasiBuangPerubahan(
                "Draft Transfer",
                "Mengganti cabang tujuan akan menghapus seluruh draft transfer. Lanjutkan?"))
            {
                bool guardSebelumnya = sedangMemuat;
                sedangMemuat = true;
                try
                {
                    PilihTujuanCombo(cabangTujuanAktif);
                }
                finally
                {
                    sedangMemuat = guardSebelumnya;
                }
                return;
            }

            draftTransfer.Clear();
            PerbaruiDraftGrid();
            cabangTujuanAktif = tujuanBaru;
            tujuanProduk = null;

            try
            {
                bool guardSebelumnya = sedangMemuat;
                sedangMemuat = true;
                try
                {
                    MuatProdukTujuanInternal();
                }
                finally
                {
                    sedangMemuat = guardSebelumnya;
                }
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("produk cabang tujuan", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("produk cabang tujuan", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("produk cabang tujuan", ex);
            }

            PerbaruiDraftDanPerubahan();
        }

        private void radioButtonProdukTransfer_CheckedChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai || !radioButtonProdukTransfer.Checked)
            {
                return;
            }
            MuatTransferUntukTipeBaru();
        }

        private void radioButtonBahanTransfer_CheckedChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai || !radioButtonBahanTransfer.Checked)
            {
                return;
            }
            MuatTransferUntukTipeBaru();
        }

        private void MuatTransferUntukTipeBaru()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                AturQtyTransfer(TipeTransferAktif());
                List<ItemInventaris> items = inventoryService.AmbilItem(
                    pengguna,
                    cabangAktif,
                    TipeTransferAktif());
                IsiComboItem(comboBoxItemTransfer, items, null);
                PerbaruiItemTransfer();
                MuatProdukTujuanInternal();
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("daftar item transfer", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("daftar item transfer", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("daftar item transfer", ex);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiDraftDanPerubahan();
            }
        }

        private void comboBoxItemTransfer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                AturQtyTransfer(TipeTransferAktif());
                PerbaruiItemTransfer();
                MuatProdukTujuanInternal();
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiDraftDanPerubahan();
            }
        }

        private void buttonTambahTransfer_Click(object sender, EventArgs e)
        {
            if (sedangMenyimpan)
            {
                return;
            }

            if (!cabangTujuanAktif.HasValue)
            {
                TampilkanPesan("Pilih cabang tujuan transfer terlebih dahulu.", "Transfer Stok", MessageBoxIcon.Warning);
                return;
            }

            ItemInventaris item = ItemTerpilih(comboBoxItemTransfer);
            if (item == null)
            {
                TampilkanPesan("Pilih item asal transfer terlebih dahulu.", "Transfer Stok", MessageBoxIcon.Warning);
                return;
            }

            string tipe = item.TipeItem;
            decimal qty = numericUpDownQtyTransfer.Value;
            if (qty <= 0m)
            {
                TampilkanPesan("Qty transfer harus lebih dari 0.", "Transfer Stok", MessageBoxIcon.Warning);
                return;
            }

            int? produkTujuanId = null;
            string namaProdukTujuan = null;
            if (tipe == "product")
            {
                produkTujuanId = IdProdukTujuanTerpilih();
                namaProdukTujuan = NamaProdukTujuanTerpilih();
                if (!produkTujuanId.HasValue)
                {
                    TampilkanPesan("Barang yang sama belum tersedia. Lengkapi master produk.", "Transfer Stok", MessageBoxIcon.Warning);
                    return;
                }
            }

            BarisTransferStok pasangan = null;
            for (int i = 0; i < draftTransfer.Count; i++)
            {
                BarisTransferStok baris = draftTransfer[i];
                if (baris.TipeItem == tipe && baris.ItemAsalId == item.Id)
                {
                    if (tipe == "product" && baris.ProdukTujuanId != produkTujuanId)
                    {
                        TampilkanPesan(
                            "Satu item asal hanya boleh memiliki satu produk tujuan dalam satu transfer. Hapus baris lama terlebih dahulu.",
                            "Transfer Stok",
                            MessageBoxIcon.Warning);
                        return;
                    }
                    pasangan = baris;
                    break;
                }
            }

            if (pasangan != null)
            {
                decimal total = pasangan.Qty + qty;
                if (total > BatasQty(tipe))
                {
                    TampilkanPesan("Total qty draft melebihi batas yang dapat disimpan.", "Transfer Stok", MessageBoxIcon.Warning);
                    return;
                }
                pasangan.Qty = total;
            }
            else
            {
                BarisTransferStok baris = new BarisTransferStok();
                baris.TipeItem = tipe;
                baris.ItemAsalId = item.Id;
                baris.ProdukTujuanId = produkTujuanId;
                baris.Qty = qty;
                baris.NamaItemAsal = item.Nama;
                baris.NamaProdukTujuan = namaProdukTujuan;
                draftTransfer.Add(baris);
            }

            PerbaruiDraftGrid();
            PerbaruiDraftDanPerubahan();
        }

        private void buttonHapusBarisTransfer_Click(object sender, EventArgs e)
        {
            if (dataGridViewDraft.SelectedRows.Count == 0)
            {
                TampilkanPesan("Pilih baris draft yang akan dihapus.", "Transfer Stok", MessageBoxIcon.Information);
                return;
            }

            int indeks = dataGridViewDraft.SelectedRows[0].Index;
            if (indeks < 0 || indeks >= draftTransfer.Count)
            {
                return;
            }

            draftTransfer.RemoveAt(indeks);
            PerbaruiDraftGrid();
            PerbaruiDraftDanPerubahan();
        }

        private void buttonKirimTransfer_Click(object sender, EventArgs e)
        {
            if (sedangMenyimpan)
            {
                return;
            }
            if (draftTransfer.Count == 0 || !cabangTujuanAktif.HasValue)
            {
                TampilkanPesan("Tambahkan item dan pilih cabang tujuan sebelum mengirim transfer.", "Transfer Stok", MessageBoxIcon.Warning);
                return;
            }

            string namaTujuan = (comboBoxTujuanTransfer.SelectedItem as CabangInventaris) == null
                ? "cabang tujuan"
                : ((CabangInventaris)comboBoxTujuanTransfer.SelectedItem).NamaCabang;
            DialogResult konfirmasi = MessageBox.Show(
                "Kirim transfer " + draftTransfer.Count + " baris ke " + namaTujuan + "?",
                "Konfirmasi Kirim Transfer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (konfirmasi != DialogResult.Yes)
            {
                return;
            }

            PermintaanTransfer permintaan = new PermintaanTransfer();
            permintaan.CabangAsalId = cabangAktif;
            permintaan.CabangTujuanId = cabangTujuanAktif.Value;
            foreach (BarisTransferStok baris in draftTransfer)
                permintaan.Detail.Add(new BarisKirimTransfer { TipeItem = baris.TipeItem,
                    ItemAsalId = baris.ItemAsalId, Qty = baris.Qty });

            SetSedangMenyimpan(true);
            try
            {
                HasilInventaris hasil = inventoryService.KirimTransfer(pengguna, pengaturan, permintaan);
                if (!hasil.Berhasil)
                {
                    TampilkanPesan(hasil.Pesan, "Transfer Stok", MessageBoxIcon.Warning);
                    return;
                }

                BersihkanDraftTransfer();
                TampilkanPesan(hasil.Pesan, "Transfer Stok", MessageBoxIcon.Information);
                MuatUlangSetelahSimpan();
            }
            catch (MySqlException ex)
            {
                CatatGagal("Kirim transfer", ex);
                TampilkanPesan("Penyimpanan transfer gagal atau belum dapat dipastikan. Periksa daftar transfer sebelum mencoba kembali.", "Transfer Stok", MessageBoxIcon.Warning);
            }
            catch (ConfigurationErrorsException ex)
            {
                CatatGagal("Kirim transfer", ex);
                TampilkanPesan("Konfigurasi database tidak tersedia. Periksa daftar transfer sebelum mencoba kembali.", "Transfer Stok", MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesan(ex.Message, "Transfer Stok", MessageBoxIcon.Warning);
            }
            finally
            {
                SetSedangMenyimpan(false);
            }
        }

        private void dataGridViewTransfer_SelectionChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }

            if (dataGridViewTransfer.SelectedRows.Count == 0)
            {
                transferTerpilihId = null;
                detailTransferTerpilih = null;
                dataGridViewDetailTransfer.DataSource = null;
                PerbaruiAksiTransfer();
                return;
            }

            DataRowView baris = dataGridViewTransfer.SelectedRows[0].DataBoundItem as DataRowView;
            if (baris == null || baris.Row == null || !baris.Row.Table.Columns.Contains("id"))
            {
                transferTerpilihId = null;
                detailTransferTerpilih = null;
                PerbaruiAksiTransfer();
                return;
            }

            MuatDetailTransferTerpilih(Convert.ToInt32(baris["id"], CultureInfo.InvariantCulture));
        }

        // Dipakai handler seleksi dan pemulihan pilihan setelah ganti cabang/daftar dimuat ulang.
        private void MuatDetailTransferTerpilih(int id)
        {
            transferTerpilihId = id;

            try
            {
                detailTransferTerpilih = inventoryService.AmbilDetailTransfer(pengguna, cabangAktif, id);
                dataGridViewDetailTransfer.DataSource = null;
                dataGridViewDetailTransfer.DataSource = detailTransferTerpilih.Detail;
                dataGridViewDetailTransfer.ClearSelection();
                PerbaruiAksiTransfer();
                TampilkanStatusTransferTerpilih();
            }
            catch (InvalidOperationException ex)
            {
                detailTransferTerpilih = null;
                dataGridViewDetailTransfer.DataSource = null;
                TanganiGagalMuat("rincian transfer", ex);
                PerbaruiAksiTransfer();
            }
            catch (MySqlException ex)
            {
                detailTransferTerpilih = null;
                dataGridViewDetailTransfer.DataSource = null;
                TanganiGagalMuat("rincian transfer", ex);
                PerbaruiAksiTransfer();
            }
            catch (ConfigurationErrorsException ex)
            {
                detailTransferTerpilih = null;
                dataGridViewDetailTransfer.DataSource = null;
                TanganiGagalMuat("rincian transfer", ex);
                PerbaruiAksiTransfer();
            }
        }

        private void TampilkanStatusTransferTerpilih()
        {
            if (detailTransferTerpilih == null)
            {
                labelPetunjukTransfer.Text = "Pilih transfer pending pada daftar untuk melihat rincian.";
                return;
            }

            labelPetunjukTransfer.Text = detailTransferTerpilih.NomorTransfer + " · " +
                detailTransferTerpilih.Status + " · " +
                NamaCabang(detailTransferTerpilih.CabangAsalId) + " → " +
                NamaCabang(detailTransferTerpilih.CabangTujuanId);
            foreach (BarisTransferStok baris in detailTransferTerpilih.Detail)
            {
                if (baris.TipeItem != "product") continue;
                labelPetunjukTransfer.Text += baris.IdentitasTerverifikasi
                    ? " · SKU " + baris.SkuKatalog
                    : " · Identitas barang belum terverifikasi (transfer lama)";
            }
        }

        private string NamaCabang(int id)
        {
            for (int i = 0; i < daftarCabang.Count; i++)
            {
                if (daftarCabang[i].Id == id)
                {
                    return daftarCabang[i].NamaCabang;
                }
            }
            if (detailTransferTerpilih != null &&
                (detailTransferTerpilih.CabangAsalId == id || detailTransferTerpilih.CabangTujuanId == id))
            {
                return id == detailTransferTerpilih.CabangAsalId
                    ? "Cabang asal"
                    : "Cabang tujuan";
            }
            return "Cabang #" + id;
        }

        private void buttonSebelumnyaTransfer_Click(object sender, EventArgs e)
        {
            if (halamanTransfer <= 0 || sedangMenyimpan)
            {
                return;
            }
            halamanTransfer--;
            MuatDaftarTransferDenganPesan();
        }

        private void buttonBerikutnyaTransfer_Click(object sender, EventArgs e)
        {
            if (halamanTransfer >= HalamanTerakhir(totalTransfer) || sedangMenyimpan)
            {
                return;
            }
            halamanTransfer++;
            MuatDaftarTransferDenganPesan();
        }

        private void MuatDaftarTransferDenganPesan()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                MuatDaftarTransferInternal();
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("daftar transfer", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("daftar transfer", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("daftar transfer", ex);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

        private void buttonMuatUlangTransfer_Click(object sender, EventArgs e)
        {
            if (sedangMenyimpan || sedangMemuat)
            {
                return;
            }

            MuatDaftarTransferDenganPesan();
        }

        private void buttonTerimaTransfer_Click(object sender, EventArgs e)
        {
            if (sedangMenyimpan || !transferTerpilihId.HasValue || detailTransferTerpilih == null)
            {
                return;
            }

            DialogResult jawaban = MessageBox.Show(
                "Terima transfer " + detailTransferTerpilih.NomorTransfer + "? Stok akan ditambahkan ke cabang tujuan.",
                "Konfirmasi Terima Transfer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (jawaban != DialogResult.Yes)
            {
                return;
            }

            SetSedangMenyimpan(true);
            try
            {
                HasilInventaris hasil = inventoryService.TerimaTransfer(
                    pengguna,
                    cabangAktif,
                    transferTerpilihId.Value);
                if (!hasil.Berhasil)
                {
                    TampilkanPesan(hasil.Pesan, "Transfer Stok", MessageBoxIcon.Warning);
                    return;
                }

                ClearTransferSelection();
                TampilkanPesan(hasil.Pesan, "Transfer Stok", MessageBoxIcon.Information);
                MuatUlangSetelahSimpan();
            }
            catch (MySqlException ex)
            {
                CatatGagal("Terima transfer", ex);
                TampilkanPesan("Penyimpanan penerimaan tidak dapat dipastikan. Periksa daftar transfer sebelum mencoba kembali.", "Transfer Stok", MessageBoxIcon.Warning);
            }
            catch (ConfigurationErrorsException ex)
            {
                CatatGagal("Terima transfer", ex);
                TampilkanPesan("Konfigurasi database tidak tersedia. Periksa daftar transfer sebelum mencoba kembali.", "Transfer Stok", MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesan(ex.Message, "Transfer Stok", MessageBoxIcon.Warning);
            }
            finally
            {
                SetSedangMenyimpan(false);
            }
        }

        private void buttonBatalkanTransfer_Click(object sender, EventArgs e)
        {
            if (sedangMenyimpan || !transferTerpilihId.HasValue || detailTransferTerpilih == null)
            {
                return;
            }

            DialogResult jawaban = MessageBox.Show(
                "Batalkan transfer " + detailTransferTerpilih.NomorTransfer + "? Stok akan dikembalikan ke cabang asal.",
                "Konfirmasi Batal Transfer",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (jawaban != DialogResult.Yes)
            {
                return;
            }

            SetSedangMenyimpan(true);
            try
            {
                HasilInventaris hasil = inventoryService.BatalkanTransfer(
                    pengguna,
                    cabangAktif,
                    transferTerpilihId.Value);
                if (!hasil.Berhasil)
                {
                    TampilkanPesan(hasil.Pesan, "Transfer Stok", MessageBoxIcon.Warning);
                    return;
                }

                ClearTransferSelection();
                TampilkanPesan(hasil.Pesan, "Transfer Stok", MessageBoxIcon.Information);
                MuatUlangSetelahSimpan();
            }
            catch (MySqlException ex)
            {
                CatatGagal("Batalkan transfer", ex);
                TampilkanPesan("Penyimpanan pembatalan tidak dapat dipastikan. Periksa daftar transfer sebelum mencoba kembali.", "Transfer Stok", MessageBoxIcon.Warning);
            }
            catch (ConfigurationErrorsException ex)
            {
                CatatGagal("Batalkan transfer", ex);
                TampilkanPesan("Konfigurasi database tidak tersedia. Periksa daftar transfer sebelum mencoba kembali.", "Transfer Stok", MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                TampilkanPesan(ex.Message, "Transfer Stok", MessageBoxIcon.Warning);
            }
            finally
            {
                SetSedangMenyimpan(false);
            }
        }
    }
}
