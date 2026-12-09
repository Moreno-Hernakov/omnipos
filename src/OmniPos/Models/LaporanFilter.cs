using System;

namespace OmniPos.Models
{
    // Parameter filter untuk keempat jenis laporan (T-30/T-32).
    // Jenis: penjualan, laba_kotor, mutasi_stok, rekap_shift.
    public class LaporanFilter
    {
        public string Jenis { get; set; }
        public DateTime Dari { get; set; }
        public DateTime Sampai { get; set; }

        // null = semua cabang. Branch Manager dipaksa ke cabangnya oleh service.
        public int? BranchId { get; set; }

        // Label tampilan filter (bukan parameter query); diisi UI supaya PDF menulis nama, bukan id.
        public string NamaCabang { get; set; }

        // null/0 = semua kasir (penjualan & rekap shift).
        public int? UserId { get; set; }

        // Label tampilan filter (bukan parameter query).
        public string NamaKasir { get; set; }

        // null/kosong/"Semua" = semua. paid/hold/void.
        public string Status { get; set; }

        // null/kosong/"Semua" = semua. cash/qris/transfer.
        public string TipeBayar { get; set; }

        // null/kosong/"Semua" = semua. product/material.
        public string TipeItem { get; set; }

        // null/kosong/"Semua" = semua. sale/restock/opname/transfer_in/transfer_out/void.
        public string Sumber { get; set; }

        // Khusus dashboard: jumlah (qty) atau omzet.
        public string UrutanDashboard { get; set; }

        public LaporanFilter()
        {
            Jenis = "penjualan";
            Dari = DateTime.Today.AddDays(-30);
            Sampai = DateTime.Today;
            UrutanDashboard = "qty";
        }
    }
}
