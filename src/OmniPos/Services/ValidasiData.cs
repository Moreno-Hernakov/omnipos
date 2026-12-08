using System.Globalization;
using System.Text.RegularExpressions;

namespace OmniPos.Services
{
    // Aturan validasi yang dipakai onboarding dan halaman pengaturan.
    // Dipisah agar teks pesan dan batas input hanya ditulis sekali.
    public static class ValidasiData
    {
        public static string ValidasiNamaToko(string nama)
        {
            string nilai = (nama == null ? "" : nama.Trim());

            if (nilai.Length < 3 || nilai.Length > 100)
            {
                return "Nama usaha harus 3 sampai 100 karakter.";
            }

            return "";
        }

        public static string ValidasiAlamat(string alamat)
        {
            string nilai = (alamat == null ? "" : alamat.Trim());

            if (nilai.Length < 5 || nilai.Length > 255)
            {
                return "Alamat harus 5 sampai 255 karakter.";
            }

            return "";
        }

        public static string ValidasiTelepon(string telepon)
        {
            string nilai = (telepon == null ? "" : telepon.Trim());

            if (nilai.Length < 6 || nilai.Length > 20)
            {
                return "Telepon harus 6 sampai 20 karakter.";
            }

            if (!Regex.IsMatch(nilai, @"^[0-9 +\-()]+$"))
            {
                return "Telepon hanya boleh berisi angka, spasi, +, -, (, dan ).";
            }

            return "";
        }

        public static string ValidasiModelBisnis(bool retail, bool fnb, bool service)
        {
            if (!retail && !fnb && !service)
            {
                return "Pilih minimal satu model bisnis (Retail, F&B, atau Jasa).";
            }

            return "";
        }

        public static string ValidasiPajak(decimal pajak)
        {
            if (pajak < 0m || pajak > 100m)
            {
                return "Pajak default harus di antara 0 dan 100.";
            }

            if (decimal.Round(pajak, 2) != pajak)
            {
                return "Pajak default maksimal 2 angka desimal.";
            }

            return "";
        }

        public static string ValidasiNamaCabang(string nama)
        {
            string nilai = (nama == null ? "" : nama.Trim());

            if (nilai.Length < 3 || nilai.Length > 100)
            {
                return "Nama cabang harus 3 sampai 100 karakter.";
            }

            return "";
        }

        public static string ValidasiUsername(string username)
        {
            string nilai = (username == null ? "" : username.Trim());

            if (nilai.Length < 4 || nilai.Length > 50)
            {
                return "Username harus 4 sampai 50 karakter.";
            }

            if (!Regex.IsMatch(nilai, @"^[a-z0-9._-]+$"))
            {
                return "Username hanya boleh huruf kecil, angka, titik, garis bawah, dan strip.";
            }

            return "";
        }

        public static string ValidasiNamaLengkap(string nama)
        {
            string nilai = (nama == null ? "" : nama.Trim());

            if (nilai.Length < 3 || nilai.Length > 100)
            {
                return "Nama lengkap harus 3 sampai 100 karakter.";
            }

            return "";
        }

        public static string ValidasiPassword(string password, string konfirmasi, bool wajibDiisi)
        {
            if (string.IsNullOrEmpty(password))
            {
                return wajibDiisi ? "Password wajib diisi." : "";
            }

            if (password.Length < 6)
            {
                return "Password minimal 6 karakter.";
            }

            if (password != konfirmasi)
            {
                return "Konfirmasi password tidak sama.";
            }

            return "";
        }

        public static string FormatAngka(decimal nilai)
        {
            return nilai.ToString("0.##", CultureInfo.InvariantCulture);
        }
    }
}
