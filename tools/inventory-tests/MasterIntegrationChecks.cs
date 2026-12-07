using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Xml;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;
using OmniPos.Services;

namespace InventoryChecks
{
    internal static class MasterIntegrationChecks
    {
        // Catches banker's rounding and UI-supplied price being trusted during save.
        public static void Midpoint()
        {
            Db.Exec("UPDATE raw_materials SET harga_beli_satuan=0.50 WHERE id=1");
            RecipeService service = new RecipeService();
            List<ResepItem> items = new List<ResepItem> {
                new ResepItem { RawMaterialId=1, Takaran=0.01m, HargaBeliSatuan=0.50m } };
            Check.Sama(0.01m, service.HitungHpp(items), "preview midpoint");
            items[0].HargaBeliSatuan=999m;
            HasilOperasi saved = service.SimpanResep(Api.Bm1(),30,items);
            Check.Benar(saved.Berhasil,saved.Pesan);
            Check.Sama(0.01m,saved.NilaiDecimal,"save uses current DB price");
            Check.Sama(0.01m,Db.Hpp(30),"stored midpoint");
            HasilInventaris restock=Api.Service().SimpanStokMasuk(Api.Bm1(),Api.Mode(1),
                Api.Restock("material",1,1m,1.50m,null,null));
            Check.Benar(restock.Berhasil,restock.Pesan);
            Check.Sama(0.02m,Db.Hpp(30),"restock same rounding");
        }

        public static void StockPreserved()
        {
            MasterProdukService service=new MasterProdukService();
            Produk fresh=new Produk { BranchId=1,CategoryId=1,KodeItem="NEW",NamaProduk="Baru",
                Tipe="retail",HargaJual=10m,HppManual=2m,Stok=999m,IsActive=true };
            HasilOperasi result=service.SimpanProduk(Api.Bm1(),fresh,true);
            Check.Benar(result.Berhasil,result.Pesan);
            Check.Sama(0m,Db.SaldoProduk(result.IdBaru),"new master cannot inject stock");
            Produk existing=new ProdukRepository().AmbilById(1);
            existing.Stok=999m; existing.NamaProduk="Nama baru";
            result=service.SimpanProduk(Api.Bm1(),existing,true);
            Check.Benar(result.Berhasil,result.Pesan);
            Check.Sama(10m,Db.SaldoProduk(1),"edit preserves stock");
            Check.Sama(0,Db.Jumlah("SELECT COUNT(*) FROM stock_movements"),"master no fake ledger");
            existing.BranchId=2;
            Check.Gagal(service.SimpanProduk(Api.Admin(),existing,true).Berhasil,"branch move rejected");
            Check.Sama(1,Db.Bulat("SELECT branch_id FROM products WHERE id=1"),"branch unchanged");
        }

        // Repository UPDATE must omit HPP when automatic, not write the stale DTO value.
        public static void StaleHpp()
        {
            Produk old=new ProdukRepository().AmbilById(30);
            HasilInventaris result=Api.Service().SimpanStokMasuk(Api.Bm1(),Api.Mode(1),
                Api.Restock("material",1,1m,3m,null,null));
            Check.Benar(result.Berhasil,result.Pesan);
            old.HppManual=777m; old.NamaProduk="Nama menu baru";
            HasilOperasi saved=new MasterProdukService().SimpanProduk(Api.Bm1(),old,true);
            Check.Benar(saved.Berhasil,saved.Pesan);
            Check.Sama(3.75m,Db.Hpp(30),"automatic HPP cannot be overwritten by master");
            Check.Sama("Nama menu baru",Db.Teks("SELECT nama_produk FROM products WHERE id=30"),"name saved");
            Api.SetFlag("enable_recipe_bom","0");
            old.HppManual=8m;
            Check.Benar(new MasterProdukService().SimpanProduk(Api.Bm1(),old,false).Berhasil,"manual BOM off save");
            Check.Sama(8m,Db.Hpp(30),"BOM off allows manual HPP");
        }

        public static void DeleteGuards()
        {
            RecipeService service=new RecipeService();
            Check.Gagal(service.HapusBahan(Api.Admin(),3).Berhasil,"stocked unused material cannot be deleted");
            Check.Sama(5m,Db.SaldoBahan(1,3),"stock remains after rejected delete");
            HasilInventaris restock=Api.Service().SimpanStokMasuk(Api.Bm1(),Api.Mode(1),
                Api.Restock("material",3,1m,null,null,null));
            Check.Benar(restock.Berhasil,restock.Pesan);
            Db.Exec("UPDATE branch_materials SET stok=0 WHERE raw_material_id=3");
            Check.Gagal(service.HapusBahan(Api.Admin(),3).Berhasil,"ledger protects zero stock material");
            Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM raw_materials WHERE id=3"),"ledger material remains");
            Db.Exec("INSERT INTO raw_materials(id,nama_bahan,satuan) VALUES(4,'Transfer only','pcs'),(5,'Unused','pcs')");
            Db.Exec("INSERT INTO stock_transfers(id,nomor_transfer,dari_branch_id,ke_branch_id,user_id,tanggal,status) VALUES(1,'REF',1,2,1,NOW(),'cancelled')");
            Db.Exec("INSERT INTO stock_transfer_details(transfer_id,tipe_item,item_id,qty) VALUES(1,'material',4,1)");
            Check.Gagal(service.HapusBahan(Api.Admin(),4).Berhasil,"historical transfer protects material");
            Check.Benar(service.HapusBahan(Api.Admin(),5).Berhasil,"truly unused material can be removed");
            Check.Sama(0,Db.Jumlah("SELECT COUNT(*) FROM raw_materials WHERE id=5"),"unused material removed");
        }

        public static void TypeUnitGuards()
        {
            MasterProdukService master=new MasterProdukService();
            Produk retail=new ProdukRepository().AmbilById(1); retail.Tipe="service";
            Check.Gagal(master.SimpanProduk(Api.Bm1(),retail,true).Berhasil,"stocked retail type protected");
            Produk fnb=new ProdukRepository().AmbilById(30); fnb.Tipe="retail";
            Check.Gagal(master.SimpanProduk(Api.Bm1(),fnb,true).Berhasil,"recipe menu type protected");
            RecipeService recipes=new RecipeService();
            BahanBaku bahan=new BahanBaku { Id=1,NamaBahan="Bahan renamed",Satuan="ml",HargaBeliSatuan=3m,StokMinimum=5m };
            Check.Gagal(recipes.SimpanBahan(Api.Bm1(),bahan).Berhasil,"used unit protected");
            Check.Sama("gram",Db.Teks("SELECT satuan FROM raw_materials WHERE id=1"),"unit remains");
            bahan.Satuan="gram";
            HasilOperasi result=recipes.SimpanBahan(Api.Bm1(),bahan);
            Check.Benar(result.Berhasil,result.Pesan);
            Check.Sama(3.75m,Db.Hpp(30),"edit material computes origin HPP");
            Check.Sama(7.50m,Db.Hpp(31),"edit material computes cross-branch HPP");
            Api.SetFlag("enable_recipe_bom","0"); bahan.HargaBeliSatuan=4m;
            Check.Benar(recipes.SimpanBahan(Api.Bm1(),bahan).Berhasil,"BOM off material save");
            Check.Sama(3.75m,Db.Hpp(30),"BOM off preserves manual HPP");
        }

        public static void Authorization()
        {
            MasterProdukService master=new MasterProdukService();
            RecipeService recipe=new RecipeService();
            User forged=Api.Kasir(); forged.Role="super_admin";
            Produk product=new ProdukRepository().AmbilById(1); product.NamaProduk="FORGED";
            Check.Gagal(master.SimpanProduk(forged,product,true).Berhasil,"DB role protects master");
            BahanBaku bahan=new BahanBaku { Id=3,NamaBahan="FORGED",Satuan="gram",HargaBeliSatuan=2m,StokMinimum=5m };
            Check.Gagal(recipe.SimpanBahan(forged,bahan).Berhasil,"DB role protects materials");
            Check.Gagal(recipe.HapusBahan(forged,3).Berhasil,"DB role protects delete");
            User bm=Api.Bm1(); bm.BranchId=2;
            Check.Gagal(master.SimpanProduk(bm,new ProdukRepository().AmbilById(10),true).Berhasil,"DB branch protects product");
            Check.Gagal(recipe.SimpanResep(bm,31,new List<ResepItem>()).Berhasil,"DB branch protects recipe");
            User noBranch=Api.Login("bmnobranch","manager123");
            Check.Gagal(recipe.SimpanResep(noBranch,30,new List<ResepItem>()).Berhasil,"BM without branch denied");
            Db.Exec("UPDATE users SET is_active=0 WHERE id=2");
            Check.Gagal(master.SimpanProduk(bm,product,true).Berhasil,"inactive writer denied");
            Check.Sama("Produk Uji Satu",Db.Teks("SELECT nama_produk FROM products WHERE id=1"),"forbidden edits leave name");
        }

        public static void RecipeValidation()
        {
            RecipeService service=new RecipeService();
            foreach(decimal qty in new decimal[]{0m,-1m,0.001m,100000000m})
            {
                Check.Gagal(service.SimpanResep(Api.Bm1(),30,new List<ResepItem>{
                    new ResepItem{RawMaterialId=1,Takaran=qty}}).Berhasil,"invalid quantity "+qty);
                Check.Sama(1.25m,Db.Angka("SELECT takaran FROM product_recipes WHERE product_id=30"),"invalid recipe leaves detail");
            }
            Check.Gagal(service.SimpanResep(Api.Bm1(),30,new List<ResepItem>{
                new ResepItem{RawMaterialId=999,Takaran=1m}}).Berhasil,"missing material rejected");
            Check.Sama(1.25m,Db.Angka("SELECT takaran FROM product_recipes WHERE product_id=30"),"missing material rollback");
        }

        public static void RecipePriceRace()
        {
            string[] result=RunPair("price","recipe");
            Check.Sama("OK",result[0],"price writer");
            Check.Sama("OK",result[1],"recipe writer");
            Check.Sama(3m,Db.HargaBahan(1),"concurrent price");
            Check.Sama(2m,Db.Angka("SELECT takaran FROM product_recipes WHERE product_id=30"),"concurrent recipe");
            Check.Sama(6m,Db.Hpp(30),"HPP includes both committed changes");
            Check.Sama(7.50m,Db.Hpp(31),"other branch HPP recomputed");
        }

        public static void DeleteRestockRace()
        {
            Db.Exec("INSERT INTO raw_materials(id,nama_bahan,satuan) VALUES(4,'Race material','pcs')");
            string[] result=RunPair("delete","restock");
            Check.Benar((result[0]=="OK") != (result[1]=="OK"),"one operation must win");
            if(result[0]=="OK")
            {
                Check.Sama(0,Db.Jumlah("SELECT COUNT(*) FROM raw_materials WHERE id=4"),"deleted material gone");
                Check.Sama(0,Db.Jumlah("SELECT COUNT(*) FROM stock_movements WHERE tipe_item='material' AND item_id=4"),"failed restock no ledger");
                Check.Sama(0,Db.Jumlah("SELECT COUNT(*) FROM branch_materials WHERE raw_material_id=4"),"failed restock no balance");
            }
            else
            {
                Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM raw_materials WHERE id=4"),"restocked master retained");
                Check.Sama(1m,Db.SaldoBahan(1,4),"restock balance retained");
                Check.Sama(1,Db.JumlahLedger("restock",1,"material",4),"restock ledger retained");
            }
        }

        public static int Worker(string[] args)
        {
            try
            {
                string mode=args[1];
                File.WriteAllText(args[2],"ready");
                WaitFile(args[3]);
                RecipeService recipes=new RecipeService();
                if(mode=="read-denied")
                {
                    User actor=new User {Id=2,Role="branch_manager",BranchId=1,IsActive=true};
                    MasterProdukService master=new MasterProdukService();
                    foreach(Action action in new Action[]{
                        delegate{master.AmbilDaftarProduk(actor,1,null,null,null,false);},
                        delegate{recipes.AmbilDaftarBahan(actor,1,null,false);},
                        delegate{recipes.AmbilResepProduk(actor,30);}})
                    {
                        try { action(); throw new Exception("read unexpectedly allowed"); }
                        catch(InvalidOperationException ex)
                        {
                            Check.Mengandung(ex.Message,"koneksi","technical error retained");
                        }
                    }
                    HasilOperasi category=master.SimpanKategori(actor,new Kategori{NamaKategori="Denied",TipeBisnis="retail"});
                    Check.Gagal(category.Berhasil,"denied category save");
                    Check.Mengandung(category.Pesan,"koneksi","category technical error not role denial");
                    category=master.HapusKategori(actor,1);
                    Check.Gagal(category.Berhasil,"denied category delete");
                    Check.Mengandung(category.Pesan,"koneksi","delete technical error retained");
                    File.WriteAllText(args[4],"FAIL"); return 0;
                }
                bool ok;
                if(mode=="price")
                    ok=recipes.SimpanBahan(Api.Bm1(),new BahanBaku {Id=1,NamaBahan="Bahan Uji Satu",
                        Satuan="gram",HargaBeliSatuan=3m,StokMinimum=5m}).Berhasil;
                else if(mode=="recipe")
                    ok=recipes.SimpanResep(Api.Bm1(),30,new List<ResepItem> {
                        new ResepItem{RawMaterialId=1,Takaran=2m}}).Berhasil;
                else if(mode=="delete") ok=recipes.HapusBahan(Api.Admin(),4).Berhasil;
                else if(mode=="restock") ok=Api.Service().SimpanStokMasuk(Api.Bm1(),Api.Mode(1),
                    Api.Restock("material",4,1m,null,null,null)).Berhasil;
                else if(mode=="rollback-recipe")
                    ok=recipes.SimpanResep(Api.Bm1(),30,new List<ResepItem>{
                        new ResepItem{RawMaterialId=1,Takaran=2m}}).Berhasil;
                else if(mode=="rollback-price")
                    ok=recipes.SimpanBahan(Api.Bm1(),new BahanBaku {Id=1,NamaBahan="Bahan Uji Satu",
                        Satuan="gram",HargaBeliSatuan=3m,StokMinimum=5m}).Berhasil;
                else return 2;
                File.WriteAllText(args[4],ok?"OK":"FAIL");
                return 0;
            }
            catch(Exception ex) { File.WriteAllText(args[4],ex.ToString()); return 1; }
        }

        private static string[] RunPair(string a,string b)
        {
            string dir=Path.Combine(Ctx.WorkDir,"master-race-"+Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            string ready1=Path.Combine(dir,"ready1"),ready2=Path.Combine(dir,"ready2"),go=Path.Combine(dir,"go");
            string out1=Path.Combine(dir,"out1"),out2=Path.Combine(dir,"out2");
            Process p1=null,p2=null;
            try
            {
                p1=Proc.Start(Ctx.ExePath,"--master-worker "+a+" "+Proc.Quote(ready1)+" "+Proc.Quote(go)+" "+Proc.Quote(out1),dir);
                p2=Proc.Start(Ctx.ExePath,"--master-worker "+b+" "+Proc.Quote(ready2)+" "+Proc.Quote(go)+" "+Proc.Quote(out2),dir);
                WaitFile(ready1); WaitFile(ready2); File.WriteAllText(go,"go");
                Check.Benar(p1.WaitForExit(10000),"master worker1 timeout");
                Check.Benar(p2.WaitForExit(10000),"master worker2 timeout");
                Check.Sama(0,p1.ExitCode,"master worker1 exit"); Check.Sama(0,p2.ExitCode,"master worker2 exit");
                return new[]{File.ReadAllText(out1),File.ReadAllText(out2)};
            }
            finally
            {
                foreach(Process p in new[]{p1,p2}) if(p!=null) { if(!p.HasExited)p.Kill(); p.Dispose(); }
                Directory.Delete(dir,true);
            }
        }

        private static void WaitFile(string path)
        {
            DateTime deadline=DateTime.UtcNow.AddSeconds(8);
            while(!File.Exists(path)&&DateTime.UtcNow<deadline) Thread.Sleep(10);
            Check.Benar(File.Exists(path),"worker barrier timeout");
        }

        public static void AtomicRollback()
        {
            string dir=Path.Combine(Ctx.WorkDir,"master-nohpp");
            Directory.CreateDirectory(dir);
            Db.ExecServer("CREATE USER 'master_nohpp'@'%' IDENTIFIED BY 'master_nohpp'");
            try
            {
                Db.ExecServer("GRANT SELECT,INSERT,DELETE ON db_uas_pos.* TO 'master_nohpp'@'%'");
                Db.ExecServer("GRANT UPDATE ON db_uas_pos.raw_materials TO 'master_nohpp'@'%'");
                foreach(string file in Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory))
                    File.Copy(file,Path.Combine(dir,Path.GetFileName(file)),true);
                string config=Path.Combine(dir,"InventoryChecks.exe.config");
                XmlDocument xml=new XmlDocument(); xml.Load(config);
                MySqlConnectionStringBuilder cs=new MySqlConnectionStringBuilder(Ctx.ConnectionString);
                cs.UserID="master_nohpp"; cs.Password="master_nohpp";
                xml.SelectSingleNode("/configuration/connectionStrings/add[@name='OmniPosDb']").Attributes["connectionString"].Value=cs.ConnectionString;
                xml.Save(config);
                foreach(string mode in new[]{"rollback-recipe","rollback-price"})
                {
                    string ready=Path.Combine(dir,"ready"),go=Path.Combine(dir,"go"),result=Path.Combine(dir,"result");
                    File.WriteAllText(go,"go");
                    string output=Proc.Run(Path.Combine(dir,"InventoryChecks.exe"),"--master-worker "+mode+" "+
                        Proc.Quote(ready)+" "+Proc.Quote(go)+" "+Proc.Quote(result),dir,10000);
                    Check.Benar(output.StartsWith("exit=0\r\n",StringComparison.Ordinal),output);
                    Check.Sama("FAIL",File.ReadAllText(result),"restricted writer rejected");
                    Check.Sama(1.25m,Db.Angka("SELECT takaran FROM product_recipes WHERE product_id=30"),"recipe rolled back");
                    Check.Sama(2m,Db.HargaBahan(1),"price rolled back");
                    Check.Sama(0m,Db.Hpp(30),"HPP unchanged on rollback");
                }
            }
            finally { Db.ExecServer("DROP USER IF EXISTS 'master_nohpp'@'%'"); Directory.Delete(dir,true); }
        }

        public static void ReadTechnicalBoundary()
        {
            string dir=Path.Combine(Ctx.WorkDir,"master-noread");
            Directory.CreateDirectory(dir);
            Db.ExecServer("CREATE USER 'master_noread'@'%' IDENTIFIED BY 'master_noread'");
            try
            {
                Db.ExecServer("GRANT SELECT ON db_uas_pos.products TO 'master_noread'@'%'");
                foreach(string file in Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory))
                    File.Copy(file,Path.Combine(dir,Path.GetFileName(file)),true);
                string config=Path.Combine(dir,"InventoryChecks.exe.config");
                XmlDocument xml=new XmlDocument(); xml.Load(config);
                MySqlConnectionStringBuilder cs=new MySqlConnectionStringBuilder(Ctx.ConnectionString);
                cs.UserID="master_noread"; cs.Password="master_noread";
                xml.SelectSingleNode("/configuration/connectionStrings/add[@name='OmniPosDb']").Attributes["connectionString"].Value=cs.ConnectionString;
                xml.Save(config);
                string ready=Path.Combine(dir,"ready"),go=Path.Combine(dir,"go"),result=Path.Combine(dir,"result");
                File.WriteAllText(go,"go");
                string output=Proc.Run(Path.Combine(dir,"InventoryChecks.exe"),"--master-worker read-denied "+
                    Proc.Quote(ready)+" "+Proc.Quote(go)+" "+Proc.Quote(result),dir,10000);
                Check.Benar(output.StartsWith("exit=0\r\n",StringComparison.Ordinal),output+" "+File.ReadAllText(result));
                Check.Sama("FAIL",File.ReadAllText(result),"read errors handled as technical rejection");
            }
            finally {Db.ExecServer("DROP USER IF EXISTS 'master_noread'@'%'");Directory.Delete(dir,true);}
        }
    }
}
