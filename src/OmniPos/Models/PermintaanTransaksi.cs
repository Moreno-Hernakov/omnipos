using System.Collections.Generic;

namespace OmniPos.Models
{
    public class PermintaanTransaksi
    {
        public int BranchId { get; set; }
        public int? CustomerId { get; set; }
        public string LabelMejaPelanggan { get; set; }
        public decimal Diskon { get; set; }
        public decimal PersenPajak { get; set; }
        public string TipeBayar { get; set; }
        public decimal UangBayar { get; set; }
        public bool IsHold { get; set; }
        public List<ItemKeranjang> Items { get; set; }

        public PermintaanTransaksi()
        {
            Items = new List<ItemKeranjang>();
        }
    }
}
