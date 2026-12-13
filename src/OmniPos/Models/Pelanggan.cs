namespace OmniPos.Models
{
    public class Pelanggan
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public string Nama { get; set; }
        public string NoTelp { get; set; }
        public string Email { get; set; }
        public int Poin { get; set; }
        public bool IsActive { get; set; }
        public string NamaCabang { get; set; }
    }
}
