using System;
using System.Collections.Generic;
using OmniPos.Models;
using OmniPos.Services;

namespace InventoryChecks
{
    internal static class CustomerChecks
    {
        public static void ReadScopeSearch()
        {
            PelangganService service = new PelangganService();
            string pesan;
            User admin = Api.Admin();
            List<Pelanggan> all = service.AmbilDaftar(admin, 1, false, "Pelanggan Uji", out pesan);
            Check.Sama("", pesan, "admin list has no error");
            Check.Benar(all.Exists(p => p.Nama == "Pelanggan Uji"), "name search finds active seed customer");
            List<Pelanggan> own = service.AmbilDaftar(Api.Bm1(), 2, false, "081", out pesan);
            Check.Benar(own.Count == 1 && own[0].BranchId == 1, "BM list is forced to live branch");
            Db.Exec("UPDATE customers SET is_active=0 WHERE id=1");
            List<Pelanggan> active = service.AmbilDaftar(admin, 1, false, "Pelanggan Uji", out pesan);
            List<Pelanggan> inactive = service.AmbilDaftar(admin, 1, true, "Pelanggan Uji", out pesan);
            Check.Sama(0, active.Count, "inactive hidden by default");
            Check.Sama(1, inactive.Count, "inactive included when requested");
        }

        public static void ValidationAndCrud()
        {
            PelangganService service = new PelangganService();
            User admin = Api.Admin();
            HasilOperasi result = service.Simpan(admin, new Pelanggan {
                BranchId=1, Nama="  Pelanggan Baru  ", NoTelp="", Email="", Poin=0, IsActive=true });
            Check.Benar(result.Berhasil, result.Pesan);
            Check.Sama("Pelanggan Baru", Db.Teks("SELECT nama FROM customers WHERE id=" + result.IdBaru), "name trimmed");
            Check.Benar(Db.Scalar("SELECT no_telp FROM customers WHERE id=@id", Db.P("@id", result.IdBaru)) == DBNull.Value,
                "blank phone stored as NULL");
            Check.Gagal(service.Simpan(admin, new Pelanggan { BranchId=1, Nama="Invalid", Email="not-email", IsActive=true }).Berhasil,
                "malformed nonblank email rejected");
            Check.Gagal(service.Simpan(admin, new Pelanggan { BranchId=1, Nama="Invalid", Poin=-1, IsActive=true }).Berhasil,
                "negative points rejected");
            Check.Gagal(service.Simpan(admin, new Pelanggan { BranchId=1, Nama=new string('x',101), IsActive=true }).Berhasil,
                "oversized name rejected");
            Check.Gagal(service.Simpan(admin, new Pelanggan { BranchId=1, Nama="Phone too long", NoTelp=new string('1',21), IsActive=true }).Berhasil,
                "oversized phone rejected");
            Check.Gagal(service.Simpan(admin, new Pelanggan { BranchId=1, Nama="Email too long", Email=new string('a',101), IsActive=true }).Berhasil,
                "oversized email rejected");
            result = service.Simpan(admin, new Pelanggan { Id=result.IdBaru, BranchId=1, Nama="Pelanggan Diubah",
                Email="valid@example.com", Poin=7, IsActive=true });
            Check.Benar(result.Berhasil, result.Pesan);
            Check.Sama(7, Db.Bulat("SELECT poin FROM customers WHERE id=" + result.IdBaru), "admin points saved");
            Check.Benar(service.Nonaktifkan(admin, result.IdBaru).Berhasil, "deactivate succeeds");
            Check.Sama(0, Db.Bulat("SELECT is_active FROM customers WHERE id=" + result.IdBaru), "deactivate writes inactive");
        }

        public static void RoleAndBranchAuthorization()
        {
            PelangganService service = new PelangganService();
            User cashier = Api.Kasir();
            HasilOperasi created = service.Simpan(cashier, new Pelanggan {
                BranchId=2, Nama="Pelanggan Kasir", Poin=0, IsActive=true });
            Check.Benar(created.Berhasil, created.Pesan);
            Check.Sama(1, Db.Bulat("SELECT branch_id FROM customers WHERE id=" + created.IdBaru),
                "cashier cannot forge branch id");
            Check.Gagal(service.Simpan(cashier, new Pelanggan { BranchId=1, Nama="Poin Palsu", Poin=10, IsActive=true }).Berhasil,
                "cashier cannot create points");
            HasilOperasi pointEdit = service.Simpan(cashier, new Pelanggan { Id=1, BranchId=1, Nama="Pelanggan Uji",
                NoTelp="081", Email="uji@example.com", Poin=5, IsActive=true });
            Check.Gagal(pointEdit.Berhasil, "cashier cannot change points");
            Check.Sama(0, Db.Bulat("SELECT poin FROM customers WHERE id=1"), "denied cashier point write leaves row unchanged");
            User forged = Api.Bm1(); forged.Role="super_admin"; forged.BranchId=2;
            List<Pelanggan> denied = service.AmbilDaftar(forged, 2, true, "", out string pesan);
            Check.Benar(denied.TrueForAll(p => p.BranchId == 1), "forged BM role does not expose branch 2");
            HasilOperasi adminCrossBranch = service.Simpan(Api.Admin(), new Pelanggan {
                BranchId=2, Nama="Pelanggan Cabang Dua", Poin=0, IsActive=true });
            Check.Benar(adminCrossBranch.Berhasil, adminCrossBranch.Pesan);
            Check.Sama(2, Db.Bulat("SELECT branch_id FROM customers WHERE id=" + adminCrossBranch.IdBaru),
                "super admin may manage a selected different branch");
            Check.Gagal(service.Simpan(Api.Admin(), new Pelanggan { Id=adminCrossBranch.IdBaru, BranchId=1,
                Nama="Pelanggan Cabang Dipindah", Poin=0, IsActive=true }).Berhasil,
                "editing customer cannot move it to another branch");
            Check.Sama(2, Db.Bulat("SELECT branch_id FROM customers WHERE id=" + adminCrossBranch.IdBaru),
                "rejected branch move preserves branch");
            Db.Exec("UPDATE users SET is_active=0 WHERE id=3");
            Check.Gagal(service.Simpan(cashier, new Pelanggan { BranchId=1, Nama="Nonaktif", IsActive=true }).Berhasil,
                "inactive actor denied");
        }

        public static void DeleteLinkedCustomer()
        {
            Db.Exec("INSERT INTO transactions (id,nomor_nota,branch_id,user_id,customer_id,waktu,subtotal,diskon,pajak,total_akhir,uang_bayar,kembalian,tipe_bayar,status) " +
                "VALUES (501,'CUSTOMER-DELETE-TEST',1,1,1,NOW(),0,0,0,0,0,0,'cash','paid')");
            HasilOperasi result = new PelangganService().Hapus(Api.Admin(), 1);
            Check.Benar(result.Berhasil, result.Pesan);
            Check.Sama(1, Db.Bulat("SELECT COUNT(*) FROM transactions WHERE id=501"), "old transaction retained");
            Check.Benar(Db.Scalar("SELECT customer_id FROM transactions WHERE id=501") == DBNull.Value,
                "customer FK set NULL on delete");
        }
    }
}
