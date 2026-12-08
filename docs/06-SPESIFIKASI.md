# Spesifikasi & Panduan Sistem: Omni-Industry POS Engine

**Versi 4.0 — panduan tim.**

Dokumen ini menjelaskan cara kerja aplikasi dan aturan bisnis yang perlu diketahui seluruh anggota. Cara teknis ada di `04-ARSITEKTUR.md` dan `05-UI-SHELL.md`; status task ada di `02-TASKS.md`. Database dan data contoh dikelola terpusat oleh pemilik database; anggota lain tidak perlu menyiapkannya.

---

## 1. Ringkasan

Omni-Industry POS Engine adalah aplikasi kasir desktop untuk Windows. Satu aplikasi yang sama dapat dipakai oleh tiga jenis usaha:

- **Retail**: minimarket, butik, toko kelontong.
- **Food & Beverage (F&B)**: kafe, kedai kopi, restoran.
- **Jasa**: bengkel, salon, laundry, layanan servis.

Jenis usaha dipilih saat pertama kali aplikasi disiapkan. Menu dan fitur menyesuaikan pilihan tersebut, sehingga pengguna tidak melihat fitur yang tidak dipakai.

Tujuan aplikasi:

- Mempercepat transaksi kasir.
- Menjaga stok tetap akurat.
- Mencatat shift dan uang kas.
- Menyediakan laporan penjualan, laba, dan stok.

---

## 2. Tiga Model Bisnis

| Model | Contoh usaha | Cara stok bekerja |
| :--- | :--- | :--- |
| Retail | Minimarket, butik | Stok barang jadi berkurang setiap penjualan. |
| F&B | Kafe, restoran | Stok bahan mentah berkurang sesuai resep menu yang terjual. |
| Jasa | Bengkel, salon, laundry | Tidak memotong stok barang; status pekerjaan dilacak. |

Satu usaha boleh menggabungkan beberapa model. Contoh: bengkel yang juga menjual oli dan suku cadang.

---

## 3. Alur Pemakaian

1. **Login pertama.** Super Admin masuk dengan akun awal.
2. **Onboarding.** Super Admin mengisi nama toko, alamat, telepon, jenis usaha, pajak, dan cabang pertama.
3. **Siapkan data.** Tambahkan pengguna, cabang, kategori, produk/layanan, bahan baku, dan resep.
4. **Buka shift.** Kasir memasukkan modal awal sebelum mulai melayani.
5. **Transaksi.** Kasir memilih produk, mengisi keranjang, memberi diskon/pajak, lalu memilih bayar langsung atau simpan tagihan.
6. **Stok berubah.** Stok berkurang otomatis. Barang masuk, opname, dan transfer dicatat lewat menu inventaris.
7. **Tutup shift.** Kasir menghitung uang fisik; sistem menampilkan selisih terhadap uang seharusnya.
8. **Laporan.** Pemilik atau manajer mencetak laporan PDF atau melihat dashboard.

---

## 4. Peran Pengguna

| Aksi | Super Admin | Branch Manager | Kasir |
| :--- | :---: | :---: | :---: |
| Onboarding, cabang, pengguna | Ya | Tidak | Tidak |
| Master produk, bahan, resep | Ya | Cabang sendiri | Tidak |
| Kasir dan transaksi | Ya | Cabang sendiri | Ya |
| Stok masuk, opname, transfer | Ya | Cabang sendiri | Tidak |
| Shift kasir | Ya | Cabang sendiri | Shift sendiri |
| Member dan servis | Ya | Cabang sendiri | Ya |
| Laporan penjualan, laba, mutasi | Ya | Cabang sendiri | Tidak |
| Rekap shift | Ya | Cabang sendiri | Shift sendiri |

Menu yang tidak boleh diakses tidak ditampilkan. Pemeriksaan hak akses tetap dilakukan di proses bisnis, bukan hanya di tampilan.

---

## 5. Fitur per Modul

### 5.1 Autentikasi & Konfigurasi

- Login dengan username dan password.
- Akun nonaktif tidak bisa masuk.
- Onboarding pertama kali: identitas toko, jenis usaha, pajak, dan cabang awal. Empat halaman, field, validasi, dan urutan tulis ada di `07-ALUR-PENGGUNA.md` §2.
- Menu utama menyesuaikan peran pengguna dan fitur yang diaktifkan.
- Manajemen cabang dan pengguna.

Aturan:

- Password tidak disimpan sebagai teks biasa.
- Super Admin dapat mengelola semua cabang; Branch Manager hanya cabangnya sendiri.
- Pengaturan toko dipakai di tampilan, struk, dan laporan.

### 5.2 Master Data & Resep

- Kategori produk dan layanan.
- Produk jadi, menu F&B, dan layanan jasa.
- Bahan baku mentah beserta satuan dan harga beli.
- Resep: daftar bahan dan takaran untuk setiap menu.
- Perhitungan HPP otomatis dari resep.

Aturan:

- Kode item harus unik.
- Produk nonaktif tidak muncul di kasir.
- HPP dihitung dari total takaran dikali harga bahan, lalu dibulatkan sekali ke dua desimal (nilai tengah menjauh dari nol). Harga bahan berasal dari database saat simpan resep. Perubahan harga bahan global memperbarui HPP menu terkait lintas cabang jika F&B+BOM aktif; saat BOM mati, HPP manual dipertahankan.
- Produk jasa tidak memiliki resep dan tidak memotong stok.
- Produk baru memiliki stok nol; edit master tidak mengubah stok maupun memindahkan cabang produk existing. HPP F&B dengan BOM aktif hanya diperbarui melalui resep/perubahan harga bahan, bukan ditimpa dari editor master.
- Tipe produk bersaldo atau sudah dipakai dalam resep, transaksi, mutasi, atau transfer tidak dapat diubah. Bahan bersaldo, beresep, atau memiliki histori mutasi/transfer tidak dapat dihapus; satuannya juga tidak dapat diganti. Koreksi nama/harga tetap diperbolehkan sesuai hak akses.
- Takaran resep harus positif dan maksimal dua desimal; duplikat bahan atau referensi bahan yang sudah tidak tersedia ditolak tanpa menyimpan sebagian perubahan.

### 5.3 Kasir & Transaksi

- Pencarian dan katalog produk.
- Keranjang belanja: tambah, kurangi, dan hapus item.
- Diskon dan pajak.
- Bayar langsung (*Paid*).
- Simpan tagihan (*Hold Bill*), misalnya untuk pesanan meja.
- Pembatalan nota (*Void*).
- Cetak struk.

Aturan:

- Satu nota memakai satu metode bayar: tunai, QRIS, atau transfer.
- Transaksi, rincian item, dan perubahan stok harus berhasil semua atau batal semua.
- Hold Bill tidak memotong stok dua kali saat dilunasi.
- Penjualan jasa tidak memotong stok barang.
- Pelanggan opsional. Transaksi walk-in tidak memilih pelanggan dan tetap bisa dibayar.

### 5.4 Inventaris & Stok

- Barang masuk (*restock*).
- Penyesuaian stok (*stock opname*).
- Transfer stok antar-cabang.
- Riwayat mutasi atau kartu stok.
- Peringatan stok menipis.

Aturan:

- Setiap perubahan stok mencatat jumlah sebelum dan sesudah.
- Sumber mutasi: `sale`, `restock`, `opname`, `transfer_out`, `transfer_in`, `void`, dan `transfer_cancel`. Ledger append-only; koreksi memakai mutasi baru, bukan menghapus riwayat.
- Mutasi karena penjualan, hold, dan void dicatat oleh proses transaksi (T-20). Restock, opname, dan transfer dicatat oleh inventaris (T-22). Keduanya memakai tabel dan kolom `stock_movements` yang sama.
- Stok dipisahkan per cabang. Produk retail memakai saldo `products.stok`; bahan memakai `branch_materials` dengan identitas bahan global. Menu F&B dan jasa tidak menerima saldo produk jadi.
- Aksi inventaris hanya untuk Super Admin atau Branch Manager aktif. Super Admin memilih satu cabang nyata; Branch Manager terkunci pada cabangnya. Validasi service memakai pengguna dan flag tersimpan, bukan hanya menu atau salinan sesi. Jika mode layar basi, aksi terkait ditolak dan pengguna diminta masuk ulang.
- Qty retail bulat; qty bahan maksimal 2 desimal. Stok masuk harus > 0; stok fisik opname >= 0. Nilai tidak dipotong/dibulatkan diam-diam, saldo tidak boleh negatif atau melampaui kapasitas kolom.
- Opname membandingkan stok sistem yang dilihat pengguna dengan saldo terkunci. Bila berubah, minta muat ulang tanpa menimpa perubahan baru. Selisih tidak nol wajib alasan; selisih nol tidak menulis ledger.
- Harga bahan baru opsional; kosong berarti tetap, nilai 0 yang dipilih eksplisit sah. Perubahan harga dan rekalkulasi HPP menu terkait seluruh cabang commit bersama restock. Rekalkulasi hanya saat F&B dan BOM tersimpan aktif; saat BOM mati HPP manual dipertahankan. Snapshot HPP nota tidak diubah.
- Dokumen restock opsional maksimal 50 karakter; keterangan maksimal 255. Peringatan menipis hanya bahan dengan stok <= stok_minimum; tidak ada ambang retail rekaan.

#### 5.4.1 Transfer dan Upgrade Schema T-22

- Tetap memakai database aktif `db_uas_pos`; upgrade T-22 hanya menambah `stock_transfer_details.tujuan_product_id` nullable dengan FK RESTRICT dan sumber `transfer_cancel`. Tidak membawa seluruh DB v2 atau perubahan settlement/shift. Database existing mengikuti migration terpisah; setup/seed bukan migration.
- Transfer retail memakai identitas katalog global (`product_catalog`, SKU unik, satuan pcs); tiap cabang paling banyak satu produk per identitas termasuk produk nonaktif. Pilih barang asal dan cabang penerima; tujuan otomatis dari identitas yang sama, bukan nama/kode lokal atau pilihan pasangan bebas. Tanpa identitas/padanan aktif, kirim ditolak tanpa auto-clone. Harga/HPP tujuan tidak ditimpa; bahan tetap memakai identitas raw_materials global.
- Kirim membuat `pending`, mengurangi asal sekali dan menulis `transfer_out`. Terima hanya dalam konteks cabang tujuan, menambah tujuan dan menulis `transfer_in`, status menjadi `completed`. Batal hanya dalam konteks asal untuk `pending`, mengembalikan jumlah mutasi kirim asli melalui `transfer_cancel`, status menjadi `cancelled`.
- Detail retail baru menyimpan produk tujuan dan snapshot katalog. Terima mencocokkan sumber/tujuan dengan snapshot; nonaktif setelah kirim tidak menghalangi pending sah. Pembatalan memakai ledger asal dan tidak bergantung validitas tujuan. Identitas produk/katalog terpakai tidak boleh diganti melalui edit master biasa; harga/nama produk lokal tetap dapat diedit sesuai hak.
- `completed`/`cancelled` terminal. Kunci header/saldo dan status bersyarat pada satu transaksi mencegah terima/batal ganda, termasuk dua pemanggil bersamaan. Produk yang dinonaktifkan sesudah kirim tetap boleh diterima/dipulihkan bila identitas/tipe/cabang tidak berubah.
- Cabang header adalah cabang operasional; asal kirim read-only mengikutinya. Daftar menampilkan transfer masuk/keluar beserta rincian asal/tujuan/qty sebelum aksi. Metadata produk tujuan untuk Branch Manager bukan hak melihat saldo/riwayat cabang lain.
- Nomor baru `TRF-<asal minimal 2 digit>-<yyyyMMdd>-<urut minimal 4 digit>`, urut per asal/hari di dalam transaksi. Nomor existing dipertahankan.
- Upgrade002 terpisah dari001: CSV `product_id,sku,nama_barang` memetakan barang secara eksplisit, tanpa menebak nama. Pending retail harus terpetakan seidentitas dan ledger sehat sebelum DDL; pending buruk dibatalkan lewat build recovery lama terlebih dahulu. Histori final snapshotNULL tetap berpenanda belum terverifikasi. Backup teruji restore dan downtime seluruh writer wajib sebelum Apply; DDL parsial dilaporkan dan tidak diperbaiki otomatis.
- Riwayat read-only mencakup item nonaktif dan pembatalan transfer. Periode memakai waktu mutasi dengan tanggal akhir inklusif; saldo hanya bermakna per item/satuan, bukan total lintas item. Kegagalan refresh setelah commit dilaporkan sebagai tersimpan dengan peringatan, bukan alasan mengirim ulang aksi.

### 5.5 Operasional Kasir & Layanan

- Buka dan tutup shift.
- Rekap uang tunai dan non-tunai.
- Data pelanggan/member. Field, batas input, dan posisi pelanggan di kasir ada di `07-ALUR-PENGGUNA.md` §3.
- Antrean dan status pekerjaan jasa.

Aturan:

- Satu kasir hanya memiliki satu shift aktif.
- Tutup shift membandingkan uang sistem dengan uang fisik.
- Member bersifat opsional; transaksi tetap bisa dilakukan tanpa member.
- `transactions.customer_id` boleh kosong. Untuk nama tamu atau meja tanpa member, gunakan `label_meja_pelanggan`.
- Pelanggan nonaktif tidak muncul di pilihan kasir. Pelanggan yang dihapus tidak merusak nota lama karena relasi memakai `ON DELETE SET NULL`.
- Satu transaksi servis memiliki satu catatan pekerjaan.

### 5.6 Laporan & Analitik

- Laporan penjualan.
- Laporan laba kotor.
- Laporan mutasi stok.
- Rekap shift kasir.
- Dashboard produk terlaris.

Aturan:

- Laporan manajemen berupa PDF ukuran A4.
- Struk kasir dicetak ke printer thermal 58 mm atau 80 mm.
- Filter tanpa data menampilkan pesan, bukan PDF kosong.
- Hak akses laporan mengikuti peran pengguna.

---

## 6. Aturan Bisnis Utama

- **Uang memakai perhitungan desimal.** Pembulatan hanya dilakukan saat ditampilkan.
- **Transaksi bersifat all-or-nothing.** Jika satu bagian gagal, seluruh transaksi dibatalkan.
- **Stok memiliki jejak audit.** Setiap perubahan stok dapat ditelusuri.
- **Data dipisahkan per cabang.** Pengguna hanya melihat data cabang yang menjadi haknya.
- **Satu nota satu metode bayar.** Pembayaran terbelah belum didukung.
- **Jasa tidak memotong stok barang.**
- **Setiap anggota menguji fiturnya sendiri.** Owner fitur transaksi dan stok juga menguji kasus gagal dan rollback.

---

## 7. Laporan & Struk

### 7.1 Laporan PDF

| Laporan | Isi utama | Akses |
| :--- | :--- | :--- |
| Penjualan | Nomor nota, tanggal, cabang, kasir, pelanggan, metode bayar, status, subtotal, diskon, pajak, total | Super Admin, Branch Manager |
| Laba kotor | Produk, kategori, jumlah terjual, omzet, HPP, laba kotor, margin | Super Admin, Branch Manager |
| Mutasi stok | Tanggal, nomor dokumen, item, masuk, keluar, saldo, sumber, petugas | Super Admin, Branch Manager |
| Rekap shift | Cabang, kasir, jam buka/tutup, modal awal, tunai, non-tunai, uang sistem, uang fisik, selisih, status | Super Admin, Branch Manager, Kasir (shift sendiri) |

Ketentuan umum:

- Format PDF A4.
- File otomatis terbuka setelah dibuat.
- Nama file unik agar tidak menimpa laporan sebelumnya.
- Header memuat identitas toko, judul laporan, periode, dan filter.
- Total pada laporan harus sama dengan data yang ditampilkan.
- Transaksi tanpa pelanggan menampilkan `-` atau "Umum" pada kolom pelanggan.

Tata letak halaman tiap jenis laporan ada di `08-MOCKUP-HALAMAN.md` §11.2. Satu jenis laporan = satu berkas PDF; jumlah halaman mengikuti baris data.

### 7.2 Dashboard Produk Terlaris

Dashboard menampilkan sepuluh produk terlaris berdasarkan jumlah terjual dan omzet. Tampilannya berupa tabel dan grafik batang.

### 7.3 Struk Thermal

- Lebar 58 mm (default) atau 80 mm.
- Berisi identitas toko, nomor nota, waktu, kasir, daftar item, subtotal, diskon, pajak, total, metode bayar, uang bayar, dan kembalian.
- Cetak ulang memakai data nota yang sama; tidak membuat nota baru.

---

## 8. Kriteria Selesai

Aplikasi dianggap siap demonstrasi jika:

- Login, onboarding, dan hak akses berjalan.
- Master data dapat ditambah, diubah, dan dinonaktifkan.
- Transaksi dapat disimpan, ditahan, dan dibatalkan.
- Stok berkurang otomatis dan tercatat di riwayat.
- Shift dapat dibuka dan ditutup dengan selisih yang benar.
- Empat laporan PDF dan dashboard tampil sesuai filter.
- Struk thermal tampil rapi.
- Build menghasilkan 0 error.
- Setiap owner sudah menguji fiturnya sendiri.

---

## 9. Lampiran

### 9.1 Pengaturan Aplikasi

Nilai disimpan di tabel `app_config` dan dibaca oleh `PengaturanService`.

| Pengaturan | Nilai | Efek |
| :--- | :--- | :--- |
| `is_onboarded` | `0` / `1` | Menentukan apakah wizard onboarding wajib tampil |
| `business_name` | teks | Nama toko pada tampilan, struk, dan laporan |
| `business_address` | teks | Alamat toko |
| `business_phone` | teks | Telepon toko |
| `enable_retail` | `0` / `1` | Mengaktifkan fitur retail |
| `enable_fnb` | `0` / `1` | Mengaktifkan fitur F&B |
| `enable_recipe_bom` | `0` / `1` | Mengaktifkan resep dan pemotongan bahan |
| `enable_service` | `0` / `1` | Mengaktifkan layanan dan antrean servis |
| `enable_shift` | `0` / `1` | Mewajibkan buka shift sebelum transaksi |
| `enable_multi_branch` | `0` / `1` | Mengaktifkan transfer stok dan filter cabang |
| `tax_percentage` | angka | Tarif pajak default |

### 9.2 Kontrak Data Laporan

Nama tabel dan kolom data laporan harus konsisten antara pengambilan data, `DataTable`, dan template.

| Laporan | Nama data | Kolom |
| :--- | :--- | :--- |
| Penjualan | `penjualan` | `nomor_nota`, `waktu`, `nama_cabang`, `nama_kasir`, `nama_pelanggan`, `tipe_bayar`, `status`, `subtotal`, `diskon`, `pajak`, `total_akhir` |
| Laba kotor | `laba_kotor` | `nama_produk`, `nama_kategori`, `qty_terjual`, `omzet`, `hpp`, `laba_kotor`, `margin_persen` |
| Mutasi stok | `mutasi_stok` | `waktu`, `nomor_dokumen`, `nama_item`, `tipe_item`, `satuan`, `masuk`, `keluar`, `saldo`, `sumber`, `keterangan`, `nama_user` |
| Rekap shift | `rekap_shift` | `nama_cabang`, `nama_kasir`, `waktu_buka`, `waktu_tutup`, `modal_awal`, `total_tunai`, `total_non_tunai`, `uang_sistem`, `uang_fisik`, `selisih`, `status` |

Parameter total:

- Penjualan: `total_subtotal`, `total_diskon`, `total_pajak`, `total_akhir`, `jumlah_nota`.
- Laba kotor: `total_omzet`, `total_hpp`, `total_laba_kotor`, `margin_total_persen`.
- Mutasi stok: `total_masuk`, `total_keluar`.
- Rekap shift: `total_modal_awal`, `total_uang_sistem`, `total_uang_fisik`, `total_selisih`.

---

## 10. Referensi

- Peta dokumen dan urutan baca: `01-README.md`.
- Pembagian tugas dan status: `02-TASKS.md`.
- Aturan kerja: `03-CONVENTIONS.md`.
- Arsitektur dan koneksi: `04-ARSITEKTUR.md`.
- Shell dan UserControl: `05-UI-SHELL.md`.
- Skema database: `../database/schema_pos.sql`.
- Proposal resmi: `proposal/PROPOSAL_POS.md`.
- Riwayat keputusan: `ctx/uas.md`.
