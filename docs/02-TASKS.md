# Papan Task Proyek UAS POS

Satu task satu owner. Status ditandai dengan emoji.

## Aturan Status

- `⬜` — task belum selesai, termasuk yang sedang dikerjakan atau menunggu dependency/koordinasi. Catat blocker di kolom catatan.
- `✅` — owner sudah memastikan hasil sesuai task, build berhasil, dan skenario utama sudah diuji.
- Tidak ada status antara. Task yang sedang dikerjakan tetap `⬜`.
- **Penanda ini sengaja memakai emoji, bukan `- [ ]` / `- [x]`.** Checkbox markdown di dalam sel tabel tidak dirender sebagai kotak centang oleh GitHub — sudah diuji lewat `POST /markdown` dan keluar sebagai teks mentah `- [x]`. Emoji dirender di mana pun tabel dibaca: GitHub, VS Code, dan Obsidian.
- Menandai selesai di GitHub: merge PR dengan `Closes #<nomor>` di body, atau klik **Close issue** manual. Setelah itu jalankan `sync-tasks.ps1 -Direction toDoc` agar penanda di file ini ikut terbarui.
- Satu task hanya boleh punya satu owner. Jika owner berubah, catat di papan ini; owner baru membaca kontrak di `06-SPESIFIKASI.md` dan memakai branch yang sama.
- Judul task ditulis dalam bahasa bisnis agar mudah dibaca dosen dan pemangku kepentingan. Detail teknis tetap ada di kolom catatan, `06-SPESIFIKASI.md` (perilaku), dan `database/schema_pos.sql`.
- Dependency adalah penghalang teknis, bukan izin untuk mulai. Pekerjaan boleh dimulai paralel selama skema dan kontrak tersedia; integrasi dicek setelah dependency selesai.

## Hubungan dengan GitHub

File ini adalah sumber utama yang dibaca manusia. GitHub adalah tempat kejadiannya.

- **Issue** dibuat per task dengan judul berawalan ID, contoh `[T-22] Pengelolaan stok: barang masuk, opname, dan transfer`. Awalan itu yang dipakai skrip untuk mencocokkan issue dengan baris di tabel.
- **Milestone**: satu untuk seluruh papan, yaitu `UAS POS - Pengumpulan` dengan tenggat **30 November 2026**. Fase **bukan** milestone: satu issue hanya bisa punya satu milestone, dan milestone adalah satu-satunya objek GitHub yang punya tanggal, jadi slot itu dipakai untuk deadline. Fase tetap terbaca dari heading di file ini dan dari baris `**Fase**:` di body setiap issue.
- **Status issue** (`open` / `closed`) adalah satu-satunya sumber kebenaran untuk checkbox. Jangan centang manual lalu lupa menutup issue-nya; jalankan sinkronisasi.
- Panduan pemasangan dan perintah lengkap ada di `09-GITHUB-MCP.md` §6.

## Prinsip Pembagian

- Modul kritikal: checkout, stok, auth, dan laporan PDF dipegang anggota yang mampu menangani integrasi.
- Task pendukung tetap punya deliverable nyata dan tidak boleh memblokir fitur inti.
- Task disusun paralel; dependency hanya untuk hal yang benar-benar menghalangi.
- Setiap anggota menguji fiturnya sendiri; tidak ada task regresi terpusat.
- Setiap anggota tahu owner task dan siapa yang bisa dimintai bantuan bila perlu.
- Perubahan arsitektur dicatat di `04-ARSITEKTUR.md`; perubahan status dicatat di file ini; riwayat lintas sesi dicatat di `ctx/uas.md`.

## Ringkasan per Anggota

Modul formal mengikuti proposal. Kolom bagian menunjukkan pengerjaan aktual tiap anggota.

| NRP | Anggota | Modul formal | Bagian yang dikerjakan |
| :--- | :--- | :--- | :--- |
| 225310690 | Bagas Rizky Putra Wardana | Modul 1: Autentikasi & Konfigurasi | Onboarding, profil toko, cabang & pengguna |
| 225310691 | FX Thiarnika Eka Atur Rangga | Modul 2: Master Data & Resep BOM | Produk & kategori, bahan baku, resep/BOM & perhitungan HPP |
| 225310692 | Gregorius Priyagung | Modul 3: Kasir & Transaksi | Halaman pelanggan/member, data demo, dan panduan pengguna |
| 225310693 | Moreno Hernakov | Modul 4: Inventaris & Stok Cabang | Fondasi arsitektur & scaffold, koneksi database, login, shell menu & hak akses, stok masuk/opname/transfer |
| 225310694 | Raymond Sugiharto | Modul 5: Operasional Kasir & Layanan | Transaksi & hold bill, halaman kasir, struk, shift kasir, antrean servis & status pekerjaan |
| 225310695 | Valencia Angie Kurniawan | Modul 6: Laporan & Analitik | Data laporan, format PDF, halaman laporan, dashboard produk terlaris |

Catatan:

- Setiap anggota menguji fiturnya sendiri sebelum menandai `✅`.
- Fase 0, T-10 (login), dan T-12 (shell menu) dikerjakan lebih dulu sebagai contoh alur. Setelah T-03 selesai, pekerjaan modul lain boleh berjalan paralel; halaman modul tinggal dipasang ke shell sesuai peta menu di `05-UI-SHELL.md`.
- Pembagian 20 Nov 2026: T-21 menyerap T-26 (Raymond), T-32 menyerap T-16 (Valencia), dan T-25 menyerap T-17 (Raymond). Tujuannya satu halaman satu owner; tidak ada file `UserControl` yang dipegang dua orang. T-11 tetap milik Bagas penuh.

## Fase 0 — Fondasi

| ID | Task | Owner | Depends on | Status | Catatan |
| :--- | :--- | :--- | :--- | :--- | :--- |
| T-00 | Perancangan arsitektur, model data, dan aturan kerja tim | Moreno | — | ✅ | Fondasi reusable: `06-SPESIFIKASI.md`, `04-ARSITEKTUR.md`, `database/schema_pos.sql` |
| T-01 | Penyiapan fondasi aplikasi dan lingkungan pengembangan | Moreno | T-00 | ✅ | `src/OmniPos.sln` (net472, C# 7.3), paket MySql.Data/FastReport, restore+build MSBuild 0 error |
| T-02 | Penyiapan data awal dan contoh bisnis | Moreno | T-01 | ✅ | `database/seed_demo.sql` + `database/README.md`; 16 tabel, 5 akun demo, seed aman dijalankan ulang |
| T-03 | Koneksi aplikasi ke basis data | Moreno | T-01 | ✅ | `App.config` + `KoneksiDB`; tes koneksi ke MariaDB 11.4 lulus, kredensial di config bukan di kode |

## Fase 1 — Akses Pengguna, Data Master, dan Tampilan Pendukung

| ID | Task | Owner | Depends on | Status | Catatan |
| :--- | :--- | :--- | :--- | :--- | :--- |
| T-10 | Login pengguna dan validasi hak akses | Moreno | T-03 | ✅ | `LoginForm` + `AuthService` + `UserRepository` SHA-256; lulus uji login benar, password salah, input kosong, akun nonaktif. Login sudah terhubung ke `MainForm` dan kembali ke form login setelah Keluar |
| T-11 | Penyiapan awal toko (onboarding) | Bagas | T-03 | ✅ | `OnboardingWizardForm` empat halaman + `OnboardingService`/`OnboardingRepository`; gate `is_onboarded` di `Program.cs` lewat `PengaturanService`; hanya `super_admin`, Batal/tutup tidak menulis. Build 0 error; uji service: validasi per halaman, urutan `app_config` → `branches` → `users` → `is_onboarded=1` dalam satu transaksi, rollback, dan login dengan kredensial baru |
| T-12 | Menu utama dan navigasi sesuai peran | Moreno | T-03 | ✅ | Dialihkan dari Bagas ke Moreno. `MainForm` shell: sidebar, header, `panelKonten`, role + feature flag dari `app_config`, tombol Keluar. Uji login 3 peran dan logout lulus; halaman modul memakai `UcSegeraHadir` sampai owner menyerahkan `UserControl` |
| T-13 | Pengelolaan produk dan kategori | Rangga | T-03 | ⬜ | `UcMasterProduk` + `UcKategori`; CRUD dan kode lokal; integrasi identitas retail katalog global (SKU unik, satu produk per cabang+identitas). BM memilih identitas existing untuk cabangnya; SA mengelola definisi katalog. Menu: Produk & Kategori. Status issue belum disinkronkan. |
| T-14 | Pengelolaan bahan baku, resep, dan HPP | Rangga | T-13 | ⬜ | `UcBahanBaku` + `UcResepBOM` + `RecipeService`; HPP = takaran × harga bahan. Menu: Bahan Baku dan Resep & HPP |
| T-15 | Pengelolaan pelanggan/member | Moreno | T-03 | ⬜ | Dialihkan dari Gregorius Priyagung ke Moreno. Issue GitHub #11. `UcPelanggan` + `PelangganService`/`PelangganRepository` CRUD (master-detail, cari nama/telepon, filter nonaktif, nonaktifkan, hapus). SA pilih cabang; BM/Kasir terkunci ke cabang sendiri; poin hanya bisa diubah SA/BM. Pelanggan opsional di kasir; transaksi walk-in tetap jalan. Build 0 error; grup uji `customer` 4/4 lulus, UI role journey lulus, regresi kasir (cross-branch member, cari telepon, walk-in) lulus. Belum ditandai selesai: belum diuji di app rilis dan belum diverifikasi dosen/demo. |
| T-18 | Pengelolaan profil toko, cabang, dan pengguna | Bagas | T-12 | ✅ | `UcPengaturanToko` + `UcPengaturanPengguna` + `PengaturanService`/`CabangService`/`PenggunaService`; menu hanya Super Admin dan simpan profil/cabang/pengguna dijaga di service. Build 0 error; uji profil toko (validasi, F&B mematikan resep), cabang (guard multi-cabang, pusat tidak berubah), pengguna (username unik, password kosong saat edit, nonaktif, guard akun sendiri dan Super Admin aktif terakhir) |

## Fase 2 — Operasional Kasir, Stok, dan Shift

| ID | Task | Owner | Depends on | Status | Catatan |
| :--- | :--- | :--- | :--- | :--- | :--- |
| T-20 | Pemrosesan transaksi penjualan secara utuh | Raymond | T-03 | ⬜ | `TransactionService` atomik: header, detail, hold, void; `MySqlTransaction` + rollback. Mutasi stok penjualan/hold/void ditulis di transaksi ini. Uji dengan produk setelah T-13, resep F&B setelah T-14 |
| T-21 | Halaman kasir: katalog, keranjang, dan alur bayar | Raymond | T-03 | ⬜ | `UcKasir` end-to-end: katalog, keranjang, diskon/pajak, bayar, hold bill; memanggil `TransactionService` (T-20). Pelanggan opsional; tanpa pelanggan tetap walk-in. Menggantikan T-26 |
| T-22 | Pengelolaan stok: barang masuk, opname, dan transfer | Moreno | T-03 | ✅ | Empat halaman inventaris tanpa tab duplikat; restock/opname/transfer atomik+ledger. Transfer retail menentukan tujuan otomatis dari katalog global dan menyimpan snapshot identitas; pending lama invalid tetap dapat dibatalkan. Upgrade002 terpisah dari001 dengan CSV eksplisit, backup/downtime. Saldo basi, rollback, konkurensi, status ulang dan HPP diuji scoped; `run.ps1 -Group all` 86 kasus lulus di DB terisolasi. Target deployment production belum diverifikasi — lihat catatan handoff. Mutasi penjualan tetap T-20. |
| T-23 | Cetak struk belanja | Raymond | T-03 | ⬜ | `PrintDocument` thermal 58/80 mm; cetak ulang tidak membuat nota baru. Uji dengan nota setelah T-20 |
| T-24 | Buka dan tutup shift kasir | Raymond | T-03 | ⬜ | `ShiftService` + `UcShift`: buka, blind close, rekap. Menu: Shift Kasir, tampil jika `enable_shift=1`. Rekap diuji setelah T-20 |
| T-25 | Halaman antrean servis dan status pekerjaan | Raymond | T-03 | ⬜ | `UcServis` + `service_jobs`: daftar antrean, status pekerjaan; satu job per transaksi servis. Menggantikan T-17. Uji dengan transaksi servis setelah T-20 |

## Fase 3 — Pelaporan dan Analitik

| ID | Task | Owner | Depends on | Status | Catatan |
| :--- | :--- | :--- | :--- | :--- | :--- |
| T-30 | Penyusunan data laporan manajemen | Valencia | T-02 | ✅ | `ReportRepository` + `ReportService` (4 laporan); query parameterized, total dihitung di C#. Uji data setelah T-20 dan T-22. **Catatan implementasi**: `src/OmniPos/Repositories/ReportRepository.cs` + `src/OmniPos/Services/ReportService.cs`; kontrak kolom/total 06 §9.2; total dihitung C#; Branch Manager dikunci ke cabangnya; akses hanya `super_admin`/`branch_manager`. Build MSBuild 0 error; skenario UI penuh diuji di app WinForms (login `admin`/`manager1`, 4 jenis laporan, filter kosong, dashboard); Branch Manager hanya melihat cabangnya dan filter Cabang terkunci. **Perbaikan Valen (13 Des 2026)**: diskon header dialokasikan proporsional ke omzet per baris (pajak tidak masuk omzet); laba kotor dikelompokkan per `product_id`/`kode_item` sehingga produk bernama sama tetap terpisah; otorisasi laporan membaca ulang `role`, `branch_id`, dan `is_active` dari DB setiap refresh; kasir nonaktif yang punya riwayat transaksi/shift tetap muncul di filter. Sudah ditandai `✅` dan disinkron ke GitHub (#19). |
| T-31 | Pembuatan format laporan PDF | Valencia | T-02 | ✅ | Empat template `.frx` + `Laporan.cs`; tanpa designer, ikuti kontrak spec. Isi data mengikuti T-30. **Catatan implementasi**: `src/OmniPos/Reports/Laporan.cs` + `Reports/{penjualan,laba_kotor,mutasi_stok,rekap_shift}.frx` (dibuat dari kode `PastikanTemplate`/`BuatTemplate`, `BuatHeader`/`BuatKolom`/`BuatTotal`); FastReport OpenSource + `PDFSimpleExport`; A4 margin 15 mm; format uang `N0` & tanggal `dd/MM/yyyy HH:mm` di C#; header identitas toko dari `app_config`; `Pelanggan=Umum`; total = `p_total`; `Microsoft.CSharp`+`System.Linq` dimuat; `Laporan_<jenis>_yyyyMMdd_HHmmss.pdf` di folder `Laporan` + buka otomatis; filter tanpa data = satu baris "Tidak ada data untuk filter ini.". Build 0 error; PDF keempat jenis diekspor dan diverifikasi visual: bingkai penuh, header toko/periode/filter berulang, header kolom, baris total, footer `Halaman n dari m` (Mutasi 2 halaman), A4 15 mm. **Perbaikan Valen (13 Des 2026)**: kolom qty Mutasi (`masuk`/`keluar`/`saldo`) memakai format `N2` agar pecahan 0,25/0,50 tidak hilang; total masuk/keluar juga `N2`. Sudah ditandai `✅` dan disinkron ke GitHub. |
| T-32 | Halaman laporan dan integrasi data/PDF | Valencia | T-12, T-30, T-31 | ✅ | `UcLaporan` penuh: shell, filter, grid, empty state, lalu integrasi `ReportService` + PDF; empat jenis laporan. Menggantikan T-16. **Catatan implementasi**: `src/OmniPos/Controls/UcLaporan.{cs,Designer.cs}` **dynamic component** (kontrol dibangun di kode `SusunTampilan()`, sesuai permintaan user, menyimpang dari aturan layout Designer 04/05); mockup 08 §11.1; Jenis (Penjualan/Laba kotor/Mutasi stok/Rekap shift), Dari/Sampai, Cabang, Kasir, Status, Metode bayar, Tipe item, Sumber; filter per jenis dinamis; Cabang hanya `super_admin`+`enable_multi_branch`, BM terkunci; `Tampilkan`, `Cetak PDF` (dinonaktifkan saat kosong); `DataGridView` readonly + format `N0` + `dd/MM/yyyy HH:mm`; urutan kolom dipaksa sesuai 06 §9.2 (`DisplayIndex`) saat berganti jenis; empty state "Tidak ada data untuk filter ini."; footer total; hanya service. Build 0 error; dijalankan di app WinForms lewat `MainForm` sebagai `admin` & `manager1`: 4 jenis laporan, grid/total, filter cabang, empty state, dan PDF. **Perbaikan Valen (13 Des 2026)**: sumber `transfer_cancel` ditambahkan; kolom qty `N2`; refresh memuat ulang pengguna aktif dari DB dan membangun ulang filter bila role/cabang berubah. Sudah ditandai `✅` dan disinkron ke GitHub. |
| T-33 | Dashboard produk terlaris | Valencia | T-02 | ✅ | `UcDashboard`: `DataGridView` + grafik batang. Menu: Dashboard Produk Terlaris. Uji setelah T-20. **Catatan implementasi**: `src/OmniPos/Controls/UcDashboard.{cs,Designer.cs}` **dynamic component**; mockup 08 §11.3; top 10 `ReportService.AmbilDashboardProdukTerlaris`; hanya `status='paid'`; USULAN periode Dari/Sampai + urutan Jumlah terjual/Omzet + Cabang; Cabang hanya SA+multi-cabang/BM terkunci; `DataGridView` (#/Produk/Qty/Omzet `N0`); grafik batang digambar GDI+ (tanpa `System.Windows.Forms.DataVisualization`, tidak menyentuh `.csproj` shared); **tidak ada tombol cetak**; empty state. Build 0 error; dijalankan di app WinForms sebagai `admin` & `manager1`: tabel, urutan Qty/Omzet, grafik, skala, cabang terkunci untuk BM, empty state. **Perbaikan Valen (13 Des 2026)**: grouping per `product_id`/`kode_item` (nama sama tetap terpisah, label diberi kode); omzet net diskon; qty `N2`; refresh memuat ulang role/cabang aktif. Sudah ditandai `✅` dan disinkron ke GitHub. |

## Fase 4 — Finalisasi dan Demonstrasi

| ID | Task | Owner | Depends on | Status | Catatan |
| :--- | :--- | :--- | :--- | :--- | :--- |
| T-40 | Data demo final dan akun contoh | Gregorius Priyagung | T-02 | ⬜ | seed demo konsisten dengan laporan; perbarui setelah fitur terbentuk |
| T-42 | Panduan pengguna dan tangkapan layar | Gregorius Priyagung | T-00 | ⬜ | panduan pengguna dan screenshot; ambil screenshot setelah UI siap, dipakai saat demo |

## Fondasi Awal yang Reusable

Bagian ini disiapkan sekali di Fase 0 dan dipakai ulang oleh seluruh modul. Tidak perlu dikerjakan ulang per fitur.

| Aset | Isi | Dipakai oleh |
| :--- | :--- | :--- |
| Arsitektur sistem | Pola 3-Tier (UI, Service, Repository), pembagian modul, dan alur transaksi atomik | Semua modul |
| Model data | Skema 16 tabel, relasi antar-cabang, dan konvensi penamaan | Master data, kasir, stok, laporan |
| Aturan kerja | Branch, commit, status task, dan Definition of Done | Seluruh anggota |
| Alat bantu dokumen | Generator proposal dan template laporan | Dokumen dan laporan akhir |
