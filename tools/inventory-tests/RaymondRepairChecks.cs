using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OmniPos.Controls;
using OmniPos.Forms;
using OmniPos.Models;
using OmniPos.Services;

namespace InventoryChecks
{
    internal static class RaymondRepairChecks
    {
        private static PermintaanTransaksi Cart(int product, int branch, bool hold)
        {
            var p = new PermintaanTransaksi { BranchId=branch, IsHold=hold, TipeBayar="qris", PersenPajak=0m };
            p.Items.Add(new ItemKeranjang { ProductId=product, Qty=1m });
            return p;
        }

        private static Transaksi Save(User user, int product, int branch, bool hold)
        {
            var h = new TransactionService().SimpanTransaksi(user, Api.Mode(branch), Cart(product, branch, hold));
            Check.Benar(h.Berhasil, h.Pesan);
            return h.DataTransaksi;
        }

        private static void WaitSql(string pattern)
        {
            var end = DateTime.UtcNow.AddSeconds(5);
            while (DateTime.UtcNow < end)
            {
                if (Db.Bulat("SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE ID<>CONNECTION_ID() AND INFO LIKE @p", Db.P("@p", pattern)) > 0) return;
                System.Threading.Thread.Sleep(20);
            }
            throw new InvalidOperationException("Expected blocked query: " + pattern);
        }

        public static void RecipeRace()
        {
            Api.SetFlag("enable_shift", "0");
            Db.Exec("UPDATE branch_materials SET stok=10 WHERE id=1");
            var user=Api.Kasir();
            HasilTransaksi sale=null;
            using(var c=Db.Open())
            using(var tx=c.BeginTransaction())
            {
                using(var cmd=new MySqlCommand("SELECT id FROM products WHERE id=30 FOR UPDATE",c,tx)) cmd.ExecuteScalar();
                var worker=Task.Run(()=>sale=new TransactionService().SimpanTransaksi(user,Api.Mode(1),Cart(30,1,false)));
                WaitSql("%FROM products%FOR UPDATE%");
                using(var cmd=new MySqlCommand("UPDATE product_recipes SET takaran=2.50 WHERE product_id=30; UPDATE products SET hpp_manual=5 WHERE id=30",c,tx)) cmd.ExecuteNonQuery();
                tx.Commit();
                Check.Benar(worker.Wait(5000),"checkout finished");
            }
            Check.Benar(sale.Berhasil,sale.Pesan);
            Check.Sama(7.50m,Db.Angka("SELECT stok FROM branch_materials WHERE id=1"),"current recipe consumption");
            Check.Sama(5m,sale.DataTransaksi.Details[0].HppSatuan,"current HPP");
        }

        public static void Fallback()
        {
            Api.SetFlag("enable_shift","0");
            var owner=Api.Login("kasir2","kasir123");
            var manager=Api.Admin();
            var note=Save(owner,33,2,true);
            foreach(bool isVoid in new[]{false,true})
            {
                HasilTransaksi result=null;
                using(var c=Db.Open())
                {
                    using(var cmd=new MySqlCommand("SELECT GET_LOCK('repair_fallback',0)",c)) cmd.ExecuteScalar();
                    string table=isVoid ? "service_jobs" : "transactions";
                    Db.Exec("CREATE TRIGGER repair_pause BEFORE UPDATE ON "+table+" FOR EACH ROW BEGIN DO GET_LOCK('repair_fallback',10); DO RELEASE_LOCK('repair_fallback'); END");
                    var worker=Task.Run(()=> {
                        result=isVoid ? new TransactionService().VoidTransaksi(manager,note.Id) :
                            new TransactionService().LunasiHold(manager,Api.Mode(2),new PermintaanPelunasanHold {TransactionId=note.Id,TipeBayar="qris"});
                    });
                    try
                    {
                        WaitSql("%GET_LOCK%");
                        Db.SetSelectPrivilege(false);
                        using(var cmd=new MySqlCommand("SELECT RELEASE_LOCK('repair_fallback')",c)) cmd.ExecuteScalar();
                        Check.Benar(worker.Wait(5000),"write returned");
                    }
                    finally { Db.SetSelectPrivilege(true); Db.Exec("DROP TRIGGER repair_pause"); }
                }
                Check.Benar(result!=null && result.Berhasil,"committed result");
                Check.Sama(1,result.DataTransaksi.Details.Count,"persisted receipt items");
                Check.Sama(owner.Id,result.DataTransaksi.UserId,"original cashier id");
                Check.Sama(owner.NamaLengkap,result.DataTransaksi.NamaKasir,"original cashier name");
                Check.Sama(note.NomorAntreanServis,result.DataTransaksi.NomorAntreanServis,"queue number");
                Check.Sama(isVoid ? "void" : "paid",result.DataTransaksi.Status,"receipt status");
            }
        }

        public static void MemberHold()
        {
            Api.SetFlag("enable_shift","0");
            Db.Exec("INSERT INTO customers(branch_id,nama,no_telp,poin,is_active) VALUES(2,'Member Dua','08123456789',50,1)");
            int customer=Db.Bulat("SELECT id FROM customers WHERE nama='Member Dua'");
            var admin=Api.Admin();
            var p=Cart(33,2,true); p.CustomerId=customer;
            var saved=new TransactionService().SimpanTransaksi(admin,Api.Mode(2),p);
            Check.Benar(saved.Berhasil,saved.Pesan);
            using(var dialogs=new DialogPlan())
            using(var host=new Form {Width=1200,Height=800})
            using(var cashier=new UcKasir {Dock=DockStyle.Fill})
            {
                host.Controls.Add(cashier); host.Show(); cashier.AturData(admin,Api.Mode(1));
                using(var timer=new Timer {Interval=50})
                {
                    timer.Tick+=delegate {
                        foreach(Form f in Application.OpenForms)
                        {
                            var list=f as DaftarNotaForm;
                            if(list==null)continue;
                            timer.Stop(); Ui.Wajib<DataGridView>(list,"dataGridViewNota").Rows[0].Selected=true;
                            Ui.Klik(Ui.Wajib<Button>(list,"buttonBukaLunasi")); break;
                        }
                    };
                    timer.Start(); Ui.Klik(Ui.Wajib<Button>(cashier,"buttonDaftarNota"));
                }
                var selected=Ui.Wajib<ComboBox>(cashier,"comboBoxPelanggan").SelectedItem as PelangganRingkas;
                Check.Benar(selected!=null && selected.Id==customer,"held bill member selected across branches");
                Ui.Wajib<RadioButton>(cashier,"radioButtonQris").Checked=true;
                dialogs.HarapOk("Transaksi Berhasil");
                using(var timer=new Timer {Interval=50})
                {
                    timer.Tick+=delegate { foreach(Form f in Application.OpenForms) if(f is StrukPreviewForm){f.Close();break;} };
                    timer.Start(); Ui.Klik(Ui.Wajib<Button>(cashier,"buttonBayar"));
                }
            }
            Check.Sama(customer,Db.Bulat("SELECT COALESCE(customer_id,0) FROM transactions WHERE id="+saved.DataTransaksi.Id),"member persisted after settlement");
        }

        public static void Phone()
        {
            Db.Exec("INSERT INTO customers(branch_id,nama,no_telp,poin,is_active) VALUES(1,'A Alicia','081234567890',50,1),(1,'B Budi','08123456789',60,1)");
            int budi=Db.Bulat("SELECT id FROM customers WHERE nama='B Budi'");
            using(var host=new Form {Width=1200,Height=800})
            using(var cashier=new UcKasir {Dock=DockStyle.Fill})
            {
                host.Controls.Add(cashier);host.Show();cashier.AturData(Api.Kasir(),Api.Mode(1));
                var combo=Ui.Wajib<ComboBox>(cashier,"comboBoxPelanggan");
                combo.Focus();combo.Text="08123456789";
                typeof(Control).GetMethod("OnLeave",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(combo,new object[]{EventArgs.Empty});
                var selected=combo.SelectedItem as PelangganRingkas;
                Check.Benar(selected!=null && selected.Id==budi,"exact phone match wins over earlier substring");
                combo.Focus();combo.Text="081234";
                typeof(Control).GetMethod("OnLeave",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(combo,new object[]{EventArgs.Empty});
                Check.Benar(combo.SelectedItem==null,"ambiguous phone substring requires explicit cashier selection");
            }
        }

        public static void BranchInvoiceLockOrder()
        {
            Api.SetFlag("enable_shift","0");
            var cashier=Api.Kasir();
            var hold=Save(cashier,1,1,true);
            HasilTransaksi checkout=null, settlement=null;
            using(var blocker=Db.Open())
            using(var tx=blocker.BeginTransaction())
            {
                using(var cmd=new MySqlCommand("SELECT id FROM products WHERE id=1 FOR UPDATE",blocker,tx)) cmd.ExecuteScalar();
                var checkoutTask=Task.Run(()=>checkout=new TransactionService().SimpanTransaksi(cashier,Api.Mode(1),Cart(1,1,false)));
                WaitSql("%FROM products%FOR UPDATE%");
                var settlementTask=Task.Run(()=>settlement=new TransactionService().LunasiHold(cashier,Api.Mode(1),new PermintaanPelunasanHold {TransactionId=hold.Id,TipeBayar="qris"}));
                WaitSql("%FROM branches%FOR UPDATE%");
                tx.Rollback();
                Check.Benar(checkoutTask.Wait(5000),"checkout completes after product release");
                Check.Benar(settlementTask.Wait(5000),"settlement completes after branch release");
            }
            Check.Benar(checkout!=null && checkout.Berhasil,"checkout result: "+(checkout==null?"null":checkout.Pesan));
            Check.Benar(settlement!=null && settlement.Berhasil,"settlement result: "+(settlement==null?"null":settlement.Pesan));
            Check.Sama("paid",Db.Teks("SELECT status FROM transactions WHERE id="+hold.Id),"hold is paid");
            Check.Sama(2,Db.Bulat("SELECT COUNT(*) FROM transactions WHERE branch_id=1 AND status IN ('hold','paid')"),"both operations persisted once");
        }

        public static void Pages()
        {
            Api.SetFlag("enable_shift","0");
            var admin=Api.Admin();
            var note=Save(admin,33,2,true);
            Db.Exec("INSERT INTO transactions(nomor_nota,branch_id,user_id,waktu,subtotal,total_akhir,status) SELECT CONCAT('TEST-',seq),2,1,NOW(),100,100,'hold' FROM seq_1_to_200");
            Db.Exec("INSERT INTO service_jobs(transaction_id,branch_id,nomor_antrean,status,tanggal_masuk) SELECT id,2,CONCAT('S-',id),'antri',NOW() FROM transactions WHERE id<>"+note.Id);
            using(var form=new DaftarNotaForm())
            {
                form.Show();form.AturData(admin,Api.Mode(2),2);
                Ui.Wajib<NumericUpDown>(form,"numericUpDownHalaman").Value=2;
                Ui.Klik(Ui.Wajib<Button>(form,"buttonMuat"));
                var grid=Ui.Wajib<DataGridView>(form,"dataGridViewNota");
                Check.Sama(1,grid.Rows.Count,"second invoice page");
                Check.Sama(note.Id,((Transaksi)grid.Rows[0].Tag).Id,"oldest invoice reachable");
                Ui.SimpanGambar(form,Path.Combine(Ctx.ArtifactDir,"repair-invoice-page2.png"));
            }
            using(var host=new Form {Width=1200,Height=800})
            using(var service=new UcServis {Dock=DockStyle.Fill})
            {
                host.Controls.Add(service);host.Show();service.AturData(admin,Api.Mode(2));
                Ui.Wajib<NumericUpDown>(service,"numericUpDownHalaman").Value=2;
                Ui.Klik(Ui.Wajib<Button>(service,"buttonMuat"));
                var grid=Ui.Wajib<DataGridView>(service,"dataGridViewAntrean");
                Check.Sama(1,grid.Rows.Count,"second service page");
                Check.Sama(note.Id,((ServiceJob)grid.Rows[0].Tag).TransactionId,"oldest job reachable");
                Ui.SimpanGambar(host,Path.Combine(Ctx.ArtifactDir,"repair-service-page2.png"));
            }
            using(var host=new Form {Width=780,Height=650})
            using(var service=new UcServis {Dock=DockStyle.Fill})
            {
                host.Controls.Add(service);host.Show();service.AturData(admin,Api.Mode(2));
                Button reload=Ui.Wajib<Button>(service,"buttonMuat");
                Check.Benar(reload.Right<=reload.Parent.ClientSize.Width,"reload remains inside minimum shell content width");
                Ui.SimpanGambar(host,Path.Combine(Ctx.ArtifactDir,"repair-service-narrow.png"));
            }
        }

        public static void Numbers()
        {
            Api.SetFlag("enable_shift","0");
            var user=Api.Kasir();
            var note=Save(user,1,1,true);
            string prefix=note.NomorNota.Substring(0,note.NomorNota.LastIndexOf('-')+1);
            Db.Exec("UPDATE transactions SET nomor_nota=@n WHERE id=@id",Db.P("@n",prefix+"9999"),Db.P("@id",note.Id));
            Check.Sama(prefix+"10000",Save(user,1,1,true).NomorNota,"first five digit invoice");
            Check.Sama(prefix+"10001",Save(user,1,1,true).NomorNota,"next five digit invoice");
        }
    }
}
