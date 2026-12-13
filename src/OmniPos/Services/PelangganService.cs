using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Net.Mail;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class PelangganService
    {
        private const string PesanDatabase = "Data pelanggan tidak dapat diproses. Periksa koneksi database dan coba lagi.";
        private readonly PelangganRepository pelangganRepository = new PelangganRepository();
        private readonly UserRepository userRepository = new UserRepository();
        private readonly CabangRepository cabangRepository = new CabangRepository();
        private readonly PengaturanRepository pengaturanRepository = new PengaturanRepository();

        public List<Pelanggan> AmbilDaftar(
            User pengguna,
            int branchId,
            bool tampilkanNonaktif,
            string kataKunci,
            out string pesan)
        {
            pesan = string.Empty;
            List<Pelanggan> hasil = new List<Pelanggan>();
            if (pengguna == null || pengguna.Id <= 0)
            {
                pesan = PesanAkses.SesiTidakValid;
                return hasil;
            }

            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    User aktual = userRepository.CariBerdasarkanId(koneksi, null, pengguna.Id);
                    int cabangEfektif = SelesaikanCabang(aktual, branchId);
                    if (!pelangganRepository.CabangAda(koneksi, null, cabangEfektif))
                    {
                        pesan = "Cabang yang dipilih tidak ditemukan.";
                        return hasil;
                    }
                    return pelangganRepository.AmbilDaftar(koneksi, null, cabangEfektif, tampilkanNonaktif, kataKunci);
                }
            }
            catch (InvalidOperationException ex)
            {
                pesan = ex.Message;
            }
            catch (MySqlException ex)
            {
                pesan = Catat("AmbilDaftar", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesan = Catat("AmbilDaftar", ex);
            }
            catch (ArgumentException ex)
            {
                pesan = Catat("AmbilDaftar", ex);
            }

            return hasil;
        }

        public List<Cabang> AmbilDaftarCabang(User pengguna, out string pesan)
        {
            pesan = string.Empty;
            List<Cabang> hasil = new List<Cabang>();
            if (pengguna == null || pengguna.Id <= 0)
            {
                pesan = PesanAkses.SesiTidakValid;
                return hasil;
            }

            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    User aktual = userRepository.CariBerdasarkanId(koneksi, null, pengguna.Id);
                    ValidasiRoleAktif(aktual);
                    int? cabang = aktual.Role == "super_admin" ? (int?)null : CabangPengguna(aktual);
                    hasil = pelangganRepository.AmbilDaftarCabang(koneksi, null, cabang);
                    if (hasil.Count == 0)
                    {
                        pesan = "Tidak ada cabang yang dapat diakses oleh akun ini.";
                    }
                    return hasil;
                }
            }
            catch (InvalidOperationException ex)
            {
                pesan = ex.Message;
            }
            catch (MySqlException ex)
            {
                pesan = Catat("AmbilDaftarCabang", ex);
            }
            catch (ConfigurationErrorsException ex)
            {
                pesan = Catat("AmbilDaftarCabang", ex);
            }
            catch (ArgumentException ex)
            {
                pesan = Catat("AmbilDaftarCabang", ex);
            }

            return hasil;
        }

        public HasilOperasi Simpan(User pengguna, Pelanggan calon)
        {
            string pesan = ValidasiInput(calon);
            if (!string.IsNullOrEmpty(pesan)) return HasilOperasi.Gagal(pesan);
            if (pengguna == null || pengguna.Id <= 0) return HasilOperasi.Gagal(PesanAkses.SesiTidakValid);

            Pelanggan aman = SalinDanNormalisasi(calon);
            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            pengaturanRepository.KunciKonfigurasi(koneksi, transaksi);
                            User awal = userRepository.CariBerdasarkanId(koneksi, transaksi, pengguna.Id);
                            ValidasiRoleAktif(awal);
                            Pelanggan sebelumLock = aman.Id > 0
                                ? pelangganRepository.Ambil(koneksi, transaksi, aman.Id)
                                : null;
                            if (aman.Id > 0 && sebelumLock == null)
                                throw new InvalidOperationException("Pelanggan yang dipilih tidak ditemukan.");

                            int branchId = TentukanCabangTulis(awal, aman, sebelumLock);
                            cabangRepository.Kunci(koneksi, transaksi, branchId);
                            User aktual = userRepository.CariBerdasarkanIdUntukKunci(koneksi, transaksi, pengguna.Id);
                            ValidasiActorSama(awal, aktual);
                            aman.BranchId = branchId;

                            if (sebelumLock != null)
                            {
                                Pelanggan lama = pelangganRepository.AmbilUntukKunci(koneksi, transaksi, aman.Id);
                                if (lama == null || lama.BranchId != sebelumLock.BranchId)
                                    throw new InvalidOperationException("Pelanggan berubah atau tidak lagi tersedia. Muat ulang daftar.");
                                if (lama.BranchId != branchId)
                                    throw new InvalidOperationException("Cabang pelanggan tidak dapat dipindahkan.");
                                if (aktual.Role == "cashier" && aman.Poin != lama.Poin)
                                    throw new InvalidOperationException("Kasir tidak dapat mengubah poin pelanggan.");
                                if (aktual.Role == "cashier") aman.Poin = lama.Poin;

                                if (!pelangganRepository.Ubah(koneksi, transaksi, aman))
                                    throw new InvalidOperationException("Pelanggan berubah atau tidak lagi tersedia. Muat ulang daftar.");
                                transaksi.Commit();
                                SalinAktor(aktual, pengguna);
                                return HasilOperasi.Sukses("Data pelanggan berhasil diperbarui.", aman.Id);
                            }

                            if (aktual.Role == "cashier" && aman.Poin != 0)
                                throw new InvalidOperationException("Kasir hanya dapat menambahkan pelanggan dengan 0 poin.");
                            aman.Id = pelangganRepository.Tambah(koneksi, transaksi, aman);
                            transaksi.Commit();
                            SalinAktor(aktual, pengguna);
                            return HasilOperasi.Sukses("Pelanggan berhasil ditambahkan.", aman.Id);
                        }
                        catch
                        {
                            CobaRollback(transaksi);
                            throw;
                        }
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                return HasilOperasi.Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return HasilOperasi.Gagal(Catat("Simpan", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return HasilOperasi.Gagal(Catat("Simpan", ex));
            }
            catch (ArgumentException ex)
            {
                return HasilOperasi.Gagal(Catat("Simpan", ex));
            }
        }

        public HasilOperasi Nonaktifkan(User pengguna, int pelangganId)
        {
            return UbahStatusAtauHapus(pengguna, pelangganId, false);
        }

        public HasilOperasi Hapus(User pengguna, int pelangganId)
        {
            return UbahStatusAtauHapus(pengguna, pelangganId, true);
        }

        private HasilOperasi UbahStatusAtauHapus(User pengguna, int pelangganId, bool hapus)
        {
            if (pelangganId <= 0) return HasilOperasi.Gagal("Pilih pelanggan yang ingin diproses.");
            if (pengguna == null || pengguna.Id <= 0) return HasilOperasi.Gagal(PesanAkses.SesiTidakValid);

            try
            {
                using (MySqlConnection koneksi = KoneksiDB.GetConnection())
                {
                    koneksi.Open();
                    using (MySqlTransaction transaksi = koneksi.BeginTransaction(System.Data.IsolationLevel.ReadCommitted))
                    {
                        try
                        {
                            pengaturanRepository.KunciKonfigurasi(koneksi, transaksi);
                            User awal = userRepository.CariBerdasarkanId(koneksi, transaksi, pengguna.Id);
                            ValidasiRoleAktif(awal);
                            Pelanggan sebelumLock = pelangganRepository.Ambil(koneksi, transaksi, pelangganId);
                            if (sebelumLock == null)
                                throw new InvalidOperationException("Pelanggan yang dipilih tidak ditemukan.");
                            int branchId = TentukanCabangTulis(awal, null, sebelumLock);
                            cabangRepository.Kunci(koneksi, transaksi, branchId);
                            User aktual = userRepository.CariBerdasarkanIdUntukKunci(koneksi, transaksi, pengguna.Id);
                            ValidasiActorSama(awal, aktual);
                            Pelanggan target = pelangganRepository.AmbilUntukKunci(koneksi, transaksi, pelangganId);
                            if (target == null || target.BranchId != sebelumLock.BranchId || target.BranchId != branchId)
                                throw new InvalidOperationException("Pelanggan yang dipilih tidak ditemukan di cabang Anda.");

                            bool berhasil = hapus
                                ? pelangganRepository.Hapus(koneksi, transaksi, pelangganId)
                                : pelangganRepository.Nonaktifkan(koneksi, transaksi, pelangganId);
                            if (!berhasil)
                                throw new InvalidOperationException("Pelanggan berubah atau tidak lagi tersedia. Muat ulang daftar.");

                            transaksi.Commit();
                            SalinAktor(aktual, pengguna);
                            return HasilOperasi.Sukses(hapus
                                ? "Pelanggan berhasil dihapus."
                                : "Pelanggan berhasil dinonaktifkan.", pelangganId);
                        }
                        catch
                        {
                            CobaRollback(transaksi);
                            throw;
                        }
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                return HasilOperasi.Gagal(ex.Message);
            }
            catch (MySqlException ex)
            {
                return HasilOperasi.Gagal(Catat(hapus ? "Hapus" : "Nonaktifkan", ex));
            }
            catch (ConfigurationErrorsException ex)
            {
                return HasilOperasi.Gagal(Catat(hapus ? "Hapus" : "Nonaktifkan", ex));
            }
            catch (ArgumentException ex)
            {
                return HasilOperasi.Gagal(Catat(hapus ? "Hapus" : "Nonaktifkan", ex));
            }
        }

        private int SelesaikanCabang(User aktual, int branchDiminta)
        {
            ValidasiRoleAktif(aktual);
            if (aktual.Role == "super_admin")
            {
                if (branchDiminta > 0) return branchDiminta;
                return CabangPengguna(aktual);
            }
            return CabangPengguna(aktual);
        }

        private int TentukanCabangTulis(User aktual, Pelanggan calon, Pelanggan lama)
        {
            ValidasiRoleAktif(aktual);
            if (lama != null)
            {
                if (aktual.Role != "super_admin" && lama.BranchId != CabangPengguna(aktual))
                    throw new InvalidOperationException("Anda hanya dapat mengelola pelanggan di cabang sendiri.");
                if (calon != null && calon.BranchId > 0 && calon.BranchId != lama.BranchId)
                    throw new InvalidOperationException("Cabang pelanggan tidak dapat dipindahkan.");
                return lama.BranchId;
            }

            if (calon == null) throw new InvalidOperationException("Data pelanggan tidak tersedia.");
            if (aktual.Role == "super_admin")
            {
                if (calon.BranchId <= 0) throw new InvalidOperationException("Pilih cabang pelanggan.");
                return calon.BranchId;
            }
            return CabangPengguna(aktual);
        }

        private void ValidasiRoleAktif(User aktual)
        {
            if (aktual == null || !aktual.IsActive)
                throw new InvalidOperationException(PesanAkses.SesiTidakValid);
            if (aktual.Role != "super_admin" && aktual.Role != "branch_manager" && aktual.Role != "cashier")
                throw new InvalidOperationException("Pengguna tidak memiliki hak akses pelanggan.");
        }

        private int CabangPengguna(User aktual)
        {
            if (!aktual.BranchId.HasValue || aktual.BranchId.Value <= 0)
                throw new InvalidOperationException("Akun pengguna belum terhubung ke cabang mana pun.");
            return aktual.BranchId.Value;
        }

        private void ValidasiActorSama(User awal, User aktual)
        {
            ValidasiRoleAktif(aktual);
            if (awal.Role != aktual.Role || awal.BranchId != aktual.BranchId || awal.IsActive != aktual.IsActive)
                throw new InvalidOperationException(PesanAkses.SesiTidakValid);
        }

        private string ValidasiInput(Pelanggan calon)
        {
            if (calon == null) return "Data pelanggan tidak tersedia.";
            string nama = (calon.Nama ?? "").Trim();
            string telepon = (calon.NoTelp ?? "").Trim();
            string email = (calon.Email ?? "").Trim();
            if (nama.Length == 0) return "Nama pelanggan wajib diisi.";
            if (nama.Length > 100) return "Nama pelanggan maksimal 100 karakter.";
            if (telepon.Length > 20) return "Telepon maksimal 20 karakter.";
            if (email.Length > 100) return "Email maksimal 100 karakter.";
            if (calon.Poin < 0) return "Poin tidak boleh kurang dari 0.";
            if (email.Length > 0)
            {
                try
                {
                    MailAddress alamat = new MailAddress(email);
                    if (!string.Equals(alamat.Address, email, StringComparison.OrdinalIgnoreCase))
                        return "Format email tidak valid.";
                }
                catch (FormatException)
                {
                    return "Format email tidak valid.";
                }
            }
            return string.Empty;
        }

        private Pelanggan SalinDanNormalisasi(Pelanggan sumber)
        {
            return new Pelanggan
            {
                Id = sumber.Id,
                BranchId = sumber.BranchId,
                Nama = sumber.Nama.Trim(),
                NoTelp = string.IsNullOrWhiteSpace(sumber.NoTelp) ? null : sumber.NoTelp.Trim(),
                Email = string.IsNullOrWhiteSpace(sumber.Email) ? null : sumber.Email.Trim(),
                Poin = sumber.Poin,
                IsActive = sumber.IsActive
            };
        }

        private void SalinAktor(User aktual, User tujuan)
        {
            tujuan.Username = aktual.Username;
            tujuan.NamaLengkap = aktual.NamaLengkap;
            tujuan.BranchId = aktual.BranchId;
            tujuan.Role = aktual.Role;
            tujuan.IsActive = aktual.IsActive;
        }

        private void CobaRollback(MySqlTransaction transaksi)
        {
            try { transaksi.Rollback(); }
            catch { }
        }

        private string Catat(string operasi, Exception ex)
        {
            Debug.WriteLine("PelangganService." + operasi + " gagal: " + ex.Message);
            return PesanDatabase;
        }
    }
}
