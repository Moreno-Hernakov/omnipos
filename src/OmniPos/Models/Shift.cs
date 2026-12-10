using System;

namespace OmniPos.Models
{
    public class Shift
    {
        public int Id { get; set; }
        public int BranchId { get; set; }
        public string NamaCabang { get; set; }
        public int UserId { get; set; }
        public string NamaKasir { get; set; }
        public DateTime WaktuBuka { get; set; }
        public DateTime? WaktuTutup { get; set; }
        public decimal ModalAwal { get; set; }
        public decimal UangSistem { get; set; }
        public decimal UangFisik { get; set; }
        public decimal Selisih { get; set; }
        public string Status { get; set; }
        public decimal TotalTunai { get; set; }
        public decimal TotalNonTunai { get; set; }
    }
}
