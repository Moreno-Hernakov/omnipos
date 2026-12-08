using System;
using System.Collections.Generic;

namespace OmniPos.Models
{
    // Model khusus modul inventaris T-22. Hanya data, tanpa kontrol atau koneksi.
    public class CabangInventaris
    {
        public int Id { get; set; }
        public string NamaCabang { get; set; }
        public bool IsPusat { get; set; }
    }

    public class ItemInventaris
    {
        public int Id { get; set; }
        public int CabangId { get; set; }
        public string TipeItem { get; set; }
        public string Kode { get; set; }
        public string Nama { get; set; }
        public string Satuan { get; set; }
        public decimal Stok { get; set; }
        public decimal? StokMinimum { get; set; }
        public decimal? HargaBeli { get; set; }
        public bool IsActive { get; set; }
        public int? KatalogId { get; set; }
    }

    public class BarisTransferStok
    {
        public string TipeItem { get; set; }
        public int ItemAsalId { get; set; }
        public int? ProdukTujuanId { get; set; }
        public decimal Qty { get; set; }
        public string NamaItemAsal { get; set; }
        public string NamaProdukTujuan { get; set; }
        public int? KatalogId { get; set; }
        public string SkuKatalog { get; set; }
        public bool IdentitasTerverifikasi { get; set; }
    }

    public class TransferStok
    {
        public int Id { get; set; }
        public string NomorTransfer { get; set; }
        public int CabangAsalId { get; set; }
        public int CabangTujuanId { get; set; }
        public int UserId { get; set; }
        public DateTime Tanggal { get; set; }
        public string Status { get; set; }
        public List<BarisTransferStok> Detail { get; set; }

        public TransferStok()
        {
            Detail = new List<BarisTransferStok>();
        }
    }

    public class PermintaanStokMasuk
    {
        public int CabangId { get; set; }
        public string TipeItem { get; set; }
        public int ItemId { get; set; }
        public decimal Qty { get; set; }
        public decimal? HargaBeliBaru { get; set; }
        public string NomorDokumen { get; set; }
        public string Keterangan { get; set; }
    }

    public class PermintaanOpname
    {
        public int CabangId { get; set; }
        public string TipeItem { get; set; }
        public int ItemId { get; set; }
        public decimal StokSistemTerlihat { get; set; }
        public decimal StokFisik { get; set; }
        public string Keterangan { get; set; }
    }

    public class PermintaanTransfer
    {
        public int CabangAsalId { get; set; }
        public int CabangTujuanId { get; set; }
        public List<BarisKirimTransfer> Detail { get; set; }

        public PermintaanTransfer()
        {
            Detail = new List<BarisKirimTransfer>();
        }
    }

    public class FilterMutasi
    {
        public int CabangId { get; set; }
        public string TipeItem { get; set; }
        public int? ItemId { get; set; }
        public string Sumber { get; set; }
        public DateTime Dari { get; set; }
        public DateTime Sampai { get; set; }
    }

    public class HasilInventaris
    {
        public bool Berhasil { get; set; }
        public string Pesan { get; set; }
        public int? TransferId { get; set; }
        public string NomorDokumen { get; set; }
    }

    public class MutasiInventaris
    {
        public int CabangId { get; set; }
        public string TipeItem { get; set; }
        public int ItemId { get; set; }
        public string Arah { get; set; }
        public decimal Qty { get; set; }
        public decimal StokSebelum { get; set; }
        public decimal StokSesudah { get; set; }
        public string Sumber { get; set; }
        public int? RefId { get; set; }
        public string NomorDokumen { get; set; }
        public string Keterangan { get; set; }
        public int UserId { get; set; }
        public DateTime Waktu { get; set; }
    }

    public class KonteksInventaris
    {
        public User Pengguna { get; set; }
        public bool EnableRetail { get; set; }
        public bool EnableFnb { get; set; }
        public bool EnableRecipeBom { get; set; }
        public bool EnableMultiBranch { get; set; }
    }
}
