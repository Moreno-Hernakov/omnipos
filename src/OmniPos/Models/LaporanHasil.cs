using System.Collections.Generic;
using System.Data;

namespace OmniPos.Models
{
    // Hasil satu laporan: baris (kontrak kolom 06 lampiran 9.2) + total dihitung di C#.
    public class LaporanHasil
    {
        public string Jenis { get; set; }
        public LaporanFilter Filter { get; set; }

        // Kolom mengikuti kontrak 06 lampiran 9.2; uang numeric; format di UI/template.
        public DataTable Data { get; set; }

        // Parameter total kontrak 06 lampiran 9.2, dihitung di C#.
        public Dictionary<string, decimal> Totals { get; set; }

        public bool Kosong
        {
            get { return Data == null || Data.Rows.Count == 0; }
        }

        public LaporanHasil()
        {
            Data = new DataTable();
            Totals = new Dictionary<string, decimal>();
        }
    }
}
