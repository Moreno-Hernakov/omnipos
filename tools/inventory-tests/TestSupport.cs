using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using OmniPos.Models;
using OmniPos.Repositories;
using OmniPos.Services;

namespace InventoryChecks
{
    internal static class Ctx
    {
        public static string RootDir;
        public static string SchemaV1;
        public static string SchemaNew;
        public static string MigrationScript;
        public static string ConfigPath;
        public static string EngineRoot;
        public static int Port;
        public static string ArtifactDir;
        public static string WorkDir;
        public static string ExePath;
        public static string CurrentCase;
        public static string Group;
        public static string Case;
        public static readonly string ConnectionName = "OmniPosDb";

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings s = ConfigurationManager.ConnectionStrings[ConnectionName];
                if (s == null)
                {
                    throw new InvalidOperationException("Connection string OmniPosDb tidak ditemukan pada config runner.");
                }
                return s.ConnectionString;
            }
        }

        public static string ServerConnectionString
        {
            get
            {
                MySqlConnectionStringBuilder b = new MySqlConnectionStringBuilder(ConnectionString);
                if (b.Server != "127.0.0.1" || Ctx.Port <= 0 || b.Port != (uint)Ctx.Port)
                    throw new InvalidOperationException("Privileged fixture connection requires the runner's loopback TEMP port.");
                b.Database = "";
                b.UserID = "root";
                b.Password = "";
                b.Pooling = false;
                return b.ConnectionString;
            }
        }
    }

    internal static class Check
    {
        public static void Sama(decimal expected, decimal actual, string pesan)
        {
            if (expected != actual)
            {
                throw new InvalidOperationException(pesan + ": actual " + actual.ToString(CultureInfo.InvariantCulture) +
                    " != expected " + expected.ToString(CultureInfo.InvariantCulture));
            }
        }

        public static void Sama(int expected, int actual, string pesan)
        {
            if (expected != actual)
            {
                throw new InvalidOperationException(pesan + ": actual " + actual + " != expected " + expected);
            }
        }

        public static void Sama(string expected, string actual, string pesan)
        {
            if (!string.Equals(expected, actual, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(pesan + ": actual '" + actual + "' != expected '" + expected + "'");
            }
        }

        public static void Benar(bool kondisi, string pesan)
        {
            if (!kondisi)
            {
                throw new InvalidOperationException(pesan);
            }
        }

        public static void Gagal(bool berhasil, string pesan)
        {
            if (berhasil)
            {
                throw new InvalidOperationException(pesan + " (operasi seharusnya ditolak)");
            }
        }

        public static void Mengandung(string teks, string bagian, string pesan)
        {
            if (teks == null || teks.IndexOf(bagian, StringComparison.OrdinalIgnoreCase) < 0)
            {
                throw new InvalidOperationException(pesan + ": '" + teks + "' tidak memuat '" + bagian + "'");
            }
        }

        public static T Lempar<T>(Action aksi, string pesan) where T : Exception
        {
            try
            {
                aksi();
            }
            catch (T ex)
            {
                return ex;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(pesan + ": jenis exception salah " + ex.GetType().Name + " - " + ex.Message, ex);
            }

            throw new InvalidOperationException(pesan + ": tidak ada exception");
        }
    }

    internal static class Db
    {
        public static MySqlConnection Open()
        {
            MySqlConnection k = new MySqlConnection(Ctx.ConnectionString);
            k.Open();
            return k;
        }

        public static MySqlConnection OpenServer()
        {
            MySqlConnection k = new MySqlConnection(Ctx.ServerConnectionString);
            k.Open();
            return k;
        }

        public static void Exec(string sql, params MySqlParameter[] ps)
        {
            using (MySqlConnection k = Open())
            using (MySqlCommand c = new MySqlCommand(sql, k))
            {
                Tambah(c, ps);
                c.ExecuteNonQuery();
            }
        }

        public static void ExecServer(string sql, params MySqlParameter[] ps)
        {
            using (MySqlConnection k = OpenServer())
            using (MySqlCommand c = new MySqlCommand(sql, k))
            {
                Tambah(c, ps);
                c.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params MySqlParameter[] ps)
        {
            using (MySqlConnection k = Open())
            using (MySqlCommand c = new MySqlCommand(sql, k))
            {
                Tambah(c, ps);
                return c.ExecuteScalar();
            }
        }

        public static decimal Angka(string sql, params MySqlParameter[] ps)
        {
            object v = Scalar(sql, ps);
            if (v == null || v == DBNull.Value)
            {
                throw new InvalidOperationException("Scalar NULL untuk: " + sql);
            }
            return Convert.ToDecimal(v, CultureInfo.InvariantCulture);
        }

        public static int Bulat(string sql, params MySqlParameter[] ps)
        {
            object v = Scalar(sql, ps);
            if (v == null || v == DBNull.Value)
            {
                throw new InvalidOperationException("Scalar NULL untuk: " + sql);
            }
            return Convert.ToInt32(v, CultureInfo.InvariantCulture);
        }

        public static string Teks(string sql, params MySqlParameter[] ps)
        {
            object v = Scalar(sql, ps);
            return v == null || v == DBNull.Value ? null : Convert.ToString(v, CultureInfo.InvariantCulture);
        }

        public static DataTable Tabel(string sql, params MySqlParameter[] ps)
        {
            using (MySqlConnection k = Open())
            using (MySqlCommand c = new MySqlCommand(sql, k))
            using (MySqlDataAdapter a = new MySqlDataAdapter(c))
            {
                Tambah(c, ps);
                DataTable t = new DataTable();
                a.Fill(t);
                return t;
            }
        }

        public static void Batch(string sql)
        {
            using (MySqlConnection k = Open())
            {
                MySqlScript s = new MySqlScript(k, sql);
                s.Execute();
            }
        }

        public static void BatchServer(string sql)
        {
            using (MySqlConnection k = OpenServer())
            {
                MySqlScript s = new MySqlScript(k, sql);
                s.Execute();
            }
        }
        public static void SetSelectPrivilege(bool enabled)
        {
            string account = Teks("SELECT CURRENT_USER()");
            int at = account == null ? -1 : account.LastIndexOf('@');
            if (at <= 0 || at == account.Length - 1)
                throw new InvalidOperationException("CURRENT_USER tidak berbentuk user@host: " + account);
            string user = account.Substring(0, at).Replace("'", "''");
            string host = account.Substring(at + 1).Replace("'", "''");
            string verb = enabled ? "GRANT SELECT ON" : "REVOKE SELECT ON";
            ExecServer(verb + " `db_uas_pos`.* " + (enabled ? "TO " : "FROM ") +
                "'" + user + "'@'" + host + "'");
        }

        public static void ImportFile(string path)
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException("Skrip SQL tidak ditemukan", path);
            }
            BatchServer(File.ReadAllText(path));
        }

        public static void DropDatabase()
        {
            BatchServer("DROP DATABASE IF EXISTS `db_uas_pos`; CREATE DATABASE `db_uas_pos` CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;");
        }

        public static void LoadV1()
        {
            DropDatabase();
            ImportFile(Ctx.SchemaV1);
        }

        public static void LoadNew()
        {
            DropDatabase();
            ImportFile(Ctx.SchemaNew);
        }

        public static void LoadT22()
        {
            DropDatabase();
            ImportFile(Path.Combine(Ctx.RootDir,"tools","inventory-tests","fixtures","schema-t22-before-catalog.sql"));
        }
        public static decimal SaldoProduk(int id)
        {
            return Angka("SELECT stok FROM products WHERE id=@id", P("@id", id));
        }

        public static decimal HargaBahan(int id)
        {
            return Angka("SELECT harga_beli_satuan FROM raw_materials WHERE id=@id", P("@id", id));
        }

        public static decimal Hpp(int produkId)
        {
            return Angka("SELECT hpp_manual FROM products WHERE id=@id", P("@id", produkId));
        }

        public static decimal SaldoBahan(int cabang, int bahan)
        {
            object v = Scalar("SELECT stok FROM branch_materials WHERE branch_id=@c AND raw_material_id=@b",
                P("@c", cabang), P("@b", bahan));
            if (v == null || v == DBNull.Value)
            {
                return -1m;
            }
            return Convert.ToDecimal(v, CultureInfo.InvariantCulture);
        }

        public static bool AdaSaldoBahan(int cabang, int bahan)
        {
            return Bulat("SELECT COUNT(*) FROM branch_materials WHERE branch_id=@c AND raw_material_id=@b",
                P("@c", cabang), P("@b", bahan)) == 1;
        }

        public static string StatusTransfer(int id)
        {
            return Teks("SELECT status FROM stock_transfers WHERE id=@id", P("@id", id));
        }

        public static int Jumlah(string sql, params MySqlParameter[] ps)
        {
            return Bulat(sql, ps);
        }

        public static int JumlahLedger(string sumber, int cabang, string tipe, int item)
        {
            return Bulat("SELECT COUNT(*) FROM stock_movements WHERE sumber=@s AND branch_id=@c AND tipe_item=@t AND item_id=@i",
                P("@s", sumber), P("@c", cabang), P("@t", tipe), P("@i", item));
        }

        public static int JumlahLedgerRef(string sumber, int refId)
        {
            return Bulat("SELECT COUNT(*) FROM stock_movements WHERE sumber=@s AND ref_id=@r",
                P("@s", sumber), P("@r", refId));
        }

        public static DataRow Ledger(string sumber, int cabang, string tipe, int item)
        {
            DataTable t = Tabel(
                "SELECT id,branch_id,tipe_item,item_id,arah,qty,stok_sebelum,stok_sesudah,sumber,ref_id," +
                "nomor_dokumen,keterangan,user_id,waktu FROM stock_movements " +
                "WHERE sumber=@s AND branch_id=@c AND tipe_item=@t AND item_id=@i ORDER BY id DESC LIMIT 1",
                P("@s", sumber), P("@c", cabang), P("@t", tipe), P("@i", item));
            Check.Sama(1, t.Rows.Count, "ledger " + sumber + " " + tipe + "#" + item + " harus ada");
            return t.Rows[0];
        }

        public static void TidakAdaLedger(string sumber, int cabang, string tipe, int item)
        {
            Check.Sama(0, JumlahLedger(sumber, cabang, tipe, item), "ledger " + sumber + " tidak boleh ada");
        }

        public static string Checksum(string table, params string[] columns)
        {
            StringBuilder sql = new StringBuilder("SELECT ");
            for (int i = 0; i < columns.Length; i++)
            {
                if (i > 0) sql.Append(",");
                sql.Append("`").Append(columns[i]).Append("`");
            }
            sql.Append(" FROM `").Append(table).Append("` ORDER BY id");

            DataTable t = Tabel(sql.ToString());
            using (SHA256 sha = SHA256.Create())
            using (MemoryStream ms = new MemoryStream())
            {
                foreach (DataRow r in t.Rows)
                {
                    for (int i = 0; i < t.Columns.Count; i++)
                    {
                        object v = r[i];
                        string s = v == null || v == DBNull.Value ? "<NULL>" : Convert.ToString(v, CultureInfo.InvariantCulture);
                        byte[] b = Encoding.UTF8.GetBytes(s);
                        ms.Write(b, 0, b.Length);
                        ms.WriteByte(0x1f);
                    }
                    ms.WriteByte(0x1e);
                }
                ms.Position = 0;
                return BitConverter.ToString(sha.ComputeHash(ms)).Replace("-", "");
            }
        }

        public static MySqlParameter P(string name, object value)
        {
            return new MySqlParameter(name, value == null ? (object)DBNull.Value : value);
        }

        private static void Tambah(MySqlCommand c, MySqlParameter[] ps)
        {
            if (ps != null)
            {
                foreach (MySqlParameter p in ps)
                {
                    c.Parameters.Add(p);
                }
            }
        }
    }

    internal static class Fixture
    {
        public static void ResetT22() { Db.Batch(FixtureSql); }

        public static void Reset()
        {
            ResetT22();
            Db.Exec("DELETE FROM product_catalog");
            Db.Exec("INSERT INTO product_catalog(id,sku,nama_barang) VALUES(101,'AIR-600','Air Mineral 600 ml')," +
                "(102,'OTHER-PCS','Barang Lain'),(103,'OFF-SOURCE','Sumber nonaktif'),(104,'OFF-TARGET','Tujuan nonaktif')");
            Db.Exec("UPDATE products SET catalog_product_id=CASE id WHEN 1 THEN 101 WHEN 10 THEN 101 WHEN 20 THEN 101 " +
                "WHEN 2 THEN 102 WHEN 11 THEN 102 WHEN 32 THEN 103 WHEN 34 THEN 104 END WHERE tipe='retail'");
        }

        private const string FixtureSql = @"
SET FOREIGN_KEY_CHECKS=0;
TRUNCATE TABLE stock_movements;
TRUNCATE TABLE stock_transfer_details;
TRUNCATE TABLE stock_transfers;
TRUNCATE TABLE transaction_details;
TRUNCATE TABLE transactions;
TRUNCATE TABLE service_jobs;
TRUNCATE TABLE shifts;
TRUNCATE TABLE product_recipes;
TRUNCATE TABLE branch_materials;
TRUNCATE TABLE products;
TRUNCATE TABLE raw_materials;
TRUNCATE TABLE customers;
TRUNCATE TABLE users;
TRUNCATE TABLE categories;
TRUNCATE TABLE branches;
TRUNCATE TABLE app_config;
SET FOREIGN_KEY_CHECKS=1;

INSERT INTO app_config (id, setting_key, setting_value) VALUES
(1,'is_onboarded','1'),
(2,'business_name','OmniPOS Uji'),
(3,'business_address','Alamat Uji'),
(4,'business_phone','031-000'),
(5,'enable_retail','1'),
(6,'enable_fnb','1'),
(7,'enable_recipe_bom','1'),
(8,'enable_service','1'),
(9,'enable_multi_branch','1'),
(10,'enable_shift','1'),
(11,'tax_percentage','10');

INSERT INTO branches (id,nama_cabang,alamat,no_telp,is_pusat) VALUES
(1,'Pusat Uji','Jl. Uji 1','031-1',1),
(2,'Cabang Uji Dua','Jl. Uji 2','031-2',0),
(3,'Cabang Uji Tiga','Jl. Uji 3','031-3',0);

INSERT INTO users (id,branch_id,username,password_hash,nama_lengkap,role,is_active) VALUES
(1,1,'admin','240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9','Super Admin Uji','super_admin',1),
(2,1,'bm1','866485796cfa8d7c0cf7111640205b83076433547577511d81f8030ae99ecea5','BM Asal','branch_manager',1),
(3,1,'kasir','f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214','Kasir Uji','cashier',1),
(4,2,'kasir2','f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214','Kasir Dua','cashier',1),
(5,1,'nonaktif','f02b7c1e519e4fa436147f7e1399974f9510aa9c8e0cb8be29151eb540f9d214','Nonaktif Uji','cashier',0),
(6,2,'bm2','866485796cfa8d7c0cf7111640205b83076433547577511d81f8030ae99ecea5','BM Tujuan','branch_manager',1),
(7,NULL,'bmnobranch','866485796cfa8d7c0cf7111640205b83076433547577511d81f8030ae99ecea5','BM Tanpa Cabang','branch_manager',1),
(8,3,'bm3','866485796cfa8d7c0cf7111640205b83076433547577511d81f8030ae99ecea5','BM Tiga','branch_manager',1);

INSERT INTO categories (id,nama_kategori,tipe_bisnis) VALUES
(1,'Retail Uji','retail'),
(2,'FNB Uji','fnb'),
(3,'Jasa Uji','service');

INSERT INTO products (id,branch_id,category_id,kode_item,nama_produk,tipe,harga_jual,hpp_manual,stok,is_active) VALUES
(1,1,1,'RTM-UJI-1','Produk Uji Satu','retail',4000.00,0.00,10.00,1),
(2,1,1,'RTM-UJI-2','Produk Uji Dua','retail',5000.00,0.00,10.00,1),
(10,2,1,'DRM-UJI-1','Produk Tujuan Satu','retail',4500.00,0.00,4.00,1),
(11,2,1,'DRM-UJI-2','Produk Tujuan Dua','retail',5500.00,0.00,4.00,1),
(20,3,1,'KTM-UJI-1','Produk Cabang Tiga','retail',5000.00,0.00,0.00,1),
(30,1,2,'FNB-UJI-1','Menu Uji Satu','fnb',22000.00,0.00,0.00,1),
(31,2,2,'FNB-UJI-2','Menu Uji Dua','fnb',24000.00,0.00,0.00,1),
(32,1,1,'RTM-UJI-OFF','Produk Nonaktif','retail',1000.00,0.00,5.00,0),
(33,2,3,'SVC-UJI-1','Jasa Uji','service',10000.00,0.00,0.00,1),
(34,2,1,'DRM-UJI-OFF','Tujuan Nonaktif','retail',1000.00,0.00,0.00,0);

INSERT INTO raw_materials (id,nama_bahan,satuan,harga_beli_satuan,stok_minimum) VALUES
(1,'Bahan Uji Satu','gram',2.00,5.00),
(2,'Bahan Uji Dua','ml',1.00,1.00),
(3,'Bahan Batas','gram',1.00,5.00);

INSERT INTO branch_materials (id,branch_id,raw_material_id,stok) VALUES
(1,1,1,1.20),
(2,1,2,10.00),
(3,1,3,5.00);

INSERT INTO product_recipes (id,product_id,raw_material_id,takaran) VALUES
(1,30,1,1.25),
(2,31,1,2.50);

INSERT INTO customers (id,branch_id,nama,no_telp,email,poin,is_active) VALUES
(1,1,'Pelanggan Uji','081','uji@example.com',0,1);
";
    }

    internal static class Api
    {
        public static User Login(string username, string password)
        {
            HasilLogin h = new AuthService().Login(username, password);
            Check.Benar(h.Berhasil, "login " + username + " gagal: " + h.Pesan);
            return h.Pengguna;
        }

        public static User Admin()
        {
            return Login("admin", "admin123");
        }

        public static User Bm1()
        {
            return Login("bm1", "manager123");
        }

        public static User Bm2()
        {
            return Login("bm2", "manager123");
        }

        public static User Kasir()
        {
            return Login("kasir", "kasir123");
        }

        public static PengaturanAplikasi Mode(int? branchId)
        {
            return new PengaturanService().Ambil(branchId);
        }

        public static PengaturanAplikasi Mode()
        {
            return Mode(null);
        }

        public static InventoryService Service()
        {
            return new InventoryService();
        }

        public static PermintaanStokMasuk Restock(string tipe, int item, decimal qty, decimal? harga, string dokumen, string keterangan)
        {
            PermintaanStokMasuk p = new PermintaanStokMasuk();
            p.CabangId = 1;
            p.TipeItem = tipe;
            p.ItemId = item;
            p.Qty = qty;
            p.HargaBeliBaru = harga;
            p.NomorDokumen = dokumen;
            p.Keterangan = keterangan;
            return p;
        }

        public static PermintaanOpname Opname(int cabang, string tipe, int item, decimal terlihat, decimal fisik, string keterangan)
        {
            PermintaanOpname p = new PermintaanOpname();
            p.CabangId = cabang;
            p.TipeItem = tipe;
            p.ItemId = item;
            p.StokSistemTerlihat = terlihat;
            p.StokFisik = fisik;
            p.Keterangan = keterangan;
            return p;
        }

        public static BarisKirimTransfer Baris(string tipe, int asal, decimal qty)
        {
            return new BarisKirimTransfer { TipeItem=tipe,ItemAsalId=asal,Qty=qty };
        }

        public static PermintaanTransfer TransferSatuProduk(decimal qty)
        {
            return TransferSatuProduk(1,2,1,qty);
        }

        public static PermintaanTransfer TransferSatuProduk(int asal,int tujuan,int item,decimal qty)
        {
            PermintaanTransfer p=new PermintaanTransfer { CabangAsalId=asal,CabangTujuanId=tujuan };
            p.Detail.Add(Baris("product",item,qty));
            return p;
        }
        public static void SetFlag(string key, string value)
        {
            Db.Exec("UPDATE app_config SET setting_value=@v WHERE setting_key=@k", Db.P("@v", value), Db.P("@k", key));
        }
    }

    internal static class Proc
    {
        public static Process Start(string exe, string arguments, string workDir)
        {
            ProcessStartInfo psi = new ProcessStartInfo(exe, arguments);
            psi.WorkingDirectory = workDir;
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            return Process.Start(psi);
        }

        public static string Run(string exe, string arguments, string workDir, int timeoutMs)
        {
            using (Process p = Start(exe, arguments, workDir))
            {
                Task<string> outTask = p.StandardOutput.ReadToEndAsync();
                Task<string> errTask = p.StandardError.ReadToEndAsync();
                if (!p.WaitForExit(timeoutMs))
                {
                    try { p.Kill(); } catch { }
                    throw new InvalidOperationException("Proses timeout: " + exe + " " + arguments);
                }
                p.WaitForExit();
                return "exit=" + p.ExitCode + "\r\nSTDOUT:\r\n" + outTask.Result +
                    "\r\nSTDERR:\r\n" + errTask.Result;
            }
        }

        public static string Quote(string s)
        {
            return "\"" + (s == null ? "" : s.Replace("\"", "\\\"")) + "\"";
        }
    }

    internal static class Ui
    {
        public static T Find<T>(Control root, string name) where T : Control
        {
            Control[] c = root.Controls.Find(name, true);
            for (int i = 0; i < c.Length; i++)
            {
                T t = c[i] as T;
                if (t != null)
                {
                    return t;
                }
            }
            return null;
        }

        public static T Wajib<T>(Control root, string name) where T : Control
        {
            T t = Find<T>(root, name);
            if (t == null)
            {
                throw new InvalidOperationException("Kontrol " + name + " (" + typeof(T).Name + ") tidak ditemukan");
            }
            return t;
        }

        public static Button MenuButton(Form form, string kunci)
        {
            FlowLayoutPanel menu = Find<FlowLayoutPanel>(form, "panelMenu");
            Check.Benar(menu != null, "panelMenu tidak ditemukan");
            foreach (Control c in menu.Controls)
            {
                Button b = c as Button;
                if (b != null && b.Tag != null && string.Equals(b.Tag.ToString(), kunci, StringComparison.Ordinal))
                {
                    return b;
                }
            }
            return null;
        }

        public static void Klik(Control c)
        {
            Button b = c as Button;
            if (b != null)
            {
                b.PerformClick();
                return;
            }
            c.Focus();
            c.Focus();
            if (c is RadioButton)
            {
                ((RadioButton)c).Checked = true;
            }
            else if (c is CheckBox)
            {
                ((CheckBox)c).Checked = !((CheckBox)c).Checked;
            }
        }

        public static void Pump(int milliseconds)
        {
            DateTime akhir = DateTime.UtcNow.AddMilliseconds(milliseconds);
            while (DateTime.UtcNow < akhir)
            {
                Application.DoEvents();
                Thread.Sleep(10);
            }
        }

        public static void SimpanGambar(Form form, string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (Bitmap bmp = new Bitmap(Math.Max(1, form.Width), Math.Max(1, form.Height)))
            {
                form.DrawToBitmap(bmp, new Rectangle(0, 0, bmp.Width, bmp.Height));
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
        }
    }

    internal sealed class DialogPlan : IDisposable
    {
        private static readonly List<DialogPlan> ActivePlans = new List<DialogPlan>();
        private readonly List<Expect> antrean = new List<Expect>();
        private readonly Thread thread;
        private volatile bool berhenti;
        public readonly List<string> TidakDikenal = new List<string>();
        public Action<string> OnDetected;
        public readonly List<string> Seen = new List<string>();

        private sealed class Expect
        {
            public string Judul;
            public int Perintah;
            public bool Terpakai;
        }

        public DialogPlan()
        {
            lock (ActivePlans) { ActivePlans.Add(this); }
            thread = new Thread(Loop);
            thread.IsBackground = true;
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
        }

        public void Harap(string judul, int perintah)
        {
            lock (antrean)
            {
                Expect e = new Expect();
                e.Judul = judul;
                e.Perintah = perintah;
                antrean.Add(e);
            }
        }

        public void HarapYa(string judul) { Harap(judul, 6); }
        public void HarapTidak(string judul) { Harap(judul, 7); }
        public void HarapOk(string judul) { Harap(judul, 1); }

        public bool SemuaTerpakai()
        {
            lock (antrean)
            {
                foreach (Expect e in antrean)
                {
                    if (!e.Terpakai) return false;
                }
                return true;
            }
        }

        private void Loop()
        {
            while (!berhenti)
            {
                try
                {
                    lock (ActivePlans)
                    {
                        if (ActivePlans.Count == 0 || ActivePlans[ActivePlans.Count - 1] != this)
                        {
                            Thread.Sleep(10);
                            continue;
                        }
                    }
                    IntPtr hwnd = IntPtr.Zero;
                    uint ownProcessId = (uint)Process.GetCurrentProcess().Id;
                    while ((hwnd = FindWindowEx(IntPtr.Zero, hwnd, "#32770", null)) != IntPtr.Zero)
                    {
                        uint ownerProcessId;
                        GetWindowThreadProcessId(hwnd, out ownerProcessId);
                        if (ownerProcessId != ownProcessId) continue;
                        string judul = Judul(hwnd);
                        Expect pakai = null;
                        lock (antrean)
                        {
                            foreach (Expect e in antrean)
                            {
                                if (!e.Terpakai && string.Equals(e.Judul, judul, StringComparison.Ordinal))
                                {
                                    pakai = e;
                                    e.Terpakai = true;
                                    break;
                                }
                            }
                        }
                        if (pakai != null)
                        {
                            lock (Seen) { Seen.Add(judul + " | " + TeksDialog(hwnd)); }
                            if (OnDetected != null)
                            {
                                try { OnDetected(judul); }
                                catch (Exception ex)
                                {
                                    lock (TidakDikenal) { TidakDikenal.Add("callback " + judul + " | " + ex.Message); }
                                }
                            }
                            Answer(hwnd, pakai.Perintah);
                        }
                        else
                        {
                            string diagnostic = judul + " | " + TeksDialog(hwnd);
                            lock (TidakDikenal) { TidakDikenal.Add(diagnostic); }
                            Console.Error.WriteLine("UNEXPECTED DIALOG " + Ctx.CurrentCase + " | " + diagnostic);
                            if (!string.IsNullOrEmpty(Ctx.ArtifactDir))
                            {
                                Directory.CreateDirectory(Ctx.ArtifactDir);
                                File.AppendAllText(Path.Combine(Ctx.ArtifactDir, "dialogs.txt"),
                                    Ctx.CurrentCase + " | " + diagnostic + Environment.NewLine);
                            }
                            Answer(hwnd, 0);
                        }
                    }
                }
                catch
                {
                    // Thread bantu tidak boleh menjatuhkan proses.
                }
                Thread.Sleep(40);
            }
        }

        public void Dispose()
        {
            berhenti = true;
            lock (ActivePlans) { ActivePlans.Remove(this); }
            try { thread.Join(500); } catch { }
        }

        private static void Answer(IntPtr dialog, int preferred)
        {
            int[] choices = preferred == 0 ? new int[] { 7, 2, 1 } : new int[] { preferred, 7, 2, 1 };
            foreach (int id in choices)
            {
                IntPtr button = GetDlgItem(dialog, id);
                if (button == IntPtr.Zero) continue;
                SendMessage(button, 0x00F5, IntPtr.Zero, IntPtr.Zero);
                return;
            }
            SendMessage(dialog, 0x0010, IntPtr.Zero, IntPtr.Zero);
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetDlgItem(IntPtr hwnd, int id);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string className, string title);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hwnd, StringBuilder text, int max);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);

        private static string Judul(IntPtr hwnd)
        {
            StringBuilder sb = new StringBuilder(512);
            GetWindowText(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }

        private static string TeksDialog(IntPtr hwnd)
        {
            StringBuilder message = new StringBuilder();
            IntPtr child = IntPtr.Zero;
            while ((child = FindWindowEx(hwnd, child, "Static", null)) != IntPtr.Zero)
            {
                StringBuilder text = new StringBuilder(2048);
                GetWindowText(child, text, text.Capacity);
                if (text.Length == 0) continue;
                if (message.Length > 0) message.Append(" ");
                message.Append(text);
            }
            return message.ToString();
        }
    }
}
