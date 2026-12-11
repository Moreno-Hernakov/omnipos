namespace OmniPos.Models
{
    public class Produk
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public int? CategoryId { get; set; }
        public int? KatalogId { get; set; }
        public string NamaKategori { get; set; }
        public string KodeItem { get; set; }
        public string NamaProduk { get; set; }
        public string Tipe { get; set; }
        public decimal HargaJual { get; set; }
        public decimal HppManual { get; set; }
        public decimal Stok { get; set; }
        public bool IsActive { get; set; }
    }
}
