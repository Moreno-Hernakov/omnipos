using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OmniPos.Forms;
using OmniPos.Models;
using OmniPos.Repositories;
using OmniPos.Services;

namespace InventoryChecks
{
    internal static class BagasChecks
    {
        private static User NewCashier()
        {
            return new User { Username = "bagasprobe", NamaLengkap = "Pengguna Pengujian", Role = "cashier", BranchId = 1, IsActive = true };
        }
        private static Cabang NewBranch()
        {
            return new Cabang { NamaCabang = "Cabang Pengujian", Alamat = "Jalan Pengujian 123", NoTelp = "031123456" };
        }
        public static void StaleSessions()
        {
            foreach (string change in new[] { "is_active=0", "role='branch_manager'", "role='cashier'" })
            {
                Fixture.Reset();
                User stale = Api.Admin();
                PengaturanService settings = new PengaturanService();
                PengaturanToko toko = settings.AmbilProfilToko(); toko.NamaToko = "Tidak Boleh Tersimpan";
                Db.Exec("UPDATE users SET " + change + " WHERE id=1");
                string beforeUsers = Db.Checksum("users", "id", "role", "is_active", "nama_lengkap");
                string beforeBranches = Db.Checksum("branches", "id", "nama_cabang");
                string message;
                Check.Gagal(settings.SimpanProfilToko(toko, stale, out message), "stale shop save denied " + change);
                Check.Sama(PesanAkses.SesiTidakValid, message, "expired session result");
                Check.Gagal(new CabangService().Simpan(NewBranch(), stale, true, out message), "stale branch save denied");
                Check.Gagal(new PenggunaService().Simpan(NewCashier(), "password123", "password123", stale, out message), "stale user create denied");
                Check.Gagal(new PenggunaService().Nonaktifkan(3, stale, out message), "stale user deactivate denied");
                Check.Sama(beforeUsers, Db.Checksum("users", "id", "role", "is_active", "nama_lengkap"), "no user writes");
                Check.Sama(beforeBranches, Db.Checksum("branches", "id", "nama_cabang"), "no branch writes");
                Check.Sama("OmniPOS Uji", Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='business_name'"), "no profile writes");
            }
            Fixture.Reset();
            User fake = Api.Bm1(); fake.Role = "super_admin";
            string error;
            Check.Gagal(new PenggunaService().Simpan(NewCashier(), "password123", "password123", fake, out error), "forged role denied");
            User active = Api.Admin();
            Db.SetSelectPrivilege(false);
            try
            {
                Check.Gagal(new PenggunaService().Simpan(NewCashier(), "password123", "password123", active, out error), "verification failure denied");
                Check.Benar(!string.IsNullOrEmpty(error) && error != PesanAkses.SesiTidakValid, "technical failure is not session-expired");
            }
            finally { Db.SetSelectPrivilege(true); }
        }
        public static void MultiBranch()
        {
            string message;
            Db.Exec("UPDATE app_config SET setting_value='0' WHERE setting_key='enable_multi_branch'");
            Check.Gagal(new CabangService().Simpan(NewBranch(), Api.Admin(), true, out message), "stale true cannot bypass disabled DB flag");
            Check.Sama(3, Db.Bulat("SELECT COUNT(*) FROM branches"), "denial preserves branches");
            Db.Exec("UPDATE app_config SET setting_value='1' WHERE setting_key='enable_multi_branch'");
            Check.Benar(new CabangService().Simpan(NewBranch(), Api.Admin(), false, out message), "actual true overrides stale false: " + message);
        }
        public static void LastAdmin()
        {
            Db.Exec("INSERT INTO users(id,branch_id,username,password_hash,nama_lengkap,role,is_active) SELECT 9,1,'adminsecond',password_hash,'Admin Kedua','super_admin',1 FROM users WHERE id=1");
            User first = Api.Admin(), second = new UserRepository().CariBerdasarkanId(9);
            bool a = false, b = false; string ma = "", mb = "";
            using (ManualResetEventSlim start = new ManualResetEventSlim(false))
            {
                Task ta = Task.Run(() => { start.Wait(); a = new PenggunaService().Nonaktifkan(9, first, out ma); });
                Task tb = Task.Run(() => { start.Wait(); b = new PenggunaService().Nonaktifkan(1, second, out mb); });
                start.Set();
                DrainWorkers(ta, tb);
            }
            Console.WriteLine("LAST-ADMIN outcomes=" + a + "/" + b + " messages=" + ma + " | " + mb);
            Check.Benar(Db.Bulat("SELECT COUNT(*) FROM users WHERE role='super_admin' AND is_active=1") >= 1, "at least one active SA remains");
        }
        public static void RevokeDuringSave()
        {
            PengaturanService settings = new PengaturanService();
            PengaturanToko toko = settings.AmbilProfilToko(); toko.NamaToko = "Revoked Writer";
            User stale = Api.Admin(); bool saved = false; string message = "";
            using (MySqlConnection gate = Db.Open())
            {
                using (MySqlCommand c = new MySqlCommand("SELECT GET_LOCK('bagas_save_gate',2)", gate))
                    Check.Sama(1, Convert.ToInt32(c.ExecuteScalar()), "gate acquired");
                Db.Exec("CREATE TRIGGER bagas_save_gate BEFORE UPDATE ON app_config FOR EACH ROW BEGIN IF NEW.setting_key='business_name' THEN DO GET_LOCK('bagas_save_gate',5); DO RELEASE_LOCK('bagas_save_gate'); END IF; END");
                Task write = Task.Run(() => { saved = settings.SimpanProfilToko(toko, stale, out message); });
                Task revoke = null;
                try
                {
                    Check.Benar(SpinWait.SpinUntil(() => Db.Bulat("SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE STATE='User lock'") > 0, 4000), "writer passed auth and waits inside profile save");
                    revoke = Task.Run(() => Db.Exec("UPDATE users SET is_active=0 WHERE id=1"));
                    WaitSql("UPDATE users SET is_active=0 WHERE id=1");
                    Check.Gagal(revoke.IsCompleted, "revoker must wait for authorized writer lock");
                    using (MySqlCommand c = new MySqlCommand("SELECT RELEASE_LOCK('bagas_save_gate')", gate)) c.ExecuteScalar();
                    Check.Benar(write.Wait(5000), "writer completes after gate release");
                    Check.Benar(revoke.Wait(5000), "revoker completes after writer commits");
                }
                finally
                {
                    try
                    {
                        using (MySqlCommand c = new MySqlCommand("SELECT RELEASE_LOCK('bagas_save_gate')", gate)) c.ExecuteScalar();
                    }
                    finally
                    {
                        try { DrainWorkers(write, revoke); }
                        finally { Db.Exec("DROP TRIGGER bagas_save_gate"); }
                    }
                }
            }
            Console.WriteLine("SERIAL-WRITER saved=" + saved + " active=" + Db.Bulat("SELECT is_active FROM users WHERE id=1") + " name=" + Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='business_name'"));
            Check.Benar(saved, "writer locking actor first may commit: " + message);
            Check.Sama(0, Db.Bulat("SELECT is_active FROM users WHERE id=1"), "revocation commits afterwards");
            Check.Sama("Revoked Writer", Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='business_name'"), "serial write persists");
        }
        public static void BranchReadFailure()
        {
            User admin = Api.Admin();
            Db.SetSelectPrivilege(false);
            Db.ExecServer("GRANT SELECT ON db_uas_pos.users TO 'inventory_checks'@'%'; GRANT SELECT ON db_uas_pos.branches TO 'inventory_checks'@'%'");
            try
            {
                string message;
                Check.Gagal(new CabangService().Simpan(NewBranch(), admin, true, out message), "flag read failure returns safe failure rather than throwing");
                Check.Benar(!string.IsNullOrEmpty(message) && message != PesanAkses.SesiTidakValid, "technical error remains technical");
            }
            finally
            {
                Db.SetSelectPrivilege(true);
                Db.ExecServer("REVOKE SELECT ON db_uas_pos.users FROM 'inventory_checks'@'%'; REVOKE SELECT ON db_uas_pos.branches FROM 'inventory_checks'@'%'");
            }
            Check.Sama(3, Db.Bulat("SELECT COUNT(*) FROM branches"), "flag read fault writes no branch");
        }
        // Tunggu semua worker, termasuk bila satu fault. Jangan reset fixture saat worker masih menulis.
        // Perintah SQL tetap memakai timeout connector; cleanup tidak memotong wait lebih pendek.
        private static void DrainWorkers(params Task[] workers)
        {
            var started = new System.Collections.Generic.List<Task>();
            foreach (Task worker in workers)
                if (worker != null) started.Add(worker);
            Task.WaitAll(started.ToArray());
        }

        private static void WaitSql(string pattern)
        {
            Check.Benar(SpinWait.SpinUntil(() => Db.Bulat(
                "SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE ID<>CONNECTION_ID() AND INFO LIKE @p",
                Db.P("@p", pattern)) > 0, 4000), "expected blocked query: " + pattern);
        }

        public static void StaleTarget()
        {
            User old = new UserRepository().CariBerdasarkanId(3);
            Db.Exec("UPDATE users SET role='super_admin' WHERE id=3; UPDATE users SET role='cashier' WHERE id=1");
            using (var connection = Db.Open())
            using (var transaction = connection.BeginTransaction())
            {
                new PengaturanRepository().KunciKonfigurasi(connection, transaction);
                Check.Lempar<InvalidOperationException>(() => new UserRepository().Ubah(connection, transaction, old, null), "stale target cannot overwrite sole promoted admin");
                transaction.Rollback();
            }
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM users WHERE role='super_admin' AND is_active=1"), "sole promoted admin survives");
            string message;
            Check.Gagal(new PenggunaService().Simpan(old, "", "", new User { Id=1,Role="super_admin",IsActive=true }, out message), "revoked actor cannot apply stale target request");
            Check.Sama(PesanAkses.SesiTidakValid, message, "revoked actor rejected");
        }

        public static void SettingsInventoryLockOrder()
        {
            var user = Api.Admin(); var mode = Api.Mode(1);
            var svc = new PengaturanService(); var shop = svc.AmbilProfilToko(); shop.NamaToko="Concurrent Profile";
            bool saved=false; string message=""; HasilInventaris restock=null;
            using(var gate=Db.Open())
            {
                using(var cmd=new MySqlCommand("SELECT GET_LOCK('bagas_order',0)",gate)) cmd.ExecuteScalar();
                Db.Exec("CREATE TRIGGER bagas_order BEFORE UPDATE ON app_config FOR EACH ROW BEGIN IF NEW.setting_key='business_name' THEN DO GET_LOCK('bagas_order',8); DO RELEASE_LOCK('bagas_order'); END IF; END");
                Task settings=Task.Run(()=>saved=svc.SimpanProfilToko(shop,user,out message));
                Task stock=null;
                try
                {
                    WaitSql("%GET_LOCK('bagas_order'%");
                    stock=Task.Run(()=>restock=Api.Service().SimpanStokMasuk(user,mode,Api.Restock("product",1,1m,null,"BAGAS-ORDER","concurrent profile")));
                    WaitSql("%FOR UPDATE%");
                }
                finally
                {
                    try
                    {
                        using(var cmd=new MySqlCommand("SELECT RELEASE_LOCK('bagas_order')",gate)) cmd.ExecuteScalar();
                    }
                    finally
                    {
                        try { DrainWorkers(settings, stock); }
                        finally { Db.Exec("DROP TRIGGER bagas_order"); }
                    }
                }
            }
            Console.WriteLine("LOCK-ORDER profile="+saved+" message="+message+" stock="+(restock==null?"null":restock.Berhasil+" "+restock.Pesan));
            Check.Benar(saved,"concurrent valid profile write: "+message);
            Check.Benar(restock!=null && restock.Berhasil,"concurrent valid inventory write: "+(restock==null?"null":restock.Pesan));
            Check.Sama(11m,Db.Angka("SELECT stok FROM products WHERE id=1"),"stock applied once");
        }

        public static void CheckoutSettingsLockOrder() { CheckoutWithSettings("profile"); }
        public static void BranchCheckoutLockOrder() { CheckoutWithSettings("branch"); }
        public static void UserCheckoutLockOrder() { CheckoutWithSettings("user"); }

        private static void CheckoutWithSettings(string action)
        {
            Api.SetFlag("enable_shift", "0");
            User user = Api.Admin();
            var mode = Api.Mode(1);
            var request = new PermintaanTransaksi { BranchId = 1, TipeBayar = "qris", PersenPajak = 0m };
            request.Items.Add(new ItemKeranjang { ProductId = 1, Qty = 1m });
            var settingsService = new PengaturanService();
            var shop = settingsService.AmbilProfilToko();
            shop.NamaToko = "Checkout Concurrent Profile";
            User target = new UserRepository().CariBerdasarkanId(3);
            target.NamaLengkap = "Kasir Sesudah Edit";
            HasilTransaksi sale = null;
            bool saved = false;
            string message = "";
            using (var blocker = Db.Open())
            using (var tx = blocker.BeginTransaction())
            {
                using (var cmd = new MySqlCommand("SELECT id FROM products WHERE id=1 FOR UPDATE", blocker, tx)) cmd.ExecuteScalar();
                Task checkout = Task.Run(() => sale = new TransactionService().SimpanTransaksi(user, mode, request));
                Task settings = null;
                try
                {
                    WaitSql("%FROM products%FOR UPDATE%");
                    settings = Task.Run(() => {
                        if (action == "profile") saved = settingsService.SimpanProfilToko(shop, user, out message);
                        else if (action == "branch") saved = new CabangService().Simpan(new Cabang {
                            Id = 1, NamaCabang = "Pusat Sesudah Edit", Alamat = "Jalan Pengujian 123", NoTelp = "031123456"
                        }, user, true, out message);
                        else saved = new PenggunaService().Simpan(target, "", "", user, out message);
                    });
                    Check.Benar(SpinWait.SpinUntil(() => settings.IsCompleted || Db.Bulat(
                        "SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE ID<>CONNECTION_ID() " +
                        "AND INFO LIKE '%FOR UPDATE%' AND INFO NOT LIKE '%FROM products%' ") > 0, 4000),
                        "settings completes or waits for checkout lock");
                }
                finally
                {
                    try { tx.Rollback(); }
                    finally { DrainWorkers(checkout, settings); }
                }
            }
            Console.WriteLine("CHECKOUT-" + action + " saved=" + saved + " message=" + message +
                " sale=" + (sale == null ? "null" : sale.Berhasil + " " + sale.Pesan));
            Check.Benar(saved, "valid " + action + " alongside checkout: " + message);
            Check.Benar(sale != null && sale.Berhasil, "valid checkout alongside settings: " + (sale == null ? "null" : sale.Pesan));
            Check.Sama(9m, Db.Angka("SELECT stok FROM products WHERE id=1"), "checkout decrements stock once");
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM transactions WHERE status='paid'"), "one paid invoice");
            if (action == "profile") Check.Sama("Checkout Concurrent Profile", Db.Teks("SELECT setting_value FROM app_config WHERE setting_key='business_name'"), "profile persisted");
            if (action == "branch") Check.Sama("Pusat Sesudah Edit", Db.Teks("SELECT nama_cabang FROM branches WHERE id=1"), "branch persisted");
            if (action == "user") Check.Sama("Kasir Sesudah Edit", Db.Teks("SELECT nama_lengkap FROM users WHERE id=3"), "user persisted");
        }

        public static void CrossBranchAdmins()
        {
            foreach (bool deactivate in new[] { true, false })
            {
                Fixture.Reset();
                Db.Exec("INSERT INTO users(id,branch_id,username,password_hash,nama_lengkap,role,is_active) " +
                    "SELECT 9,2,'adminsecond',password_hash,'Admin Kedua','super_admin',1 FROM users WHERE id=1");
                User first = Api.Admin(), second = new UserRepository().CariBerdasarkanId(9);
                User targetFirst = new UserRepository().CariBerdasarkanId(1), targetSecond = new UserRepository().CariBerdasarkanId(9);
                targetFirst.Role = "cashier"; targetSecond.Role = "cashier";
                bool a = false, b = false; string ma = "", mb = "";
                using (var blocker = Db.Open())
                using (var tx = blocker.BeginTransaction())
                {
                    using (var cmd = new MySqlCommand("SELECT id FROM branches WHERE id IN (1,2) ORDER BY id FOR UPDATE", blocker, tx))
                    using (var reader = cmd.ExecuteReader()) { while (reader.Read()) { } }
                    Task ta = Task.Run(() => a = deactivate
                        ? new PenggunaService().Nonaktifkan(9, first, out ma)
                        : new PenggunaService().Simpan(targetSecond, "", "", first, out ma));
                    Task tb = Task.Run(() => b = deactivate
                        ? new PenggunaService().Nonaktifkan(1, second, out mb)
                        : new PenggunaService().Simpan(targetFirst, "", "", second, out mb));
                    try
                    {
                        Check.Benar(SpinWait.SpinUntil(() => Db.Bulat(
                            "SELECT COUNT(*) FROM information_schema.PROCESSLIST WHERE ID<>CONNECTION_ID() AND INFO LIKE '%FOR UPDATE%'") >= 2, 4000),
                            "both admin writers reach blocked lock");
                    }
                    finally
                    {
                        try { tx.Rollback(); }
                        finally { DrainWorkers(ta, tb); }
                    }
                }
                Console.WriteLine("CROSS-ADMIN deactivate=" + deactivate + " outcomes=" + a + "/" + b + " messages=" + ma + " | " + mb);
                Check.Sama(1, (a ? 1 : 0) + (b ? 1 : 0), "one revocation wins");
                Check.Sama(PesanAkses.SesiTidakValid, a ? mb : ma, "loser is revoked, not a SQL/deadlock error");
                Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM users WHERE role='super_admin' AND is_active=1"), "exactly one active admin remains");
            }
        }

        public static void FlagDisableFirst()
        {
            var user=Api.Admin(); bool saved=true; string message="";
            using(var c=Db.Open())
            using(var tx=c.BeginTransaction())
            {
                using(var cmd=new MySqlCommand("UPDATE app_config SET setting_value='0' WHERE setting_key='enable_multi_branch'",c,tx)) cmd.ExecuteNonQuery();
                Task write=Task.Run(()=>saved=new CabangService().Simpan(NewBranch(),user,true,out message));
                try { WaitSql("%FROM app_config%FOR UPDATE%"); }
                finally
                {
                    try { tx.Commit(); }
                    finally { DrainWorkers(write); }
                }
            }
            Check.Gagal(saved,"disable committing first denies new branch");
            Check.Sama(3,Db.Bulat("SELECT COUNT(*) FROM branches"),"no branch after concurrent disable");
        }

        public static void ExpiredUi()
        {
            foreach(string action in new[]{"shop","branch","user","disable","technical"})
            {
                Fixture.Reset();
                using (DialogPlan dialogs = new DialogPlan())
                using (MainForm form = new MainForm())
                {
                    form.Pengguna = Api.Admin(); form.Show(); Ui.Pump(50);
                    bool shop=action=="shop" || action=="technical";
                    Ui.Klik(Ui.MenuButton(form, shop ? "pengaturan-toko" : "pengaturan-pengguna")); Ui.Pump(50);
                    string button="buttonSimpan";
                    if(action=="branch")
                    {
                        Ui.Wajib<TextBox>(form,"textBoxNamaCabang").Text="Cabang Pengujian";
                        Ui.Wajib<TextBox>(form,"textBoxAlamatCabang").Text="Jalan Pengujian 123";
                        Ui.Wajib<TextBox>(form,"textBoxTeleponCabang").Text="031123456";
                        button="buttonSimpanCabang";
                    }
                    if(action=="user" || action=="disable")
                    {
                        var grid=Ui.Wajib<DataGridView>(form,"gridPengguna");
                        ((TabControl)grid.Parent.Parent).SelectedTab=(TabPage)grid.Parent;
                        grid.CurrentCell=grid.Rows[2].Cells[0]; grid.Rows[2].Selected=true; Ui.Pump(50);
                        button=action=="user" ? "buttonSimpanPengguna" : "buttonNonaktifkan";
                    }
                    Ui.SimpanGambar(form, Path.Combine(Ctx.ArtifactDir,"bagas-settings-"+action+".png"));
                    if(action=="technical") Db.SetSelectPrivilege(false);
                    else Db.Exec("UPDATE users SET role='cashier' WHERE id=1");
                    try
                    {
                        if(action=="disable") dialogs.HarapYa("Nonaktifkan Pengguna");
                        dialogs.HarapOk(action=="technical" ? "Profil Toko" : "Sesi Berakhir");
                        Ui.Klik(Ui.Wajib<Button>(form,button)); Ui.Pump(60);
                        Check.Sama(0, dialogs.TidakDikenal.Count, "no unexpected errors for "+action);
                        Check.Sama(action=="disable" ? 2 : 1, dialogs.Seen.Count, "one notification (+optional confirmation) "+action);
                        Check.Benar((action!="technical") == (form.IsDisposed && form.KeluarKarenaLogout), "logout only for invalid session "+action);
                        Console.WriteLine("UI-"+action+" dialogs="+string.Join(" || ",dialogs.Seen));
                    }
                    finally { if(action=="technical") Db.SetSelectPrivilege(true); }
                }
            }
        }
    }
}
