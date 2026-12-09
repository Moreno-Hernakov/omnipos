using System;

namespace OmniPos.Models
{
    public class ServiceJob
    {
        public int Id { get; set; }
        public int TransactionId { get; set; }
        public string NomorNota { get; set; }
        public int BranchId { get; set; }
        public string NamaCabang { get; set; }
        public string NomorAntrean { get; set; }
        public string LabelPelanggan { get; set; }
        public string Status { get; set; }
        public int? TeknisiUserId { get; set; }
        public string NamaTeknisi { get; set; }
        public DateTime TanggalMasuk { get; set; }
        public DateTime? TanggalSelesai { get; set; }
        public string Catatan { get; set; }
        public string DaftarLayanan { get; set; }
    }
}
