namespace OmniPos.Models
{
    // Seluruh isian wizard onboarding ditahan di memori sampai tombol Selesai ditekan.
    public class DataOnboarding
    {
        public string NamaUsaha { get; set; }
        public string AlamatUsaha { get; set; }
        public string TeleponUsaha { get; set; }

        public bool EnableRetail { get; set; }
        public bool EnableFnb { get; set; }
        public bool EnableService { get; set; }
        public bool EnableRecipeBom { get; set; }
        public bool EnableShift { get; set; }
        public bool EnableMultiBranch { get; set; }
        public decimal TaxPercentage { get; set; }

        public string NamaCabang { get; set; }
        public string AlamatCabang { get; set; }
        public string TeleponCabang { get; set; }

        public string UsernameAdmin { get; set; }
        public string NamaLengkapAdmin { get; set; }
        public string Password { get; set; }
        public string KonfirmasiPassword { get; set; }
        public string PasswordHash { get; set; }
    }
}
