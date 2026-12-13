namespace OmniPos.Models
{
    public class PelangganRingkas
    {
        public int Id { get; set; }
        public string Nama { get; set; }
        public string NoTelp { get; set; }
        public int Poin { get; set; }

        public string DisplayText
        {
            get
            {
                string namaAman = Nama ?? string.Empty;

                if (!string.IsNullOrWhiteSpace(NoTelp))
                {
                    return namaAman + " (" + NoTelp + ")";
                }

                return namaAman;
            }
        }

        public override string ToString()
        {
            return DisplayText;
        }
    }
}
