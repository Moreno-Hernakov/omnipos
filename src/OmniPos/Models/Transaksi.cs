using System;
using System.Collections.Generic;

namespace OmniPos.Models
{
    public class Transaksi
    {
        public int Id { get; set; }
        public string NomorNota { get; set; }
        public int BranchId { get; set; }
        public string NamaCabang { get; set; }
        public int UserId { get; set; }
        public string NamaKasir { get; set; }
        public int? CustomerId { get; set; }
        public string NamaPelanggan { get; set; }
        public int? ShiftId { get; set; }
        public DateTime Waktu { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Diskon { get; set; }
        public decimal Pajak { get; set; }
        public decimal TotalAkhir { get; set; }
        public decimal UangBayar { get; set; }
        public decimal Kembalian { get; set; }
        public string TipeBayar { get; set; }
        public string Status { get; set; }
        public string LabelMejaPelanggan { get; set; }
        public string NomorAntreanServis { get; set; }
        public List<TransaksiDetail> Details { get; set; }

        public Transaksi()
        {
            Details = new List<TransaksiDetail>();
        }
    }
}
