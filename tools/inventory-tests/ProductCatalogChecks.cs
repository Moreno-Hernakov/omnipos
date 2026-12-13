using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using OmniPos.Models;
using OmniPos.Repositories;
using OmniPos.Services;

namespace InventoryChecks
{
    internal static class ProductCatalogChecks
    {
        public static void SeedCatalogRerun()
        {
            Db.LoadNew();
            string seed=Path.Combine(Ctx.RootDir,"database","seed_demo.sql");
            Db.ImportFile(seed);
            Check.Sama(4,Db.Jumlah("SELECT COUNT(*) FROM product_catalog"),"seed four explicit identities");
            int identity=Db.Bulat("SELECT catalog_product_id FROM products WHERE id=1");
            Check.Sama(identity,Db.Bulat("SELECT catalog_product_id FROM products WHERE id=10"),"demo same item same identity");
            Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM products WHERE branch_id=2 AND tipe='retail'"),"seed no automatic clone");
            Db.ImportFile(seed);
            Check.Sama(4,Db.Jumlah("SELECT COUNT(*) FROM product_catalog"),"seed rerun no duplicate catalog");
            Check.Sama(120m,Db.SaldoProduk(1),"seed rerun preserves product balance");
        }
        public static void LegacyCatalogDefinition()
        {
            Db.Exec("INSERT INTO stock_transfers(id,nomor_transfer,dari_branch_id,ke_branch_id,user_id,tanggal,status) VALUES(1,'LEGACY-CANCEL',1,2,1,NOW(),'cancelled')");
            Db.Exec("INSERT INTO stock_transfer_details(transfer_id,tipe_item,item_id,tujuan_product_id,qty) VALUES(1,'product',1,11,1)");
            HasilKatalog h=new ProductCatalogService().Simpan(Api.Admin(),new PermintaanKatalog{Id=102,Sku="REDEFINED",NamaBarang="Different goods",IsActive=true});
            Check.Gagal(h.Berhasil,"legacy destination reference freezes identity definition");
            Check.Sama("OTHER-PCS",Db.Teks("SELECT sku FROM product_catalog WHERE id=102"),"definition unchanged");
        }
        public static void CreateAndAuthorize()
        {
            ProductCatalogService s=new ProductCatalogService();
            Check.Gagal(s.Simpan(Api.Kasir(),new PermintaanKatalog{Sku="NEW",NamaBarang="Baru",IsActive=true}).Berhasil,"cashier catalog denied");
            Check.Gagal(s.Simpan(Api.Bm1(),new PermintaanKatalog{Sku="NEW",NamaBarang="Baru",IsActive=true}).Berhasil,"BM global edits denied");
            HasilKatalog h=s.Simpan(Api.Admin(),new PermintaanKatalog{Sku=" new-sku ",NamaBarang=" Barang baru ",IsActive=true});
            Check.Benar(h.Berhasil,h.Pesan);
            Check.Sama("NEW-SKU",Db.Teks("SELECT sku FROM product_catalog WHERE id=@id",Db.P("@id",h.KatalogId)),"SKU normalized");
            Check.Gagal(s.Simpan(Api.Admin(),new PermintaanKatalog{Sku="NEW-sku",NamaBarang="Baru",IsActive=true}).Berhasil,"duplicate SKU rejected");
            Check.Gagal(s.Simpan(Api.Admin(),new PermintaanKatalog{Sku="BAD SPACE",NamaBarang="Baru",IsActive=true}).Berhasil,"invalid SKU rejected");
            Check.Sama(5,Db.Jumlah("SELECT COUNT(*) FROM product_catalog"),"no duplicate identities created");
        }
        public static void MasterAssociation()
        {
            MasterProdukService master=new MasterProdukService();
            Produk p=new Produk{BranchId=3,CategoryId=1,KodeItem="NEW-OTHER",NamaProduk="Nama lokal lain",Tipe="retail",KatalogId=102,HargaJual=99m,HppManual=3m,IsActive=true,Stok=999m};
            HasilOperasi h=master.SimpanProduk(Api.Login("bm3","manager123"),p,true);
            Check.Benar(h.Berhasil,h.Pesan);Check.Sama(0m,Db.SaldoProduk(h.IdBaru),"association never clones stock");
            Check.Sama(102,Db.Bulat("SELECT catalog_product_id FROM products WHERE id=@id",Db.P("@id",h.IdBaru)),"real master associates identity");
            p.Id=0;p.KodeItem="DUP";Check.Gagal(master.SimpanProduk(Api.Admin(),p,true).Berhasil,"duplicate branch identity");
            p.KatalogId=null;p.KodeItem="LEGACY";h=master.SimpanProduk(Api.Admin(),p,true);Check.Benar(h.Berhasil,h.Pesan);
            Check.Lempar<InvalidOperationException>(delegate{Api.Service().AmbilTujuanProdukTransfer(Api.Admin(),3,2,h.IdBaru);},"NULL never matches NULL");
        }
        public static void UsedIdentityProtected()
        {
            HasilInventaris send=Api.Service().KirimTransfer(Api.Bm1(),Api.Mode(1),Api.TransferSatuProduk(1m));Check.Benar(send.Berhasil,send.Pesan);
            Produk product=new ProdukRepository().AmbilById(1);product.KatalogId=null;
            Check.Gagal(new MasterProdukService().SimpanProduk(Api.Bm1(),product,true).Berhasil,"used identity cannot detach");
            product.KatalogId=102;Check.Gagal(new MasterProdukService().SimpanProduk(Api.Bm1(),product,true).Berhasil,"used identity cannot swap");
            ProductCatalogService s=new ProductCatalogService();
            Check.Gagal(s.Simpan(Api.Admin(),new PermintaanKatalog{Id=101,Sku="AIR-600",NamaBarang="Barang berbeda",IsActive=true}).Berhasil,"used definition frozen");
            Check.Benar(s.Simpan(Api.Admin(),new PermintaanKatalog{Id=101,Sku="AIR-600",NamaBarang="Air Mineral 600 ml",IsActive=false}).Berhasil,"can deactivate used catalog");
            product.KatalogId=101;product.HargaJual=17m;
            Check.Benar(new MasterProdukService().SimpanProduk(Api.Bm1(),product,true).Berhasil,"inactive association permits price edit");
            Check.Sama(17m,Db.Angka("SELECT harga_jual FROM products WHERE id=1"),"local price edited");
            Check.Benar(Api.Service().TerimaTransfer(Api.Bm2(),2,send.TransferId.Value).Berhasil,"inactive catalog after send allowed");
        }
        public static void TransferMatrix()
        {
            foreach(string mode in new[]{"unmapped","missing","inactive-target","inactive-catalog","same-name-different"})
            {
                Fixture.Reset();
                if(mode=="unmapped")Db.Exec("UPDATE products SET catalog_product_id=NULL WHERE id=1");
                if(mode=="missing"||mode=="same-name-different")Db.Exec("UPDATE products SET catalog_product_id=NULL WHERE id=10");
                if(mode=="same-name-different")Db.Exec("UPDATE products SET nama_produk='Produk Uji Satu' WHERE id=11");
                if(mode=="inactive-target")Db.Exec("UPDATE products SET is_active=0 WHERE id=10");
                if(mode=="inactive-catalog")Db.Exec("UPDATE product_catalog SET is_active=0 WHERE id=101");
                Check.Gagal(Api.Service().KirimTransfer(Api.Bm1(),Api.Mode(1),Api.TransferSatuProduk(1m)).Berhasil,mode);
                Check.Sama(10m,Db.SaldoProduk(1),mode+" no stock loss");Check.Sama(0,Db.Jumlah("SELECT COUNT(*) FROM stock_transfers"),mode+" no header");
            }
            Fixture.Reset();
            TujuanProdukTransfer preview=Api.Service().AmbilTujuanProdukTransfer(Api.Bm1(),1,2,1);Check.Sama(10,preview.ProdukTujuanId,"metadata target");
            Db.Exec("UPDATE products SET is_active=0 WHERE id=10");
            Check.Gagal(Api.Service().KirimTransfer(Api.Bm1(),Api.Mode(1),Api.TransferSatuProduk(1m)).Berhasil,"stale preview revalidated");
        }
        public static void SnapshotAndLegacy()
        {
            foreach(string corruption in new[]{"catalog_product_id=102","catalog_product_id=NULL","tujuan_product_id=11"})
            {
                Fixture.Reset();HasilInventaris send=Api.Service().KirimTransfer(Api.Bm1(),Api.Mode(1),Api.TransferSatuProduk(1m));Check.Benar(send.Berhasil,send.Pesan);int id=send.TransferId.Value;
                Db.Exec("UPDATE stock_transfer_details SET "+corruption+" WHERE transfer_id=@id",Db.P("@id",id));
                Check.Gagal(Api.Service().TerimaTransfer(Api.Bm2(),2,id).Berhasil,"snapshot mismatch receive rejected");
                Check.Sama("pending",Db.StatusTransfer(id),"pending unchanged");Check.Sama(4m,Db.SaldoProduk(10),"target unchanged");
                Check.Benar(Api.Service().BatalkanTransfer(Api.Bm1(),1,id).Berhasil,"cancel still restores");
                Check.Sama(10m,Db.SaldoProduk(1),"restored origin");
                if(corruption=="catalog_product_id=NULL")Check.Benar(!Api.Service().AmbilDetailTransfer(Api.Bm1(),1,id).Detail[0].IdentitasTerverifikasi,"legacy badge state");
            }
        }
        public static void DuplicateRace(){Pair("create","create");Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM products WHERE branch_id=3 AND catalog_product_id=102"),"unique branch identity race");}
        public static void MasterTransferRace()
        {
            Pair("change","send");
            if(Db.Jumlah("SELECT COUNT(*) FROM stock_transfers")>0)
            {
                Check.Sama(101,Db.Bulat("SELECT catalog_product_id FROM products WHERE id=1"),"sent identity cannot change");
                Check.Sama(101,Db.Bulat("SELECT catalog_product_id FROM stock_transfer_details LIMIT 1"),"snapshot correct");
            }
            else Check.Sama(10m,Db.SaldoProduk(1),"rejected send preserves balance");
        }
        private static void Pair(string a,string b)
        {
            string dir=Path.Combine(Ctx.WorkDir,"catalog-race-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
            Process p1=null,p2=null;
            try
            {
                string go=Path.Combine(dir,"go");
                p1=Proc.Start(Ctx.ExePath,"--catalog-worker "+a+" "+Proc.Quote(Path.Combine(dir,"ready1"))+" "+Proc.Quote(go)+" "+Proc.Quote(Path.Combine(dir,"out1")),dir);
                p2=Proc.Start(Ctx.ExePath,"--catalog-worker "+b+" "+Proc.Quote(Path.Combine(dir,"ready2"))+" "+Proc.Quote(go)+" "+Proc.Quote(Path.Combine(dir,"out2")),dir);
                Wait(Path.Combine(dir,"ready1"));Wait(Path.Combine(dir,"ready2"));File.WriteAllText(go,"go");
                Check.Benar(p1.WaitForExit(10000)&&p2.WaitForExit(10000),"catalog workers finish");
                Check.Sama(0,p1.ExitCode,"worker1 no crash");Check.Sama(0,p2.ExitCode,"worker2 no crash");
                string r1=File.ReadAllText(Path.Combine(dir,"out1")),r2=File.ReadAllText(Path.Combine(dir,"out2"));
                Check.Benar(r1=="OK"||r2=="OK","at least one race participant succeeds");
                if(a=="create")Check.Benar(r1!=r2,"only one registration wins");
            }
            finally{foreach(Process p in new[]{p1,p2})if(p!=null){if(!p.HasExited)p.Kill();p.Dispose();}Directory.Delete(dir,true);}
        }
        private static void Wait(string path){DateTime until=DateTime.UtcNow.AddSeconds(8);while(!File.Exists(path)&&DateTime.UtcNow<until)Thread.Sleep(10);Check.Benar(File.Exists(path),"catalog barrier");}
        public static int Worker(string[] args)
        {
            try
            {
                File.WriteAllText(args[2],"ready");Wait(args[3]);bool ok;
                if(args[1]=="create")ok=new MasterProdukService().SimpanProduk(Api.Admin(),new Produk{BranchId=3,KodeItem="RACE-NEW",NamaProduk="Barang lain",Tipe="retail",KatalogId=102,IsActive=true},true).Berhasil;
                else if(args[1]=="change"){Produk p=new ProdukRepository().AmbilById(1);p.KatalogId=null;ok=new MasterProdukService().SimpanProduk(Api.Bm1(),p,true).Berhasil;}
                else ok=Api.Service().KirimTransfer(Api.Bm1(),Api.Mode(1),Api.TransferSatuProduk(1m)).Berhasil;
                File.WriteAllText(args[4],ok?"OK":"FAIL");return 0;
            }catch(Exception ex){File.WriteAllText(args[4],ex.ToString());return 1;}
        }
    }
}
