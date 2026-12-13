namespace OmniPos.Models
{
    public class KategoriOption
    {
        public int Id { get; set; }
        public string NamaKategori { get; set; }
        public string TipeBisnis { get; set; }

        public override string ToString()
        {
            return NamaKategori ?? string.Empty;
        }
    }
}
