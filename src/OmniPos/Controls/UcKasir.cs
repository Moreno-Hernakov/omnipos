using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using OmniPos.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace OmniPos.Controls
{
    public partial class UcKasir : UserControl
    {
        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");
        private static readonly Color WarnaMerah = Color.FromArgb(185, 28, 28);

        private readonly TransactionService transactionService = new TransactionService();
        private readonly ShiftService shiftService = new ShiftService();
        private readonly StrukService strukService = new StrukService();

        private readonly List<ItemKeranjang> keranjang = new List<ItemKeranjang>();
        private List<ProdukKasir> katalogSaatIni = new List<ProdukKasir>();

        private User pengguna;
        private PengaturanAplikasi pengaturan;
        private decimal persenPajakDefault = 10m;
        private bool sedangInisialisasi;
        private int indeksCabangSebelumnya = -1;
        private int? holdTransactionId;
        private string holdNomorNota = string.Empty;

        public UcKasir()
        {
            InitializeComponent();
        }

        public void AturData(User pengguna, PengaturanAplikasi pengaturan)
        {
            this.pengguna = pengguna;
            this.pengaturan = pengaturan ?? new PengaturanAplikasi();

            sedangInisialisasi = true;
            try
            {
                labelKasir.Text = "Kasir: " + (pengguna != null ? pengguna.NamaLengkap : "-");
                persenPajakDefault = transactionService.AmbilPersenPajakDefault();
                numericUpDownPajak.Value = persenPajakDefault;

                MuatDaftarCabang();
                MuatKategori();
                MuatPelanggan();
                MuatStatusShift();
                MuatKatalog();
                SegarkanKeranjangDanRingkasan();
            }
            finally
            {
                sedangInisialisasi = false;
            }
        }

        private void MuatDaftarCabang()
        {
            comboBoxCabang.Items.Clear();

            string pesanError;
            List<Cabang> daftarCabang = shiftService.AmbilDaftarCabang(out pesanError);

            foreach (Cabang cabang in daftarCabang)
            {
                comboBoxCabang.Items.Add(cabang);
            }

            bool bolehPilihCabang = pengguna != null
                && pengguna.Role == "super_admin"
                && pengaturan.EnableMultiBranch;
            comboBoxCabang.Enabled = bolehPilihCabang;

            int indeksTerpilih = -1;

            if (pengguna != null && pengguna.BranchId.HasValue)
            {
                for (int i = 0; i < comboBoxCabang.Items.Count; i++)
                {
                    Cabang item = comboBoxCabang.Items[i] as Cabang;
                    if (item != null && item.Id == pengguna.BranchId.Value)
                    {
                        indeksTerpilih = i;
                        break;
                    }
                }

                if (indeksTerpilih < 0)
                {
                    Cabang fallback = new Cabang();
                    fallback.Id = pengguna.BranchId.Value;
                    fallback.NamaCabang = pengaturan.NamaCabang;
                    comboBoxCabang.Items.Add(fallback);
                    indeksTerpilih = comboBoxCabang.Items.Count - 1;
                }
            }

            if (indeksTerpilih < 0 && comboBoxCabang.Items.Count > 0)
            {
                indeksTerpilih = 0;
            }

            if (indeksTerpilih >= 0)
            {
                comboBoxCabang.SelectedIndex = indeksTerpilih;
                indeksCabangSebelumnya = indeksTerpilih;
            }
        }

        private int AmbilBranchIdAktif()
        {
            Cabang cabang = comboBoxCabang.SelectedItem as Cabang;
            if (cabang != null && cabang.Id > 0)
            {
                return cabang.Id;
            }

            if (pengguna != null && pengguna.BranchId.HasValue)
            {
                return pengguna.BranchId.Value;
            }

            return 0;
        }

        private void MuatStatusShift()
        {
            if (pengguna == null)
            {
                labelStatusShift.Text = "Shift: -";
                labelStatusShift.ForeColor = Tema.TeksLembut;
                return;
            }

            if (!pengaturan.EnableShift)
            {
                labelStatusShift.Text = "Shift: Tidak diwajibkan";
                labelStatusShift.ForeColor = Tema.TeksLembut;
                return;
            }

            string pesanError;
            Shift shiftAktif = shiftService.AmbilShiftAktif(pengguna.Id, out pesanError);

            if (!string.IsNullOrEmpty(pesanError))
            {
                labelStatusShift.Text = "Shift: Gagal memeriksa";
                labelStatusShift.ForeColor = WarnaMerah;
                return;
            }

            if (shiftAktif != null)
            {
                labelStatusShift.Text = "Shift: open sejak " + shiftAktif.WaktuBuka.ToString("HH:mm", BudayaIndonesia);
                labelStatusShift.ForeColor = Tema.SuksesTeks;
            }
            else
            {
                labelStatusShift.Text = "Shift: Belum dibuka";
                labelStatusShift.ForeColor = WarnaMerah;
            }
        }

        private void MuatKategori()
        {
            comboBoxKategori.Items.Clear();

            KategoriOption semua = new KategoriOption();
            semua.Id = 0;
            semua.NamaKategori = "Semua kategori";
            comboBoxKategori.Items.Add(semua);

            string pesanError;
            List<KategoriOption> daftar = transactionService.AmbilKategoriKatalog(pengaturan, out pesanError);

            foreach (KategoriOption item in daftar)
            {
                comboBoxKategori.Items.Add(item);
            }

            comboBoxKategori.SelectedIndex = 0;
        }

        private void MuatPelanggan()
        {
            comboBoxPelanggan.Items.Clear();

            PelangganRingkas walkIn = new PelangganRingkas();
            walkIn.Id = 0;
            walkIn.Nama = "Walk-in (tanpa pelanggan)";
            walkIn.NoTelp = "";
            walkIn.Poin = 0;
            comboBoxPelanggan.Items.Add(walkIn);

            int branchId = AmbilBranchIdAktif();
            if (branchId > 0)
            {
                string pesanError;
                List<PelangganRingkas> daftar = transactionService.AmbilPelangganAktif(pengguna, branchId, out pesanError);

                foreach (PelangganRingkas p in daftar)
                {
                    comboBoxPelanggan.Items.Add(p);
                }
            }

            comboBoxPelanggan.SelectedIndex = 0;
            PerbaruiLabelPoin();
        }

        private void MuatKatalog()
        {
            dataGridViewKatalog.Rows.Clear();

            int branchId = AmbilBranchIdAktif();
            if (branchId <= 0)
            {
                katalogSaatIni = new List<ProdukKasir>();
                labelKatalogKosong.Text = "Cabang belum dipilih.";
                labelKatalogKosong.Visible = true;
                dataGridViewKatalog.Visible = false;
                return;
            }

            KategoriOption kategoriDipilih = comboBoxKategori.SelectedItem as KategoriOption;
            int? categoryId = kategoriDipilih != null && kategoriDipilih.Id > 0
                ? (int?)kategoriDipilih.Id
                : null;

            string pesanError;
            katalogSaatIni = transactionService.AmbilProdukKatalog(
                pengguna,
                pengaturan,
                branchId,
                textBoxCari.Text,
                categoryId,
                out pesanError);

            if (!string.IsNullOrEmpty(pesanError))
            {
                labelKatalogKosong.Text = pesanError;
                labelKatalogKosong.Visible = true;
                dataGridViewKatalog.Visible = false;
                return;
            }

            if (katalogSaatIni.Count == 0)
            {
                labelKatalogKosong.Text = "Tidak ada produk yang cocok.";
                labelKatalogKosong.Visible = true;
                dataGridViewKatalog.Visible = false;
                return;
            }

            labelKatalogKosong.Visible = false;
            dataGridViewKatalog.Visible = true;

            foreach (ProdukKasir produk in katalogSaatIni)
            {
                string teksStok = produk.Tipe == "retail"
                    ? FormatQty(produk.Stok)
                    : "-";

                int idx = dataGridViewKatalog.Rows.Add(
                    produk.KodeItem,
                    produk.NamaProduk,
                    produk.HargaJual.ToString("N0", BudayaIndonesia),
                    teksStok);

                DataGridViewRow baris = dataGridViewKatalog.Rows[idx];
                baris.Tag = produk;

                if (produk.Tipe == "retail" && produk.Stok <= 0m)
                {
                    baris.DefaultCellStyle.ForeColor = WarnaMerah;
                }
            }
        }

        private void TambahProdukKeKeranjang(ProdukKasir produk)
        {
            if (produk == null)
            {
                return;
            }

            if (holdTransactionId.HasValue)
            {
                MessageBox.Show(
                    "Sedang melunasi tagihan hold. Item keranjang tidak dapat diubah.",
                    "Pelunasan Hold",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            ItemKeranjang ada = CariItemDiKeranjang(produk.Id);
            decimal qtyBaru = ada != null ? ada.Qty + 1m : 1m;

            if (produk.Tipe == "retail" && qtyBaru > produk.Stok)
            {
                MessageBox.Show(
                    "Stok produk '" + produk.NamaProduk + "' hanya tersisa " + FormatQty(produk.Stok) + ".",
                    "Stok Tidak Cukup",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (ada != null)
            {
                ada.Qty = qtyBaru;
                ada.Subtotal = Math.Round(ada.Qty * ada.HargaSatuan, 2, MidpointRounding.AwayFromZero);
            }
            else
            {
                ItemKeranjang baru = new ItemKeranjang();
                baru.ProductId = produk.Id;
                baru.KodeItem = produk.KodeItem;
                baru.NamaProduk = produk.NamaProduk;
                baru.Tipe = produk.Tipe;
                baru.Qty = 1m;
                baru.HargaSatuan = produk.HargaJual;
                baru.Subtotal = Math.Round(produk.HargaJual, 2, MidpointRounding.AwayFromZero);
                keranjang.Add(baru);
            }

            SegarkanKeranjangDanRingkasan(produk.Id);
        }

        private ItemKeranjang CariItemDiKeranjang(int productId)
        {
            foreach (ItemKeranjang item in keranjang)
            {
                if (item.ProductId == productId)
                {
                    return item;
                }
            }

            return null;
        }

        private ProdukKasir CariProdukDiKatalog(int productId)
        {
            foreach (ProdukKasir p in katalogSaatIni)
            {
                if (p.Id == productId)
                {
                    return p;
                }
            }

            return null;
        }

        private void SegarkanKeranjangDanRingkasan(int? productIdPilih = null)
        {
            int indeksTerpilihSebelumnya = dataGridViewKeranjang.SelectedRows.Count > 0
                ? dataGridViewKeranjang.SelectedRows[0].Index
                : -1;

            dataGridViewKeranjang.Rows.Clear();

            for (int i = 0; i < keranjang.Count; i++)
            {
                ItemKeranjang item = keranjang[i];
                int idx = dataGridViewKeranjang.Rows.Add(
                    item.NamaProduk,
                    FormatQty(item.Qty),
                    item.HargaSatuan.ToString("N0", BudayaIndonesia),
                    item.Subtotal.ToString("N0", BudayaIndonesia));
                dataGridViewKeranjang.Rows[idx].Tag = item;

                if (productIdPilih.HasValue && item.ProductId == productIdPilih.Value)
                {
                    dataGridViewKeranjang.Rows[idx].Selected = true;
                }
            }

            if (!productIdPilih.HasValue && indeksTerpilihSebelumnya >= 0 && indeksTerpilihSebelumnya < dataGridViewKeranjang.Rows.Count)
            {
                dataGridViewKeranjang.Rows[indeksTerpilihSebelumnya].Selected = true;
            }

            HitungRingkasan();
            PerbaruiStatusKontrol();
        }

        private void HitungRingkasan()
        {
            decimal subtotal = HitungSubtotal();
            decimal diskon = numericUpDownDiskon.Value;
            decimal persenPajak = numericUpDownPajak.Value;

            decimal dpp = subtotal - diskon;
            decimal pajak = dpp > 0m
                ? Math.Round(dpp * persenPajak / 100m, 2, MidpointRounding.AwayFromZero)
                : 0m;
            decimal totalAkhir = dpp + pajak;

            if (totalAkhir < 0m)
            {
                totalAkhir = 0m;
            }

            labelNilaiSubtotal.Text = FormatRupiah(subtotal);
            labelNilaiDiskon.Text = diskon > 0m ? "- " + FormatRupiah(diskon) : FormatRupiah(0m);
            labelNilaiDiskon.ForeColor = diskon > subtotal ? WarnaMerah : Color.FromArgb(30, 41, 59);
            labelTitlePajak.Text = "Pajak " + persenPajak.ToString("0.##", BudayaIndonesia) + "%";
            labelNilaiPajak.Text = FormatRupiah(pajak);
            labelNilaiTotal.Text = FormatRupiah(totalAkhir);

            if (!radioButtonTunai.Checked)
            {
                bool prev = sedangInisialisasi;
                sedangInisialisasi = true;
                try
                {
                    numericUpDownUangBayar.Value = totalAkhir > numericUpDownUangBayar.Maximum
                        ? numericUpDownUangBayar.Maximum
                        : totalAkhir;
                }
                finally
                {
                    sedangInisialisasi = prev;
                }

                labelNilaiKembalian.Text = FormatRupiah(0m);
                labelNilaiKembalian.ForeColor = Tema.SuksesTeks;
                return;
            }

            decimal kembalian = numericUpDownUangBayar.Value - totalAkhir;
            if (kembalian < 0m)
            {
                labelNilaiKembalian.Text = "- " + FormatRupiah(Math.Abs(kembalian));
                labelNilaiKembalian.ForeColor = WarnaMerah;
            }
            else
            {
                labelNilaiKembalian.Text = FormatRupiah(kembalian);
                labelNilaiKembalian.ForeColor = Tema.SuksesTeks;
            }
        }

        private decimal HitungSubtotal()
        {
            decimal total = 0m;
            foreach (ItemKeranjang item in keranjang)
            {
                total += item.Subtotal;
            }

            return total;
        }

        private decimal HitungTotalAkhir(out decimal subtotal, out decimal diskon, out decimal pajak)
        {
            subtotal = HitungSubtotal();
            diskon = numericUpDownDiskon.Value;
            decimal dpp = subtotal - diskon;
            pajak = dpp > 0m
                ? Math.Round(dpp * numericUpDownPajak.Value / 100m, 2, MidpointRounding.AwayFromZero)
                : 0m;
            decimal total = dpp + pajak;
            return total < 0m ? 0m : total;
        }

        private void PerbaruiStatusKontrol()
        {
            bool sedangHold = holdTransactionId.HasValue;
            bool adaItem = keranjang.Count > 0;

            panelBannerHold.Visible = sedangHold;
            labelBannerHold.Text = sedangHold
                ? "Mode pelunasan nota hold: " + holdNomorNota + " (item keranjang dikunci)"
                : "";

            comboBoxCabang.Enabled = !sedangHold
                && pengguna != null
                && pengguna.Role == "super_admin"
                && pengaturan.EnableMultiBranch;
            textBoxCari.Enabled = !sedangHold;
            comboBoxKategori.Enabled = !sedangHold;
            dataGridViewKatalog.Enabled = !sedangHold;
            buttonTambahKeranjang.Enabled = !sedangHold;

            buttonKurangQty.Enabled = !sedangHold && adaItem;
            buttonTambahQty.Enabled = !sedangHold && adaItem;
            buttonHapusItem.Enabled = !sedangHold && adaItem;

            buttonSimpanTagihan.Enabled = !sedangHold && adaItem;
            buttonBayar.Enabled = adaItem;
            buttonBayar.Text = sedangHold ? "Lunasi & Bayar" : "Bayar";
            buttonBatalTransaksi.Text = sedangHold ? "Batal Pelunasan" : "Bersihkan Keranjang";
            buttonBatalTransaksi.Enabled = sedangHold || adaItem;

            numericUpDownUangBayar.Enabled = radioButtonTunai.Checked;
        }

        private void PerbaruiLabelPoin()
        {
            PelangganRingkas pelanggan = comboBoxPelanggan.SelectedItem as PelangganRingkas;
            if (pelanggan != null && pelanggan.Id > 0)
            {
                labelPoinPelanggan.Text = "Poin: " + pelanggan.Poin.ToString("N0", BudayaIndonesia);
            }
            else
            {
                labelPoinPelanggan.Text = "Poin: -";
            }
        }

        private int? AmbilCustomerIdTerpilih()
        {
            PelangganRingkas pelanggan = comboBoxPelanggan.SelectedItem as PelangganRingkas;
            if (pelanggan != null && pelanggan.Id > 0)
            {
                return pelanggan.Id;
            }

            return null;
        }

        private void PilihPelangganById(int? customerId)
        {
            if (!customerId.HasValue)
            {
                if (comboBoxPelanggan.Items.Count > 0)
                {
                    comboBoxPelanggan.SelectedIndex = 0;
                }
                PerbaruiLabelPoin();
                return;
            }

            for (int i = 0; i < comboBoxPelanggan.Items.Count; i++)
            {
                PelangganRingkas p = comboBoxPelanggan.Items[i] as PelangganRingkas;
                if (p != null && p.Id == customerId.Value)
                {
                    comboBoxPelanggan.SelectedIndex = i;
                    PerbaruiLabelPoin();
                    return;
                }
            }

            if (comboBoxPelanggan.Items.Count > 0)
            {
                comboBoxPelanggan.SelectedIndex = 0;
            }
            PerbaruiLabelPoin();
        }

        private string AmbilMetodeBayarTerpilih()
        {
            if (radioButtonQris.Checked)
            {
                return "qris";
            }

            if (radioButtonTransfer.Checked)
            {
                return "transfer";
            }

            return "cash";
        }

        private void MasukModePelunasanHold(Transaksi nota)
        {
            if (nota == null)
            {
                return;
            }

            sedangInisialisasi = true;
            try
            {
                for (int i = 0; i < comboBoxCabang.Items.Count; i++)
                {
                    Cabang cabang = comboBoxCabang.Items[i] as Cabang;
                    if (cabang != null && cabang.Id == nota.BranchId)
                    {
                        comboBoxCabang.SelectedIndex = i;
                        indeksCabangSebelumnya = i;
                        break;
                    }
                }
                MuatPelanggan();
                MuatKatalog();
                holdTransactionId = nota.Id;
                holdNomorNota = nota.NomorNota;

                keranjang.Clear();
                foreach (TransaksiDetail d in nota.Details)
                {
                    ItemKeranjang item = new ItemKeranjang();
                    item.ProductId = d.ProductId;
                    item.KodeItem = d.KodeItem;
                    item.NamaProduk = d.NamaProduk;
                    item.Tipe = d.Tipe;
                    item.Qty = d.Qty;
                    item.HargaSatuan = d.HargaSatuan;
                    item.Subtotal = d.Subtotal;
                    keranjang.Add(item);
                }

                PilihPelangganById(nota.CustomerId);
                textBoxLabelMeja.Text = nota.LabelMejaPelanggan ?? "";
                numericUpDownDiskon.Value = nota.Diskon > numericUpDownDiskon.Maximum
                    ? numericUpDownDiskon.Maximum
                    : nota.Diskon;

                decimal dpp = nota.Subtotal - nota.Diskon;
                if (dpp > 0m)
                {
                    if (nota.Pajak <= 0m)
                    {
                        numericUpDownPajak.Value = 0m;
                    }
                    else
                    {
                        decimal persen = Math.Round((nota.Pajak * 100m) / dpp, 2, MidpointRounding.AwayFromZero);
                        numericUpDownPajak.Value = persen > 100m ? 100m : persen;
                    }
                }
                else
                {
                    numericUpDownPajak.Value = 0m;
                }

                radioButtonTunai.Checked = true;
                numericUpDownUangBayar.Value = 0m;
            }
            finally
            {
                sedangInisialisasi = false;
            }

            SegarkanKeranjangDanRingkasan();
        }

        private void ResetTransaksi()
        {
            sedangInisialisasi = true;
            try
            {
                holdTransactionId = null;
                holdNomorNota = string.Empty;
                keranjang.Clear();

                if (comboBoxPelanggan.Items.Count > 0)
                {
                    comboBoxPelanggan.SelectedIndex = 0;
                }

                PerbaruiLabelPoin();
                textBoxLabelMeja.Clear();
                numericUpDownDiskon.Value = 0m;
                numericUpDownPajak.Value = persenPajakDefault;
                radioButtonTunai.Checked = true;
                numericUpDownUangBayar.Value = 0m;
            }
            finally
            {
                sedangInisialisasi = false;
            }

            SegarkanKeranjangDanRingkasan();
        }

        private void TampilkanStruk(Transaksi transaksi, bool isCetakUlang)
        {
            if (transaksi == null)
            {
                return;
            }

            DataStruk dataStruk = strukService.SiapkanDataStruk(transaksi, isCetakUlang);
            using (StrukPreviewForm preview = new StrukPreviewForm())
            {
                preview.AturData(dataStruk);
                preview.ShowDialog(this);
            }
        }

        private void SetSibuk(bool sibuk)
        {
            buttonBayar.Enabled = !sibuk && keranjang.Count > 0;
            buttonSimpanTagihan.Enabled = !sibuk && !holdTransactionId.HasValue && keranjang.Count > 0;
            buttonDaftarNota.Enabled = !sibuk;
            buttonBatalTransaksi.Enabled = !sibuk && (holdTransactionId.HasValue || keranjang.Count > 0);
            Cursor = sibuk ? Cursors.WaitCursor : Cursors.Default;
        }

        private void comboBoxCabang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangInisialisasi)
            {
                return;
            }

            if (keranjang.Count > 0)
            {
                DialogResult jawaban = MessageBox.Show(
                    "Mengganti cabang akan membersihkan keranjang belanja saat ini. Lanjutkan?",
                    "Ganti Cabang",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (jawaban != DialogResult.Yes)
                {
                    sedangInisialisasi = true;
                    try
                    {
                        comboBoxCabang.SelectedIndex = indeksCabangSebelumnya;
                    }
                    finally
                    {
                        sedangInisialisasi = false;
                    }
                    return;
                }

                ResetTransaksi();
            }

            indeksCabangSebelumnya = comboBoxCabang.SelectedIndex;
            MuatPelanggan();
            MuatKatalog();
        }

        private void textBoxCari_TextChanged(object sender, EventArgs e)
        {
            if (sedangInisialisasi)
            {
                return;
            }

            MuatKatalog();
        }

        private void textBoxCari_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;
            string kata = textBoxCari.Text.Trim();

            if (string.IsNullOrEmpty(kata) || holdTransactionId.HasValue)
            {
                return;
            }

            foreach (ProdukKasir p in katalogSaatIni)
            {
                if (string.Equals(p.KodeItem, kata, StringComparison.OrdinalIgnoreCase))
                {
                    TambahProdukKeKeranjang(p);
                    textBoxCari.Clear();
                    textBoxCari.Focus();
                    return;
                }
            }
        }

        private void comboBoxKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sedangInisialisasi)
            {
                return;
            }

            MuatKatalog();
        }

        private void dataGridViewKatalog_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            ProdukKasir produk = dataGridViewKatalog.Rows[e.RowIndex].Tag as ProdukKasir;
            TambahProdukKeKeranjang(produk);
        }

        private void buttonTambahKeranjang_Click(object sender, EventArgs e)
        {
            if (dataGridViewKatalog.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih produk di katalog terlebih dahulu.", "Kasir", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ProdukKasir produk = dataGridViewKatalog.SelectedRows[0].Tag as ProdukKasir;
            TambahProdukKeKeranjang(produk);
        }

        private ItemKeranjang AmbilItemKeranjangTerpilih()
        {
            if (dataGridViewKeranjang.SelectedRows.Count == 0)
            {
                return null;
            }

            return dataGridViewKeranjang.SelectedRows[0].Tag as ItemKeranjang;
        }

        private void buttonKurangQty_Click(object sender, EventArgs e)
        {
            if (holdTransactionId.HasValue)
            {
                return;
            }

            ItemKeranjang item = AmbilItemKeranjangTerpilih();
            if (item == null)
            {
                return;
            }

            if (item.Qty <= 1m)
            {
                MessageBox.Show("Jumlah minimal 1. Gunakan tombol Hapus Item untuk menghapus baris.", "Keranjang", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            item.Qty -= 1m;
            item.Subtotal = Math.Round(item.Qty * item.HargaSatuan, 2, MidpointRounding.AwayFromZero);
            SegarkanKeranjangDanRingkasan(item.ProductId);
        }

        private void buttonTambahQty_Click(object sender, EventArgs e)
        {
            if (holdTransactionId.HasValue)
            {
                return;
            }

            ItemKeranjang item = AmbilItemKeranjangTerpilih();
            if (item == null)
            {
                return;
            }

            ProdukKasir produk = CariProdukDiKatalog(item.ProductId);
            if (produk != null && produk.Tipe == "retail" && item.Qty + 1m > produk.Stok)
            {
                MessageBox.Show(
                    "Stok produk '" + produk.NamaProduk + "' hanya tersisa " + FormatQty(produk.Stok) + ".",
                    "Stok Tidak Cukup",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            item.Qty += 1m;
            item.Subtotal = Math.Round(item.Qty * item.HargaSatuan, 2, MidpointRounding.AwayFromZero);
            SegarkanKeranjangDanRingkasan(item.ProductId);
        }

        private void buttonHapusItem_Click(object sender, EventArgs e)
        {
            if (holdTransactionId.HasValue)
            {
                return;
            }

            ItemKeranjang item = AmbilItemKeranjangTerpilih();
            if (item == null)
            {
                return;
            }

            keranjang.Remove(item);
            SegarkanKeranjangDanRingkasan();
        }

        private void comboBoxPelanggan_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerbaruiLabelPoin();
        }

        private void comboBoxPelanggan_Leave(object sender, EventArgs e)
        {
            SelesaikanPencarianPelanggan();
        }

        private bool SelesaikanPencarianPelanggan()
        {
            string pencarian = comboBoxPelanggan.Text.Trim();
            PelangganRingkas terpilih = comboBoxPelanggan.SelectedItem as PelangganRingkas;
            if (terpilih != null && pencarian == terpilih.DisplayText) return true;
            if (pencarian.Length == 0)
            {
                comboBoxPelanggan.SelectedIndex = 0;
                return true;
            }
            PelangganRingkas tepat = null, sebagian = null;
            int jumlahTepat = 0, jumlahSebagian = 0;
            foreach (PelangganRingkas pelanggan in comboBoxPelanggan.Items)
            {
                if (string.Equals(pelanggan.NoTelp, pencarian, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(pelanggan.Nama, pencarian, StringComparison.CurrentCultureIgnoreCase))
                {
                    tepat = pelanggan;
                    jumlahTepat++;
                }
                if ((pelanggan.Nama ?? "").IndexOf(pencarian, StringComparison.CurrentCultureIgnoreCase) >= 0
                    || (pelanggan.NoTelp ?? "").IndexOf(pencarian, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    sebagian = pelanggan;
                    jumlahSebagian++;
                }
            }
            PelangganRingkas cocok = jumlahTepat == 1 ? tepat : (jumlahTepat == 0 && jumlahSebagian == 1 ? sebagian : null);
            comboBoxPelanggan.SelectedItem = cocok;
            if (cocok == null) comboBoxPelanggan.Text = pencarian;
            PerbaruiLabelPoin();
            return cocok != null;
        }

        private void numericUpDownDiskonPajak_ValueChanged(object sender, EventArgs e)
        {
            if (sedangInisialisasi)
            {
                return;
            }

            HitungRingkasan();
        }

        private void radioButtonMetode_CheckedChanged(object sender, EventArgs e)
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

            PerbaruiStatusKontrol();
            HitungRingkasan();
        }

        private void numericUpDownUangBayar_ValueChanged(object sender, EventArgs e)
        {
            if (sedangInisialisasi)
            {
                return;
            }

            HitungRingkasan();
        }

        private void buttonSimpanTagihan_Click(object sender, EventArgs e)
        {
            if (holdTransactionId.HasValue || keranjang.Count == 0)
            {
                return;
            }
            if (!SelesaikanPencarianPelanggan())
            {
                MessageBox.Show("Pilih satu pelanggan dari daftar atau kosongkan pencarian untuk Walk-in.", "Pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxPelanggan.Focus();
                return;
            }

            decimal subtotal;
            decimal diskon;
            decimal pajak;
            HitungTotalAkhir(out subtotal, out diskon, out pajak);

            if (diskon > subtotal)
            {
                MessageBox.Show("Diskon tidak boleh melebihi subtotal belanja.", "Validasi Diskon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PermintaanTransaksi permintaan = new PermintaanTransaksi();
            permintaan.BranchId = AmbilBranchIdAktif();
            permintaan.CustomerId = AmbilCustomerIdTerpilih();
            permintaan.LabelMejaPelanggan = textBoxLabelMeja.Text;
            permintaan.Diskon = diskon;
            permintaan.PersenPajak = numericUpDownPajak.Value;
            permintaan.TipeBayar = "cash";
            permintaan.UangBayar = 0m;
            permintaan.IsHold = true;
            permintaan.Items = new List<ItemKeranjang>(keranjang);

            SetSibuk(true);
            try
            {
                HasilTransaksi hasil = transactionService.SimpanTransaksi(pengguna, pengaturan, permintaan);

                if (!hasil.Berhasil)
                {
                    MessageBox.Show(hasil.Pesan, "Simpan Tagihan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Transaksi dataNota = hasil.DataTransaksi;
                string nomorNota = dataNota != null ? dataNota.NomorNota : "";
                string infoAntrean = string.IsNullOrEmpty(hasil.NomorAntreanServis)
                    ? ""
                    : "\r\nNomor Antrean Servis: " + hasil.NomorAntreanServis;

                ResetTransaksi();

                DialogResult cetak = MessageBox.Show(
                    "Tagihan " + nomorNota + " berhasil disimpan (Hold)." + infoAntrean +
                    "\r\n\r\nCetak struk tagihan sekarang?",
                    "Simpan Tagihan Berhasil",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (cetak == DialogResult.Yes && dataNota != null)
                {
                    TampilkanStruk(dataNota, false);
                }

                MuatKatalog();
                MuatStatusShift();
            }
            finally
            {
                SetSibuk(false);
                PerbaruiStatusKontrol();
            }
        }

        private void buttonBayar_Click(object sender, EventArgs e)
        {
            if (keranjang.Count == 0)
            {
                return;
            }
            if (!SelesaikanPencarianPelanggan())
            {
                MessageBox.Show("Pilih satu pelanggan dari daftar atau kosongkan pencarian untuk Walk-in.", "Pelanggan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBoxPelanggan.Focus();
                return;
            }

            decimal subtotal;
            decimal diskon;
            decimal pajak;
            decimal totalAkhir = HitungTotalAkhir(out subtotal, out diskon, out pajak);

            if (diskon > subtotal)
            {
                MessageBox.Show("Diskon tidak boleh melebihi subtotal belanja.", "Validasi Diskon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipeBayar = AmbilMetodeBayarTerpilih();
            decimal uangBayar = tipeBayar == "cash" ? numericUpDownUangBayar.Value : totalAkhir;

            if (tipeBayar == "cash" && uangBayar < totalAkhir)
            {
                MessageBox.Show("Uang bayar kurang dari total tagihan (" + FormatRupiah(totalAkhir) + ").", "Pembayaran", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numericUpDownUangBayar.Focus();
                return;
            }

            SetSibuk(true);
            try
            {
                HasilTransaksi hasil;

                if (holdTransactionId.HasValue)
                {
                    PermintaanPelunasanHold pelunasan = new PermintaanPelunasanHold();
                    pelunasan.TransactionId = holdTransactionId.Value;
                    pelunasan.CustomerId = AmbilCustomerIdTerpilih();
                    pelunasan.LabelMejaPelanggan = textBoxLabelMeja.Text;
                    pelunasan.Diskon = diskon;
                    pelunasan.PersenPajak = numericUpDownPajak.Value;
                    pelunasan.TipeBayar = tipeBayar;
                    pelunasan.UangBayar = uangBayar;

                    hasil = transactionService.LunasiHold(pengguna, pengaturan, pelunasan);
                }
                else
                {
                    PermintaanTransaksi permintaan = new PermintaanTransaksi();
                    permintaan.BranchId = AmbilBranchIdAktif();
                    permintaan.CustomerId = AmbilCustomerIdTerpilih();
                    permintaan.LabelMejaPelanggan = textBoxLabelMeja.Text;
                    permintaan.Diskon = diskon;
                    permintaan.PersenPajak = numericUpDownPajak.Value;
                    permintaan.TipeBayar = tipeBayar;
                    permintaan.UangBayar = uangBayar;
                    permintaan.IsHold = false;
                    permintaan.Items = new List<ItemKeranjang>(keranjang);

                    hasil = transactionService.SimpanTransaksi(pengguna, pengaturan, permintaan);
                }

                if (!hasil.Berhasil)
                {
                    MessageBox.Show(hasil.Pesan, "Pembayaran", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Transaksi dataNota = hasil.DataTransaksi;
                string nomorNota = dataNota != null ? dataNota.NomorNota : "";
                string infoAntrean = string.IsNullOrEmpty(hasil.NomorAntreanServis)
                    ? ""
                    : "\r\nNomor Antrean Servis: " + hasil.NomorAntreanServis;

                ResetTransaksi();

                MessageBox.Show(
                    "Transaksi " + nomorNota + " berhasil dibayar." + infoAntrean,
                    "Transaksi Berhasil",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (dataNota != null)
                {
                    TampilkanStruk(dataNota, false);
                }

                MuatKatalog();
                MuatStatusShift();
            }
            finally
            {
                SetSibuk(false);
                PerbaruiStatusKontrol();
            }
        }

        private void buttonDaftarNota_Click(object sender, EventArgs e)
        {
            using (DaftarNotaForm dialog = new DaftarNotaForm())
            {
                int? branchFilter = pengguna != null && pengguna.Role == "super_admin"
                    ? (int?)null
                    : (int?)AmbilBranchIdAktif();

                dialog.AturData(pengguna, pengaturan, branchFilter);

                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.NotaUntukDilunasi != null)
                {
                    MasukModePelunasanHold(dialog.NotaUntukDilunasi);
                }
                else if (dialog.AdaPerubahanData)
                {
                    MuatKatalog();
                }
            }
        }

        private void buttonBatalTransaksi_Click(object sender, EventArgs e)
        {
            if (holdTransactionId.HasValue)
            {
                ResetTransaksi();
                return;
            }

            if (keranjang.Count == 0)
            {
                return;
            }

            DialogResult konfirmasi = MessageBox.Show(
                "Kosongkan seluruh item di keranjang?",
                "Bersihkan Keranjang",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi == DialogResult.Yes)
            {
                ResetTransaksi();
            }
        }

        private string FormatRupiah(decimal nilai)
        {
            return "Rp " + nilai.ToString("N0", BudayaIndonesia);
        }

        private string FormatQty(decimal qty)
        {
            if (qty == decimal.Truncate(qty))
            {
                return qty.ToString("N0", BudayaIndonesia);
            }

            return qty.ToString("0.##", BudayaIndonesia);
        }
    }
}
