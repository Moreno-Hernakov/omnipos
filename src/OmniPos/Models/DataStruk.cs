namespace OmniPos.Models
{
    public class DataStruk
    {
        public string NamaToko { get; set; }
        public string AlamatToko { get; set; }
        public string TeleponToko { get; set; }
        public Transaksi Transaksi { get; set; }
        public bool IsCetakUlang { get; set; }

        public DataStruk()
        {
            NamaToko = "OmniPOS";
            AlamatToko = string.Empty;
            TeleponToko = string.Empty;
        }
    }
}
