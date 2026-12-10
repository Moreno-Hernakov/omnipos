# Pre-merge review Raymond

**Keputusan terbaru: GO.** Kandidat terverifikasi sudah disimpan sebagai merge commit `ca6cd46` (parent `main` `9f5b5da` dan Raymond `9913387`), lalu `main` lokal di-fast-forward ke commit tersebut. Commit remote Raymond `9913387` saja masih memiliki temuan pada riwayat review di bagian berikutnya.

## Hasil perbaikan integrasi lokal — 10 Des 2026

Source koreksi `9913387` disinkronkan ke branch integrasi dengan mempertahankan resolusi Cabang/csproj, lalu disimpan beserta seluruh perbaikan dan regresi lokal pada `ca6cd46`. `App.config` lokal dikecualikan dari commit dan hash file tetap sama. Tidak menutup issue atau memutasi DB kerja. Status push dan hasil verifikasi pascamerge dicatat di konteks workspace.

Perbaikan:
- Checkout membaca resep/HPP pada `ReadCommitted`; alokasi nomor nota diserialisasi lewat lock cabang, suffix diurut numerik. Urutan writer checkout/pelunasan/void diseragamkan cabang → shift → header/item untuk menghindari inversi lock cabang/header.
- Pelunasan dan void mengambil detail struk lengkap pada koneksi/transaksi caller sebelum write; hasil pascakomit mempertahankan item, kasir asli dan nomor antrean meski SELECT refresh gagal.
- Membuka hold lintas cabang memuat cabang dan pelanggan nota terlebih dahulu. Pencarian pelanggan nama/telepon mengutamakan kecocokan tepat; hasil parsial ambigu harus dipilih eksplisit sebelum bayar/hold, tidak otomatis menjadi member pertama.
- Daftar nota/antrean memakai 200 baris per halaman, pemilih **Halaman** lalu **Muat**. Baris ke-201 dapat diakses; kontrol antrean dua baris tetap terjangkau pada lebar konten 764px.
- Regresi permanen ditambahkan di `tools/inventory-tests/RaymondRepairChecks.cs`; barrier `CloseDuringCheckout` diperbaiki menjadi konkuren; tes PDF shift memastikan satu file PDF baru dan menyimpan artefaknya.

### Verifikasi setelah perubahan produksi terakhir

Runner: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File UAS_POS/tools/inventory-tests/run.ps1 -Group <grup> -Port <port>`.

| Grup | Port | Hasil |
|---|---:|---:|
| raymond | 33511 | 28/28 PASS |
| integration | 33512 | 5/5 PASS |
| ui | 33512 | 9/9 PASS |
| master | 33512 | 11/11 PASS |
| stock | 33512 | 7/7 PASS |
| transfer | 33512 | 20/20 PASS |

Total **80/80** dari enam pemanggilan scoped, bukan satu run seluruh suite. Restore/build OmniPos dan InventoryChecks berhasil. Semua memakai MariaDB 11.4.5/datadir TEMP terisolasi; tidak menguji MySQL 8 atau printer fisik. Log `.superpowers/raymond-reviewed-final.log` dan `.superpowers/raymond-reviewed-callers.log`.

Reviewer independen menemukan tiga Important pada iterasi awal: inversi lock cabang/header, telepon exact kalah oleh substring, dan tombol Muat terpotong. Ketiganya ditambah regresi yang gagal sebelum koreksi dan lulus sesudahnya. Tidak mengklaim rereview bersih; hasil koreksi dibuktikan tes. Render antrean sempit, halaman kedua nota, dan PDF shift diperiksa; artefak Raymond `%TEMP%/omnipos-inventory-artifacts-2a918fc6c36b45d19026ea359b3111f4`.

**Minor tersisa, non-blocking:** daftar belum menampilkan total halaman/indikator halaman berikutnya, dan filter tetap mempertahankan nomor halaman. Bila filter baru kosong pada halaman lanjut, pilih halaman 1 lalu Muat. Tidak ada perombakan UI lebih lanjut pada scope ini.

## Riwayat recheck remote `9913387` — sebelum perbaikan lokal

Commit perbaikan Raymond (`origin/raymond-kasir-layanan` `9913387`, sudah merge `origin/main` `9f5b5da` lewat `f6ebbcb`) menyelesaikan **seluruh 13 temuan runtime lama** secara efektif. Namun audit statis independen dan reproduksi runtime pada snapshot terisolasi `9913387` membuktikan **3 bug perilaku nyata baru/sisa** (1 P1 konkurensi resep/HPP, 2 P2 kehilangan data pelunasan hold & struk fallback) plus **3 temuan statis** (batas daftar 200 baris, pencarian member via telepon, urutan nomor nota >9999).

Tidak ada merge ke `main`, commit, push, mutasi DB kerja, atau perubahan pada `App.config` lokal. Working tree lokal `review/raymond-premerge` dibiarkan utuh (merge lama belum diubah); seluruh pengujian dijalankan di salinan terisolasi `9913387`.

## Verifikasi kandidat `9913387`

Dijalankan pada snapshot terisolasi `9913387` + harness `RaymondChecks.cs` terhadap MariaDB 11.4.5 datadir TEMP terisolasi (bukan DB kerja; server dihentikan dan datadir dihapus oleh runner). Restore dan build `OmniPos` + `InventoryChecks` berhasil.

| Suite / kasus | Port | Hasil | Catatan |
|---|---:|---|---|
| `ui/shell-dispatch-roles-and-audit-surface` | 33493 | **1/1 PASS** | Dispatch shell & audit aman terhadap perubahan Raymond |
| `integration` (onboarding, pengaturan, laporan Valencia) | 33495 | **5/5 PASS** | Tidak ada regresi pada modul `main` |
| `raymond` (suite asli 21 kasus) | 33494 | **20/21 PASS, 1 FAIL** | 12/13 failure lama berubah PASS; 1 gagal di `close-during-checkout` karena harness lama memanggil `TutupShift` sinkron sambil menahan lock produk (bentrok dengan lock shift baru) |
| `raymond/close-during-checkout` (harness konkuren diperbaiki) | 33496 | **1/1 PASS** | Membuktikan `TutupShift` menunggu lock shift dari checkout lalu mencatat `uang_sistem = 5400` dengan benar |
| `raymond/probe-recipe-race` (repro temuan baru P1) | 33497 | **FAIL (terbukti)** | `sisa = 8.75`, `hpp = 2.50` (seharusnya `7.50` dan `5.00`) |
| `raymond/probe-hold-fallback` (repro temuan baru P2) | 33498 | **FAIL (terbukti)** | `DataTransaksi.Details.Count = 0` saat SELECT pascakomit gagal pada pelunasan hold |
| `raymond/probe-cross-branch-hold-member` (repro temuan baru P2) | 33499 | **FAIL (terbukti)** | `customer_id` pada nota hold cabang 2 terhapus menjadi `NULL` (0) saat SA melunasi dari tampilan cabang 1 |

Artefak visual yang diperiksa (DrawToBitmap / GDI render, bukan screenshot framebuffer, bukan printer thermal fisik):
- `receipt-multiline-overflow.png`: alamat 60 baris, rincian item, subtotal/diskon/pajak/total, pembayaran, dan footer tampil utuh dalam satu halaman.
- `raymond-shift-close.png` dan `raymond-zero-tax-hold.png`: layout rekap blind-close dan pajak `0,00` pada mode pelunasan hold tampil sesuai.
- Log lokal: `UAS_POS/.superpowers/raymond-recheck-9913387.log`, `raymond-recheck-integration.log`, `raymond-recheck-shell.log`.

## Status 13 temuan lama (semua terverifikasi selesai)

1. `postcommit-read-failure-is-not-sale-failure` — **PASS** (`TransaksiRepository.cs:607–653`).
2. `disabled-user-stale-session` — **PASS** (`ValidasiPenggunaLive`).
3. `disabled-feature-stale-catalog` — **PASS** (`AmbilPengaturanLive` + `ValidasiFiturProdukAktif`).
4. `close-during-checkout` — **PASS** setelah harness diperbaiki menjadi konkuren (`AmbilShiftAktifId ... FOR UPDATE` + `TutupShift` mengunci shift lebih dulu).
5. `checkout-shift-branch-match` — **PASS** (filter `branch_id` pada `AmbilShiftAktifId`).
6. `void-closed-reconciliation` — **PASS** (void nota `paid` pada shift `closed` ditolak untuk menjaga snapshot rekonsiliasi).
7. `fractional-retail-rejected` & `fractional-sale-void-no-drift` — **PASS** (retail wajib bulat, qty > 2 desimal ditolak).
8. `money-precision-reconciles` — **PASS** (diskon/uang bayar dinormalisasi 2 desimal sebelum hitung total/kembalian).
9. `ui-zero-tax-hold-preserved` — **PASS** (`UcKasir.cs:609–625`).
10. `void-service-cancels-work` — **PASS** (`UPDATE service_jobs SET status='batal'` dalam transaksi void + guard transaksi void di `ServisRepository`).
11. `ui-cashier-shift-pdf` — **PASS** (terhubung ke `ReportService.AmbilRekapShiftById` + `Laporan.Cetak`). Catatan: verifikasi isi file PDF secara eksplisit tetap disarankan di suite tes.
12. `receipt-multiline-fits` — **PASS** (ukur tinggi dan render memakai rutin yang sama di `StrukPrinter.cs:43–64`).

## Temuan tersisa sebelum merge

### Terbukti runtime (wajib benahi sebelum merge)

| Prioritas | Temuan | Bukti runtime dan sumber (`9913387`) |
|---|---|---|
| P1 | Resep & HPP basi saat checkout bersamaan dengan edit resep | Checkout memakai isolasi default `REPEATABLE READ` dan membuka read view di `ValidasiPenggunaLive` sebelum mengunci produk, sedangkan `AmbilResepProduk` (`TransaksiRepository.cs:1337–1366`) membaca `product_recipes`/`raw_materials` tanpa lock. Saat editor resep memegang lock produk 30, mengubah takaran `1.25 → 2.50` & `hpp_manual = 5.00`, lalu commit, checkout tetap memotong `1.25` (`sisa = 8.75`, bukan `7.50`) dan mencatat `hpp_satuan = 2.50` (bukan `5.00`). Perbaikan: selaraskan isolasi transaksi (`IsolationLevel.ReadCommitted` seperti `RecipeService.cs:260` / `InventoryService.cs`) dan/atau gunakan `LOCK IN SHARE MODE` saat membaca resep + harga bahan setelah produk terkunci. |
| P2 | Pelunasan hold lintas cabang oleh Super Admin menghapus member (`customer_id` → `NULL`) | `DaftarNotaForm` menampilkan semua cabang untuk SA (`UcKasir.cs:1100–1104`), tetapi `MasukModePelunasanHold` (`UcKasir.cs:576–636`) tidak mengganti cabang aktif atau memuat ulang daftar pelanggan cabang nota sebelum memanggil `PilihPelangganById`. Saat SA di cabang 1 membuka & melunasi hold cabang 2 milik `customer_id = 2`, dropdown jatuh ke Walk-in dan `LunasiHold` menimpa `transactions.customer_id = NULL` (`actual 0 != expected 2`). Perbaikan: sinkronkan cabang aktif & daftar pelanggan ke `nota.BranchId` sebelum memilih member, atau kunci `customer_id` cabang nota. |
| P2 | Fallback pascakomit pada `LunasiHold` & `VoidTransaksi` kehilangan detail item dan nomor antrean | Saat SELECT pascakomit gagal sesudah `LunasiHold` commit, `TransaksiRepository.cs:767–788` membangun fallback dengan `daftarItem = null`, `nomorAntreanServis = ""`, dan `penggunaLive` sebagai kasir nota (bukan pemilik nota asli). `probe-hold-fallback` membuktikan `DataTransaksi.Details.Count == 0`, lalu `UcKasir.cs:1081–1084` langsung mencetak struk lunas tanpa daftar barang dan tanpa nomor antrean servis. Pola serupa pada `VoidTransaksi` (`TransaksiRepository.cs:911–932`). Perbaikan: muat detail + nomor antrean + nama kasir asli di dalam transaksi sebelum commit, atau tandai hasil sebagai "tersimpan, struk gagal dimuat" tanpa merender struk kosong. |

### Temuan statis (belum direproduksi runtime, disarankan ikut dibereskan)

| Prioritas | Temuan | Sumber (`9913387`) |
|---|---|---|
| P2 | Daftar nota & antrean servis terpotong diam-diam di 200 baris | `TransaksiRepository.cs:265` (`LIMIT 200`), `ServisRepository.cs:81` (`LIMIT 200`) tanpa paginasi/pencarian nomor nota atau antrean. Pada >200 nota hold/job di hari & status sama, baris terlama tidak bisa diakses dari UI. |
| P2 | Pencarian member hanya cocok prefix nama, tidak mendukung nomor telepon | `UcKasir.Designer.cs:620–621` memakai `AutoCompleteMode.SuggestAppend` (`ListItems`) dengan format `Nama (NoTelp)` (`Models/PelangganRingkas.cs:14–18`). Mengetik nomor telepon tidak menemukan member; kontrak `07-ALUR-PENGGUNA.md §3` mensyaratkan cari berdasarkan nama/telepon. |
| Minor | Urutan nomor nota gagal setelah 9999 per cabang/hari | `TransaksiRepository.cs:1375–1378` mengurutkan `nomor_nota DESC` secara leksikografis; `...-9999` > `...-10000` sehingga nota ke-10001 bentrok UNIQUE. |

## Catatan integrasi & tindak lanjut

1. **Harness tes belum ada di branch Raymond:** `tools/inventory-tests/RaymondChecks.cs` saat ini hanya lokal di checkout review. Saat final merge, integrasikan suite `RaymondChecks` yang sudah diperbarui (`CloseDuringCheckout` konkuren + 3 kasus regresi baru di atas + asersi file PDF shift).
2. **Urutan kerja disarankan:** minta Raymond (atau kerjakan bersama di branch review) membenahi minimal 3 temuan terbukti runtime (P1 resep + 2 P2 hold/fallback) serta 2 P2 UI/daftar bila ingin bersih kontrak, lalu ulangi `run.ps1 -Group raymond`, `-Group integration`, dan `-Group ui` sebelum merge ke `main`.
3. **Riwayat review sebelumnya (9 Des 2026, commit `14da214`):** 21 kasus 8 PASS / 13 FAIL; seluruh 13 kegagalan lama kini sudah tertutup di `9913387`.
