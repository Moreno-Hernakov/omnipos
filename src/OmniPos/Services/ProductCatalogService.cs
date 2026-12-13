using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;

namespace OmniPos.Services
{
    public class ProductCatalogService
    {
        private readonly ProductCatalogRepository repository=new ProductCatalogRepository();
        public List<ProdukKatalog> AmbilPilihan(User pengguna,int cabangId)
        {
            try
            {
                using(MySqlConnection k=KoneksiDB.GetConnection())
                {
                    k.Open();KonteksInventaris konteks=MasterProdukService.BukaKonteks(k,null,pengguna);
                    MasterProdukService.ValidasiCabang(k,null,konteks,cabangId);
                    if(!konteks.EnableRetail)throw new InvalidOperationException("Modul retail tidak aktif.");
                    // Include inactive existing associations so legitimate local edits never clear them implicitly.
                    return repository.AmbilSemua(k,null);
                }
            }
            catch(MySqlException ex){Debug.WriteLine(ex.Message);throw new InvalidOperationException("Gagal memuat katalog. Periksa koneksi database.");}
            catch(ConfigurationErrorsException ex){Debug.WriteLine(ex.Message);throw new InvalidOperationException("Gagal memuat katalog. Periksa koneksi database.");}
        }
        public HasilKatalog Simpan(User pengguna,PermintaanKatalog data)
        {
            if(data==null)return Gagal("Data katalog tidak valid.");
            string sku=(data.Sku??"").Trim().ToUpperInvariant(),nama=(data.NamaBarang??"").Trim();
            if(!Regex.IsMatch(sku,@"^[A-Z0-9][A-Z0-9._-]{0,49}$")||nama.Length==0||nama.Length>150||
                (data.Id.HasValue&&data.Id.Value<=0))return Gagal("SKU/nama katalog tidak valid.");
            try
            {
                using(MySqlConnection k=KoneksiDB.GetConnection())
                {
                    k.Open();using(MySqlTransaction t=k.BeginTransaction(IsolationLevel.ReadCommitted))
                    {
                        KonteksInventaris konteks=MasterProdukService.BukaKonteks(k,t,pengguna);
                        if(konteks.Pengguna.Role!="super_admin"||!konteks.EnableRetail)
                            throw new InvalidOperationException("Hanya Super Admin dapat mengelola katalog retail.");
                        if(data.Id.HasValue)
                        {
                            ProdukKatalog lama=repository.Ambil(k,t,data.Id.Value,true);
                            if(lama==null)throw new InvalidOperationException("Katalog tidak ditemukan.");
                            if((lama.Sku!=sku||lama.NamaBarang!=nama)&&repository.IdentitasSudahDipakai(k,t,lama.Id))
                                throw new InvalidOperationException("Identitas yang sudah dipakai tidak dapat diganti. Nonaktifkan bila diperlukan.");
                        }
                        data.Sku=sku;data.NamaBarang=nama;
                        int id=repository.Simpan(k,t,data);t.Commit();
                        return new HasilKatalog{Berhasil=true,KatalogId=id,Pesan="Katalog berhasil disimpan."};
                    }
                }
            }
            catch(InvalidOperationException ex){return Gagal(ex.Message);}
            catch(MySqlException ex){Debug.WriteLine(ex.Message);return Gagal(ex.Number==1062?"SKU sudah terdaftar.":"Gagal menyimpan katalog. Periksa koneksi database.");}
            catch(ConfigurationErrorsException ex){Debug.WriteLine(ex.Message);return Gagal("Gagal menyimpan katalog. Periksa koneksi database.");}
        }
        public void ValidasiPengaitan(MySqlConnection k,MySqlTransaction t,User pengguna,
            int cabangId,int? produkId,int? katalogId,string tipe)
        {
            KonteksInventaris konteks=MasterProdukService.BukaKonteks(k,t,pengguna);
            MasterProdukService.ValidasiCabang(k,t,konteks,cabangId);
            if(tipe=="retail"&&!konteks.EnableRetail)throw new InvalidOperationException("Modul retail tidak aktif.");
            // Caller already owns config/user and branch locks; lock catalogs before the product row.
            Produk lama=produkId.HasValue?new ProdukRepository().AmbilById(k,t,produkId.Value,false):null;
            if(produkId.HasValue&&lama==null)throw new InvalidOperationException("Produk tidak ditemukan.");
            List<int> ids=new List<int>();
            if(lama!=null&&lama.KatalogId.HasValue)ids.Add(lama.KatalogId.Value);
            if(katalogId.HasValue)ids.Add(katalogId.Value);
            repository.KunciDaftar(k,t,ids);
            if(lama!=null)
            {
                Produk terkunci=new ProdukRepository().AmbilById(k,t,lama.Id,true);
                if(terkunci==null||terkunci.KatalogId!=lama.KatalogId||terkunci.BranchId!=cabangId)
                    throw new InvalidOperationException("Identitas produk berubah. Muat ulang master.");
                if((lama.KatalogId!=katalogId||lama.Tipe!=tipe)&&repository.ProdukSudahDipakai(k,t,lama.Id))
                    throw new InvalidOperationException("Identitas/tipe produk yang sudah dipakai tidak dapat diganti.");
            }
            if(tipe!="retail"&&katalogId.HasValue)throw new InvalidOperationException("Katalog hanya untuk produk retail.");
            if(katalogId.HasValue)
            {
                ProdukKatalog katalog=repository.Ambil(k,t,katalogId.Value,false);
                bool sama=lama!=null&&lama.KatalogId==katalogId&&lama.Tipe==tipe;
                if(katalog==null||(!katalog.IsActive&&!sama))throw new InvalidOperationException("Pilih identitas katalog yang aktif.");
                if(repository.DuplikatCabang(k,t,cabangId,katalogId.Value,produkId))
                    throw new InvalidOperationException("Barang ini sudah terdaftar di cabang tersebut, termasuk produk nonaktif.");
            }
        }
        private HasilKatalog Gagal(string pesan){return new HasilKatalog{Berhasil=false,Pesan=pesan};}
    }
}
