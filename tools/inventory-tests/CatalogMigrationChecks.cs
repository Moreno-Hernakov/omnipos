using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Globalization;

namespace InventoryChecks
{
    internal static class CatalogMigrationChecks
    {
        private static void Baseline(){Db.LoadT22();Fixture.ResetT22();}
        private static string Csv(string rows)
        {
            string file=Path.Combine(Ctx.WorkDir,"catalog-"+Guid.NewGuid().ToString("N")+".csv");
            File.WriteAllText(file,"product_id,sku,nama_barang\n"+rows);return file;
        }
        private static string ValidCsv(){return Csv("1,AIR-600,Air Mineral 600 ml\n10,AIR-600,Air Mineral 600 ml\n2,OTHER-PCS,Barang lain\n11,OTHER-PCS,Barang lain");}
        private static string Run(string csv,bool apply,string backup=null,string config=null)
        {
            string script=Path.Combine(Ctx.RootDir,"database","migrations","002_product_catalog.ps1");
            string args="-NoProfile -ExecutionPolicy Bypass -File "+Proc.Quote(script)+" -ConfigPath "+Proc.Quote(config??Ctx.ConfigPath);
            if(csv!=null)args+=" -MappingCsv "+Proc.Quote(csv);
            if(apply)
            {
                if(backup==null){backup=Path.Combine(Ctx.WorkDir,"catalog-backup-confirmation.txt");File.WriteAllText(backup,"TEMP confirmation, not proof of backup restore");}
                args+=" -Apply -BackupPath "+Proc.Quote(backup);
            }
            return Proc.Run("powershell.exe",args,Ctx.RootDir,20000);
        }
        private static void Exit(string output,int code){Check.Benar(output.StartsWith("exit="+code+"\r\n",StringComparison.Ordinal),output);}
        private static int CatalogColumns(){return Db.Jumlah("SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND COLUMN_NAME='catalog_product_id'");}
        private static Dictionary<string,string> Snapshot()
        {
            Dictionary<string,string> result=new Dictionary<string,string>();
            foreach(DataRow row in Db.Tabel("SELECT TABLE_NAME FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME<>'product_catalog'").Rows)
            {
                string table=Convert.ToString(row[0]);List<string> cols=new List<string>();
                foreach(DataRow c in Db.Tabel("SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=@t AND COLUMN_NAME<>'catalog_product_id' ORDER BY ORDINAL_POSITION",Db.P("@t",table)).Rows)cols.Add(Convert.ToString(c[0]));
                result[table]=Db.Checksum(table,cols.ToArray());
            }
            Check.Sama(16,result.Count,"all old tables snapshot");return result;
        }
        private static void Same(Dictionary<string,string> before){Dictionary<string,string> after=Snapshot();foreach(var p in before)Check.Sama(p.Value,after[p.Key],"preserve "+p.Key);}
        public static void Preview(){Baseline();var before=Snapshot();Exit(Run(ValidCsv(),false),0);Check.Sama(0,CatalogColumns(),"preview no DDL");Same(before);}
        public static void ApplyPreserves(){Baseline();var before=Snapshot();Exit(Run(ValidCsv(),true),0);Check.Sama(2,CatalogColumns(),"both identity columns");Check.Sama(2,Db.Jumlah("SELECT COUNT(*) FROM product_catalog"),"two identities explicit");Check.Sama(Db.Bulat("SELECT catalog_product_id FROM products WHERE id=1"),Db.Bulat("SELECT catalog_product_id FROM products WHERE id=10"),"same physical identity");Same(before);}
        public static void Rerun(){Baseline();string csv=ValidCsv();Exit(Run(csv,true),0);var before=Snapshot();Exit(Run(csv,true),0);Check.Sama(2,Db.Jumlah("SELECT COUNT(*) FROM product_catalog"),"rerun no duplicates");Exit(Run(Csv("1,DIFFERENT,Barang lain"),true),1);Same(before);}
        private static void Pending(int target,string status)
        {
            Db.Exec("INSERT INTO stock_transfers(id,nomor_transfer,dari_branch_id,ke_branch_id,user_id,tanggal,status) VALUES(1,'OLD-PENDING',1,2,2,'2026-01-01',@s)",Db.P("@s",status));
            Db.Exec("INSERT INTO stock_transfer_details(transfer_id,tipe_item,item_id,tujuan_product_id,qty) VALUES(1,'product',1,@t,2)",Db.P("@t",target));
            Db.Exec("UPDATE products SET stok=8 WHERE id=1");
            Db.Exec("INSERT INTO stock_movements(branch_id,tipe_item,item_id,arah,qty,stok_sebelum,stok_sesudah,sumber,ref_id,nomor_dokumen,user_id,waktu) VALUES(1,'product',1,'out',2,10,8,'transfer_out',1,'OLD-PENDING',2,'2026-01-01')");
        }
        public static void PendingMapping()
        {
            Baseline();Pending(10,"pending");var before=Snapshot();Exit(Run(null,false),1);Check.Sama(0,CatalogColumns(),"unmapped pending blocked before DDL");
            Exit(Run(ValidCsv(),true),0);Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM stock_transfer_details WHERE catalog_product_id IS NOT NULL"),"pending snapshot filled");Same(before);
            Baseline();Pending(11,"pending");Exit(Run(ValidCsv(),true),1);Check.Sama(0,CatalogColumns(),"wrong physical pending blocked before DDL");
            Baseline();Pending(10,"pending");Db.Exec("UPDATE stock_movements SET qty=3 WHERE ref_id=1");Exit(Run(ValidCsv(),false),1);Check.Sama(0,CatalogColumns(),"bad ledger blocked");
        }
        public static void CsvRejections()
        {
            Baseline();var before=Snapshot();
            foreach(string rows in new[]{"1,AIR,Air\n1,AIR,Air","999,AIR,Air","30,AIR,Air","1,AIR,Air\n2,AIR,Air","1,AIR,Air\n10,AIR,Different","1,BAD SPACE,Air","0,AIR,Air"})
            {Exit(Run(Csv(rows),true),1);Check.Sama(0,CatalogColumns(),"bad CSV no DDL");Same(before);}
            string malformed=Csv("");File.WriteAllText(malformed,"id,sku,name\n1,AIR,Air");Exit(Run(malformed,false),1);
            string empty=Path.Combine(Ctx.WorkDir,"empty-backup");File.WriteAllText(empty,"");Exit(Run(ValidCsv(),true,empty),1);Check.Sama(0,CatalogColumns(),"empty backup rejected before DDL");
        }
        public static void PartialSchema()
        {
            Baseline();Db.Exec("ALTER TABLE products ADD COLUMN catalog_product_id INT NULL AFTER category_id");Exit(Run(ValidCsv(),true),1);Check.Sama(1,CatalogColumns(),"partial not repaired silently");
            Baseline();Exit(Run(ValidCsv(),true),0);Db.Exec("ALTER TABLE products ADD INDEX ix_branch_for_fixture(branch_id)");Db.Exec("ALTER TABLE products DROP INDEX uk_product_branch_catalog");Exit(Run(ValidCsv(),false),1);
            Baseline();Exit(Run(ValidCsv(),true),0);Db.Exec("ALTER TABLE product_catalog MODIFY sku VARCHAR(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci NOT NULL");Exit(Run(ValidCsv(),false),1);
        }
        public static void DdlPrivilegeFailure()
        {
            Baseline();Db.ExecServer("CREATE USER 'catalog_noalter'@'%' IDENTIFIED BY 'catalog_noalter'");
            try
            {
                Db.ExecServer("GRANT SELECT,CREATE,INSERT,UPDATE ON db_uas_pos.* TO 'catalog_noalter'@'%'");
                string dir=Path.Combine(Ctx.WorkDir,"catalog-noalter");Directory.CreateDirectory(dir);
                foreach(string file in Directory.GetFiles(AppDomain.CurrentDomain.BaseDirectory))File.Copy(file,Path.Combine(dir,Path.GetFileName(file)),true);
                string config=Path.Combine(dir,"InventoryChecks.exe.config");System.Xml.XmlDocument xml=new System.Xml.XmlDocument();xml.Load(config);
                var cs=new MySql.Data.MySqlClient.MySqlConnectionStringBuilder(Ctx.ConnectionString);cs.UserID="catalog_noalter";cs.Password="catalog_noalter";
                xml.SelectSingleNode("/configuration/connectionStrings/add[@name='OmniPosDb']").Attributes["connectionString"].Value=cs.ConnectionString;xml.Save(config);
                var before=Snapshot();string output=Run(ValidCsv(),true,null,config);Exit(output,1);Check.Mengandung(output,"DDL produk","reports exact failed stage");Same(before);
                Check.Sama(0,CatalogColumns(),"no product fields after denied ALTER");Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='product_catalog'"),"DDL partial table exists");Exit(Run(ValidCsv(),false),1);
            }
            finally{Db.ExecServer("DROP USER IF EXISTS 'catalog_noalter'@'%'");}
        }
        public static void LegacyFinalNull(){Baseline();Pending(11,"completed");var before=Snapshot();Exit(Run(ValidCsv(),true),0);Check.Sama(1,Db.Jumlah("SELECT COUNT(*) FROM stock_transfer_details WHERE catalog_product_id IS NULL"),"legacy finalized snapshot remains NULL");Same(before);}
        public static void MissingPendingMaterial()
        {
            Baseline();Pending(10,"pending");
            Db.Exec("UPDATE stock_transfer_details SET tipe_item='material',item_id=999,tujuan_product_id=NULL");
            Db.Exec("UPDATE stock_movements SET tipe_item='material',item_id=999");
            Exit(Run(ValidCsv(),false),1);Check.Sama(0,CatalogColumns(),"missing material blocks before DDL");
        }
        public static void FractionalPendingLedger()
        {
            Baseline();Pending(10,"pending");
            Db.Exec("UPDATE stock_movements SET stok_sebelum=10.50,stok_sesudah=8.50");
            Exit(Run(ValidCsv(),false),1);Check.Sama(0,CatalogColumns(),"fractional retail ledger blocks before DDL");
        }
        public static void ForeignSchemaConstraint()
        {
            Baseline();Exit(Run(ValidCsv(),true),0);
            Db.ExecServer("CREATE DATABASE IF NOT EXISTS catalog_wrong_fk; CREATE TABLE catalog_wrong_fk.product_catalog(id INT PRIMARY KEY) ENGINE=InnoDB; INSERT INTO catalog_wrong_fk.product_catalog SELECT id FROM db_uas_pos.product_catalog");
            Db.ExecServer("GRANT REFERENCES ON catalog_wrong_fk.* TO 'inventory_checks'@'%'");
            try
            {
                Db.Exec("ALTER TABLE products DROP FOREIGN KEY fk_product_catalog");
                Db.Exec("ALTER TABLE products ADD CONSTRAINT fk_product_catalog FOREIGN KEY(catalog_product_id) REFERENCES catalog_wrong_fk.product_catalog(id) ON DELETE RESTRICT");
                Exit(Run(ValidCsv(),false),1);
                Db.Exec("ALTER TABLE products DROP FOREIGN KEY fk_product_catalog");
                Db.Exec("ALTER TABLE products ADD CONSTRAINT fk_product_catalog FOREIGN KEY(catalog_product_id) REFERENCES db_uas_pos.product_catalog(id) ON DELETE RESTRICT ON UPDATE CASCADE");
                Exit(Run(ValidCsv(),false),1);
            }
            finally
            {
                Db.Exec("ALTER TABLE products DROP FOREIGN KEY fk_product_catalog");
                Db.ExecServer("DROP DATABASE catalog_wrong_fk");
            }
        }
    }
}
