using System;
using System.Data;
using OmniPos.Models;
using OmniPos.Services;
namespace InventoryChecks
{
    internal static class HistoryChecks
    {
        public static void DateBoundaries()
        {
            InsertMovement(new DateTime(2025, 2, 3, 0, 0, 0), "BOUND-START");
            InsertMovement(new DateTime(2025, 2, 3, 23, 59, 59), "BOUND-END");
            InsertMovement(new DateTime(2025, 2, 4, 0, 0, 0), "BOUND-NEXT");

            FilterMutasi f = Filter(new DateTime(2025, 2, 3), new DateTime(2025, 2, 3));
            int total;
            DataTable rows = Api.Service().AmbilMutasi(Api.Bm1(), f, 0, out total);
            Check.Sama(2, total, "mutasi harus memasukkan kedua batas tanggal");
            Check.Sama(2, rows.Rows.Count, "baris mutasi pada satu hari");
            Check.Sama(3, Db.Jumlah("SELECT COUNT(*) FROM stock_movements WHERE nomor_dokumen LIKE 'BOUND-%'"), "ketiga fixture tersimpan, hanya dua berada dalam filter");
        }

        public static void Pages()
        {
            for (int i = 0; i < 101; i++)
            {
                InsertMovement(new DateTime(2025, 3, 1, 0, 0, 0).AddSeconds(i), "PAGE-" + i.ToString("000"));
            }

            FilterMutasi f = Filter(new DateTime(2025, 3, 1), new DateTime(2025, 3, 1));
            int total0;
            DataTable page0 = Api.Service().AmbilMutasi(Api.Bm1(), f, 0, out total0);
            int total1;
            DataTable page1 = Api.Service().AmbilMutasi(Api.Bm1(), f, 1, out total1);
            int total2;
            DataTable page2 = Api.Service().AmbilMutasi(Api.Bm1(), f, 2, out total2);

            Check.Sama(101, total0, "total mutasi halaman pertama");
            Check.Sama(101, total1, "total mutasi halaman kedua");
            Check.Sama(101, total2, "total mutasi halaman kosong");
            Check.Sama(100, page0.Rows.Count, "baris halaman pertama");
            Check.Sama(1, page1.Rows.Count, "baris halaman kedua");
            Check.Sama(0, page2.Rows.Count, "baris halaman setelah akhir");
            Check.Benar(Convert.ToInt32(page0.Rows[0]["id"]) < Convert.ToInt32(page0.Rows[99]["id"]),
                "urutan halaman pertama waktu/id menaik");
        }

        public static void Validation()
        {
            InventoryService svc = Api.Service();
            int total;
            Check.Lempar<InvalidOperationException>(
                delegate { svc.AmbilMutasi(Api.Bm1(), Filter(DateTime.Today, DateTime.Today), -1, out total); },
                "halaman negatif harus ditolak");
            Check.Lempar<InvalidOperationException>(
                delegate { svc.AmbilMutasi(Api.Bm1(), Filter(DateTime.Today, DateTime.Today), int.MaxValue, out total); },
                "halaman yang meluap harus ditolak");
            Check.Lempar<InvalidOperationException>(
                delegate { svc.AmbilMutasi(Api.Bm1(), Filter(2, DateTime.Today, DateTime.Today), 0, out total); },
                "BM tidak boleh membaca mutasi cabang lain");
            FilterMutasi terbalik = Filter(new DateTime(2025, 4, 2), new DateTime(2025, 4, 1));
            Check.Lempar<InvalidOperationException>(
                delegate { svc.AmbilMutasi(Api.Bm1(), terbalik, 0, out total); },
                "rentang tanggal terbalik harus ditolak");
        }

        public static void ProjectionAndScope()
        {
            Db.Exec("UPDATE products SET is_active=0 WHERE id=1");
            InsertMovement(DateTime.Today, "INACTIVE");
            Db.Exec("INSERT INTO stock_movements(branch_id,tipe_item,item_id,arah,qty,stok_sebelum,stok_sesudah,sumber,user_id,waktu) VALUES(1,'material',999,'in',1,0,1,'transfer_cancel',NULL,NOW())");
            FilterMutasi f = new FilterMutasi { CabangId=1, Dari=DateTime.Today, Sampai=DateTime.Today };
            int total;
            InventoryService svc = Api.Service();
            DataTable rows = svc.AmbilMutasi(Api.Bm1(), f, 0, out total);
            Check.Sama(2, total, "inactive dan orphan tetap dalam riwayat");
            DataRow orphan = rows.Rows[1];
            Check.Mengandung(Convert.ToString(orphan["nama_item"]), "999", "identitas orphan terlihat");
            Check.Sama("transfer_cancel", Convert.ToString(orphan["sumber"]), "sumber reversal terlihat");
            Check.Benar(!string.IsNullOrEmpty(Convert.ToString(orphan["nama_user"])), "user NULL diberi penanda");
            Check.Benar(svc.AmbilPilihanRiwayat(Api.Bm1(), 1, "material").Exists(x => x.Id==999), "orphan dapat difilter");
            for (int i=0; i<55; i++) InsertMovement(DateTime.Today, "LATEST-"+i);
            DataTable latest = svc.AmbilMutasiTerbaru(Api.Bm1(),1,"restock");
            Check.Sama(50, latest.Rows.Count,"terbaru dibatasi50");
            foreach(DataRow row in latest.Rows) Check.Sama("restock",Convert.ToString(row["sumber"]),"terbaru filter source");
            Db.Exec("INSERT INTO stock_transfers(nomor_transfer,dari_branch_id,ke_branch_id,user_id,tanggal,status) VALUES('SCOPE-1',1,2,2,NOW(),'completed'),('SCOPE-2',2,3,2,NOW(),'completed')");
            DataTable transfers=svc.AmbilDaftarTransfer(Api.Bm1(),1,0,out total);
            Check.Sama(1,total,"daftar transfer hanya cabang terotorisasi");
            int hidden=Db.Bulat("SELECT id FROM stock_transfers WHERE nomor_transfer='SCOPE-2'");
            Check.Lempar<InvalidOperationException>(delegate { svc.AmbilDetailTransfer(Api.Bm1(),1,hidden); },"detail cabang lain ditolak");
            f.TipeItem="material"; f.ItemId=999; f.Sumber="transfer_cancel";
            rows=svc.AmbilMutasi(Api.Bm1(),f,0,out total);
            Check.Sama(1,total,"kombinasi tipe item sumber");
        }

        private static FilterMutasi Filter(DateTime dari, DateTime sampai)
        {
            return Filter(1, dari, sampai);
        }

        private static FilterMutasi Filter(int cabang, DateTime dari, DateTime sampai)
        {
            return new FilterMutasi
            {
                CabangId = cabang,
                TipeItem = "product",
                ItemId = 1,
                Sumber = "restock",
                Dari = dari,
                Sampai = sampai
            };
        }

        private static void InsertMovement(DateTime when, string document)
        {
            Db.Exec("INSERT INTO stock_movements (branch_id,tipe_item,item_id,arah,qty,stok_sebelum,stok_sesudah,sumber,ref_id,nomor_dokumen,keterangan,user_id,waktu) " +
                "VALUES (1,'product',1,'in',1,10,11,'restock',NULL,@d,'riwayat uji',2,@w)",
                Db.P("@d", document), Db.P("@w", when));
        }
    }
}