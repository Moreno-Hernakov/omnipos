namespace OmniPos.Models
{
    public class TransaksiDetail
    {
        public int Id { get; set; }
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public string KodeItem { get; set; }
        public string NamaProduk { get; set; }
        public string Tipe { get; set; }
        public decimal Qty { get; set; }
        public decimal HargaSatuan { get; set; }
        public decimal HppSatuan { get; set; }
        public decimal Subtotal { get; set; }
    }
}
