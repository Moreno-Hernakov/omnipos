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
            using (Form host = Host())
            using (UcInventaris ui = new UcInventaris())
            using (DialogPlan dialogs = new DialogPlan())
            {
                host.Controls.Add(ui);
                host.Show();
                ui.AturData(bm, Api.Mode(bm.BranchId));
                ui.PilihTab("stok-masuk");
                TabControl tabs = Ui.Wajib<TabControl>(ui, "tabControlInventaris");
                Rectangle header = tabs.GetTabRect(0);
                Check.Benar(header.Width <= 1 && header.Height <= 1,
                    "strip tab inventaris tersembunyi dari navigasi menu");
                SelectItem(Ui.Wajib<ComboBox>(ui, "comboBoxItemMasuk"), 1);
                Check.Sama(0, Ui.Wajib<NumericUpDown>(ui, "numericUpDownQtyMasuk").DecimalPlaces,
                    "qty retail tanpa pecahan");
                Check.Benar(!Ui.Wajib<Label>(ui, "labelStokMasuk").Text.EndsWith(" — Menipis", StringComparison.Ordinal) &&
                    !Ui.Wajib<Label>(ui, "labelStokMasuk").Text.EndsWith(" — OK", StringComparison.Ordinal),
                    "stok retail tidak menampilkan suffix kondisi bahan");

                Ui.Wajib<RadioButton>(ui, "radioButtonBahanMasuk").Checked = true;
                SelectItem(Ui.Wajib<ComboBox>(ui, "comboBoxItemMasuk"), 1);
                Check.Sama(2, Ui.Wajib<NumericUpDown>(ui, "numericUpDownQtyMasuk").DecimalPlaces,
                    "qty bahan memakai dua desimal");
                Check.Benar(Ui.Wajib<Label>(ui, "labelStokMasuk").Text.EndsWith(" — Menipis", StringComparison.Ordinal),
                    "stok bahan di bawah minimum berlabel Menipis");
                NumericUpDown harga = Ui.Wajib<NumericUpDown>(ui, "numericUpDownHargaMasuk");
                Check.Sama(2, harga.DecimalPlaces, "harga bahan memakai dua desimal");
                Check.Benar(!harga.Enabled, "harga bahan nonaktif tanpa checkbox");
                Ui.Wajib<CheckBox>(ui, "checkBoxUbahHarga").Checked = true;
                Check.Benar(harga.Enabled, "harga bahan aktif setelah checkbox");

                ui.PilihTab("stok-opname");
                Ui.Wajib<RadioButton>(ui, "radioButtonBahanOpname").Checked = true;
                SelectItem(Ui.Wajib<ComboBox>(ui, "comboBoxItemOpname"), 1);
                Check.Benar(Ui.Wajib<Label>(ui, "labelStokSistemOpname").Text.EndsWith(" — Menipis", StringComparison.Ordinal),
                    "stok sistem bahan opname menampilkan kondisi menipis");

                ui.PilihTab("stok-transfer");
                Ui.Wajib<RadioButton>(ui, "radioButtonBahanTransfer").Checked = true;
                SelectItem(Ui.Wajib<ComboBox>(ui, "comboBoxItemTransfer"), 1);
                Check.Benar(Ui.Wajib<Label>(ui, "labelStokAsalTransfer").Text.EndsWith(" — Menipis", StringComparison.Ordinal),
                    "stok bahan asal transfer menampilkan kondisi menipis");

                Grid(ui, "dataGridViewMasukTerbaru");
                Grid(ui, "dataGridViewOpnameTerbaru");
                Grid(ui, "dataGridViewDraft");
                Grid(ui, "dataGridViewTransfer");
                Grid(ui, "dataGridViewDetailTransfer");
                Grid(ui, "dataGridViewMutasi");

                List<ItemInventaris> bmItems = Ui.Wajib<ComboBox>(ui, "comboBoxItemMasuk").DataSource as List<ItemInventaris>;
                Check.Benar(bmItems != null && bmItems.All(x => x.CabangId == 1),
                    "pilihan barang BM hanya cabangnya sendiri");
                ComboBox cabang = Ui.Wajib<ComboBox>(ui, "comboBoxCabang");
                Check.Sama(1, cabang.Items.Count, "BM hanya mendapat satu pilihan cabang");
                Check.Benar(!cabang.Enabled, "pemilih cabang tunggal dinonaktifkan");
                Check.Sama(0, dialogs.TidakDikenal.Count, "tidak ada modal tak diharapkan sebelum mode tunggal");

                PengaturanAplikasi single = Api.Mode(bm.BranchId);
                single.EnableMultiBranch = false;
                using (UcInventaris singleUi = new UcInventaris())
                {
                    Form singleHost = Host();
                    try
                    {
                        singleHost.Controls.Add(singleUi);
                        singleHost.Show();
                        singleUi.AturData(bm, single);
                        dialogs.HarapOk("Akses Ditolak");
                        singleUi.PilihTab("stok-transfer");
                        Ui.Pump(100);
                        TabControl singleTabs = Ui.Wajib<TabControl>(singleUi, "tabControlInventaris");
                        TabPage transferPage = Ui.Find<TabPage>(singleUi, "tabPageTransfer");
                        Check.Benar(transferPage == null || !singleTabs.TabPages.Contains(transferPage),
                            "tab transfer dihapus saat multi-cabang off");
                        Check.Benar(dialogs.SemuaTerpakai(), "navigasi transfer single branch menampilkan akses ditolak");
                    }
                    finally { singleHost.Dispose(); }
                }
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
                UcInventaris inv = CurrentInventory(form);
                Check.Benar(inv != null, "MainForm menampilkan UcInventaris");
                SelectItem(Ui.Wajib<ComboBox>(inv, "comboBoxItemMasuk"), 1);
                Ui.Wajib<TextBox>(inv, "textBoxDokumenMasuk").Text = "DRAFT-UI";
                dialogs.HarapTidak("Perubahan Belum Disimpan");
                Ui.Klik(Ui.MenuButton(form, "stok-mutasi"));
                Ui.Pump(100);
                Check.Sama("Stok Masuk", Ui.Wajib<Label>(form, "labelJudulHalaman").Text,
                    "jawaban Tidak menjaga halaman aktif");
                Check.Sama("DRAFT-UI", Ui.Wajib<TextBox>(inv, "textBoxDokumenMasuk").Text,
                    "jawaban Tidak mempertahankan draft");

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
        }

        public static void SaveFlow()
        {
            User bm = Api.Bm1();
            using (Form host = Host())
            using (UcInventaris ui = new UcInventaris())
            using (DialogPlan dialogs = new DialogPlan())
            {
                host.Controls.Add(ui);
                host.Show();
                ui.AturData(bm, Api.Mode(bm.BranchId));
                ui.PilihTab("stok-masuk");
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
                    Ui.Pump(100);
                    UcInventaris inv=CurrentInventory(form);
                    Check.Benar(inv!=null,"dispatch inventaris "+key);
                    string expected=key=="stok-masuk"?"tabPageMasuk":key=="stok-opname"?"tabPageOpname":key=="stok-transfer"?"tabPageTransfer":"tabPageMutasi";
                    Check.Sama(expected,Ui.Wajib<TabControl>(inv,"tabControlInventaris").SelectedTab.Name,"tab awal sidebar");
                    if(key=="stok-transfer")
                    {
                        Panel content=Ui.Wajib<Panel>(inv,"panelTransferIsi");
                        TabPage page=Ui.Wajib<TabControl>(inv,"tabControlInventaris").SelectedTab;
                        Check.Benar(content.AutoScroll,"konten transfer dapat discroll pada1100x700");
                        Check.Benar(!page.AutoScroll,"tab transfer tidak ikut scroll (hindari dua bar vertikal)");
                        Check.Benar(content.Dock==DockStyle.Fill,"panel transfer mengisi tab");
                        content.AutoScrollPosition=new Point(1000,1000);
                    }
                    if(key=="stok-mutasi")
                    {
                        DataGridView grid=Ui.Wajib<DataGridView>(inv,"dataGridViewMutasi");
                        foreach(DataGridViewColumn column in grid.Columns) Check.Benar(column.Visible,"kolom audit terlihat "+column.Name);
                        Panel filter=Ui.Wajib<Panel>(inv,"panelFilterMutasi");
                        Check.Benar(!filter.VerticalScroll.Visible,"strip filter mutasi hanya butuh bar horizontal pada1100x700");
                    }
                    Ui.SimpanGambar(form,Path.Combine(Ctx.ArtifactDir,"shell-"+actor.Role+"-"+key+".png"));
                }
                UcInventaris active=CurrentInventory(form);
                active.PilihTab("stok-masuk");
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
                UcInventaris inventory=CurrentInventory(form);
                Ui.Wajib<RadioButton>(inventory,"radioButtonBahanMasuk").Checked=true;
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
            using(UcInventaris page=new UcInventaris())
            {
                host.Controls.Add(page);page.Dock=DockStyle.Fill;host.Show();page.AturData(Api.Bm1(),Api.Mode(1));page.PilihTab("stok-transfer");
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
                UcInventaris inv = CurrentInventory(form);
                SelectItem(Ui.Wajib<ComboBox>(inv, "comboBoxItemMasuk"), 1);
                Ui.Wajib<NumericUpDown>(inv, "numericUpDownQtyMasuk").Value = 3m;
                Ui.Wajib<TextBox>(inv, "textBoxDokumenMasuk").Text = "E2E-UI-MASUK";
                dialogs.HarapOk("Stok Masuk");
                Ui.Klik(Ui.Wajib<Button>(inv, "buttonSimpanMasuk"));
                Check.Sama(13m, Db.SaldoProduk(1), "UI restock menambah stok 10 menjadi 13");
                Check.Sama(1, Db.JumlahLedger("restock", 1, "product", 1), "UI restock menulis ledger sekali");

                Ui.Klik(Ui.MenuButton(form, "stok-opname"));
                inv = CurrentInventory(form);
                SelectItem(Ui.Wajib<ComboBox>(inv, "comboBoxItemOpname"), 1);
                Ui.Wajib<NumericUpDown>(inv, "numericUpDownFisikOpname").Value = 12m;
                Ui.Wajib<TextBox>(inv, "textBoxKeteranganOpname").Text = "E2E selisih hitung fisik";
                dialogs.HarapOk("Stok Opname");
                Ui.Klik(Ui.Wajib<Button>(inv, "buttonSimpanOpname"));
                Check.Sama(12m, Db.SaldoProduk(1), "UI opname mengoreksi saldo menjadi 12");
                Check.Sama(1, Db.JumlahLedger("opname", 1, "product", 1), "UI opname menulis ledger sekali");

                Ui.Klik(Ui.MenuButton(form, "stok-transfer"));
                inv = CurrentInventory(form);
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
                inv = CurrentInventory(form);
                Ui.Wajib<ComboBox>(inv, "comboBoxTipeMutasi").SelectedIndex = 1;
                SelectItem(Ui.Wajib<ComboBox>(inv, "comboBoxItemMutasi"), 1);
                Ui.Wajib<DateTimePicker>(inv, "dateTimePickerDariMutasi").Value = DateTime.Today.AddDays(-1);
                Ui.Wajib<DateTimePicker>(inv, "dateTimePickerSampaiMutasi").Value = DateTime.Today.AddDays(1);
                Ui.Klik(Ui.Wajib<Button>(inv, "buttonTampilkanMutasi"));
                System.Data.DataTable history = Ui.Wajib<DataGridView>(inv, "dataGridViewMutasi").DataSource as System.Data.DataTable;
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

        private static void SendThroughUi(UcInventaris inv, DialogPlan dialogs, decimal qty)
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

        private static int SelectedTransferId(UcInventaris inv)
        {
            DataGridView grid = Ui.Wajib<DataGridView>(inv, "dataGridViewTransfer");
            if (grid.SelectedRows.Count == 0)
            {
                return 0;
            }
            System.Data.DataRowView data = grid.SelectedRows[0].DataBoundItem as System.Data.DataRowView;
            return data == null ? 0 : Convert.ToInt32(data["id"]);
        }

        private static void SelectTransferThroughUi(UcInventaris inv, int id)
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

        private static UcInventaris CurrentInventory(Form form)
        {
            Panel panel = Ui.Wajib<Panel>(form, "panelKonten");
            return panel.Controls.OfType<UcInventaris>().FirstOrDefault();
        }
    }
}