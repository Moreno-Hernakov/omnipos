namespace OmniPos.Models
{
    // Data halaman Profil Toko. Kunci yang dipakai sama dengan onboarding, kecuali is_onboarded.
    public class PengaturanToko
    {
        public string NamaToko { get; set; }
        public string AlamatToko { get; set; }
        public string TeleponToko { get; set; }
        public bool EnableRetail { get; set; }
        public bool EnableFnb { get; set; }
        public bool EnableService { get; set; }
        public bool EnableRecipeBom { get; set; }
        public bool EnableShift { get; set; }
        public bool EnableMultiBranch { get; set; }
        public decimal TaxPercentage { get; set; }

        public PengaturanToko()
        {
            NamaToko = "";
            AlamatToko = "";
            TeleponToko = "";
            EnableRetail = true;
            EnableFnb = true;
            EnableService = false;
            EnableRecipeBom = true;
            EnableShift = true;
            EnableMultiBranch = true;
            TaxPercentage = 10m;
        }
    }
}
