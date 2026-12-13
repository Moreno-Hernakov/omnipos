# T-15 Pengelolaan Pelanggan — Spesifikasi Desain

## Tujuan

Menyelesaikan pengelolaan pelanggan/member dalam OmniPOS melalui satu halaman `UcPelanggan`, tanpa mengubah perilaku transaksi kasir walk-in maupun menambah aturan loyalitas yang belum ditetapkan.

## Scope

- Daftar pelanggan per cabang, pencarian nama/telepon, serta opsi menyertakan pelanggan nonaktif.
- Tambah dan edit data pelanggan: nama wajib; telepon dan email opsional; poin bilangan bulat >= 0; status aktif.
- Nonaktifkan dan hard-delete dengan konfirmasi di UI. Relasi nota memakai FK `ON DELETE SET NULL`; nota lama tetap ada bila pelanggan dihapus.
- Super Admin dapat memilih cabang. Branch Manager dan Kasir hanya melihat/mengelola cabangnya sendiri.
- `branch_id` pelanggan yang sudah dibuat tidak dapat dipindah saat edit; pemindahan pelanggan lintas cabang belum menjadi perilaku yang disepakati.
- Poin dapat diedit Super Admin/Branch Manager; Kasir tidak dapat mengubah poin.
- Hanya pelanggan aktif yang ditawarkan pada kasir. Walk-in tetap default dengan `customer_id = NULL`.
- Poin tidak bertambah atau ditukar otomatis.

## Tidak termasuk

- Perubahan schema atau seed database.
- Tombol tambah pelanggan di kasir.
- Perubahan `TransactionService`/proses checkout kecuali bila pengujian menemukan regresi nyata pada integrasi daftar pelanggan.
- Pengelolaan kampanye, histori poin, atau aturan reward.
- Perubahan menu/label yang sudah ada selain mengganti fallback halaman pada dispatch `pelanggan` menjadi `UcPelanggan`.

## Arsitektur dan tanggung jawab

Alur satu arah: `UcPelanggan` → `PelangganService` → `PelangganRepository` → tabel `customers`.

- `Pelanggan` menjadi model penuh pelanggan; `PelangganRingkas` tetap dipakai kasir.
- Repository hanya menjalankan SQL parameterized; setiap koneksi/command/reader dibungkus `using`.
- Service memvalidasi input, memeriksa pengguna aktif/role/cabang dari database, membatasi cabang efektif, dan menjaga `branch_id` record tetap saat edit. Service tidak memanggil kontrol UI.
- UI memakai master-detail sesuai mockup `docs/08-MOCKUP-HALAMAN.md` §7 dan menerima `User` melalui `AturData(...)` setelah konstruksi.
- File baru didaftarkan di project non-SDK `.csproj`. Dispatch dan akses shell mengikuti pola `MainForm.BuatHalaman()`; menu sudah tersedia.
- Tidak mengubah `schema_pos.sql`, `06-SPESIFIKASI.md`, koneksi DB, atau transaksi kasir.

## Validasi dan akses

- Nama wajib setelah trim, maksimal 100 karakter sesuai kolom.
- Telepon opsional, maksimal 20 karakter.
- Email opsional, maksimal 100 karakter; format diperiksa hanya jika tidak kosong.
- Poin >= 0 dan dibatasi pada kapasitas `INT`.
- Super Admin memilih cabang yang ada untuk data baru; saat mengedit, cabang record pelanggan tidak dapat diubah.
- Branch Manager dan Kasir selalu memakai cabang pengguna yang tervalidasi live, bukan `branch_id` yang dikirim UI.
- Kasir tidak dapat menyimpan nilai poin yang diubah dengan memanggil service secara langsung; otorisasi bukan hanya `NumericUpDown.Enabled`.
- Akun tidak aktif atau role/cabang sesi basi ditolak; halaman menampilkan pesan aman dan tidak melakukan tulis parsial.
- Penghapusan dilakukan satu baris pelanggan; bila gagal karena constraint database, data tetap utuh dan UI menampilkan pesan yang aman.

## Penanganan kesalahan

Repository membiarkan exception DB naik. Service mencatat detail teknis ke `Debug.WriteLine` dan memberikan pesan aman. UI mempertahankan input saat validasi atau simpan gagal; setelah mutasi berhasil, daftar dimuat ulang dan seleksi/form diperbarui. Data kosong dibedakan dari kegagalan memuat.

## Definition of Done khusus T-15

- Hak akses berlaku di service untuk baca dan seluruh operasi tulis.
- Filter daftar, tambah, edit, nonaktifkan, dan hapus bekerja; pencarian cocok terhadap nama atau telepon.
- Kasir hanya bisa mengelola pelanggan cabangnya dan tidak bisa mengubah poin.
- Super Admin bisa memilih cabang; Branch Manager/Kasir tidak.
- Pelanggan nonaktif tidak muncul di kasir; walk-in tetap bisa checkout tanpa pelanggan.
- Hapus pelanggan tidak menghapus transaksi lama dan membuat FK pelanggan pada nota menjadi NULL.
- MSBuild berhasil tanpa error; uji service dan smoke test UI untuk tiap role serta kasus validasi utama lulus.
- Issue `[T-15]` diperbarui, assign ke `Moreno-Hernakov`, dan owner T-15 pada `docs/02-TASKS.md` diselaraskan; status tetap belum selesai sampai semua skenario diuji.

## Eksekusi GitHub

Cari issue yang sudah ada dengan prefix `[T-15]`; gunakan issue itu jika tersedia untuk menghindari duplikasi. Jika belum ada, buat satu issue dengan ID dan kontrak di atas. Assign ke `Moreno-Hernakov`. Jangan mengubah status menjadi selesai sebelum Definition of Done terpenuhi. Jika akses GitHub tidak tersedia, jangan mengklaim issue dibuat; selesaikan pekerjaan lokal yang masih dapat dilakukan dan catat blocker.

## Keputusan desain

- Menggunakan service/repository pelanggan tersendiri, bukan menambah CRUD ke `TransactionService`, agar tanggung jawab transaksi tetap terpisah dari master pelanggan.
- Tidak ada perubahan schema karena `customers`, FK, dan kolom yang dibutuhkan sudah tersedia.
- Hard-delete tetap disediakan karena mockup menentukannya; nonaktifkan adalah pilihan utama untuk penggunaan normal.
- Kepemilikan task pelaksanaan beralih dari Gregorius Priyagung ke Moreno-Hernakov untuk issue T-15 yang sama, bukan task duplikat.
