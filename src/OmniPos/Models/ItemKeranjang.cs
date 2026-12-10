namespace OmniPos.Models
{
    public class ItemKeranjang
    {
        public int ProductId { get; set; }
        public string KodeItem { get; set; }
        public string NamaProduk { get; set; }
        public string Tipe { get; set; }
        public decimal Qty { get; set; }
        public decimal HargaSatuan { get; set; }
        public decimal Subtotal { get; set; }
    }
}
