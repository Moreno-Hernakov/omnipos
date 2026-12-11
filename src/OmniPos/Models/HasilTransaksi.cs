namespace OmniPos.Models
{
    public class HasilTransaksi
    {
        public bool Berhasil { get; set; }
        public string Pesan { get; set; }
        public Transaksi DataTransaksi { get; set; }
        public string NomorAntreanServis { get; set; }
    }
}
