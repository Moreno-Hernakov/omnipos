# Desain Pemisahan Halaman Inventaris menjadi UserControl Mandiri

**Tanggal:** 2026-12-11  
**Status:** Menunggu tinjauan pengguna

## Tujuan

Empat menu inventaris membuka empat `UserControl` mandiri, konsisten dengan pola halaman tim lainnya. Perubahan hanya merapikan batas UI; operasi stok, aturan bisnis, dan penyimpanan tetap sama.

## Konteks saat ini

- `MainForm.SusunMenu()` sudah menampilkan menu terpisah: Stok Masuk, Stok Opname, Transfer Stok, dan Riwayat Mutasi.
- `MainForm.BuatHalaman()` saat ini mengarahkan keempat key ke `UcInventaris`, yang kemudian memilih satu dari empat TabPage tersembunyi.
- `UcInventaris.cs` dan `UcInventaris.Designer.cs` menggabungkan state, handler, dan kontrol keempat halaman dalam satu komponen besar.
- `InventoryService`, repository, model, operasi database, serta tes berkelompok telah digunakan oleh T-22 dan tidak perlu didesain ulang.
- Navigasi shell membuang halaman sebelumnya saat berpindah menu. Karena itu, tiap UC baru akan diinisialisasi kembali saat dibuka, sebagaimana lifecycle shell yang berjalan sekarang.

## Desain yang diusulkan

Buat empat kontrol mandiri, tanpa host inventaris, base class, tab tersembunyi, atau pustaka baru:

| Key sidebar | UserControl | Tanggung jawab |
|---|---|---|
| `stok-masuk` | `UcStokMasuk` | Restock produk/bahan, perubahan harga bahan yang eksplisit, dan riwayat restock terbaru |
| `stok-opname` | `UcStokOpname` | Stok sistem/fisik, selisih, keterangan, dan riwayat opname terbaru |
| `stok-transfer` | `UcTransferStok` | Draft transfer, pemetaan tujuan retail, daftar/detail transfer, kirim/terima/batal |
| `stok-mutasi` | `UcRiwayatMutasi` | Filter periode/item/tipe/sumber serta riwayat mutasi read-only berhalaman |

Setiap kontrol memiliki pasangan `*.cs` dan `*.Designer.cs`, langsung mewarisi `UserControl`, konstruktor yang hanya menjalankan `InitializeComponent()`, serta method publik `AturData(User, PengaturanAplikasi)`. Header cabang/status dan picker cabang berada pada masing-masing UC; duplikasi kontrol header diterima agar halaman independen dan tidak memperkenalkan abstraksi baru. Pemilihan cabang awal tetap mengikuti aturan sekarang: cabang sesi bila tersedia, lalu cabang pusat, lalu pilihan pertama; Branch Manager tetap terkunci pada cabangnya.

Kontrol halaman mempertahankan nama kontrol yang saat ini dipakai tes/otomasi bila nama itu masih relevan. Tidak ada navigasi tab internal. Stok masuk, opname, dan transfer masing-masing mempertahankan `BolehTinggalkanHalaman()` untuk mencegah input/draft hilang serta mencegah keluar saat penyimpanan. Riwayat mutasi tetap read-only dan tidak memerlukan guard draft.

`MainForm` akan memetakan setiap key sidebar langsung ke UC yang sesuai dan memanggil `AturData`. Sebelum navigasi, logout, atau tutup jendela, shell memanggil guard hanya pada UC inventaris yang sedang aktif dan dapat memiliki perubahan belum tersimpan. Penolakan konfirmasi harus menjaga halaman dan status navigasi tetap aktif seperti saat ini.

Menu Transfer hanya ditampilkan saat `enable_multi_branch` aktif. Jika `UcTransferStok` dibuka langsung dalam konfigurasi yang tidak mendukung multi-cabang, kontrol tersebut menampilkan penolakan akses, menonaktifkan aksi transfer, dan tidak memanggil service transfer. Pembacaan cabang untuk header tetap mengikuti kontrak `AturData`. Menu tersembunyi bukan validasi bisnis.

Semua empat UC tetap memanggil `InventoryService`; tidak ada SQL, repository langsung, atau aturan stok baru di UI. Service, repository, model, transaksi database, schema dan data database tidak berubah.

## Ruang lingkup berkas

- Buat: `src/OmniPos/Controls/UcStokMasuk.{cs,Designer.cs}`, `UcStokOpname.{cs,Designer.cs}`, `UcTransferStok.{cs,Designer.cs}`, `UcRiwayatMutasi.{cs,Designer.cs}`.
- Ubah: `src/OmniPos/Forms/MainForm.cs` untuk routing dan penjagaan navigasi; `src/OmniPos/OmniPos.csproj` untuk registrasi kontrol WinForms.
- Migrasikan assertions/pemakaian UI ke empat UC di `tools/inventory-tests/UiChecks.cs`, tanpa menghapus journey yang menguji commit, rollback, ledger, atau refresh.
- Selaraskan kontrak teknis dan mockup di `docs/03-CONVENTIONS.md`, `04-ARSITEKTUR.md`, `05-UI-SHELL.md`, `08-MOCKUP-HALAMAN.md`.
- Hapus `UcInventaris.cs` dan `UcInventaris.Designer.cs` setelah semua consumer dan project registration berpindah.
- Catat keputusan/hasil aktual di `ctx/uas.md` (di luar repo) setelah implementasi selesai.

## Perilaku yang wajib tetap

1. Stok masuk, opname, dan transfer tetap menampilkan konfirmasi bila meninggalkan input/draft yang belum tersimpan. Pilihan Tidak mempertahankan input; Ya membuangnya hanya dengan meninggalkan UC.
2. Branch Manager hanya mengakses cabangnya; Super Admin tetap dapat memilih cabang yang tersedia.
3. Nilai barang retail/bahan, batas presisi, harga bahan, alasan opname, dan hasil validasi tetap memakai service/kontrak sekarang.
4. Kirim transfer tetap menentukan tujuan retail melalui identitas katalog; receive/cancel tetap mengikuti cabang/status dan aturan transaksi existing.
5. Seleksi transfer terpilih dan rinciannya tetap dapat dipulihkan setelah ganti cabang atau muat ulang daftar.
6. Semua mutasi tetap ditulis atomik ke ledger oleh `InventoryService`; UI tidak mengubah urutan commit atau mengulang write bila refresh pasca-commit gagal.
7. Riwayat tetap read-only, filter tanggal akhir inklusif dan paging 100 baris tetap melalui service.
8. Transfer tetap satu-satunya area dengan scroller konten khusus; filter mutasi tidak memperoleh scrollbar vertikal ganda pada lebar UI yang diuji.

## Verifikasi rancangan

- Build aplikasi WinForms dan runner `InventoryChecks` setelah file terdaftar.
- Jalankan tes UI yang memeriksa visibilitas menu per role, dispatch tiap key ke tipe UC yang tepat, guard draft, transfer-disabled, alur simpan/refresh, serta journey end-to-end inventaris.
- Jalankan regresi T-22 scoped untuk stock, transfer, history hanya bila integrasi menunjukkan perubahan menyentuh pemanggil/kontrak service; service production code sendiri tidak diubah.
- Periksa render WinForms aktual/DrawToBitmap untuk keempat UC pada lebar normal dan sempit. Render bukan bukti framebuffer atau printer fisik.
- Runner yang memerlukan database harus memakai server/datadir sementara terisolasi; database kerja dan `App.config` lokal tetap tidak disentuh.

## Batasan eksplisit

- Tidak mengubah proposal akademik atau generator proposal.
- Tidak mengubah `InventoryService`, repository, model domain, skema/migrasi/seed, kredensial, atau status task/issue.
- Tidak membuat host bersama, base class, interface, framework, paket baru, atau shim kompatibilitas `UcInventaris`.
- Tidak melakukan commit, merge, push, atau perubahan database kerja tanpa permintaan terpisah.

## Tinjauan mandiri

- Desain menghapus semua empat rute internal tersembunyi dan menggantinya dengan pemetaan satu menu-satu kelas.
- Kasus akses tanpa multi-cabang, guard perubahan, lifecycle `Dispose`, dan commit sukses dengan refresh gagal tetap ditetapkan eksplisit.
- Batas perubahan meliputi seluruh consumer internal yang ditemukan: `MainForm`, csproj, `UiChecks`, empat dokumen aktif dan konteks lokal; proposal dikecualikan.
- Tidak ada perubahan layanan/database/library yang diperlukan untuk mencapai tujuan konsistensi.
