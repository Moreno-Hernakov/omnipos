namespace OmniPos.Models
{
    public class ResepItem
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public int RawMaterialId { get; set; }
        public string NamaBahan { get; set; }
        public string Satuan { get; set; }
        public decimal Takaran { get; set; }
        public decimal HargaBeliSatuan { get; set; }
        public decimal Biaya
        {
            get { return Takaran * HargaBeliSatuan; }
        }
    }
}
