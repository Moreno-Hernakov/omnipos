namespace OmniPos.Models
{
    public class BahanBaku
    {
        public int Id { get; set; }
        public string NamaBahan { get; set; }
        public string Satuan { get; set; }
        public decimal HargaBeliSatuan { get; set; }
        public decimal StokMinimum { get; set; }
        public decimal StokCabang { get; set; }
    }
}
