namespace OmniPos.Services
{
    public class HasilOperasi
    {
        public bool Berhasil { get; set; }
        public string Pesan { get; set; }
        public int IdBaru { get; set; }
        public decimal NilaiDecimal { get; set; }

        public static HasilOperasi Sukses(string pesan, int idBaru = 0, decimal nilaiDecimal = 0m)
        {
            HasilOperasi hasil = new HasilOperasi();
            hasil.Berhasil = true;
            hasil.Pesan = pesan;
            hasil.IdBaru = idBaru;
            hasil.NilaiDecimal = nilaiDecimal;
            return hasil;
        }

        public static HasilOperasi Gagal(string pesan)
        {
            HasilOperasi hasil = new HasilOperasi();
            hasil.Berhasil = false;
            hasil.Pesan = pesan;
            return hasil;
        }
    }
}
