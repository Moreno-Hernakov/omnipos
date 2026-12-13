using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcRiwayatMutasi : UserControl
    {
        private const int UkuranHalaman = 100;

        private User pengguna;
        private InventoryService inventoryService;
        private List<CabangInventaris> daftarCabang = new List<CabangInventaris>();
        private int cabangAktif;
        private int halamanMutasi;
        private int totalMutasi;
        private bool sedangMemuat;
        private bool siapPakai;

        public UcRiwayatMutasi()
        {
            InitializeComponent();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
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
            dataGridViewMutasi.AutoGenerateColumns = false;
            foreach (DataGridViewColumn kolom in dataGridViewMutasi.Columns)
            {
                kolom.Visible = true;
            }

            // Strip filter mutasi menggulir mendatar di lebar sempit. Sisakan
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
                MuatPilihanItemMutasiInternal();
                halamanMutasi = 0;
                MuatMutasiInternal();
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

        private void PerbaruiAksi()
        {
            bool adaCabang = cabangAktif > 0 && inventoryService != null;
            buttonTampilkanMutasi.Enabled = adaCabang;
            PerbaruiNavigasiMutasi();
        }

        private void PerbaruiNavigasiMutasi()
        {
            int terakhir = HalamanTerakhir(totalMutasi);
            buttonSebelumnyaMutasi.Enabled = halamanMutasi > 0;
            buttonBerikutnyaMutasi.Enabled = halamanMutasi < terakhir;
            labelHalamanMutasi.Text = "Halaman " + (halamanMutasi + 1) + " dari " + (terakhir + 1) +
                " (" + totalMutasi + " baris)";
        }

        private void NonaktifkanAksi()
        {
            buttonTampilkanMutasi.Enabled = false;
            buttonSebelumnyaMutasi.Enabled = false;
            buttonBerikutnyaMutasi.Enabled = false;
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
                dataGridViewMutasi.DataSource = null;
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

            cabangAktif = baru.Id;
            ResetFilterUntukCabangBaru();
            MuatDataCabangAktif();
        }

        private void ResetFilterUntukCabangBaru()
        {
            bool guardSebelumnya = sedangMemuat;
            sedangMemuat = true;
            try
            {
                halamanMutasi = 0;
                totalMutasi = 0;
                comboBoxItemMutasi.DataSource = null;
                dataGridViewMutasi.DataSource = null;
            }
            finally
            {
                sedangMemuat = guardSebelumnya;
            }
        }

        private void MuatDataCabangAktif()
        {
            halamanMutasi = 0;
            labelStatusAtas.Text = "Cabang: " + NamaCabangAktif();
            labelStatusAtas.ForeColor = Tema.TeksLembut;
            MuatDataAktif();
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
            halamanMutasi = 0;
            MuatMutasiDenganPesan();
        }

        private void buttonSebelumnyaMutasi_Click(object sender, EventArgs e)
        {
            if (halamanMutasi <= 0)
            {
                return;
            }
            halamanMutasi--;
            MuatMutasiDenganPesan();
        }

        private void buttonBerikutnyaMutasi_Click(object sender, EventArgs e)
        {
            if (halamanMutasi >= HalamanTerakhir(totalMutasi))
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
