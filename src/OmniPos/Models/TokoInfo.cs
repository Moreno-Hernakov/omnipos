namespace OmniPos.Models
{
    // Identitas toko untuk header laporan PDF (dibaca dari app_config).
    public class TokoInfo
    {
        public string NamaToko { get; set; }
        public string Alamat { get; set; }
        public string Telepon { get; set; }

        public TokoInfo()
        {
            NamaToko = "";
            Alamat = "";
            Telepon = "";
        }
    }
}
