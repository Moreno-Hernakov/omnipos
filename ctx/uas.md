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
