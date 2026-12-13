using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OmniPos.Controls;
using OmniPos.Models;
using OmniPos.Forms;

namespace InventoryChecks
{
    internal static class UiChecks
    {
        public static void ControlState()
        {
            User bm = Api.Bm1();
            using (DialogPlan dialogs = new DialogPlan())
            {
                using (Form host = Host())
                using (UcStokMasuk masuk = new UcStokMasuk())
                {
                    host.Controls.Add(masuk);
                    masuk.Dock = DockStyle.Fill;
                    host.Show();
                    masuk.AturData(bm, Api.Mode(bm.BranchId));
                    Check.Benar(!masuk.Controls.OfType<TabControl>().Any(),
                        "stok masuk mandiri tanpa strip tab");
                    SelectItem(Ui.Wajib<ComboBox>(masuk, "comboBoxItemMasuk"), 1);
                    Check.Sama(0, Ui.Wajib<NumericUpDown>(masuk, "numericUpDownQtyMasuk").DecimalPlaces,
                        "qty retail tanpa pecahan");
                    Check.Benar(!Ui.Wajib<Label>(masuk, "labelStokMasuk").Text.EndsWith(" — Menipis", StringComparison.Ordinal) &&
                        !Ui.Wajib<Label>(masuk, "labelStokMasuk").Text.EndsWith(" — OK", StringComparison.Ordinal),
                        "stok retail tidak menampilkan suffix kondisi bahan");

                    Ui.Wajib<RadioButton>(masuk, "radioButtonBahanMasuk").Checked = true;
                    Ui.Pump(50);
                    SelectItem(Ui.Wajib<ComboBox>(masuk, "comboBoxItemMasuk"), 1);
                    Check.Sama(2, Ui.Wajib<NumericUpDown>(masuk, "numericUpDownQtyMasuk").DecimalPlaces,
                        "qty bahan memakai dua desimal");
                    Check.Benar(Ui.Wajib<Label>(masuk, "labelStokMasuk").Text.EndsWith(" — Menipis", StringComparison.Ordinal),
                        "stok bahan di bawah minimum berlabel Menipis");
                    NumericUpDown harga = Ui.Wajib<NumericUpDown>(masuk, "numericUpDownHargaMasuk");
                    Check.Sama(2, harga.DecimalPlaces, "harga bahan memakai dua desimal");
                    Check.Benar(!harga.Enabled, "harga bahan nonaktif tanpa checkbox");
                    Ui.Wajib<CheckBox>(masuk, "checkBoxUbahHarga").Checked = true;
                    Check.Benar(harga.Enabled, "harga bahan aktif setelah checkbox");

                    Grid(masuk, "dataGridViewMasukTerbaru");

                    List<ItemInventaris> bmItems = Ui.Wajib<ComboBox>(masuk, "comboBoxItemMasuk").DataSource as List<ItemInventaris>;
                    Check.Benar(bmItems != null && bmItems.All(x => x.CabangId == 1),
                        "pilihan barang BM hanya cabangnya sendiri");
                    ComboBox cabang = Ui.Wajib<ComboBox>(masuk, "comboBoxCabang");
                    Check.Sama(1, cabang.Items.Count, "BM hanya mendapat satu pilihan cabang");
                    Check.Benar(!cabang.Enabled, "pemilih cabang tunggal dinonaktifkan");
                }

                using (Form host = Host())
                using (UcStokOpname opname = new UcStokOpname())
                {
                    host.Controls.Add(opname);
                    opname.Dock = DockStyle.Fill;
                    host.Show();
                    opname.AturData(bm, Api.Mode(bm.BranchId));
                    Ui.Wajib<RadioButton>(opname, "radioButtonBahanOpname").Checked = true;
                    Ui.Pump(50);
                    SelectItem(Ui.Wajib<ComboBox>(opname, "comboBoxItemOpname"), 1);
                    Check.Benar(Ui.Wajib<Label>(opname, "labelStokSistemOpname").Text.EndsWith(" — Menipis", StringComparison.Ordinal),
                        "stok sistem bahan opname menampilkan kondisi menipis");
                    Check.Sama(2, Ui.Wajib<NumericUpDown>(opname, "numericUpDownFisikOpname").DecimalPlaces,
                        "fisik bahan memakai dua desimal");
                    Grid(opname, "dataGridViewOpnameTerbaru");
                }

                using (Form host = Host())
                using (UcTransferStok transfer = new UcTransferStok())
                {
                    host.Controls.Add(transfer);
                    transfer.Dock = DockStyle.Fill;
                    host.Show();
                    transfer.AturData(bm, Api.Mode(bm.BranchId));
                    Ui.Wajib<RadioButton>(transfer, "radioButtonBahanTransfer").Checked = true;
                    Ui.Pump(50);
                    SelectItem(Ui.Wajib<ComboBox>(transfer, "comboBoxItemTransfer"), 1);
                    Check.Benar(Ui.Wajib<Label>(transfer, "labelStokAsalTransfer").Text.EndsWith(" — Menipis", StringComparison.Ordinal),
                        "stok bahan asal transfer menampilkan kondisi menipis");
                    Check.Sama(2, Ui.Wajib<NumericUpDown>(transfer, "numericUpDownQtyTransfer").DecimalPlaces,
                        "qty bahan transfer memakai dua desimal");
                    Grid(transfer, "dataGridViewDraft");
                    Grid(transfer, "dataGridViewTransfer");
                    Grid(transfer, "dataGridViewDetailTransfer");
                }

                using (Form host = Host())
                using (UcRiwayatMutasi riwayat = new UcRiwayatMutasi())
                {
                    host.Controls.Add(riwayat);
                    riwayat.Dock = DockStyle.Fill;
                    host.Show();
                    host.Size = new Size(1100, 700);
                    Ui.Pump(50);
                    riwayat.AturData(bm, Api.Mode(bm.BranchId));
                    Ui.Pump(50);
                    Grid(riwayat, "dataGridViewMutasi");
                    DataGridView grid = Ui.Wajib<DataGridView>(riwayat, "dataGridViewMutasi");
                    string[] kolomAudit =
                    {
                        "kolomMutasiWaktu", "kolomMutasiDokumen", "kolomMutasiItem", "kolomMutasiTipe",
                        "kolomMutasiSatuan", "kolomMutasiMasuk", "kolomMutasiKeluar", "kolomMutasiSaldo",
                        "kolomMutasiSumber", "kolomMutasiKeterangan", "kolomMutasiUser"
                    };
                    foreach (string kolom in kolomAudit)
                    {
                        Check.Benar(grid.Columns.Contains(kolom), "kolom audit " + kolom + " ada");
                        Check.Benar(grid.Columns[kolom].Visible, "kolom audit " + kolom + " terlihat");
                    }
                    Check.Sama(kolomAudit.Length, grid.Columns.Count, "riwayat memuat tepat seluruh kolom audit");
                    Check.Sama(3, Ui.Wajib<ComboBox>(riwayat, "comboBoxTipeMutasi").Items.Count,
                        "filter tipe mutasi memuat semua/produk/bahan");
                    Check.Sama(8, Ui.Wajib<ComboBox>(riwayat, "comboBoxSumberMutasi").Items.Count,
                        "filter sumber mutasi memuat seluruh sumber ledger");
                    Check.Benar(!Ui.Wajib<ComboBox>(riwayat, "comboBoxItemMutasi").Enabled,
                        "filter item menunggu tipe dipilih");
                    Panel filter = Ui.Wajib<Panel>(riwayat, "panelFilterMutasi");
                    Check.Benar(filter.AutoScroll, "strip filter mutasi dapat menggulir mendatar");
                    Check.Benar(!filter.VerticalScroll.Visible,
                        "strip filter mutasi hanya butuh bar horizontal pada 1100x700");
                }

                // Transfer langsung tanpa multi-cabang: tolak, nonaktifkan aksi, tanpa query transfer.
                PengaturanAplikasi single = Api.Mode(bm.BranchId);
                single.EnableMultiBranch = false;
                using (UcTransferStok singleUi = new UcTransferStok())
                {
                    Form singleHost = Host();
                    try
                    {
                        singleHost.Controls.Add(singleUi);
                        singleUi.Dock = DockStyle.Fill;
                        singleHost.Show();
                        dialogs.HarapOk("Akses Ditolak");
                        RevokeTransferSelect(false);
                        try
                        {
                            singleUi.AturData(bm, single);
                        }
                        finally
                        {
                            RevokeTransferSelect(true);
                        }
                        Check.Benar(dialogs.SemuaTerpakai(),
                            "navigasi transfer single branch menampilkan akses ditolak");
                        Check.Mengandung(Ui.Wajib<Label>(singleUi, "labelStatusAtas").Text, "multi-cabang",
                            "alasan penolakan transfer single branch tampil di header");
                        ComboBox cabangHeader = Ui.Wajib<ComboBox>(singleUi, "comboBoxCabang");
                        Check.Sama(1, cabangHeader.Items.Count,
                            "header cabang tetap dimuat dari AturData saat transfer ditolak");
                        Check.Benar(!cabangHeader.Enabled, "pemilih cabang nonaktif saat transfer ditolak");
                        foreach (string tombol in new[]
                        {
                            "buttonTambahTransfer", "buttonHapusBarisTransfer", "buttonKirimTransfer",
                            "buttonTerimaTransfer", "buttonBatalkanTransfer", "buttonMuatUlangTransfer",
                            "buttonSebelumnyaTransfer", "buttonBerikutnyaTransfer"
                        })
                        {
                            Check.Benar(!Ui.Wajib<Button>(singleUi, tombol).Enabled,
                                tombol + " nonaktif saat multi-cabang off");
                        }
                        Ui.Klik(Ui.Wajib<Button>(singleUi, "buttonKirimTransfer"));
                        Ui.Pump(50);
                        Check.Sama(0, Db.Jumlah("SELECT COUNT(*) FROM stock_transfers"),
                            "tidak ada transfer dibuat tanpa multi-cabang");
                        lock (dialogs.TidakDikenal)
                            Check.Sama(0, dialogs.TidakDikenal.Count,
                                "tanpa query transfer/gagal saat multi-cabang off");
                    }
                    finally
                    {
                        singleHost.Dispose();
                    }
                }

                lock (dialogs.TidakDikenal)
                    Check.Sama(0, dialogs.TidakDikenal.Count, "tidak ada modal tak diharapkan pada control state");
            }
        }

        public static void CustomerJourney()
        {
            foreach (User actor in new User[] { Api.Admin(), Api.Bm1(), Api.Kasir() })
            using (MainForm form = new MainForm())
            using (DialogPlan dialogs = new DialogPlan())
            {
                form.Pengguna = actor;
                form.Show();
                form.Size = new Size(1100, 700);
                Ui.Pump(100);
                Button menu = Ui.MenuButton(form, "pelanggan");
                Check.Benar(menu != null, "menu pelanggan tersedia untuk " + actor.Role);
                Ui.Klik(menu);
                Ui.Pump(100);
                Panel content = Ui.Wajib<Panel>(form, "panelKonten");
                Check.Sama(1, content.Controls.Count, "tepat satu halaman pelanggan aktif");
                UcPelanggan page = content.Controls[0] as UcPelanggan;
                Check.Benar(page != null, "menu pelanggan membuka UcPelanggan");
                ComboBox branches = Ui.Wajib<ComboBox>(page, "comboBoxCabangPelanggan");
                NumericUpDown points = Ui.Wajib<NumericUpDown>(page, "numericUpDownPoinPelanggan");
                if (actor.Role == "super_admin")
                {
                    Check.Sama(3, branches.Items.Count, "SA memilih dari daftar cabang aktual");
                    Check.Benar(branches.Enabled, "SA dapat memilih cabang");
                    Check.Benar(points.Enabled, "SA dapat mengubah poin");

                    Ui.Klik(Ui.Wajib<Button>(page, "buttonBaruPelanggan"));
                    Ui.Wajib<TextBox>(page, "textBoxNamaPelanggan").Text = "Pelanggan UI";
                    Ui.Wajib<TextBox>(page, "textBoxTeleponPelanggan").Text = "081-UI";
                    Ui.Wajib<TextBox>(page, "textBoxEmailPelanggan").Text = "";
                    Ui.Wajib<NumericUpDown>(page, "numericUpDownPoinPelanggan").Value = 12;
                    Ui.Klik(Ui.Wajib<Button>(page, "buttonSimpanPelanggan"));
                    Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM customers WHERE nama='Pelanggan UI' AND no_telp='081-UI' AND poin=12"),
                        "SA creates customer from page");

                    Ui.Wajib<TextBox>(page, "textBoxCariPelanggan").Text = "081-UI";
                    Ui.Pump(60);
                    DataGridView grid = Ui.Wajib<DataGridView>(page, "dataGridViewPelanggan");
                    Check.Benar(grid.Rows.Count == 1 && grid.Rows[0].Cells["kolomNamaPelanggan"].Value.ToString() == "Pelanggan UI",
                        "search by phone narrows customer list");

                    grid.Rows[0].Selected = true;
                    Ui.Pump(60);
                    Check.Sama("Pelanggan UI", Ui.Wajib<TextBox>(page, "textBoxNamaPelanggan").Text,
                        "selecting a row fills the detail form");
                    Check.Sama(12m, Ui.Wajib<NumericUpDown>(page, "numericUpDownPoinPelanggan").Value,
                        "selected row carries its points");

                    Ui.Wajib<TextBox>(page, "textBoxCariPelanggan").Text = "";
                    Ui.Pump(60);
                    dialogs.HarapTidak("Hapus Pelanggan");
                    Ui.Klik(Ui.Wajib<Button>(page, "buttonHapusPelanggan"));
                    Ui.Pump(80);
                    Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM customers WHERE nama='Pelanggan UI'"),
                        "cancelling delete keeps the customer");
                    Check.Benar(dialogs.SemuaTerpakai(), "delete confirmation handled");

                    Db.Exec("UPDATE customers SET is_active=0 WHERE nama='Pelanggan UI'");
                    Ui.Wajib<CheckBox>(page, "checkBoxTampilkanNonaktif").Checked = true;
                    Ui.Pump(60);
                    Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM customers WHERE nama='Pelanggan UI' AND is_active=0"),
                        "inactive fixture present");
                    Check.Benar(Ui.Wajib<DataGridView>(page, "dataGridViewPelanggan").Rows.Count > 0,
                        "inactive customers appear when filter enabled");
                    Ui.SimpanGambar(form, Path.Combine(Ctx.ArtifactDir, "customer-sa-page.png"));

                    Ui.Wajib<TextBox>(page, "textBoxCariPelanggan").Text = "NO-MATCH-T15";
                    Ui.Pump(60);
                    Check.Sama(0, grid.Rows.Count, "unmatched search empties grid");
                    Check.Sama("", Ui.Wajib<TextBox>(page, "textBoxNamaPelanggan").Text,
                        "unmatched search clears hidden customer details");
                    Check.Benar(!Ui.Wajib<Button>(page, "buttonHapusPelanggan").Enabled &&
                        !Ui.Wajib<Button>(page, "buttonNonaktifkanPelanggan").Enabled,
                        "unmatched search disables existing customer actions");
                    Ui.Wajib<TextBox>(page, "textBoxNamaPelanggan").Text = "Pelanggan Filter Baru";
                    Ui.Klik(Ui.Wajib<Button>(page, "buttonSimpanPelanggan"));
                    Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM customers WHERE nama='Pelanggan Filter Baru'"),
                        "save after empty search creates a new customer");
                    Check.Sama(1, Db.Jumlah("SELECT COUNT(*) FROM customers WHERE nama='Pelanggan UI' AND poin=12"),
                        "save after empty search preserves previous customer");
                    Check.Sama("", Ui.Wajib<TextBox>(page, "textBoxNamaPelanggan").Text,
                        "saved customer excluded by filter leaves no hidden editing identity");
                    Ui.Wajib<CheckBox>(page, "checkBoxTampilkanNonaktif").Checked = false;
                    Ui.Wajib<TextBox>(page, "textBoxCariPelanggan").Text = "Pelanggan Filter Baru";
                    Ui.Klik(Ui.Wajib<Button>(page, "buttonNonaktifkanPelanggan"));
                    Check.Sama(0, grid.Rows.Count, "deactivated customer disappears from active filter");
                    Check.Sama("", Ui.Wajib<TextBox>(page, "textBoxNamaPelanggan").Text,
                        "deactivation clears excluded customer details");
                    Check.Benar(!Ui.Wajib<Button>(page, "buttonHapusPelanggan").Enabled,
                        "deactivated hidden customer cannot be deleted through stale selection");
                }
                else
                {
                    Check.Sama(1, branches.Items.Count, actor.Role + " sees exactly own branch");
                    Check.Benar(!branches.Enabled, actor.Role + " cannot choose a different branch");
                    Check.Benar(points.Enabled == (actor.Role == "branch_manager"),
                        actor.Role + " point edit follows role contract");
                    Check.Benar(Ui.Wajib<Button>(page, "buttonSimpanPelanggan").Enabled,
                        actor.Role + " may manage customer records");
                    Check.Sama(1, ((Cabang)branches.SelectedItem).Id, actor.Role + " branch scope uses live branch");
                }
            }
        }

        public static void StandaloneDispatch()
        {
            using (DialogPlan dialogs = new DialogPlan())
            using (MainForm form = new MainForm())
            {
                form.Pengguna = Api.Admin();
                form.Show();
                form.Size = new Size(1100, 700);
                Ui.Pump(150);
                string[] keys = { "stok-masuk", "stok-opname", "stok-transfer", "stok-mutasi" };
                string[] judul = { "Stok Masuk", "Stok Opname", "Transfer Stok", "Riwayat Mutasi" };
                for (int i = 0; i < keys.Length; i++)
                {
                    Button menu = Ui.MenuButton(form, keys[i]);
                    Check.Benar(menu != null, "menu " + keys[i] + " tersedia untuk super admin");
                    Ui.Klik(menu);
                    Ui.Pump(200);
                    Panel konten = Ui.Wajib<Panel>(form, "panelKonten");
                    Check.Sama(1, konten.Controls.Count, "tepat satu halaman aktif untuk " + keys[i]);
                    Control halaman = konten.Controls[0];
                    bool tipeBenar = i == 0 ? halaman is UcStokMasuk
                        : i == 1 ? halaman is UcStokOpname
                        : i == 2 ? halaman is UcTransferStok
                        : halaman is UcRiwayatMutasi;
                    Check.Benar(tipeBenar, keys[i] + " membuka UC mandiri, bukan " + halaman.GetType().Name);
                    Check.Sama(judul[i], Ui.Wajib<Label>(form, "labelJudulHalaman").Text,
                        "judul shell untuk " + keys[i]);
                    Check.Benar(!halaman.Controls.OfType<TabControl>().Any(),
                        keys[i] + " tidak memakai strip tab internal");
                    Check.Benar(Ui.Wajib<ComboBox>(halaman, "comboBoxCabang").Items.Count > 0,
                        keys[i] + " memuat header cabang dari AturData");
                    Check.Benar(menu.BackColor == OmniPos.Tema.Primer, "menu aktif " + keys[i]);
                    Ui.SimpanGambar(form, Path.Combine(Ctx.ArtifactDir, "standalone-" + keys[i] + ".png"));
                }

                // Riwayat mutasi read-only: meninggalkannya tidak boleh memunculkan guard draft.
                Ui.Klik(Ui.MenuButton(form, "beranda"));
                Ui.Pump(150);
                Check.Benar(dialogs.SemuaTerpakai(), "riwayat mutasi read-only tidak meminta konfirmasi draft");
                lock (dialogs.TidakDikenal)
                    Check.Sama(0, dialogs.TidakDikenal.Count, "tanpa dialog tak diharapkan saat dispatch");
            }
        }

        public static void DraftGuards()
        {
            using (DialogPlan dialogs = new DialogPlan())
            using (MainForm form = new MainForm())
            {
                form.Pengguna = Api.Bm1();
                form.Show();
                Ui.Pump(150);
                Button menu = Ui.MenuButton(form, "stok-masuk");
                Check.Benar(menu != null, "menu stok masuk ada untuk BM");
                Ui.Klik(menu);
                Ui.Pump(150);
                UcStokMasuk masuk = CurrentPage<UcStokMasuk>(form);
                Check.Benar(masuk != null, "MainForm menampilkan UcStokMasuk");
                SelectItem(Ui.Wajib<ComboBox>(masuk, "comboBoxItemMasuk"), 1);
                Ui.Wajib<TextBox>(masuk, "textBoxDokumenMasuk").Text = "DRAFT-UI";
                dialogs.HarapTidak("Perubahan Belum Disimpan");
                Ui.Klik(Ui.MenuButton(form, "stok-mutasi"));
                Ui.Pump(100);
                Check.Sama("Stok Masuk", Ui.Wajib<Label>(form, "labelJudulHalaman").Text,
                    "jawaban Tidak menjaga halaman aktif");
                Check.Sama("DRAFT-UI", Ui.Wajib<TextBox>(masuk, "textBoxDokumenMasuk").Text,
                    "jawaban Tidak mempertahankan draft");
                Check.Benar(ReferenceEquals(masuk, CurrentPage<UcStokMasuk>(form)),
                    "jawaban Tidak mempertahankan instance halaman stok masuk");
                Check.Benar(menu.BackColor == OmniPos.Tema.Primer, "menu stok masuk tetap terpilih");
                Check.Benar(Ui.MenuButton(form, "stok-mutasi").BackColor != OmniPos.Tema.Primer,
                    "menu tujuan tidak terpilih saat navigasi ditolak");

                dialogs.HarapYa("Konfirmasi Keluar");
                dialogs.HarapTidak("Perubahan Belum Disimpan");
                Ui.Klik(Ui.Wajib<Button>(form, "buttonLogout"));
                Ui.Pump(150);
                Check.Benar(form.Visible, "logout dengan discard No membatalkan penutupan");
                Check.Benar(!form.KeluarKarenaLogout, "logout batal tidak menandai sesi keluar");
                Check.Benar(dialogs.SemuaTerpakai(), "dua dialog logout tertangani");
                lock (dialogs.TidakDikenal)
                    Check.Sama(0, dialogs.TidakDikenal.Count, "tidak ada dialog tak dikenal");

                dialogs.HarapYa("Perubahan Belum Disimpan");
                form.Close();
                Ui.Pump(100);
                Check.Benar(!form.Visible, "jawaban Ya menutup shell");
                Check.Benar(dialogs.SemuaTerpakai(), "dialog penutupan dengan draft tertangani");
            }

            // Guard opname: isian selisih yang belum disimpan juga menahan navigasi.
            using (DialogPlan dialogs = new DialogPlan())
            using (MainForm form = new MainForm())
            {
                form.Pengguna = Api.Admin();
                form.Show();
                Ui.Pump(150);
                Ui.Klik(Ui.MenuButton(form, "stok-opname"));
                Ui.Pump(150);
                UcStokOpname opname = CurrentPage<UcStokOpname>(form);
                Check.Benar(opname != null, "menu opname membuka UcStokOpname");
                Ui.Wajib<TextBox>(opname, "textBoxKeteranganOpname").Text = "OPNAME-DRAFT";
                dialogs.HarapTidak("Perubahan Belum Disimpan");
                Ui.Klik(Ui.MenuButton(form, "stok-mutasi"));
                Ui.Pump(100);
                Check.Sama("Stok Opname", Ui.Wajib<Label>(form, "labelJudulHalaman").Text,
                    "guard opname menjaga judul halaman");
                Check.Sama("OPNAME-DRAFT", Ui.Wajib<TextBox>(opname, "textBoxKeteranganOpname").Text,
                    "guard opname mempertahankan isian");
                dialogs.HarapYa("Perubahan Belum Disimpan");
                form.Close();
                Ui.Pump(100);
                Check.Benar(!form.Visible, "opname ditutup setelah konfirmasi Ya");
                Check.Benar(dialogs.SemuaTerpakai(), "dialog guard opname tertangani");
            }

            // Guard transfer: draft yang belum dikirim menahan navigasi dan tetap utuh.
            using (DialogPlan dialogs = new DialogPlan())
            using (MainForm form = new MainForm())
            {
                form.Pengguna = Api.Admin();
                form.Show();
                form.Size = new Size(1100, 700);
                Ui.Pump(150);
                Ui.Klik(Ui.MenuButton(form, "stok-transfer"));
                Ui.Pump(200);
                UcTransferStok transfer = CurrentPage<UcTransferStok>(form);
                Check.Benar(transfer != null, "menu transfer membuka UcTransferStok");
                Ui.Wajib<ComboBox>(transfer, "comboBoxTujuanTransfer").SelectedValue = 2;
                SelectItem(Ui.Wajib<ComboBox>(transfer, "comboBoxItemTransfer"), 1);
                Ui.Wajib<NumericUpDown>(transfer, "numericUpDownQtyTransfer").Value = 1m;
                Ui.Klik(Ui.Wajib<Button>(transfer, "buttonTambahTransfer"));
                DataGridView draftGrid = Ui.Wajib<DataGridView>(transfer, "dataGridViewDraft");
                Check.Sama(1, draftGrid.Rows.Count, "draft transfer tercatat sebelum navigasi");
                dialogs.HarapTidak("Perubahan Belum Disimpan");
                Ui.Klik(Ui.MenuButton(form, "stok-mutasi"));
                Ui.Pump(100);
                Check.Sama("Transfer Stok", Ui.Wajib<Label>(form, "labelJudulHalaman").Text,
                    "guard transfer menjaga judul halaman");
                Check.Sama(1, draftGrid.Rows.Count, "guard transfer mempertahankan draft");
                Check.Benar(ReferenceEquals(transfer, CurrentPage<UcTransferStok>(form)),
                    "guard transfer mempertahankan instance halaman");
                dialogs.HarapYa("Perubahan Belum Disimpan");
                form.Close();
                Ui.Pump(100);
                Check.Benar(!form.Visible, "transfer ditutup setelah konfirmasi Ya");
                Check.Benar(dialogs.SemuaTerpakai(), "dialog guard transfer tertangani");
            }
        }

        public static void SaveFlow()
        {
            User bm = Api.Bm1();
            using (Form host = Host())
            using (UcStokMasuk ui = new UcStokMasuk())
            using (DialogPlan dialogs = new DialogPlan())
            {
                host.Controls.Add(ui);
                ui.Dock = DockStyle.Fill;
                host.Show();
                ui.AturData(bm, Api.Mode(bm.BranchId));
                SelectItem(Ui.Wajib<ComboBox>(ui, "comboBoxItemMasuk"), 1);
                Ui.Wajib<NumericUpDown>(ui, "numericUpDownQtyMasuk").Value = 2m;
                Ui.Wajib<TextBox>(ui, "textBoxDokumenMasuk").Text = "UJI-UI-REFRESH";
                dialogs.HarapOk("Stok Masuk");
                dialogs.HarapOk("Inventaris");
                bool committedWhileSuccessDialogOpen = false;
                bool warningAfterRefresh = false;
                dialogs.OnDetected = delegate(string title)
                {
                    if (title == "Stok Masuk")
                    {
                        Check.Sama(12m, Db.SaldoProduk(1),
                            "saldo sudah committed ketika dialog sukses muncul sebelum refresh");
                        committedWhileSuccessDialogOpen = true;
                        Db.SetSelectPrivilege(false);
                    }
                    else if (title == "Inventaris")
                    {
                        warningAfterRefresh = true;
                    }
                };

                try
                {
                    Ui.Klik(Ui.Wajib<Button>(ui, "buttonSimpanMasuk"));
                    Ui.Pump(200);
                    Check.Benar(committedWhileSuccessDialogOpen, "dialog sukses diperlihatkan setelah commit");
                    Check.Benar(warningAfterRefresh, "kegagalan refresh ditampilkan sesudah dialog sukses");
                    Check.Benar(dialogs.SemuaTerpakai(), "dialog sukses dan refresh tertangani");
                    lock (dialogs.Seen)
                    {
                        string seen = string.Join("\n", dialogs.Seen.ToArray());
                        Check.Mengandung(seen, "Stok Masuk | Stok masuk tersimpan.",
                            "isi dialog sukses berasal dari hasil service");
                        Check.Mengandung(seen, "Inventaris | Tersimpan, tetapi tampilan gagal dimuat ulang.",
                            "pesan kegagalan refresh yang dibekukan");
                    }
                    Check.Sama("", Ui.Wajib<TextBox>(ui, "textBoxDokumenMasuk").Text,
                        "form dibersihkan setelah commit sukses");
                    Ui.SimpanGambar(host, Path.Combine(Ctx.ArtifactDir, "ui-save-refresh-warning.png"));
                    lock (dialogs.TidakDikenal)
                        Check.Sama(0, dialogs.TidakDikenal.Count, "tidak ada dialog tak dikenal");
                }
                finally
                {
                    Db.SetSelectPrivilege(true);
                }
                Check.Sama(12m, Db.SaldoProduk(1), "commit tetap ada setelah refresh gagal");
                Check.Sama(1, Db.JumlahLedger("restock", 1, "product", 1),
                    "ledger commit tetap ada setelah refresh gagal");
            }
        }

        public static void ShellSurface()
        {
            foreach (User actor in new User[] { Api.Admin(), Api.Bm1(), Api.Kasir() })
            using (MainForm form=new MainForm())
            using (DialogPlan dialogs=new DialogPlan())
            {
                form.Pengguna=actor;
                form.Show();
                form.Size=new Size(1100,700);
                Ui.Pump(100);
                string[] keys={"stok-masuk","stok-opname","stok-transfer","stok-mutasi"};
                if(actor.Role=="cashier")
                {
                    foreach(string key in keys) Check.Benar(Ui.MenuButton(form,key)==null,"kasir tanpa menu inventaris");
                    Ui.SimpanGambar(form,Path.Combine(Ctx.ArtifactDir,"shell-cashier.png"));
                    continue;
                }
                foreach(string key in keys)
                {
                    Ui.Klik(Ui.MenuButton(form,key));
                    Ui.Pump(150);
                    Panel konten=Ui.Wajib<Panel>(form,"panelKonten");
                    Check.Sama(1,konten.Controls.Count,"satu halaman inventaris aktif "+key);
                    Control page=konten.Controls[0];
                    bool tipeBenar=key=="stok-masuk"?page is UcStokMasuk
                        :key=="stok-opname"?page is UcStokOpname
                        :key=="stok-transfer"?page is UcTransferStok
                        :page is UcRiwayatMutasi;
                    Check.Benar(tipeBenar,"dispatch inventaris "+key+" ke UC mandiri");
                    if(key=="stok-transfer")
                    {
                        Panel content=Ui.Wajib<Panel>(page,"panelTransferIsi");
                        Panel badan=Ui.Wajib<Panel>(page,"panelIsiTransfer");
                        Check.Benar(content.AutoScroll,"konten transfer dapat discroll pada1100x700");
                        Check.Benar(!badan.AutoScroll,"badan transfer tidak ikut scroll (hindari dua bar vertikal)");
                        Check.Benar(content.Dock==DockStyle.Fill,"panel transfer mengisi badan halaman");
                        content.AutoScrollPosition=new Point(1000,1000);
                    }
                    if(key=="stok-mutasi")
                    {
                        DataGridView grid=Ui.Wajib<DataGridView>(page,"dataGridViewMutasi");
                        foreach(DataGridViewColumn column in grid.Columns) Check.Benar(column.Visible,"kolom audit terlihat "+column.Name);
                        Panel filter=Ui.Wajib<Panel>(page,"panelFilterMutasi");
                        Check.Benar(!filter.VerticalScroll.Visible,"strip filter mutasi hanya butuh bar horizontal pada1100x700");
                    }
                    Ui.SimpanGambar(form,Path.Combine(Ctx.ArtifactDir,"shell-"+actor.Role+"-"+key+".png"));
                }
                Ui.Klik(Ui.MenuButton(form,"stok-masuk"));
                Ui.Pump(100);
                UcStokMasuk active=CurrentPage<UcStokMasuk>(form);
                Check.Benar(active!=null,"halaman stok masuk aktif sebelum close");
                Ui.Wajib<TextBox>(active,"textBoxDokumenMasuk").Text="CLOSE-NO";
                dialogs.HarapTidak("Perubahan Belum Disimpan");
                form.Close();
                Ui.Pump(100);
                Check.Benar(form.Visible,"close-X No mempertahankan shell");
                Check.Sama("CLOSE-NO",Ui.Wajib<TextBox>(active,"textBoxDokumenMasuk").Text,"close-X No mempertahankan isian");
                dialogs.HarapYa("Perubahan Belum Disimpan");
                form.Close();
                Check.Benar(dialogs.SemuaTerpakai(),"dialog close habis");
            }
        }

        public static void MasterJourney()
        {
            foreach(User actor in new[]{Api.Admin(),Api.Bm1(),Api.Kasir()})
            using(MainForm form=new MainForm())
            using(DialogPlan dialogs=new DialogPlan())
            {
                form.Pengguna=actor; form.Show(); form.Size=new Size(1100,700); Ui.Pump(50);
                string[] keys={"produk","bahan","resep"};
                if(actor.Role=="cashier")
                {
                    foreach(string key in keys) Check.Benar(Ui.MenuButton(form,key)==null,"cashier cannot access "+key);
                    continue;
                }
                foreach(string key in keys)
                {
                    Ui.Klik(Ui.MenuButton(form,key)); Ui.Pump(50);
                    Panel content=Ui.Wajib<Panel>(form,"panelKonten");
                    Check.Benar(content.Controls.Count==1,"one active master page");
                    Control page=content.Controls[0];
                    Check.Benar(key=="produk"?page is UcMasterProduk:key=="bahan"?page is UcBahanBaku:page is UcResepBOM,"master dispatch "+key);
                    if(key=="produk")
                    {
                        Ui.Klik(Ui.Wajib<Button>(page,"buttonBaru"));
                        Ui.Wajib<TextBox>(page,"textBoxKode").Text="UI-"+actor.Id;
                        Ui.Wajib<TextBox>(page,"textBoxNama").Text="Produk UI "+actor.Id;
                        Ui.Wajib<ComboBox>(page,"comboBoxTipe").SelectedItem="retail";
                        Ui.Wajib<NumericUpDown>(page,"numericUpDownHarga").Value=100m;
                        Ui.Klik(Ui.Wajib<Button>(page,"buttonSimpan"));
                        Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM products WHERE kode_item=@kode AND stok=0",Db.P("@kode","UI-"+actor.Id)),"UI creates product with zero stock");
                        Ui.Wajib<TextBox>(page,"textBoxNama").Text="Produk UI edited "+actor.Id;
                        Ui.Klik(Ui.Wajib<Button>(page,"buttonSimpan"));
                        Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM products WHERE nama_produk=@nama",Db.P("@nama","Produk UI edited "+actor.Id)),"UI edits product");
                        UcKategori category=Ui.Wajib<UcKategori>(page,"ucKategori");
                        Ui.Wajib<TabControl>(page,"tabControlMaster").SelectedTab=Ui.Wajib<TabPage>(page,"tabPageKategori");
                        Ui.Klik(Ui.Wajib<Button>(category,"buttonBaru"));
                        Ui.Wajib<TextBox>(category,"textBoxNamaKategori").Text="Kategori UI "+actor.Id;
                        Ui.Wajib<ComboBox>(category,"comboBoxTipeBisnis").SelectedItem="retail";
                        Ui.Klik(Ui.Wajib<Button>(category,"buttonSimpan"));
                        Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM categories WHERE nama_kategori=@nama",Db.P("@nama","Kategori UI "+actor.Id)),"UI creates category");
                    }
                    else if(key=="bahan")
                    {
                        SelectMasterRow(Ui.Wajib<DataGridView>(page,"dataGridViewBahan"),1);
                        Ui.Wajib<NumericUpDown>(page,"numericUpDownHargaBeli").Value=3m;
                        Ui.Klik(Ui.Wajib<Button>(page,"buttonSimpan"));
                        Check.Sama(3m,Db.HargaBahan(1),"UI saves ingredient price");
                        Ui.Klik(Ui.Wajib<Button>(page,"buttonBaru"));
                        Ui.Wajib<TextBox>(page,"textBoxNamaBahan").Text="Bahan UI "+actor.Id;
                        Ui.Wajib<ComboBox>(page,"comboBoxSatuan").SelectedItem="gram";
                        Ui.Wajib<NumericUpDown>(page,"numericUpDownHargaBeli").Value=1m;
                        Ui.Klik(Ui.Wajib<Button>(page,"buttonSimpan"));
                        Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM raw_materials WHERE nama_bahan=@nama",Db.P("@nama","Bahan UI "+actor.Id)),"UI creates ingredient");
                    }
                    else
                    {
                        SelectMasterRow(Ui.Wajib<DataGridView>(page,"dataGridViewMenu"),30);
                        Ui.Wajib<ComboBox>(page,"comboBoxBahan").SelectedValue=1;
                        Ui.Wajib<NumericUpDown>(page,"numericUpDownTakaran").Value=2m;
                        Ui.Klik(Ui.Wajib<Button>(page,"buttonTambahBahan"));
                        Ui.Klik(Ui.Wajib<Button>(page,"buttonSimpanResep"));
                        Check.Sama(2m,Db.Angka("SELECT takaran FROM product_recipes WHERE product_id=30 AND raw_material_id=1"),"UI recipe saved");
                        Check.Sama(6m,Db.Hpp(30),"UI HPP saved");
                    }
                    Ui.SimpanGambar(form,Path.Combine(Ctx.ArtifactDir,"master-"+actor.Role+"-"+key+".png"));
                }
                Ui.Klik(Ui.MenuButton(form,"stok-masuk"));
                Ui.Pump(50);
                UcStokMasuk inventory=CurrentPage<UcStokMasuk>(form);
                Check.Benar(inventory!=null,"restock mandiri aktif setelah master journey");
                Ui.Wajib<RadioButton>(inventory,"radioButtonBahanMasuk").Checked=true;
                Ui.Pump(50);
                SelectItem(Ui.Wajib<ComboBox>(inventory,"comboBoxItemMasuk"),1);
                Ui.Wajib<NumericUpDown>(inventory,"numericUpDownQtyMasuk").Value=1m;
                Ui.Wajib<CheckBox>(inventory,"checkBoxUbahHarga").Checked=true;
                Ui.Wajib<NumericUpDown>(inventory,"numericUpDownHargaMasuk").Value=4m;
                dialogs.HarapYa("Konfirmasi Perubahan Harga");
                dialogs.HarapOk("Stok Masuk");
                Ui.Klik(Ui.Wajib<Button>(inventory,"buttonSimpanMasuk"));
                Check.Sama(4m,Db.HargaBahan(1),"UI restock changes material price");
                Check.Sama(8m,Db.Hpp(30),"UI restock recomputes saved recipe");
                Ui.Klik(Ui.MenuButton(form,"resep"));
                Ui.Pump(50);
                Control recipe=Ui.Wajib<Panel>(form,"panelKonten").Controls[0];
                Check.Mengandung(Ui.Wajib<Label>(recipe,"labelHppNilai").Text,"8","reopened recipe shows restock HPP");
                Check.Benar(dialogs.SemuaTerpakai(),"all expected UI confirmations consumed");
            }
        }

        public static void PreviewOverflow()
        {
            Db.Exec("UPDATE raw_materials SET harga_beli_satuan=100000 WHERE id=1");
            using(Form host=Host())
            using(UcResepBOM page=new UcResepBOM())
            {
                host.Controls.Add(page); page.Dock=DockStyle.Fill; host.Show();
                page.AturData(Api.Bm1(),Api.Mode(1));
                Ui.Wajib<ComboBox>(page,"comboBoxBahan").SelectedValue=1;
                Ui.Wajib<NumericUpDown>(page,"numericUpDownTakaran").Value=100000m;
                Ui.Klik(Ui.Wajib<Button>(page,"buttonTambahBahan"));
                Check.Benar(!Ui.Wajib<Button>(page,"buttonSimpanResep").Enabled,"overflow preview blocks save");
                Check.Mengandung(Ui.Wajib<Label>(page,"labelPesan").Text,"batas","overflow explained");
                Check.Sama(1.25m,Db.Angka("SELECT takaran FROM product_recipes WHERE product_id=30"),"overflow draft never persisted");
                Ui.Wajib<NumericUpDown>(page,"numericUpDownTakaran").Value=1m;
                Ui.Klik(Ui.Wajib<Button>(page,"buttonTambahBahan"));
                Check.Benar(Ui.Wajib<Button>(page,"buttonSimpanResep").Enabled,"corrected preview usable");
                Ui.Klik(Ui.Wajib<Button>(page,"buttonSimpanResep"));
                Check.Sama(100000m,Db.Hpp(30),"corrected recipe saves");
            }
        }

        public static void CatalogIdentityJourney()
        {
            foreach (User actor in new[] { Api.Admin(), Api.Login("bm3","manager123") })
            using (Form host=Host())
            using (UcMasterProduk page=new UcMasterProduk())
            {
                host.Controls.Add(page);page.Dock=DockStyle.Fill;host.Show();page.AturData(actor,Api.Mode(actor.BranchId));
                ComboBox cabang=Ui.Wajib<ComboBox>(page,"comboBoxCabang");cabang.SelectedValue=3;
                Ui.Klik(Ui.Wajib<Button>(page,"buttonBaru"));
                Ui.Wajib<TextBox>(page,"textBoxKode").Text="CAT-UI-"+actor.Id;
                Ui.Wajib<TextBox>(page,"textBoxNama").Text="Barang seidentitas cabang tiga";
                Ui.Wajib<ComboBox>(page,"comboBoxTipe").SelectedItem="retail";
                Ui.Wajib<ComboBox>(page,"comboBoxKatalog").SelectedValue=102;
                Ui.Klik(Ui.Wajib<Button>(page,"buttonSimpan"));
                if(actor.Role=="super_admin")Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM products WHERE branch_id=3 AND catalog_product_id=102"),"SA registers same item in branch via UI");
                else Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM products WHERE branch_id=3 AND catalog_product_id=102"),"BM duplicate does not create another identity");
                Ui.SimpanGambar(host,Path.Combine(Ctx.ArtifactDir,"catalog-master-"+actor.Role+".png"));
            }
            Db.Exec("UPDATE products SET catalog_product_id=NULL WHERE branch_id=3 AND catalog_product_id=102");
            using(Form host=Host())
            using(UcTransferStok page=new UcTransferStok())
            {
                host.Controls.Add(page);page.Dock=DockStyle.Fill;host.Show();page.AturData(Api.Bm1(),Api.Mode(1));
                Ui.Wajib<ComboBox>(page,"comboBoxTujuanTransfer").SelectedValue=3;
                SelectItem(Ui.Wajib<ComboBox>(page,"comboBoxItemTransfer"),2);
                Check.Benar(!Ui.Wajib<Button>(page,"buttonTambahTransfer").Enabled,"no target blocks adding draft");
                Check.Mengandung(Ui.Wajib<Label>(page,"labelProdukTujuanInfo").Text,"master","missing target explains master dependency");
                Check.Sama(0,Db.Jumlah("SELECT COUNT(*) FROM stock_transfers"),"missing target no header");
                SelectItem(Ui.Wajib<ComboBox>(page,"comboBoxItemTransfer"),1);
                Check.Benar(Ui.Wajib<Button>(page,"buttonTambahTransfer").Enabled,"valid automatic target enables draft");
                Check.Mengandung(Ui.Wajib<Label>(page,"labelBarangTujuanTransfer").Text,"AIR-600","new selection correct identity");
                Ui.SimpanGambar(host,Path.Combine(Ctx.ArtifactDir,"catalog-automatic-target.png"));
            }
            using(KatalogForm dialog=new KatalogForm())
            {
                dialog.Pengguna=Api.Admin();dialog.CabangId=1;dialog.Show();Ui.Pump(40);
                Ui.Klik(Ui.Wajib<Button>(dialog,"buttonBaru"));
                Ui.Wajib<TextBox>(dialog,"textBoxSku").Text="UI-IDENTITY";
                Ui.Wajib<TextBox>(dialog,"textBoxNama").Text="Barang UI merek/varian 250 ml";
                Ui.Klik(Ui.Wajib<Button>(dialog,"buttonSimpan"));
                Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM product_catalog WHERE sku='UI-IDENTITY'"),"catalog editor creates explicit identity");
                Ui.SimpanGambar(dialog,Path.Combine(Ctx.ArtifactDir,"catalog-editor.png"));
            }
        }
        public static void CatalogEditorSelection()
        {
            using(KatalogForm form=new KatalogForm())
            {
                form.Pengguna=Api.Admin();form.CabangId=1;form.Show();Ui.Pump(40);
                DataGridView grid=Ui.Wajib<DataGridView>(form,"gridKatalog");
                foreach(DataGridViewRow row in grid.Rows)
                    if(((ProdukKatalog)row.DataBoundItem).Id==102){grid.CurrentCell=row.Cells[0];row.Selected=true;break;}
                Ui.Wajib<TextBox>(form,"textBoxNama").Text="Barang kedua edited";
                Ui.Klik(Ui.Wajib<Button>(form,"buttonSimpan"));
                Check.Sama("OTHER-PCS",Ui.Wajib<TextBox>(form,"textBoxSku").Text,"saved identity remains selected");
                Ui.Wajib<TextBox>(form,"textBoxNama").Text="Barang kedua edited twice";
                Ui.Klik(Ui.Wajib<Button>(form,"buttonSimpan"));
                Check.Sama("Barang kedua edited twice",Db.Teks("SELECT nama_barang FROM product_catalog WHERE id=102"),"second save targets same catalog");
                Check.Sama("Air Mineral 600 ml",Db.Teks("SELECT nama_barang FROM product_catalog WHERE id=101"),"first row untouched");
            }
        }

        private static void SelectMasterRow(DataGridView grid,int id)
        {
            grid.ClearSelection();
            foreach(DataGridViewRow row in grid.Rows)
            {
                Produk product=row.DataBoundItem as Produk;
                BahanBaku material=row.DataBoundItem as BahanBaku;
                if((product!=null&&product.Id==id)||(material!=null&&material.Id==id))
                {
                    grid.CurrentCell=row.Cells[0]; row.Selected=true; Ui.Pump(30); return;
                }
            }
            throw new InvalidOperationException("Master row missing: "+id);
        }

        public static void InventoryJourney()
        {
            // Missing submit effects, wrong branch routing, or a missing ledger must fail this journey.
            User actor;
            using (LoginForm login = new LoginForm())
            {
                login.Show();
                Ui.Wajib<TextBox>(login, "textBoxUsername").Text = "admin";
                Ui.Wajib<TextBox>(login, "textBoxPassword").Text = "admin123";
                Ui.Klik(Ui.Wajib<Button>(login, "buttonLogin"));
                Check.Sama((int)DialogResult.OK, (int)login.DialogResult, "login UI berhasil");
                actor = login.PenggunaLogin;
                Check.Benar(actor != null, "login UI menghasilkan pengguna");
            }

            using (MainForm form = new MainForm())
            using (DialogPlan dialogs = new DialogPlan())
            {
                form.Pengguna = actor;
                form.Show();
                Ui.Pump(100);
                Ui.Klik(Ui.MenuButton(form, "stok-masuk"));
                Ui.Pump(100);
                UcStokMasuk masuk = CurrentPage<UcStokMasuk>(form);
                Check.Benar(masuk != null, "menu stok masuk membuka UC mandiri");
                SelectItem(Ui.Wajib<ComboBox>(masuk, "comboBoxItemMasuk"), 1);
                Ui.Wajib<NumericUpDown>(masuk, "numericUpDownQtyMasuk").Value = 3m;
                Ui.Wajib<TextBox>(masuk, "textBoxDokumenMasuk").Text = "E2E-UI-MASUK";
                dialogs.HarapOk("Stok Masuk");
                Ui.Klik(Ui.Wajib<Button>(masuk, "buttonSimpanMasuk"));
                Check.Sama(13m, Db.SaldoProduk(1), "UI restock menambah stok 10 menjadi 13");
                Check.Sama(1, Db.JumlahLedger("restock", 1, "product", 1), "UI restock menulis ledger sekali");

                Ui.Klik(Ui.MenuButton(form, "stok-opname"));
                Ui.Pump(100);
                UcStokOpname opname = CurrentPage<UcStokOpname>(form);
                Check.Benar(opname != null, "menu stok opname membuka UC mandiri");
                SelectItem(Ui.Wajib<ComboBox>(opname, "comboBoxItemOpname"), 1);
                Ui.Wajib<NumericUpDown>(opname, "numericUpDownFisikOpname").Value = 12m;
                Ui.Wajib<TextBox>(opname, "textBoxKeteranganOpname").Text = "E2E selisih hitung fisik";
                dialogs.HarapOk("Stok Opname");
                Ui.Klik(Ui.Wajib<Button>(opname, "buttonSimpanOpname"));
                Check.Sama(12m, Db.SaldoProduk(1), "UI opname mengoreksi saldo menjadi 12");
                Check.Sama(1, Db.JumlahLedger("opname", 1, "product", 1), "UI opname menulis ledger sekali");

                Ui.Klik(Ui.MenuButton(form, "stok-transfer"));
                Ui.Pump(100);
                UcTransferStok inv = CurrentPage<UcTransferStok>(form);
                Check.Benar(inv != null, "menu transfer membuka UC mandiri");
                SendThroughUi(inv, dialogs, 2m);
                int receivedId = Db.Bulat("SELECT MAX(id) FROM stock_transfers");
                Check.Sama("pending", Db.StatusTransfer(receivedId), "UI kirim menghasilkan pending");
                Check.Sama(10m, Db.SaldoProduk(1), "UI kirim mengurangi asal dua");
                Check.Sama(4m, Db.SaldoProduk(10), "tujuan belum bertambah sebelum terima");
                Ui.Wajib<ComboBox>(inv, "comboBoxCabang").SelectedValue = 2;
                Ui.Pump(50);
                SelectTransferThroughUi(inv, receivedId);
                Check.Benar(Ui.Wajib<Button>(inv, "buttonTerimaTransfer").Enabled,
                    "cabang tujuan dapat menerima transfer terpilih");
                dialogs.HarapYa("Konfirmasi Terima Transfer");
                dialogs.HarapOk("Transfer Stok");
                Ui.Klik(Ui.Wajib<Button>(inv, "buttonTerimaTransfer"));
                Check.Sama("completed", Db.StatusTransfer(receivedId), "UI terima menyelesaikan transfer");
                Check.Sama(6m, Db.SaldoProduk(10), "UI terima menambah tujuan dari 4 ke 6");
                SelectTransferThroughUi(inv, receivedId);
                Check.Benar(!Ui.Wajib<Button>(inv, "buttonTerimaTransfer").Enabled &&
                    !Ui.Wajib<Button>(inv, "buttonBatalkanTransfer").Enabled,
                    "transfer completed tidak bisa diterima atau dibatalkan ulang di UI");

                Ui.Wajib<ComboBox>(inv, "comboBoxCabang").SelectedValue = 1;
                Ui.Pump(50);
                SendThroughUi(inv, dialogs, 1m);
                int cancelledId = Db.Bulat("SELECT MAX(id) FROM stock_transfers");
                Check.Sama(9m, Db.SaldoProduk(1), "kirim kedua mengurangi asal dari 10 ke 9");
                SelectTransferThroughUi(inv, cancelledId);
                Check.Benar(Ui.Wajib<Button>(inv, "buttonBatalkanTransfer").Enabled,
                    "cabang asal dapat membatalkan pending");
                dialogs.HarapYa("Konfirmasi Batal Transfer");
                dialogs.HarapOk("Transfer Stok");
                Ui.Klik(Ui.Wajib<Button>(inv, "buttonBatalkanTransfer"));
                Check.Sama("cancelled", Db.StatusTransfer(cancelledId), "UI batal mengakhiri transfer");
                Check.Sama(10m, Db.SaldoProduk(1), "UI batal memulihkan satu unit ke asal");
                Check.Sama(6m, Db.SaldoProduk(10), "UI batal tidak menambah tujuan");
                SelectTransferThroughUi(inv, cancelledId);
                Check.Benar(!Ui.Wajib<Button>(inv, "buttonTerimaTransfer").Enabled &&
                    !Ui.Wajib<Button>(inv, "buttonBatalkanTransfer").Enabled,
                    "transfer cancelled tidak dapat difinalisasi ulang di UI");

                // Regresi: ganti cabang bolak-balik tidak boleh menghapus transfer terpilih dan rinciannya.
                Ui.Wajib<ComboBox>(inv, "comboBoxCabang").SelectedValue = 2;
                Ui.Pump(80);
                SelectTransferThroughUi(inv, cancelledId);
                Check.Sama(cancelledId, SelectedTransferId(inv), "transfer terpilih tercatat di cabang tujuan");
                DataGridView detailGrid = Ui.Wajib<DataGridView>(inv, "dataGridViewDetailTransfer");
                Check.Sama(1, detailGrid.Rows.Count, "rincian tampil pada cabang tujuan");
                Ui.Wajib<ComboBox>(inv, "comboBoxCabang").SelectedValue = 1;
                Ui.Pump(80);
                Check.Sama(cancelledId, SelectedTransferId(inv),
                    "ganti cabang kembali mempertahankan transfer terpilih");
                Check.Sama(1, detailGrid.Rows.Count, "ganti cabang kembali tetap menampilkan rincian");
                Check.Benar(Ui.Wajib<Button>(inv, "buttonMuatUlangTransfer").Enabled,
                    "tombol muat ulang aktif pada cabang asal");
                Ui.Klik(Ui.Wajib<Button>(inv, "buttonMuatUlangTransfer"));
                Ui.Pump(50);
                Check.Sama(cancelledId, SelectedTransferId(inv), "muat ulang mempertahankan pilihan");
                Check.Sama(1, detailGrid.Rows.Count, "muat ulang mengembalikan rincian");

                Ui.Klik(Ui.MenuButton(form, "stok-mutasi"));
                Ui.Pump(100);
                UcRiwayatMutasi mutasi = CurrentPage<UcRiwayatMutasi>(form);
                Check.Benar(mutasi != null, "menu riwayat membuka UC mandiri");
                Ui.Wajib<ComboBox>(mutasi, "comboBoxTipeMutasi").SelectedIndex = 1;
                SelectItem(Ui.Wajib<ComboBox>(mutasi, "comboBoxItemMutasi"), 1);
                Ui.Wajib<DateTimePicker>(mutasi, "dateTimePickerDariMutasi").Value = DateTime.Today.AddDays(-1);
                Ui.Wajib<DateTimePicker>(mutasi, "dateTimePickerSampaiMutasi").Value = DateTime.Today.AddDays(1);
                Ui.Klik(Ui.Wajib<Button>(mutasi, "buttonTampilkanMutasi"));
                System.Data.DataTable history = Ui.Wajib<DataGridView>(mutasi, "dataGridViewMutasi").DataSource as System.Data.DataTable;
                Check.Benar(history != null, "riwayat UI memuat data");
                Check.Sama(5, history.Rows.Count, "riwayat asal memuat restock, opname, dua kirim, dan batal");
                foreach (string source in new string[] { "restock", "opname", "transfer_out", "transfer_cancel" })
                    Check.Benar(history.Rows.Cast<System.Data.DataRow>().Any(r => Convert.ToString(r["sumber"]) == source),
                        "riwayat UI menampilkan " + source);
                Check.Sama(6, Db.Jumlah("SELECT COUNT(*) FROM stock_movements"),
                    "enam ledger total termasuk penerimaan cabang tujuan");
                Check.Sama(1, Db.JumlahLedgerRef("transfer_in", receivedId), "penerimaan ditulis sekali");
                Check.Sama(1, Db.JumlahLedgerRef("transfer_cancel", cancelledId), "pembatalan ditulis sekali");
                Check.Benar(dialogs.SemuaTerpakai(), "seluruh dialog konfirmasi dan sukses tampil");
                lock (dialogs.TidakDikenal)
                    Check.Sama(0, dialogs.TidakDikenal.Count, "tanpa dialog gagal tidak diharapkan");
                Ui.SimpanGambar(form, Path.Combine(Ctx.ArtifactDir, "ui-e2e-inventory-history.png"));
                form.Close();
            }
        }

        private static void SendThroughUi(UcTransferStok inv, DialogPlan dialogs, decimal qty)
        {
            Ui.Wajib<ComboBox>(inv, "comboBoxTujuanTransfer").SelectedValue = 2;
            SelectItem(Ui.Wajib<ComboBox>(inv, "comboBoxItemTransfer"), 1);
            Check.Mengandung(Ui.Wajib<Label>(inv, "labelBarangTujuanTransfer").Text,"AIR-600","automatic target identity");
            Ui.Wajib<NumericUpDown>(inv, "numericUpDownQtyTransfer").Value = qty;
            Ui.Klik(Ui.Wajib<Button>(inv, "buttonTambahTransfer"));
            dialogs.HarapYa("Konfirmasi Kirim Transfer");
            dialogs.HarapOk("Transfer Stok");
            Ui.Klik(Ui.Wajib<Button>(inv, "buttonKirimTransfer"));
        }

        private static int SelectedTransferId(UcTransferStok inv)
        {
            DataGridView grid = Ui.Wajib<DataGridView>(inv, "dataGridViewTransfer");
            if (grid.SelectedRows.Count == 0)
            {
                return 0;
            }
            System.Data.DataRowView data = grid.SelectedRows[0].DataBoundItem as System.Data.DataRowView;
            return data == null ? 0 : Convert.ToInt32(data["id"]);
        }

        private static void SelectTransferThroughUi(UcTransferStok inv, int id)
        {
            DataGridView grid = Ui.Wajib<DataGridView>(inv, "dataGridViewTransfer");
            grid.ClearSelection();
            foreach (DataGridViewRow row in grid.Rows)
            {
                System.Data.DataRowView data = row.DataBoundItem as System.Data.DataRowView;
                if (data != null && Convert.ToInt32(data["id"]) == id)
                {
                    row.Selected = true;
                    Ui.Pump(50);
                    return;
                }
            }
            throw new InvalidOperationException("Transfer #" + id + " tidak tampil pada daftar UI");
        }

        private static void Grid(Control root, string name)
        {
            DataGridView grid = Ui.Wajib<DataGridView>(root, name);
            Check.Benar(grid.ReadOnly, name + " harus read-only");
            Check.Sama((int)DataGridViewSelectionMode.FullRowSelect, (int)grid.SelectionMode,
                name + " harus memilih satu baris penuh");
            Check.Benar(!grid.AllowUserToAddRows, name + " tidak boleh menambah baris manual");
        }

        private static Form Host()
        {
            return new Form { Text = "Uji Inventaris", Width = 1200, Height = 850, StartPosition = FormStartPosition.Manual, Left = 20, Top = 20 };
        }

        private static void SelectItem(ComboBox combo, int itemId)
        {
            if (combo.DataSource == null) throw new InvalidOperationException(combo.Name + " belum memuat pilihan");
            combo.SelectedValue = itemId;
            ItemInventaris selected = combo.SelectedItem as ItemInventaris;
            if (selected == null || selected.Id != itemId)
            {
                foreach (object item in combo.Items)
                {
                    ItemInventaris candidate = item as ItemInventaris;
                    if (candidate != null && candidate.Id == itemId)
                    {
                        combo.SelectedItem = item;
                        selected = candidate;
                        break;
                    }
                }
            }
            Check.Benar(selected != null && selected.Id == itemId, combo.Name + " tidak memuat item #" + itemId);
        }

        private static T CurrentPage<T>(Form form) where T : Control
        {
            Panel panel = Ui.Wajib<Panel>(form, "panelKonten");
            return panel.Controls.OfType<T>().FirstOrDefault();
        }

        // Bukti tidak ada query transfer: SELECT hanya disisakan untuk tabel header
        // (app_config/users/branches). Query transfer apa pun akan memunculkan dialog
        // kegagalan yang tidak diharapkan sehingga kasus ini gagal.
        private static void RevokeTransferSelect(bool enabled)
        {
            string account = Db.Teks("SELECT CURRENT_USER()");
            int at = account == null ? -1 : account.LastIndexOf('@');
            Check.Benar(at > 0, "akun SQL uji harus user@host");
            string quoted = "'" + account.Substring(0, at).Replace("'", "''") + "'@'" +
                account.Substring(at + 1).Replace("'", "''") + "'";
            // Semula user hanya punya ALL pada database (dari runner). Saat dinonaktifkan
            // seluruh hak database dicabut lalu hanya tabel header yang tetap terbaca.
            string sql = enabled
                ? "GRANT ALL PRIVILEGES ON db_uas_pos.* TO " + quoted + "; FLUSH PRIVILEGES;"
                : "REVOKE ALL PRIVILEGES ON db_uas_pos.* FROM " + quoted + "; " +
                  "GRANT SELECT ON db_uas_pos.app_config TO " + quoted + "; " +
                  "GRANT SELECT ON db_uas_pos.users TO " + quoted + "; " +
                  "GRANT SELECT ON db_uas_pos.branches TO " + quoted + "; FLUSH PRIVILEGES;";
            Db.BatchServer(sql);
        }
    }
}
