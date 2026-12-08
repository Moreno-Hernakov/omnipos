namespace OmniPos.Models
{
    public class ProdukKatalog
    {
        public int Id { get; set; }
        public string Sku { get; set; }
        public string NamaBarang { get; set; }
        public string Satuan { get; set; }
        public bool IsActive { get; set; }
        public string Tampilan { get { return Sku + " — " + NamaBarang + (IsActive ? "" : " (nonaktif)"); } }
    }
    public class PermintaanKatalog
    {
        public int? Id { get; set; }
        public string Sku { get; set; }
        public string NamaBarang { get; set; }
        public bool IsActive { get; set; }
    }
    public class HasilKatalog
    {
        public bool Berhasil { get; set; }
        public string Pesan { get; set; }
        public int? KatalogId { get; set; }
    }
    public class TujuanProdukTransfer
    {
        public int ProdukTujuanId { get; set; }
        public int KatalogId { get; set; }
        public string Sku { get; set; }
        public string NamaBarang { get; set; }
        public string NamaProdukTujuan { get; set; }
    }
    public class BarisKirimTransfer
    {
        public string TipeItem { get; set; }
        public int ItemAsalId { get; set; }
        public decimal Qty { get; set; }
    }
}
