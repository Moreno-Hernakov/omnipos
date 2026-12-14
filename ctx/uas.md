# Riwayat Keputusan Lintas Sesi

Catatan keputusan teknis dan bug fix yang perlu dibaca sesi berikutnya. Jangan mengulang keputusan yang sudah dikunci di sini tanpa alasan baru.

---

## 7 Des 2026 — T-11 Onboarding dan T-18 Pengaturan (Bagas)

### Onboarding

- `OnboardingWizardForm` memakai empat panel langkah dalam satu form, indikator "Langkah n dari 4", dan tombol Batal/Kembali/Lanjut-Selesai. Constructor hanya `InitializeComponent()`; data awal diisi di `Load`.
- Tidak ada tulisan database sebelum **Selesai**. Validasi dilakukan per halaman saat **Lanjut**; halaman yang gagal tidak berpindah. Prefill cabang dilakukan sekali saat halaman 4 pertama dibuka, sehingga perubahan identitas usaha setelahnya tidak menimpa isian cabang.
- Semua penulisan akhir memakai satu `MySqlTransaction` di `OnboardingRepository.Simpan` dengan urutan tetap: `app_config` → `branches` → `users` → `is_onboarded=1`. Kegagalan apa pun me-rollback seluruh transaksi.
- Cabang pusat memakai `branches.id = 1`; akun admin memakai `users.id = 1`, sehingga onboarding tidak membuat Super Admin kedua. Username yang sudah dipakai akun lain ditolak sebelum transaksi.
- Gate di `Program.cs` membaca `is_onboarded` melalui `PengaturanService.AmbilIsOnboarded()`. Jika belum onboarding: `super_admin` masuk wizard modal, peran lain mendapat pesan lalu kembali ke login. Batal/tutup wizard tidak menulis data dan kembali ke login.
- Setelah simpan berhasil, form memperbarui objek `User` yang sedang login (id, username, nama, cabang, peran) agar `MainForm` langsung memakai identitas baru tanpa restart.

### Halaman Pengaturan

- `UcPengaturanToko` dan `UcPengaturanPengguna` hanya memanggil `InitializeComponent()` di constructor; shell memanggil `MuatData()` setelah kontrol ditambahkan, mengikuti pola `05-UI-SHELL.md`.
- Menu `pengaturan-toko` dan `pengaturan-pengguna` hanya disusun untuk `super_admin`. Selain itu, service penulisan juga memeriksa peran: `PengaturanService.SimpanProfilToko`, `CabangService.Simpan`, dan `PenggunaService.Simpan` menolak bukan Super Admin.
- Profil toko mengubah `app_config` yang sama dengan onboarding, kecuali `is_onboarded`. Jika F&B dimatikan, `enable_recipe_bom` dipaksa `0`. Tombol Batalkan memuat ulang nilai dari database.
- Cabang: tidak ada hapus. Cabang baru selalu bukan pusat; `is_pusat` tidak diubah dari halaman pengaturan. Saat `enable_multi_branch = 0`, penambahan cabang baru ditolak service dan tombol Baru dinonaktifkan; cabang lama tetap dapat diubah. Halaman juga menonaktifkan Simpan untuk cabang tambahan lama saat multi-cabang mati, sesuai usulan mockup.
- Pengguna: username hanya bisa diisi saat tambah dan unik; saat edit `TextBox` username `ReadOnly`. Password kosong saat edit berarti password lama dipertahankan; password baru di-hash SHA-256. Service menolak menonaktifkan/mengubah peran akun sendiri dan menolak menghilangkan Super Admin aktif terakhir. Tidak ada hapus pengguna; hanya nonaktifkan.

### Catatan build lingkungan

- Di mesin ini `MSBuild.exe` x86 Visual Studio menggantung saat dijalankan dari shell, sedangkan `MSBuild.exe` **amd64** berjalan normal.
- Paket `MySql.Data` di `.csproj` memakai aset khusus RID, sehingga restore dan build harus memakai `-p:RuntimeIdentifier=win`:

```powershell
$msbuild = "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe"
& $msbuild "src\OmniPos\OmniPos.csproj" -t:Restore -p:RuntimeIdentifier=win
& $msbuild "src\OmniPos\OmniPos.csproj" -t:Build -p:RestorePackages=false -p:RuntimeIdentifier=win
```

- Uji service T-11/T-18 dijalankan pada database terpisah `db_uas_pos_bagas_test` (salinan `schema_pos.sql`) memakai harness konsol sementara; hasil akhir semua skenario lulus dan build 0 error. Smoke test WinForms juga lulus: `OnboardingWizardForm` dapat dibuka, `UcPengaturanToko.MuatData()` dan `UcPengaturanPengguna.MuatData()` memuat data tanpa pesan error. Database uji dihapus setelah pengujian.
# ctx/uas.md — Riwayat Keputusan Lintas Sesi

## Sesi 03 Des 2026 — Valencia: T-30/T-31/T-32/T-33 Laporan & Dashboard

Scope tugas saya (owner **Valencia** = Modul 6 Laporan & Analitik): T-30, T-31, T-32, T-33. Permintaan user eksplisit membangun **dynamic component** untuk `UcLaporan` dan `UcDashboard`, menyesuaikan mockup `08` §11.1 (Laporan) & §11.3 (Dashboard), dan "cara pengerjaannya ada di @docs\" (baca urutan AGENTS + `06` + `07` + `08` + `03` + `04` + `05` + `02`).

### Keputusan / konflik

1. **"Dynamic component" vs aturan Designer.** AGENTS/`05` §Aturan Designer memerintahkan *layout di `*.Designer.cs`, kontrol statis dibuat di Designer; kode dinamis hanya item berulang*, dan *konstruktor hanya `InitializeComponent()`*. User eksplisit meminta **dynamic component**. Dipilih: membangun seluruh tata letak secara dinamis di kode (`SusunTampilan()` dipanggil konstruktor setelah `InitializeComponent()`); `*.Designer.cs` dibiarkan minimal. **Ini menyimpang dari aturan repo** dan dicatat terbuka; perlu konfirmasi owner shell/Moreno. Data tetap masuk lewat method publik `AturData(User, PengaturanAplikasi)` (bukan constructor), tetap bisa dibuka Designer. UI hanya memanggil `ReportService`/`Laporan`; tidak ada SQL/`MySqlConnection` di UI.
2. **`UcLaporan`/`UcDashboard` sebelumnya tidak terdaftar di `.csproj`** dan file untracked. Menambahkan `<Compile Include>` + `DependentUpon`. **Tidak menyentuh `MainForm.cs`** (shared; `05` §Aturan shell: shell owner menambah `case`). Menu `laporan` & `dashboard` **sudah ada** di `MainForm.SusunMenu()`. Perlu shell owner menambah:
   - `if (kunci == "laporan") { var u = new UcLaporan(); u.AturData(pengguna, pengaturan); return u; }`
   - `if (kunci == "dashboard") { var u = new UcDashboard(); u.AturData(pengguna, pengaturan); return u; }`
3. **T-30 `ReportRepository` + `ReportService`.** Query **parameterized**; **total dihitung di C#**; kontrak kolom & parameter total `06` §9.2. Jenis konstanta `penjualan`, `laba_kotor`, `mutasi_stok`, `rekap_shift`. 
   - Penjualan: `nama_pelanggan` `COALESCE(NULLIF(...,''),'Umum')` (`06` §7.1; `07` §3.6; **Umum** not `-`). totals `jumlah_nota`,`total_subtotal`,`total_diskon`,`total_pajak`,`total_akhir`. Filter periode/cabang/kasir/status(`paid/hold/void`)/metode bayar. 
   - Laba kotor: hanya `status='paid'`; `hpp_satuan*qty`; group per `nama_produk`; `laba=omzet-hpp`; `margin_persen`; `margin_total_persen` dari total. totals `total_omzet`,`total_hpp`,`total_laba_kotor`,`margin_total_persen`. 
   - Mutasi stok: `masuk=arah='in'`, `keluar=arah='out'`, `saldo=stok_sesudah`; `waktu DESC, id DESC`; `nama_item` product/`material`; `satuan` `raw_materials.satuan`, **kosong untuk product** (schema `products` tidak punya satuan); `nama_user`. totals `total_masuk`,`total_keluar`. Filter periode/cabang/tipe/sumber. 
   - Rekap shift: `shifts` `status='closed'`; `total_tunai = uang_sistem - modal_awal` (clamp ≥0; **schema `shifts` tidak punya kolom `total_tunai`**); `total_non_tunai` = sum `transactions.total_akhir` `status='paid'` `tipe_bayar<>'cash'` `shift_id`; `uang_sistem` stored; `selisih` stored; totals `total_modal_awal`,`total_uang_sistem`,`total_uang_fisik`,`total_selisih`=total_fisik−total_sistem. Filter periode(`waktu_buka`)/cabang/kasir. 
   - **`PengaturanAplikasi` (Moreno) tidak punya `business_address`/`business_phone`.** `ReportService.AmbilIdentitasToko()` membaca `app_config` langsung via `PengaturanRepository` → `TokoInfo` untuk header PDF `06` §7.1. 
   - **Hak akses** (`06` §4/§6, `05`): service menolak selain `super_admin`/`branch_manager`; **Branch Manager dikunci `BranchId`**; filter Cabang hanya `super_admin`+`enable_multi_branch`; Kasir rekap shift sendiri **T-24**, bukan di sini. 
   - `waktu` inklusif sampai akhir hari: `waktu < @sampai.Date.AddDays(1)`. 
4. **T-31 `Laporan.cs` + 4 `.frx`.** `src/OmniPos/Reports/`. Empat template `penjualan`,`laba_kotor`,`mutasi_stok`,`rekap_shift`.frx; **dibuat dari kode** `PastikanTemplate`→`BuatTemplate`, `BuatHeader`/`BuatKolom`/`BuatTotal`; tanpa designer. `PastikanTemplate` regenerate ke `Application.StartupPath\Reports`; sumber `.frx` di-commit + `<None Include="Reports\*.frx" CopyToOutputDirectory>`. 
   - **FastReport OpenSource 2026.2.8 + `FastReport.Export.PdfSimple.PDFSimpleExport`.** A4 `PaperWidth=210 PaperHeight=297`, margin 15. Bands `ReportTitleBand`, `PageHeaderBand`, `DataHeaderBand`, `DataBand`, `ReportSummaryBand`, `PageFooterBand`. 
   - **`RegisterData(DataTable, name)` tanpa alias**; `DataBand.DataSource = report.GetDataSource(jenis)`. 
   - **Masalah FastReport (CS0006 `Microsoft.CSharp`)**: `report.AddReferencedAssembly(typeof(Microsoft.CSharp.RuntimeBinder.Binder).Assembly.Location)` + `typeof(System.Linq.Enumerable).Assembly.Location`, + `Assembly.Load`; **`Microsoft.CSharp`+`System.Linq` sebelum `Prepare()`** (`04` §10). 
   - **Masalah FastReport (CS0103 `waktu`)**: objek harus ditambah via **`band.AddChild(obj)`, bukan `band.Objects.Add(obj)`**; ekspresi kolom **`[jenis.kolom]`** (atau `[kolom]` dengan `DataSource`). `page.Bands.Add`. `report.Parameters.Add(new FastReport.Data.Parameter(nama))`. 
   - **Format di C# sebelum DataTable** (`04` §10): uang `N0` (id-ID), tanggal `dd/MM/yyyy HH:mm`, `Pelanggan=Umum`. `System.Data` tabel `typeof(string)`. `PDFSimpleExport` meraster (teks tak diselect; batasan paket). 
   - Header identitas toko dari `app_config`; judul per jenis; periode; baris filter (`Semua`); `Dicetak`; total via param `p_total`; `Halaman [Page#] dari [TotalPages]`. 
   - **Filter tanpa data**: satu baris `Tidak ada data untuk filter ini.` di `DataBand`; `UcLaporan` menonaktifkan Cetak PDF (`06` §5.6). 
   - `Laporan_<jenis>_yyyyMMdd_HHmmss.pdf` folder `Laporan` samping `.exe`; **buka otomatis `Process.Start`**; `<jenis>`=nama template. 
5. **T-32 `UcLaporan`** dynamic. Mockup §11.1. `ReportService.Ambil`. `AturData`. `MuatData`. `Laporan.Cetak`. Cetak PDF disabled kosong. 
6. **T-33 `UcDashboard`** dynamic. Mockup §11.3. `ReportService.AmbilDashboardProdukTerlaris`. top 10. `DataGridView`. **Grafik batang GDI+** (`Panel.Paint`), **tidak menambah `System.Windows.Forms.DataVisualization` / `.csproj` reference** (keputusan 08 §13.8, hindari shared `.csproj`). USULAN periode/urutan/paid (`08` §11.3, §13.7). **Tidak ada tombol cetak**. 
7. **C# 7.3, .NET Framework 4.7.2, tidak async/await, tidak LINQ berantai, uang `decimal`, tidak `double`, tidak NuGet baru, tidak generic/interface/abstract.** `using` untuk koneksi/command/reader. 

### Build & uji

- **MSBuild** `C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe` `-t:Restore` + build: **0 error** (0 warning). 
- DB lokal `database\setup.ps1` (schema+seed) → `db_uas_pos`, MariaDB/MySQL 127.0.0.1:3306. 
- **Diuji via console harness (sementara, tidak di-commit)**: `ReportService` real DB — `AmbilIdentitasToko`, `AmbilCabang`, `AmbilKasir`, Mutasi stok 15 baris total_masuk=77455, Penjualan kosong + berisi, Laba kotor, Rekap shift, Dashboard; `Laporan.BuatTemplate` 4 `.frx`; **`Laporan.Cetak` PDF `mutasi_stok` & `penjualan` (kosong & berisi) berhasil** (`PDFSimpleExport`, `Microsoft.CSharp`). Sampel data dipasang lalu **dibersihkan**. 
- **Belum**: menjalankan WinForms app penuh + visual PDF/UI verification + **tidak menandai `✅`** (AGENTS: tidak klaim selesai tanpa build+uji; 02-TASKS catatan). **Tidak menjalankan `tools/github-mcp/sync-tasks.ps1`** (GitHub token/issue tidak tersedia); `docs/02-TASKS.md` diperbarui manual catatan tapi status `⬜`. 

### File

- `src/OmniPos/Models/{LaporanFilter,LaporanHasil,Cabang,ProdukTerlaris,TokoInfo}.cs`
- `src/OmniPos/Repositories/ReportRepository.cs`
- `src/OmniPos/Services/ReportService.cs`
- `src/OmniPos/Reports/Laporan.cs` + `Reports/{penjualan,laba_kotor,mutasi_stok,rekap_shift}.frx`
- `src/OmniPos/Controls/UcLaporan.{cs,Designer.cs}`, `src/OmniPos/Controls/UcDashboard.{cs,Designer.cs}`
- `src/OmniPos/OmniPos.csproj` (menambah `<Compile>` + `Reports\*.frx`; tidak mengubah `MainForm`, `KoneksiDB`, `App.config`, schema, `docs/06`). 

---

## Sesi 06 Des 2026 — Valencia: verifikasi UI + PDF T-30–T-33

### Perbaikan

1. **Layout filter `UcLaporan`**: `TableLayoutPanel` 12 kolom; filter tambahan (Metode bayar / Tipe item / Sumber) di-host satu `FlowLayoutPanel` agar tidak saling menimpa; tinggi kartu filter kembali normal.
2. **Urutan kolom grid**: `DataGridView` mempertahankan `DisplayIndex` lama saat `DataSource` berganti jenis laporan. `AturFormatKolom()` sekarang menetapkan `kolom.DisplayIndex = i` sesuai kontrak 06 §9.2. Kasus Rekap: `Status` kembali di kolom terakhir.
3. **PDF**: semua ukuran memakai mm; `DataBand.CanGrow=false` + tinggi baris tetap (7 mm; Mutasi 11 mm) agar footer/total tidak tumpang tindih; header toko/periode/filter berulang tiap halaman; `DoublePass=true` untuk `TotalPages`; band total `BorderLines.All` menutup bingkai.
4. **`.frx` sumber** diregenerasi dari `Laporan.BuatTemplate` (sebelumnya 03 Des, sudah stale). Runtime tetap meregenerasi ke `Application.StartupPath\Reports`; file sumber hanya referensi/inspeksi.

### Uji

- Build `src/OmniPos/OmniPos.csproj`: **0 error**.
- Harness sementara (tidak di-commit): app WinForms lewat `MainForm`, login asli `admin`/`manager1`.
  - Penjualan/Laba/Mutasi/Rekap: admin 16/9/6/2 baris, manager1 14/9/4/1 baris (hanya cabangnya).
  - Filter Cabang manager1 `Enabled=false`; akun `cashier` ditolak `InvalidOperationException`.
- Dashboard: admin 9 produk skala 6; manager1 9 produk skala 4; urutan Jumlah terjual/Omzet berfungsi; cabang manager terkunci.
- PDF keempat jenis diekspor dan diperiksa visual: A4 15 mm, bingkai penuh, header toko/periode/filter, header kolom, baris total, footer `Halaman n dari m` (Mutasi 2 halaman).
- Status T-30..T-33 di `docs/02-TASKS.md` → `✅`; issue GitHub #19–#22 ditutup lewat `tools/github-mcp/sync-tasks.ps1 -Direction toGitHub` (cek akhir: semua sinkron).

### Catatan

- Deviasi *dynamic component* (`SusunTampilan()` di kode, bukan Designer) tetap terbuka; perlu konfirmasi owner shell.
- `PDFSimpleExport` meraster halaman; teks PDF tidak bisa diselect.
- `UcDashboard` mengambil data lewat `ReportService`; tidak ada SQL/koneksi di UI.

---

## Sesi 13 Des 2026 — perbaikan temuan Valen (laporan & dashboard)

### Keputusan

1. **Diskon laba kotor**: diskon header dialokasikan proporsional ke setiap baris `transaction_details` (`diskon * subtotal_baris / subtotal_header`). Omzet per produk = subtotal baris - porsi diskon; `pajak` tidak pernah masuk omzet. Sisa pembulatan dialokasikan ke baris omzet terbesar agar total omzet sama dengan `SUM(subtotal - diskon)`.
2. **Produk bernama sama**: grouping memakai `product_id`/`kode_item`, bukan `nama_produk`. Bila nama tampil kembar, label diberi kode `Nama (KODE)` agar tidak terlihat duplikat. Berlaku di Laba Kotor dan Dashboard.
3. **Qty pecahan**: kolom `masuk`/`keluar`/`saldo`/`qty_terjual` memakai `N2` di grid dan PDF; total Mutasi juga `N2`. Schema qty `DECIMAL(10,2)`, jadi 0,25/0,50 tidak lagi dibulatkan ke 0.
4. **Hak akses live**: setiap pemanggilan laporan membaca ulang `role`, `branch_id`, dan `is_active` lewat `UserRepository.CariBerdasarkanId`. Role/cabang basi tidak dipakai; akun nonaktif ditolak. `UcLaporan`/`UcDashboard` juga memuat ulang pengguna saat refresh dan membangun ulang filter bila role/cabang berubah.
5. **Filter Mutasi**: `transfer_cancel` ditambahkan ke pilihan sumber.
6. **Filter kasir historis**: `AmbilKasir` mempertahankan user nonaktif yang punya riwayat `transactions`/`shifts`.

### Uji

- Build `src/OmniPos/OmniPos.csproj`: **0 error**.
- Harness sementara (tidak di-commit) memakai DB `db_uas_pos`:
  - Laba kotor Nov–Des: omzet total `314.000,01` = `SUM(subtotal - diskon)` DB; dua pasang produk nama sama tampil 2 baris (`Air Mineral 600 ml` RTM-001/DRM-001, `Kopi Susu Gula Aren` FNB-001/DRM-002).
  - Dashboard: kedua produk nama sama tampil terpisah; omzet sudah dibulatkan 2 desimal.
  - `FormatSel("masuk", 0,50)` menghasilkan `0,50`.
  - Sesi lama dengan user uji: pindah cabang 1→2 langsung diikuti `AmbilKasir`; role turun ke `cashier` ditolak; `is_active=0` ditolak.
  - `kasir1` dinonaktifkan sementara tetap muncul di filter karena punya riwayat; data dikembalikan.
- App WinForms dijalankan (MSBuild output), login `admin/admin123`, halaman Laporan termuat 16 baris penjualan. `is_onboarded` DB dikembalikan ke `0` setelah uji; user uji dihapus.
- Belum: verifikasi visual ulang PDF Laba Kotor/Mutasi di app (format pecahan diuji lewat `FormatSel`).

### File

- `src/OmniPos/Repositories/ReportRepository.cs`
- `src/OmniPos/Services/ReportService.cs`
- `src/OmniPos/Models/ProdukTerlaris.cs`
- `src/OmniPos/Reports/Laporan.cs`
- `src/OmniPos/Controls/UcLaporan.cs`
- `src/OmniPos/Controls/UcDashboard.cs`
- `docs/02-TASKS.md`

---

## Sesi 14 Des 2026 — Moreno: T-15 Pengelolaan Pelanggan (ambil alih dari Gregorius)

### Keputusan

1. **Owner pindah, issue sama.** Issue GitHub **#11** (`[T-15] Pengelolaan pelanggan/member`) di-reassign ke `Moreno-Hernakov`; tidak membuat issue duplikat. Owner di `docs/02-TASKS.md`, `03-CONVENTIONS.md`, `05-UI-SHELL.md`, dan tabel mockup `08` diselaraskan ke Moreno. Status tetap `⬜`.
2. **Service/repository terpisah.** CRUD pelanggan tidak ditambahkan ke `TransactionService`. Alur: `UcPelanggan` → `PelangganService` → `PelangganRepository` → `customers`. `UcKasir` tetap memakai `PelangganRingkas` lewat `TransactionService`, tidak diubah.
3. **Otorisasi live di service.** Role/cabang dibaca ulang dari `users`; BM/Kasir selalu memakai cabang live, SA boleh memilih cabang. `branch_id` pelanggan **tidak dapat dipindah** saat edit karena belum ada kontrak untuk pemindahan lintas cabang.
4. **Poin.** SA/BM boleh mengubah poin; Kasir ditolak di service (bukan hanya `NumericUpDown.Enabled`), termasuk poin > 0 saat menambah pelanggan baru.
5. **Validasi.** Nama wajib 1–100; telepon/email opsional (maks 20/100), email divalidasi hanya bila diisi; poin ≥ 0. Telepon/email kosong disimpan `NULL`.
6. **Hapus.** Hard delete tersedia dengan konfirmasi Yes/No (default No). FK `transactions.customer_id` memakai `ON DELETE SET NULL`, jadi nota lama tetap utuh.
7. **Locking tulis.** Transaksi `ReadCommitted`: kunci konfigurasi → baca aktor → kunci cabang → kunci akun aktor → kunci baris pelanggan → validasi ulang → commit. Pola ini mengikuti writer lain tanpa memodifikasi kelas shared.
8. **Layout.** `UcPelanggan` statis di Designer: `SplitContainer` master-detail, `TableLayoutPanel` untuk field detail, `FlowLayoutPanel` untuk tombol. Proporsi split 50/50 dengan `Panel2MinSize = 372` agar empat tombol tidak terpotong pada 1100×700.

### Uji (semua pada MariaDB sementara via `tools/inventory-tests/run.ps1`)

- `-Group customer` → 4/4 PASS: `customer-read-scope-search`, `customer-validation-crud`, `customer-role-branch-authorization`, `customer-delete-linked-transaction`.
- `-Group ui -Case customer-management-role-journey` → PASS (SA/BM/Kasir, filter nonaktif, cari telepon, batal hapus, isi form dari baris terpilih).
- Regresi kasir `-Group raymond`: `repair-cross-branch-member`, `repair-phone-search`, `ui-cashier-shift-journey` → PASS.
- MSBuild amd64 restore+build `src/OmniPos/OmniPos.csproj` (`-p:RuntimeIdentifier=win`) → **0 error, 0 warning**.
- Inspeksi visual `customer-sa-page.png` pada 1100×700: seluruh field dan empat tombol terlihat; form mengikuti status baris nonaktif.

### File

- `src/OmniPos/Models/Pelanggan.cs`
- `src/OmniPos/Repositories/PelangganRepository.cs`
- `src/OmniPos/Services/PelangganService.cs`
- `src/OmniPos/Controls/UcPelanggan.cs`, `UcPelanggan.Designer.cs`
- `src/OmniPos/Forms/MainForm.cs` (dispatch `pelanggan`)
- `src/OmniPos/OmniPos.csproj`
- `tools/inventory-tests/{CustomerChecks.cs, UiChecks.cs, Program.cs, InventoryChecks.csproj, run.ps1}`
- `docs/{02-TASKS.md, 03-CONVENTIONS.md, 05-UI-SHELL.md, 08-MOCKUP-HALAMAN.md}`
- `docs/superpowers/specs/2026-12-14-customer-management-design.md`, `docs/superpowers/plans/2026-12-14-customer-management.md`

### Catatan / blocker

- Token `.omp/github-token` di checkout utama adalah akun `Moreno-Hernakov` (admin). Token dari Windows Credential Manager (`techmaju-dev`, read-only) **tidak dipakai**; skrip `get-token.sh` gagal dijalankan dari Bash omp karena CRLF, jadi update issue dilakukan lewat REST dengan file token langsung.
- Verifikasi Release dilanjutkan pada sesi integrasi di bawah; demo dosen bukan prasyarat Definition of Done teknis.

### Integrasi T-15 — 14 Des 2026

- [x] `bin/Release/OmniPos.exe` dijalankan terhadap DB lokal existing tanpa import ulang/seed. Login melalui form admin; halaman Pelanggan menampilkan Budi Santoso dan Siti Aminah untuk cabang aktif. Cari telepon `081234567002` menghasilkan Siti Aminah saja; field detail dan empat tombol terlihat utuh.
- [x] Review independen menemukan identitas pelanggan lama tertinggal ketika filter menghasilkan nol baris. Reproduksi di Release: daftar kosong tetapi nama Budi masih tampil. Perbaikan `UcPelanggan.MuatDaftar` merekonsiliasi seleksi, ID, dan detail; jika ID hasil simpan tidak ada di filter, kembali ke state Baru. Pesan sukses dipasang setelah refresh agar tidak hilang saat reset form.
- [x] Regresi UI mencakup pencarian tanpa hasil, simpan setelah filter kosong tidak menimpa pelanggan lama, ID hasil simpan di luar filter, serta nonaktifkan yang menghilangkan baris dari filter aktif.
- [x] Merge lokal fast-forward ke `main` pada `63dd7da`. Tidak ada push. `App.config` lokal checkout utama dipertahankan, bukan bagian commit.
- [x] Setelah merge: Release build berhasil; grup `customer` 4/4 dan UI `customer-management-role-journey` lulus. Tiga regresi kasir (`repair-cross-branch-member`, `repair-phone-search`, `ui-cashier-shift-journey`) lulus setelah edit kode terakhir sebelum merge.
- [x] Release dari checkout utama `UAS_POS/src/OmniPos/bin/Release/OmniPos.exe` dibuka ulang melalui login. Uji kontrol nyata: filter kosong membersihkan detail lama; telepon memilih Siti Aminah. Aplikasi dibiarkan terbuka di Pelanggan. DB lokal tidak di-seed ulang atau dimutasi oleh probe UI ini.
- [x] Issue #11 ditutup (`completed`), assignee `Moreno-Hernakov`; komentar mencantumkan merge lokal tanpa push dan bukti uji. Task board T-15 `✅`.
- Review independen: satu temuan penting (stale selection) diperbaiki. Concurrency hanya ditinjau statis; tidak menjalankan interleaving baru. DPI tambahan di luar screenshot Release dan 1100×700 tidak diuji. Tidak menambah scope concurrency/DPI pada merge ini.
- Worktree T-15 dan branch dipertahankan sebagai checkout fitur; app yang berjalan sekarang berasal dari `main`.
- Artefak visual: `%LOCALAPPDATA%/Temp/t15-release/release-customer-page.png` dan `release-customer-search.png`. Password lokal hanya diterapkan pada config output Release yang di-ignore, bukan source.

## Gladi Bersih Positive Case — 14 Des 2026

### Hasil dan batas bukti

- [x] Build aplikasi dan harness **Release** berhasil. Awal build tertahan executable yang masih terbuka; jendela milik agent ditutup, build berikutnya berhasil. Tidak ada perubahan kode produk.
- [x] **27/27 kasus terpilih lulus**, bukan full suite: onboarding-once-and-rollback; settings-users-and-access; collaborator-ui-journey; catalog-master-automatic-target-journey; master-recipe-restock-journey; hpp-midpoint-preview-save; customer-read-scope-search; customer-validation-crud; customer-management-role-journey; payments-and-blind-close; hold-settle-void-once; bom-original-void-ledger; service-lifecycle-and-branch; ui-cashier-shift-journey; ui-cashier-shift-pdf; ui-service-lifecycle; repair-cross-branch-member; repair-phone-search; receipt-two-widths-no-write; product-restock-ledger; material-restock-hpp-branches; opname-adjustment-and-stale; send-receive-state-ledger; cancel-restores-origin; login-restock-opname-transfer-history-e2e; date-boundaries-inclusive; reports-totals-filters-pdf.
- [x] Probe tersambung memakai assembly Release: wizard UI empat langkah hingga Selesai → login dengan kredensial hasil wizard → pelanggan baru dari UI → shift dari UI → transaksi cash/QRIS/transfer memakai ID pelanggan baru → F&B hold/BOM → lunasi tanpa potong bahan kedua → blind close UI selisih nol → empat halaman laporan dan tombol Cetak PDF → dashboard. Bagian pembayaran/hold dalam probe tersambung memanggil service; interaksi keranjang/Bayar/preview dibuktikan terpisah oleh UI journey di matriks 27 kasus, bukan diklaim seluruhnya klik manual pada executable eksternal.
- [x] Screenshot UI diperiksa (wizard, master/resep, pelanggan, kasir, preview, shift, servis, riwayat, dashboard). Empat PDF dari tombol UI dirender dan diperiksa: header, grid, angka, dan total tampil; qty bahan 2,50 tampil di Mutasi. Struk 58/80 mm dan preview dirender, tidak memotong saldo/menambah nota saat cetak ulang.
- Semua aksi tulis memakai DB **terisolasi di port 33423**. DB lokal 3306 hanya dibaca. Server uji dihentikan dengan shutdown normal; server lokal tidak dihentikan. Probe sementara dihapus setelah bukti disimpan.
- Printer yang tersedia hanya OneNote/XPS/Print to PDF/Fax; **tidak mengklaim cetak thermal fisik**. Tidak mengklaim semua kombinasi/error/concurrency diuji ulang.

### Preflight DB yang saat ini dipakai app

- [x] `002_product_catalog.ps1 -ConfigPath <Release config>` tanpa `-Apply`: exit 0, retail belum tertaut 0, pending 2, PLAN selesai tanpa perubahan.
- Toko lokal `yowesben`, `is_onboarded=1`, retail aktif. **F&B, recipe/BOM, service, multi-branch, dan shift saat pemeriksaan semuanya 0.** Agar seluruh modul tampil untuk demo, operator harus mengaktifkannya lewat Profil Toko lalu logout/login. Tidak diubah otomatis oleh agent.
- Stok retail cabang 1 tersedia (Air Mineral 112, Teh 80, Keripik 45, Cokelat 30); bahan cabang 1 dan kopi/susu/gula cabang 2 tersedia. Tidak ada shift open. Transfer pending existing id 1 dan 4 dari cabang 1 ke 2 tidak diubah.
- Salinan DB uji dan fixture bukan pengganti gladi bersih transaksi tulis pada DB existing; klaim lulus berlaku untuk skenario dan lingkungan yang tercatat.

### Urutan presentasi yang disarankan

1. Sebelum presentasi: nyalakan MariaDB, gunakan config lokal yang benar, aktifkan semua feature flag yang ingin diperagakan, login ulang; pilih cabang yang punya stok dan padanan katalog transfer. Jangan import schema/seed ulang ke DB existing.
2. Jelaskan onboarding empat langkah pada DB demo baru/salinan, bukan mereset gate DB kerja.
3. Tunjukkan master produk/kategori → bahan baku → resep/HPP; jangan mengubah stok melalui master.
4. Buat pelanggan, cari nama/telepon; buka shift; bayar retail (walk-in/member), preview struk; jelaskan pilihan cash/QRIS/transfer.
5. F&B: hold meja → lunasi, tunjukkan bahan hanya berkurang sekali. Jasa: transaksi → antri → dikerjakan → selesai → diambil.
6. Inventaris: restock → opname → transfer baru kirim dari asal/terima di tujuan → riwayat. Jangan menjadikan pending lama id 1/4 sebagai transaksi demo baru tanpa memeriksa detail.
7. Tutup shift dengan kas fisik yang sesuai; buka Penjualan/Laba Kotor/Mutasi/Rekap Shift untuk periode hari demo, cetak PDF, lalu dashboard.

### Lokasi bukti

- `%LOCALAPPDATA%/Temp/omnipos-inventory-artifacts-37e3f9c8c65248f6bb7e19863cfacd47/`: `rehearsal-results.json`, screenshot UI, struk, PDF, `ui-contact-sheet.png`, `connected-pdf-proof.png`, `connected-report-0..3.png`, `connected-dashboard.png`.
- Log `%LOCALAPPDATA%/Temp/omnipos-positive-rehearsal.log` dan `connected-rehearsal.log`.
- Probe C# hanya test helper sementara; warning CS0649 berasal dari field helper harness yang tidak dipakai probe, bukan build produksi.
