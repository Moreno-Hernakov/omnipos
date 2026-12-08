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
    public partial class UcInventaris : UserControl
    {
        private const int UkuranHalaman = 100;
        private const decimal BatasStokBahan = 99999999.99m;
        private const decimal BatasStokRetail = 99999999m;
        private const decimal BatasHarga = 9999999999.99m;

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
        private int halamanMutasi;
        private int totalMutasi;
        private decimal stokSistemOpname;
        private bool sedangMemuat;
        private bool sedangMenyimpan;
        private bool adaPerubahan;
        private bool siapPakai;
        private readonly HashSet<TabPage> halamanDimuat = new HashSet<TabPage>();

        public UcInventaris()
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
                if (!pengaturan.EnableMultiBranch && tabControlInventaris.TabPages.Contains(tabPageTransfer))
                {
                    tabControlInventaris.TabPages.Remove(tabPageTransfer);
                }

                radioButtonProdukMasuk.Enabled = pengaturan.EnableRetail;
                radioButtonProdukOpname.Enabled = pengaturan.EnableRetail;
                radioButtonProdukTransfer.Enabled = pengaturan.EnableRetail;
                radioButtonBahanMasuk.Enabled = pengaturan.EnableFnb;
                radioButtonBahanOpname.Enabled = pengaturan.EnableFnb;
                radioButtonBahanTransfer.Enabled = pengaturan.EnableFnb;
                if (!pengaturan.EnableRetail && pengaturan.EnableFnb)
                {
                    radioButtonBahanMasuk.Checked = true;
                    radioButtonBahanOpname.Checked = true;
                    radioButtonBahanTransfer.Checked = true;
                }
                SiapkanFilterMutasi();
                dateTimePickerDariMutasi.Value = DateTime.Today.AddDays(-30);
                dateTimePickerSampaiMutasi.Value = DateTime.Today;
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
                halamanDimuat.Clear();
                MuatDataTabAktif();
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
            dataGridViewOpnameTerbaru.AutoGenerateColumns = false;
            dataGridViewDraft.AutoGenerateColumns = false;
            dataGridViewTransfer.AutoGenerateColumns = false;
            dataGridViewDetailTransfer.AutoGenerateColumns = false;
            dataGridViewMutasi.AutoGenerateColumns = false;
            foreach (DataGridViewColumn kolom in dataGridViewMutasi.Columns)
            {
                kolom.Visible = true;
            }

            // Satu-satunya scroller tab transfer adalah panel ini: grup anaknya
            // berlebar tetap, jadi bar horizontal tetap terjangkau saat shell menyempit.
            // Tab luar tidak boleh ikut AutoScroll, kalau tidak muncul dua bar vertikal.
            panelTransferIsi.AutoScroll = true;

            // Strip filter mutasi juga menggulir mendatar di lebar sempit. Sisakan
            // tinggi untuk bar horizontal itu, kalau tidak bar vertikal ikut muncul.
            int isiFilterMutasi = 0;
            foreach (Control kontrol in panelFilterMutasi.Controls)
            {
                if (kontrol.Bottom > isiFilterMutasi)
                {
                    isiFilterMutasi = kontrol.Bottom;
                }
            }
            panelFilterMutasi.Height = isiFilterMutasi + SystemInformation.HorizontalScrollBarHeight;

            // Navigasi inventaris sudah tersedia di sidebar shell; jangan tampilkan tab duplikat.
            tabControlInventaris.Appearance = TabAppearance.FlatButtons;
            tabControlInventaris.SizeMode = TabSizeMode.Fixed;
            tabControlInventaris.ItemSize = new Size(0, 1);
        }

        public void PilihTab(string kunciMenu)
        {
            if (string.IsNullOrWhiteSpace(kunciMenu))
            {
                return;
            }

            TabPage tujuan = null;

            switch (kunciMenu)
            {
                case "stok-masuk":
                    tujuan = tabPageMasuk;
                    break;
                case "stok-opname":
                    tujuan = tabPageOpname;
                    break;
                case "stok-transfer":
                    if (!tabControlInventaris.TabPages.Contains(tabPageTransfer))
                    {
                        TampilkanPesan(
                            "Transfer stok tidak tersedia karena multi-cabang dinonaktifkan.",
                            "Akses Ditolak",
                            MessageBoxIcon.Warning);
                        return;
                    }
                    tujuan = tabPageTransfer;
                    break;
                case "stok-mutasi":
                    tujuan = tabPageMutasi;
                    break;
            }

            if (tujuan == null)
            {
                return;
            }

            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;

            try
            {
                tabControlInventaris.SelectedTab = tujuan;
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }

            if (!halamanDimuat.Contains(tujuan))
            {
                MuatDataTabAktif();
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

            adaPerubahan = AdaInputBelumTersimpan();

            if (!adaPerubahan)
            {
                return true;
            }

            DialogResult jawaban = MessageBox.Show(
                "Masih ada isian stok masuk, opname, atau draft transfer yang belum disimpan. Tinggalkan halaman dan buang perubahan?",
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

        private void SiapkanFilterMutasi()
        {
            comboBoxTipeMutasi.Items.Clear();
            comboBoxTipeMutasi.Items.Add("Semua tipe");
            comboBoxTipeMutasi.Items.Add("Produk");
            comboBoxTipeMutasi.Items.Add("Bahan baku");
            comboBoxTipeMutasi.SelectedIndex = 0;

            comboBoxSumberMutasi.Items.Clear();
            comboBoxSumberMutasi.Items.Add("Semua sumber");
            comboBoxSumberMutasi.Items.Add("sale");
            comboBoxSumberMutasi.Items.Add("restock");
            comboBoxSumberMutasi.Items.Add("opname");
            comboBoxSumberMutasi.Items.Add("transfer_in");
            comboBoxSumberMutasi.Items.Add("transfer_out");
            comboBoxSumberMutasi.Items.Add("transfer_cancel");
            comboBoxSumberMutasi.Items.Add("void");
            comboBoxSumberMutasi.SelectedIndex = 0;

            comboBoxItemMutasi.DataSource = null;
            comboBoxItemMutasi.Enabled = false;
        }

        private void MuatDataTabAktif()
        {
            if (!siapPakai || inventoryService == null || cabangAktif <= 0 || sedangMemuat)
            {
                return;
            }

            if (halamanDimuat.Contains(tabControlInventaris.SelectedTab))
            {
                return;
            }

            sedangMemuat = true;

            try
            {
                labelStatusAtas.Text = "Cabang: " + NamaCabangAktif();
                labelStatusAtas.ForeColor = Tema.TeksLembut;
                if (tabControlInventaris.SelectedTab == tabPageMasuk)
                {
                    MuatMasukInternal(null);
                }
                else if (tabControlInventaris.SelectedTab == tabPageOpname)
                {
                    MuatOpnameInternal(null);
                }
                else if (tabControlInventaris.SelectedTab == tabPageTransfer)
                {
                    MuatTransferInternal();
                }
                else if (tabControlInventaris.SelectedTab == tabPageMutasi)
                {
                    MuatPilihanItemMutasiInternal();
                    halamanMutasi = 0;
                    MuatMutasiInternal();
                }

                halamanDimuat.Add(tabControlInventaris.SelectedTab);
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

        private void MuatTransferInternal()
        {
            if (!tabControlInventaris.TabPages.Contains(tabPageTransfer))
            {
                return;
            }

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

        // Memilih kembali transfer yang sama setelah daftar dimuat ulang (ganti cabang/pindah halaman).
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

        private void MuatPilihanItemMutasiInternal()
        {
            string tipe = TipeMutasiTerpilih();

            if (tipe == null)
            {
                comboBoxItemMutasi.DataSource = null;
                comboBoxItemMutasi.Enabled = false;
                return;
            }

            List<ItemInventaris> pilihan = inventoryService.AmbilPilihanRiwayat(
                pengguna,
                cabangAktif,
                tipe);
            List<ItemInventaris> semua = new List<ItemInventaris>();
            ItemInventaris semuaItem = new ItemInventaris();
            semuaItem.Id = 0;
            semuaItem.Nama = "Semua item";
            semuaItem.TipeItem = tipe;
            semua.Add(semuaItem);

            if (pilihan != null)
            {
                semua.AddRange(pilihan);
            }

            IsiComboItem(comboBoxItemMutasi, semua, 0);
            comboBoxItemMutasi.Enabled = true;
        }

        private void MuatMutasiInternal()
        {
            DateTime dari = dateTimePickerDariMutasi.Value.Date;
            DateTime sampai = dateTimePickerSampaiMutasi.Value.Date;

            if (dari > sampai)
            {
                throw new InvalidOperationException("Tanggal awal tidak boleh melewati tanggal akhir.");
            }

            FilterMutasi filter = new FilterMutasi();
            filter.CabangId = cabangAktif;
            filter.TipeItem = TipeMutasiTerpilih();
            filter.ItemId = IdItemMutasiTerpilih();
            filter.Sumber = SumberMutasiTerpilih();
            filter.Dari = dari;
            filter.Sampai = sampai;

            int jumlah;
            DataTable tabel = inventoryService.AmbilMutasi(
                pengguna,
                filter,
                halamanMutasi,
                out jumlah);

            totalMutasi = jumlah;
            int halamanMaks = HalamanTerakhir(totalMutasi);

            if (halamanMutasi > halamanMaks)
            {
                halamanMutasi = halamanMaks;
                tabel = inventoryService.AmbilMutasi(
                    pengguna,
                    filter,
                    halamanMutasi,
                    out jumlah);
                totalMutasi = jumlah;
            }

            dataGridViewMutasi.DataSource = null;
            dataGridViewMutasi.DataSource = tabel;
            dataGridViewMutasi.ClearSelection();
            PerbaruiNavigasiMutasi();

            if (totalMutasi == 0)
            {
                labelStatusAtas.Text = "Tidak ada mutasi pada filter dan periode ini.";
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

        private void AturQtyTransfer(string tipe)
        {
            decimal min = tipe == "material" ? 0.01m : 1m;
            numericUpDownQtyTransfer.DecimalPlaces = tipe == "material" ? 2 : 0;
            numericUpDownQtyTransfer.Minimum = min;
            numericUpDownQtyTransfer.Maximum = tipe == "material" ? BatasStokBahan : BatasStokRetail;
            numericUpDownQtyTransfer.Increment = min;
            numericUpDownQtyTransfer.Value = min;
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

        private string TipeMasukAktif()
        {
            return radioButtonBahanMasuk.Checked ? "material" : "product";
        }

        private string TipeOpnameAktif()
        {
            return radioButtonBahanOpname.Checked ? "material" : "product";
        }

        private string TipeTransferAktif()
        {
            return radioButtonBahanTransfer.Checked ? "material" : "product";
        }

        private string TipeMutasiTerpilih()
        {
            if (comboBoxTipeMutasi.SelectedIndex == 1)
            {
                return "product";
            }
            if (comboBoxTipeMutasi.SelectedIndex == 2)
            {
                return "material";
            }
            return null;
        }

        private int? IdItemMutasiTerpilih()
        {
            ItemInventaris item = ItemTerpilih(comboBoxItemMutasi);
            if (item == null || item.Id <= 0)
            {
                return null;
            }
            return item.Id;
        }

        private string SumberMutasiTerpilih()
        {
            if (comboBoxSumberMutasi.SelectedIndex <= 0)
            {
                return null;
            }
            return comboBoxSumberMutasi.SelectedItem as string;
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

        private bool AdaInputBelumTersimpan()
        {
            decimal defaultQty = TipeMasukAktif() == "material" ? 0.01m : 1m;
            bool masukBerubah = numericUpDownQtyMasuk.Value != defaultQty ||
                textBoxDokumenMasuk.TextLength > 0 ||
                textBoxKeteranganMasuk.TextLength > 0 ||
                checkBoxUbahHarga.Checked;

            bool opnameBerubah = numericUpDownFisikOpname.Value != stokSistemOpname ||
                textBoxKeteranganOpname.TextLength > 0;

            adaPerubahan = masukBerubah || opnameBerubah || draftTransfer.Count > 0;
            return adaPerubahan;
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
                BersihkanInputMasuk();
                BersihkanInputOpname();
                draftTransfer.Clear();
                dataGridViewDraft.DataSource = null;
                dataGridViewDraft.DataSource = draftTransfer;
                cabangTujuanAktif = null;
                tujuanProduk = null;
                dataGridViewDetailTransfer.DataSource = null;
                halamanTransfer = 0;
                halamanMutasi = 0;
                stokSistemOpname = 0m;
                comboBoxItemMasuk.DataSource = null;
                comboBoxItemOpname.DataSource = null;
                comboBoxItemTransfer.DataSource = null;
                comboBoxItemMutasi.DataSource = null;
                comboBoxTujuanTransfer.DataSource = null;
                dataGridViewMasukTerbaru.DataSource = null;
                dataGridViewOpnameTerbaru.DataSource = null;
                dataGridViewTransfer.DataSource = null;
                dataGridViewMutasi.DataSource = null;
                numericUpDownFisikOpname.Value = 0m;
                PerbaruiItemMasuk();
                PerbaruiItemOpname(false);
                PerbaruiItemTransfer();
                halamanDimuat.Clear();
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
            adaPerubahan = false;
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
            buttonSimpanMasuk.Enabled = !sedangMenyimpan && adaCabang && ItemTerpilih(comboBoxItemMasuk) != null;
            buttonSimpanOpname.Enabled = !sedangMenyimpan && adaCabang && ItemTerpilih(comboBoxItemOpname) != null;
            buttonTambahTransfer.Enabled = !sedangMenyimpan &&
                tabControlInventaris.TabPages.Contains(tabPageTransfer) &&
                cabangTujuanAktif.HasValue &&
                ItemTerpilih(comboBoxItemTransfer) != null &&
                (TipeTransferAktif() == "material" || IdProdukTujuanTerpilih().HasValue);
            buttonHapusBarisTransfer.Enabled = !sedangMenyimpan &&
                draftTransfer.Count > 0;
            buttonKirimTransfer.Enabled = !sedangMenyimpan &&
                draftTransfer.Count > 0 && cabangTujuanAktif.HasValue;
            buttonTampilkanMutasi.Enabled = !sedangMenyimpan && adaCabang;
            PerbaruiNavigasiTransfer();
            PerbaruiNavigasiMutasi();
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

        private void PerbaruiNavigasiMutasi()
        {
            int terakhir = HalamanTerakhir(totalMutasi);
            buttonSebelumnyaMutasi.Enabled = !sedangMenyimpan && halamanMutasi > 0;
            buttonBerikutnyaMutasi.Enabled = !sedangMenyimpan && halamanMutasi < terakhir;
            labelHalamanMutasi.Text = "Halaman " + (halamanMutasi + 1) + " dari " + (terakhir + 1) +
                " (" + totalMutasi + " baris)";
        }

        private void PerbaruiAksiTransfer()
        {
            bool pending = detailTransferTerpilih != null &&
                string.Equals(detailTransferTerpilih.Status, "pending", StringComparison.OrdinalIgnoreCase);
            buttonTerimaTransfer.Enabled = !sedangMenyimpan && pending &&
                detailTransferTerpilih.CabangTujuanId == cabangAktif;
            buttonBatalkanTransfer.Enabled = !sedangMenyimpan && pending &&
                detailTransferTerpilih.CabangAsalId == cabangAktif;
            buttonMuatUlangTransfer.Enabled = !sedangMenyimpan;
        }

        private void NonaktifkanAksi()
        {
            buttonSimpanMasuk.Enabled = false;
            buttonSimpanOpname.Enabled = false;
            buttonTambahTransfer.Enabled = false;
            buttonKirimTransfer.Enabled = false;
            buttonTerimaTransfer.Enabled = false;
            buttonBatalkanTransfer.Enabled = false;
            buttonMuatUlangTransfer.Enabled = false;
            buttonTampilkanMutasi.Enabled = false;
            buttonSebelumnyaMutasi.Enabled = false;
            buttonBerikutnyaMutasi.Enabled = false;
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

        private void MuatUlangSetelahSimpan(int? pilihItemMasuk, int? pilihItemOpname)
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;

            try
            {
                if (tabControlInventaris.SelectedTab == tabPageMasuk)
                {
                    MuatMasukInternal(pilihItemMasuk);
                }
                else if (tabControlInventaris.SelectedTab == tabPageOpname)
                {
                    MuatOpnameInternal(pilihItemOpname);
                }
                else if (tabControlInventaris.SelectedTab == tabPageTransfer)
                {
                    MuatTransferInternal();
                }
                else if (tabControlInventaris.SelectedTab == tabPageMutasi)
                {
                    MuatMutasiInternal();
                }

                labelStatusAtas.Text = "Cabang: " + NamaCabangAktif();
                labelStatusAtas.ForeColor = Tema.TeksLembut;
                halamanDimuat.Add(tabControlInventaris.SelectedTab);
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
            halamanDimuat.Remove(tabControlInventaris.SelectedTab);
            KosongkanPilihanTabAktif();

            string pesan = ex is InvalidOperationException
                ? ex.Message
                : "Data " + konteks + " tidak dapat dimuat. Periksa koneksi database lalu coba lagi.";
            TampilkanPesan(pesan, "Inventaris", MessageBoxIcon.Warning);
        }

        private void KosongkanPilihanTabAktif()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                if (tabControlInventaris.SelectedTab == tabPageMasuk)
                {
                    comboBoxItemMasuk.DataSource = null;
                    dataGridViewMasukTerbaru.DataSource = null;
                    PerbaruiItemMasuk();
                }
                else if (tabControlInventaris.SelectedTab == tabPageOpname)
                {
                    comboBoxItemOpname.DataSource = null;
                    dataGridViewOpnameTerbaru.DataSource = null;
                    PerbaruiItemOpname(false);
                }
                else if (tabControlInventaris.SelectedTab == tabPageTransfer)
                {
                    comboBoxItemTransfer.DataSource = null;
                    tujuanProduk = null;
                    dataGridViewTransfer.DataSource = null;
                    ClearTransferSelection();
                    PerbaruiItemTransfer();
                }
                else
                {
                    dataGridViewMutasi.DataSource = null;
                }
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
            adaPerubahan = AdaInputBelumTersimpan();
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

            if (AdaInputBelumTersimpan() && !KonfirmasiBuangPerubahan(
                "Perubahan Belum Disimpan",
                "Mengganti cabang akan membuang isian stok masuk, opname, dan draft transfer. Lanjutkan?"))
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
            halamanMutasi = 0;
            labelStatusAtas.Text = "Cabang: " + NamaCabangAktif();
            labelStatusAtas.ForeColor = Tema.TeksLembut;
            MuatDataTabAktif();
        }

        private void tabControlInventaris_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!sedangMemuat && siapPakai)
            {
                MuatDataTabAktif();
            }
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
                PerbaruiDraftDanPerubahan();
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
                PerbaruiDraftDanPerubahan();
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
            PerbaruiDraftDanPerubahan();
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
                adaPerubahan = AdaInputBelumTersimpan();
                TampilkanPesan(hasil.Pesan, "Stok Masuk", MessageBoxIcon.Information);
                MuatUlangSetelahSimpan(item.Id, null);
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
                PerbaruiDraftDanPerubahan();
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
                PerbaruiDraftDanPerubahan();
            }
        }

        private void numericUpDownFisikOpname_ValueChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }
            PerbaruiSelisihOpname();
            PerbaruiDraftDanPerubahan();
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
                adaPerubahan = AdaInputBelumTersimpan();
                TampilkanPesan(hasil.Pesan, "Stok Opname", MessageBoxIcon.Information);
                MuatUlangSetelahSimpan(null, item.Id);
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
                adaPerubahan = AdaInputBelumTersimpan();
                TampilkanPesan(hasil.Pesan, "Transfer Stok", MessageBoxIcon.Information);
                MuatUlangSetelahSimpan(null, null);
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
                MuatUlangSetelahSimpan(null, null);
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
                MuatUlangSetelahSimpan(null, null);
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

        private void comboBoxTipeMutasi_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangMemuat || !siapPakai)
            {
                return;
            }

            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                MuatPilihanItemMutasiInternal();
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("pilihan item riwayat", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("pilihan item riwayat", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("pilihan item riwayat", ex);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

        private void buttonTampilkanMutasi_Click(object sender, EventArgs e)
        {
            if (sedangMenyimpan)
            {
                return;
            }
            halamanMutasi = 0;
            MuatMutasiDenganPesan();
        }

        private void buttonSebelumnyaMutasi_Click(object sender, EventArgs e)
        {
            if (halamanMutasi <= 0 || sedangMenyimpan)
            {
                return;
            }
            halamanMutasi--;
            MuatMutasiDenganPesan();
        }

        private void buttonBerikutnyaMutasi_Click(object sender, EventArgs e)
        {
            if (halamanMutasi >= HalamanTerakhir(totalMutasi) || sedangMenyimpan)
            {
                return;
            }
            halamanMutasi++;
            MuatMutasiDenganPesan();
        }

        private void MuatMutasiDenganPesan()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                MuatMutasiInternal();
                labelStatusAtas.Text = totalMutasi == 0
                    ? "Tidak ada mutasi pada filter dan periode ini."
                    : "Cabang: " + NamaCabangAktif();
                labelStatusAtas.ForeColor = Tema.TeksLembut;
            }
            catch (InvalidOperationException ex)
            {
                TanganiGagalMuat("riwayat mutasi", ex);
            }
            catch (MySqlException ex)
            {
                TanganiGagalMuat("riwayat mutasi", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                TanganiGagalMuat("riwayat mutasi", ex);
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
                PerbaruiAksi();
            }
        }

    }
}
