# Database OmniPOS

Basis data MySQL/MariaDB untuk aplikasi OmniPOS. Pemilik: Moreno (225310693).

## Tidak ada database di dalam repo

Repo hanya menyimpan skrip SQL dan `setup.ps1`. File data server (folder `data`, `ibdata1`, dan sejenisnya) tidak ikut Git; `bin/`, `obj/`, dan folder data MySQL juga di-ignore. Setiap anggota membuat database sendiri dari skrip di bawah, memakai server MySQL/MariaDB yang tersedia di komputernya.

Artinya: clone repo tidak otomatis memberi database. Yang dibagikan adalah **skema + seed**, bukan data server.

## Berkas

| Berkas | Isi |
| :--- | :--- |
| `setup.ps1` | Jalankan sekali setelah clone: import schema + seed. |
| `schema_pos.sql` | DDL 16 tabel + konfigurasi awal + akun `admin`. |
| `seed_demo.sql` | Data contoh retail, F&B, dan jasa untuk demonstrasi. Aman dijalankan ulang. |
| `seed_laporan.sql` | Fixture tambahan untuk pengujian laporan pada DB v1; bukan seed standar atau migration. |

## Seeder Laporan (DB v1)

Jalankan fixture ini **setelah** `schema_pos.sql` dan `seed_demo.sql` berhasil diimpor. Targetnya adalah database aktif v1 `db_uas_pos`; jangan menjalankannya pada `db_uas_pos_v2` atau memakai fixture ini sebagai migration.

Dari root repo `UAS_POS/`, ganti `<mysql.exe>` dengan klien dari server yang sedang dipakai:

```powershell
cmd /c '"<mysql.exe>" -h 127.0.0.1 -P 3306 -u root db_uas_pos < database\seed_laporan.sql'
```

Jika root memakai password, ikuti pola koneksi lokal yang dipakai saat setup (misalnya tambahkan `-p` atau set `MYSQL_PWD` tanpa menyimpan kredensial ke Git). Fixture ini mengisi contoh `paid`, `hold`, dan `void`, tiga metode bayar, beberapa tanggal dan cabang, pelanggan/walk-in, variasi diskon dan snapshot HPP, tiga shift, ranking produk, serta keenam sumber mutasi stok yang tersedia di v1.

Baris `stock_movements` dari fixture diberi keterangan `REPORT-SEED fixture only; does not change master stock` dan hanya untuk menguji query/grid laporan. Baris tersebut **tidak** mengubah `products.stok` atau `branch_materials.stok`, sehingga tidak boleh dianggap sebagai saldo inventaris aktif atau riwayat transaksi nyata. Skrip bersifat additive dan idempotent: prefix `VALEN-RPT-` pada ID nota/dokumen dipertahankan sebagai kunci kompatibilitas rerun, bukan nama tampilan seeder.

Baris yang sudah diimpor lewat skrip lama tetap memakai keterangan lama; rename ini tidak menulis ulang data existing.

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
