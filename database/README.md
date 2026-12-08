# Database OmniPOS

Basis data MySQL/MariaDB untuk aplikasi OmniPOS. Pemilik: Moreno (225310693).

## Tidak ada database di dalam repo

Repo hanya menyimpan skrip SQL dan `setup.ps1`. File data server (folder `data`, `ibdata1`, dan sejenisnya) tidak ikut Git; `bin/`, `obj/`, dan folder data MySQL juga di-ignore. Setiap anggota membuat database sendiri dari skrip di bawah, memakai server MySQL/MariaDB yang tersedia di komputernya.

Artinya: clone repo tidak otomatis memberi database. Yang dibagikan adalah **skema + seed**, bukan data server.

## Berkas

| Berkas | Isi |
| :--- | :--- |
| `setup.ps1` | Jalankan sekali setelah clone: import schema + seed. |
| `schema_pos.sql` | DDL 16 tabel + konfigurasi awal + akun `admin`, termasuk ekstensi transfer T-22 untuk instalasi baru. |
| `seed_demo.sql` | Data contoh retail, F&B, dan jasa untuk demonstrasi. Aman dijalankan ulang. |
| `seed_laporan.sql` | Fixture tambahan untuk pengujian laporan pada DB v1; bukan seed standar atau migration. |
| `migrations/001_t22_transfer.ps1` | Preview/apply upgrade database existing ke struktur transfer T-22; tidak menjalankan seed. |

## Seeder Laporan (DB v1)

Jalankan fixture ini **setelah** `schema_pos.sql` dan `seed_demo.sql` berhasil diimpor. Targetnya adalah database aktif v1 `db_uas_pos`; jangan menjalankannya pada `db_uas_pos_v2` atau memakai fixture ini sebagai migration.

Dari root repo `UAS_POS/`, ganti `<mysql.exe>` dengan klien dari server yang sedang dipakai:

```powershell
cmd /c '"<mysql.exe>" -h 127.0.0.1 -P 3306 -u root db_uas_pos < database\seed_laporan.sql'
```

Jika root memakai password, ikuti pola koneksi lokal yang dipakai saat setup (misalnya tambahkan `-p` atau set `MYSQL_PWD` tanpa menyimpan kredensial ke Git). Fixture ini mengisi contoh `paid`, `hold`, dan `void`, tiga metode bayar, beberapa tanggal dan cabang, pelanggan/walk-in, variasi diskon dan snapshot HPP, tiga shift, ranking produk, serta keenam sumber mutasi stok yang tersedia di v1.

Baris `stock_movements` dari fixture diberi keterangan `REPORT-SEED fixture only; does not change master stock` dan hanya untuk menguji query/grid laporan. Baris tersebut **tidak** mengubah `products.stok` atau `branch_materials.stok`, sehingga tidak boleh dianggap sebagai saldo inventaris aktif atau riwayat transaksi nyata. Skrip bersifat additive dan idempotent: prefix `VALEN-RPT-` pada ID nota/dokumen dipertahankan sebagai kunci kompatibilitas rerun, bukan nama tampilan seeder.

Baris yang sudah diimpor lewat skrip lama tetap memakai keterangan lama; rename ini tidak menulis ulang data existing.

## Upgrade database existing ke T-22

Instalasi baru dari `schema_pos.sql` sudah memiliki `stock_transfer_details.tujuan_product_id INT NULL`, FK `fk_std_tujuan_product` ke `products.id` dengan `ON DELETE RESTRICT`, dan sumber ledger `transfer_cancel` pada posisi terakhir ENUM. Tidak ada CHECK yang mewajibkan target histori lama. Database tetap **`db_uas_pos`**, bukan DB v2; tidak ada perubahan settlement, shift, saldo awal, atau FK lainnya.

Untuk database existing v1, **jangan mengimpor setup/seed ulang sebagai migration**. `CREATE TABLE IF NOT EXISTS` tidak menambahkan kolom ke tabel existing. Gunakan skrip migration berikut dari root `UAS_POS/` setelah build aplikasi:

```powershell
# Preview saja: tidak menulis DDL, mapping, seed, atau data lainnya
powershell -ExecutionPolicy Bypass -File database\migrations\001_t22_transfer.ps1
```

Config default adalah `src\OmniPos\bin\Debug\OmniPos.exe.config`, bukan `App.config` source. Skrip membaca `OmniPosDb` lewat XML dan MySql.Data output build, tidak mencetak password, dan menolak nama database selain `db_uas_pos`. Assembly dicari di direktori config; jika config salinan tidak membawa DLL, skrip memakai DLL dari output Debug aplikasi. Untuk endpoint uji/salinan, gunakan `-ConfigPath "D:\uji\OmniPos.exe.config"` yang menunjuk server salinan; jangan mengganti config produksi untuk pengujian.

Preview menampilkan host/port/database, jumlah detail produk pending, mapping yang masih diperlukan, dan DDL yang direncanakan. Exit code **0** berarti preflight/operasi berhasil; **1** berarti ditolak atau gagal, dengan tahap serta alasan. Preview juga exit 1 bila ada pending product yang belum bisa dipetakan. Tanpa `-Apply`, tidak ada write meskipun CSV diberikan.

### Backup, downtime, dan mapping legacy

1. Tutup aplikasi **seluruh anggota/komputer** yang memakai database target. Downtime adalah prasyarat operator; transaksi DML bukan perlindungan untuk DDL.
2. Buat backup penuh memakai tool server operator (misalnya `mysqldump`/`mariadb-dump` atau ekspor phpMyAdmin). **Uji restore ke server salinan**, bukan menimpa database kerja. Simpan backup di luar folder data server.
3. Jika ada produk pada transfer pending lama yang targetnya belum tercatat, siapkan CSV UTF-8. Contoh berikut hanya untuk detail yang benar-benar telah dikonfirmasi operator:

```csv
detail_id,tujuan_product_id
1,10
```

Header boleh dihilangkan. Setiap ID harus integer > 0. Detail ganda, CSV untuk detail bahan/completed/cancelled/tidak ada, target tidak ada/salah cabang/bukan retail/nonaktif, dan pending product yang tidak terpetakan ditolak **sebelum DDL**. Target baru harus produk retail aktif di cabang tujuan header. Tidak ada pencocokan nama/kode atau auto-clone. Pending bahan memakai identitas bahan global dan tidak membutuhkan CSV. Histori completed/cancelled lama dibiarkan NULL bila targetnya tidak pernah tercatat.

Preflight memeriksa 16 tabel InnoDB, nama/urutan/tipe/nullability kolom serta FK terhadap schema yang dikirim. ENUM sumber wajib persis enam sumber v1 atau tujuh dengan `transfer_cancel` terakhir. Kolom/FK parsial yang tidak sesuai, CHECK tambahan, dan ENUM asing ditolak; skrip tidak menimpanya. Target yang sudah dipetakan tidak perlu dicantumkan kembali. CSV target sama boleh diulang; target berbeda dari existing ditolak, bukan ditimpa. Produk yang dinonaktifkan setelah pemetaan tidak memaksa mapping lama diubah.

### Apply dan pemulihan

```powershell
# Hanya setelah backup diuji restore dan semua aplikasi ditutup
powershell -ExecutionPolicy Bypass -File database\migrations\001_t22_transfer.ps1 `
  -Apply -BackupPath "D:\backup\omnipos-before-t22.sql" `
  -MappingCsv "D:\backup\pending-transfer-map.csv"
```

Hilangkan `-MappingCsv` bila tidak ada pending product yang belum dipetakan. `-Apply` selalu memerlukan `-BackupPath` berupa file existing nonkosong, termasuk saat rerun. Pemeriksaan file **hanya membuktikan keberadaan/ukuran**, bukan keabsahan isi backup atau keberhasilan restore.

Urutan apply: preflight seluruh struktur/mapping → snapshot data → DDL yang belum ada → revalidasi header/detail → update mapping berparameter dalam transaksi DML → verifikasi struktur/mapping, jumlah baris 16 tabel, dan fingerprint SHA-256 isi data lama. Fingerprint membedakan teks kosong, spasi akhir, separator, dan NULL; kolom tujuan saja dikecualikan dari fingerprint lalu diperiksa terpisah. Saldo produk/bahan, header/detail nota, dan seluruh ledger termasuk dalam pemeriksaan. Fingerprint bukan pengganti backup serta uji restore.

**DDL MySQL melakukan implicit commit.** Jika gagal sesudah suatu DDL, struktur yang telah berhasil dapat tetap ada walaupun DML mapping di-rollback. Skrip berhenti dengan tahap kegagalan; tidak drop kolom, seed ulang, retry otomatis, atau menjanjikan rollback DDL. Jangan membuka aplikasi sampai struktur/data dipastikan lengkap. Periksa kondisi pada salinan backup, lalu pulihkan backup dengan tool operator bila perlu; jangan memperbaiki struktur parsial secara coba-coba pada database kerja. Rerun struktur T-22 yang lengkap dengan seluruh pending product sudah dipetakan adalah no-op dan tidak memerlukan CSV.

## Cara Tercepat (setelah clone)

1. Nyalakan MySQL: XAMPP Control Panel → **Start** MySQL, atau Laragon → **Start All**.
2. Dari root repo `UAS_POS/`:

```powershell
powershell -ExecutionPolicy Bypass -File database\setup.ps1
```

Kalau root memakai password atau port bukan 3306:

```powershell
powershell -ExecutionPolicy Bypass -File database\setup.ps1 -Password root -Port 3307
```

Skrip mencari `mysql.exe` di XAMPP, lalu Laragon, lalu MariaDB portable. Kalau tidak ketemu, arahkan manual dengan `-Server "C:\path\mysql.exe"`. Setelah selesai, buka `src\OmniPos.sln`, build, lalu login `admin` / `admin123`.

Koneksi aplikasi memakai user `root` tanpa password (default XAMPP/Laragon), sama seperti pola W11. Tidak ada user MySQL tambahan yang dibuat. Kalau root di komputermu berpassword, ubah `Pwd` di `src/OmniPos/App.config` **secara lokal** dan jangan di-commit.

## Pilihan server lokal

| Lingkungan | Klien | Port default | Root default |
| :--- | :--- | :--- | :--- |
| XAMPP | `C:\xampp\mysql\bin\mysql.exe` | 3306 | password kosong |
| Laragon | `C:\laragon\bin\mysql\mysql-<versi>-winx64\bin\mysql.exe` | 3306 | password kosong |
| MariaDB portable (acuan pengembangan) | `C:\Users\Reno\AppData\Local\omnipos-db\mariadb-11.4.5-winx64\bin\mysql.exe` | 3306 | `root` |

Semua pilihan memakai MySQL/MariaDB, jadi skrip yang sama dipakai di mana saja.

### Manual (tanpa skrip)

Kalau tidak mau memakai `setup.ps1`, import dua berkas ini berurutan. Ganti `<mysql.exe>` dengan path dari tabel di atas.

```powershell
cmd /c '"<mysql.exe>" -u root < database\schema_pos.sql'
cmd /c '"<mysql.exe>" -u root < database\seed_demo.sql'
```

`cmd /c` dipakai karena PowerShell tidak mendukung operator `<`. Kalau root memakai password, tambahkan `-p` setelah `-u root`.

Untuk MariaDB portable, nyalakan server lebih dulu (biarkan jendela terbuka):

```powershell
& "C:\Users\Reno\AppData\Local\omnipos-db\mariadb-11.4.5-winx64\bin\mariadbd.exe" `
  --basedir="C:\Users\Reno\AppData\Local\omnipos-db\mariadb-11.4.5-winx64" `
  --datadir="C:\Users\Reno\AppData\Local\omnipos-db\data" `
  --port=3306 --bind-address=127.0.0.1 --console
```

### phpMyAdmin

Bisa dipakai di XAMPP maupun Laragon:

1. Buka `http://localhost/phpmyadmin`.
2. Tab **Import**, pilih `database/schema_pos.sql`, klik **Go**.
3. Ulangi untuk `database/seed_demo.sql`.

Urutan wajib: schema dulu, seed setelahnya.

## Idempotensi

Skrip seed memakai ID tetap dan `ON DUPLICATE KEY UPDATE`, jadi menjalankannya ulang tidak menggandakan data master. Baris saldo awal `stock_movements` dengan nomor dokumen `SEED-AWAL` dihapus lalu ditulis ulang. `schema_pos.sql` memakai `CREATE DATABASE IF NOT EXISTS` dan `CREATE TABLE IF NOT EXISTS`.

## Menyamakan koneksi aplikasi

Aplikasi membaca connection string dari `src/OmniPos/App.config`:

```text
Server=127.0.0.1;Port=3306;Database=db_uas_pos;Uid=root;Pwd=;CharSet=utf8mb4;SslMode=Disabled;AllowPublicKeyRetrieval=True;
```

Pola ini sama dengan W11: satu tempat pengaturan, user `root`, password kosong, sesuai default XAMPP/Laragon. Tidak ada user MySQL khusus yang perlu dibuat, jadi hasil `setup.ps1` langsung bisa dipakai aplikasi.

`SslMode` ditulis `Disabled`, bukan `None`. Nilai `None` dihapus dari Connector/NET 9.5.0 ([bugs.mysql.com/119211](https://bugs.mysql.com/bug.php?id=119211)), sehingga muncul `Requested value 'None' was not found` kalau paket ter-resolve ke versi lebih baru. `Disabled` setara dan valid di 8.x maupun 9.x.

Kalau root di komputermu berpassword atau portnya bukan 3306, ubah `App.config` **secara lokal** dan jangan commit kredensial pribadi. Setelah mengubahnya, build ulang; `bin\Debug\OmniPos.exe.config` tidak berubah sendiri.

Catatan:

- Jika MySQL portable dan Laragon/XAMPP sama-sama memakai port 3306, jalankan salah satu saja.

## Kompatibilitas MySQL 8 dan MariaDB

- Skema hanya memakai DDL standar: `InnoDB`, `utf8mb4`, `ENUM`, foreign key, `ON DUPLICATE KEY UPDATE`. Tidak ada stored procedure, trigger, atau `DELIMITER`.
- Acuan pengembangan: MariaDB 11.4.5. Laragon memakai MySQL 8.0.30; sintaks yang dipakai kompatibel.
- MySQL 8 memakai `caching_sha2_password` sebagai default. `MySql.Data` 8.4 mendukungnya, dan connection string sudah memuat `AllowPublicKeyRetrieval=True` serta `SslMode=Disabled`.
- Peringatan `TINYINT(1)` display width di MySQL 8 tidak memengaruhi data.

## Akun demo

| Username | Password | Peran | Cabang | Catatan |
| :--- | :--- | :--- | :--- | :--- |
| `admin` | `admin123` | super_admin | Pusat (HQ) | Dibuat oleh `schema_pos.sql`. |
| `manager1` | `manager123` | branch_manager | Pusat (HQ) | Untuk uji menu manajer. |
| `kasir1` | `kasir123` | cashier | Pusat (HQ) | Untuk uji transaksi. |
| `kasir2` | `kasir123` | cashier | Cabang Darmo | Untuk uji filter cabang. |
| `nonaktif` | `kasir123` | cashier | Pusat (HQ) | `is_active = 0`, login harus ditolak. |

Password disimpan sebagai hash SHA-256 di kolom `users.password_hash`.

## Upgrade identitas transfer (002)

Instalasi baru memakai schema17tabel dan seed katalog eksplisit. Database existing jangan di-setup/seed ulang: setelah migration001 lengkap, gunakan `migrations/002_product_catalog.ps1` default preview, parameter `-ConfigPath`, `-MappingCsv`.

CSV wajib header `product_id,sku,nama_barang`; SKU yang sama menyatakan barang fisik sama (merek/varian/ukuran/satuan pcs), bukan pencocokan nama otomatis. Produk yang belum dipetakan tetap NULL dan tidak dapat dikirim. Daftarkan barang yang sama di cabang lain lewat master; tidak ada auto-clone.

Sebelum `-Apply -BackupPath <backup.sql>`, tutup semua writer dan uji restore backup ke salinan. File nonkosong hanya pemeriksaan keberadaan, bukan bukti restore. Preview menolak pending salah identitas/ledger dan schema parsial. Pending buruk dibatalkan lewat build recovery sebelum schema002; jangan mengubah pasangan detail lama. DDL implicit commit tidak dapat di-rollback penuh; hentikan cutover dan pulihkan lewat operator bila parsial. Build baru dan schema baru harus diterapkan bersama; binary lama tidak boleh dipakai sesudah cutover. Migrasi tidak otomatis dijalankan saat aplikasi dibuka.
