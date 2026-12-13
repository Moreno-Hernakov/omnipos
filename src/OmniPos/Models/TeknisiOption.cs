namespace OmniPos.Models
{
    public class TeknisiOption
    {
        public int? Id { get; set; }
        public string NamaLengkap { get; set; }

        public override string ToString()
        {
            return NamaLengkap ?? string.Empty;
        }
    }
}
