namespace OmniPos.Models
{
    public class PermintaanPelunasanHold
    {
        public int TransactionId { get; set; }
        public int? CustomerId { get; set; }
        public string LabelMejaPelanggan { get; set; }
        public decimal Diskon { get; set; }
        public decimal PersenPajak { get; set; }
        public string TipeBayar { get; set; }
        public decimal UangBayar { get; set; }
    }
}
