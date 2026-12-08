namespace OmniPos.Models
{
    // Pilihan cabang untuk filter laporan.
    public class Cabang
    {
        public int Id { get; set; }
        public string NamaCabang { get; set; }
        public string Alamat { get; set; }
        public string NoTelp { get; set; }
        public bool IsPusat { get; set; }
    }
}
