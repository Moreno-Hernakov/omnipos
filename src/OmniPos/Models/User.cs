namespace OmniPos.Models
{
    public class User
    {
        public int Id { get; set; }
        public int? BranchId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string NamaLengkap { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public string NamaCabang { get; set; }
    }
}
