namespace OmniPos.Models
{
    // Satu baris dashboard produk terlaris (T-33). Hanya transaksi paid.
    public class ProdukTerlaris
    {
        public int No { get; set; }
        public string NamaProduk { get; set; }
        public string KodeItem { get; set; }
        public decimal QtyTerjual { get; set; }
        public decimal Omzet { get; set; }
    }
}
