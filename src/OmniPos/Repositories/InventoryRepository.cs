using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    // Akses data inventaris. Koneksi/transaksi dipasok service; repository tidak commit.
    public class InventoryRepository
    {
        private const string SelectMutasi =
            "SELECT m.id, m.waktu, m.nomor_dokumen, m.tipe_item, m.item_id, " +
            "COALESCE(p.nama_produk, r.nama_bahan, CONCAT('[Item hilang #', m.item_id, ']')) AS nama_item, " +
            "CASE WHEN m.tipe_item = 'product' THEN 'pcs' ELSE r.satuan END AS satuan, " +
            "CASE WHEN m.arah = 'in' THEN m.qty ELSE 0 END AS masuk, " +
            "CASE WHEN m.arah = 'out' THEN m.qty ELSE 0 END AS keluar, " +
            "m.stok_sebelum, m.stok_sesudah AS saldo, m.sumber, m.keterangan, " +
            "COALESCE(u.nama_lengkap, '[Pengguna tidak tersedia]') AS nama_user " +
            "FROM stock_movements m " +
            "LEFT JOIN products p ON m.tipe_item = 'product' AND p.id = m.item_id " +
            "LEFT JOIN raw_materials r ON m.tipe_item = 'material' AND r.id = m.item_id " +
            "LEFT JOIN users u ON u.id = m.user_id ";

        public KonteksInventaris AmbilKonteks(MySqlConnection koneksi, MySqlTransaction transaksi,
            int userId, bool kunci)
        {
            KonteksInventaris konteks = new KonteksInventaris();

            string queryConfig =
                "SELECT setting_key, setting_value FROM app_config " +
                "WHERE setting_key IN ('enable_fnb', 'enable_multi_branch', 'enable_recipe_bom', 'enable_retail') " +
                "ORDER BY setting_key" + (kunci ? " FOR UPDATE" : "");

            Dictionary<string, string> nilai = new Dictionary<string, string>();

            using (MySqlCommand perintah = new MySqlCommand(queryConfig, koneksi, transaksi))
            using (MySqlDataReader pembaca = perintah.ExecuteReader())
            {
                while (pembaca.Read())
                {
                    nilai[pembaca.GetString(0)] = pembaca.IsDBNull(1) ? null : pembaca.GetString(1);
                }
            }

            konteks.EnableFnb = BacaFlag(nilai, "enable_fnb");
            konteks.EnableMultiBranch = BacaFlag(nilai, "enable_multi_branch");
            konteks.EnableRecipeBom = BacaFlag(nilai, "enable_recipe_bom");
            konteks.EnableRetail = BacaFlag(nilai, "enable_retail");

            string queryUser =
                "SELECT id, branch_id, username, nama_lengkap, role, is_active " +
                "FROM users WHERE id = @id LIMIT 1" + (kunci ? " FOR UPDATE" : "");

            using (MySqlCommand perintah = new MySqlCommand(queryUser, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", userId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        throw new InvalidOperationException("Sesi pengguna tidak valid. Silakan login ulang.");
                    }

                    User pengguna = new User();
                    pengguna.Id = pembaca.GetInt32("id");
                    pengguna.BranchId = pembaca.IsDBNull(pembaca.GetOrdinal("branch_id"))
                        ? (int?)null
                        : pembaca.GetInt32("branch_id");
                    pengguna.Username = pembaca.GetString("username");
                    pengguna.NamaLengkap = pembaca.GetString("nama_lengkap");
                    pengguna.Role = pembaca.GetString("role");
                    pengguna.IsActive = pembaca.GetBoolean("is_active");
                    konteks.Pengguna = pengguna;
                }
            }

            return konteks;
        }

        private static bool BacaFlag(Dictionary<string, string> nilai, string kunci)
        {
            string isi;

            if (!nilai.TryGetValue(kunci, out isi) || (isi != "0" && isi != "1"))
            {
                throw new InvalidOperationException(
                    "Konfigurasi aplikasi '" + kunci + "' tidak valid. Hubungi administrator.");
            }

            return isi == "1";
        }

        public List<CabangInventaris> AmbilCabang(MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            const string query = "SELECT id, nama_cabang, is_pusat FROM branches ORDER BY id";
            List<CabangInventaris> hasil = new List<CabangInventaris>();

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            using (MySqlDataReader pembaca = perintah.ExecuteReader())
            {
                while (pembaca.Read())
                {
                    CabangInventaris cabang = new CabangInventaris();
                    cabang.Id = pembaca.GetInt32("id");
                    cabang.NamaCabang = pembaca.GetString("nama_cabang");
                    cabang.IsPusat = pembaca.GetBoolean("is_pusat");
                    hasil.Add(cabang);
                }
            }

            return hasil;
        }

        public int? AmbilCabangPusat(MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            const string query = "SELECT id FROM branches WHERE is_pusat = 1 ORDER BY id LIMIT 1";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                object hasil = perintah.ExecuteScalar();
                return hasil == null || hasil == DBNull.Value ? (int?)null : Convert.ToInt32(hasil);
            }
        }

        public bool CabangAda(MySqlConnection koneksi, MySqlTransaction transaksi, int cabangId)
        {
            const string query = "SELECT 1 FROM branches WHERE id = @id LIMIT 1";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", cabangId);
                return perintah.ExecuteScalar() != null;
            }
        }

        public void KunciCabang(MySqlConnection koneksi, MySqlTransaction transaksi, int cabangId)
        {
            const string query = "SELECT id FROM branches WHERE id = @id FOR UPDATE";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", cabangId);

                if (perintah.ExecuteScalar() == null)
                {
                    throw new InvalidOperationException("Cabang tidak ditemukan.");
                }
            }
        }

        public ItemInventaris AmbilItem(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangId, string tipeItem, int itemId, bool kunci, bool buatSaldoBahan)
        {
            if (tipeItem == "product")
            {
                return AmbilProduk(koneksi, transaksi, cabangId, itemId, kunci);
            }

            if (tipeItem == "material")
            {
                return AmbilBahan(koneksi, transaksi, cabangId, itemId, kunci, buatSaldoBahan);
            }

            return null;
        }

        private ItemInventaris AmbilProduk(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangId, int itemId, bool kunci)
        {
            string query =
                "SELECT id, branch_id, kode_item, nama_produk, stok, is_active " +
                "FROM products WHERE id = @item AND branch_id = @cabang AND tipe = 'retail'" +
                (kunci ? " FOR UPDATE" : "");

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@item", itemId);
                perintah.Parameters.AddWithValue("@cabang", cabangId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    ItemInventaris item = new ItemInventaris();
                    item.Id = pembaca.GetInt32("id");
                    item.CabangId = pembaca.GetInt32("branch_id");
                    item.TipeItem = "product";
                    item.Kode = pembaca.GetString("kode_item");
                    item.Nama = pembaca.GetString("nama_produk");
                    item.Satuan = "pcs";
                    item.Stok = pembaca.GetDecimal("stok");
                    item.StokMinimum = null;
                    item.HargaBeli = null;
                    item.IsActive = pembaca.GetBoolean("is_active");
                    return item;
                }
            }
        }

        private ItemInventaris AmbilBahan(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangId, int itemId, bool kunci, bool buatSaldoBahan)
        {
            string queryBahan =
                "SELECT id, nama_bahan, satuan, harga_beli_satuan, stok_minimum " +
                "FROM raw_materials WHERE id = @item" + (kunci ? " FOR UPDATE" : "");

            ItemInventaris item = null;

            using (MySqlCommand perintah = new MySqlCommand(queryBahan, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@item", itemId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    item = new ItemInventaris();
                    item.Id = pembaca.GetInt32("id");
                    item.CabangId = cabangId;
                    item.TipeItem = "material";
                    item.Kode = "";
                    item.Nama = pembaca.GetString("nama_bahan");
                    item.Satuan = pembaca.GetString("satuan");
                    item.HargaBeli = pembaca.GetDecimal("harga_beli_satuan");
                    item.StokMinimum = pembaca.GetDecimal("stok_minimum");
                    item.IsActive = true;
                }
            }

            if (buatSaldoBahan)
            {
                const string queryBuat =
                    "INSERT INTO branch_materials (branch_id, raw_material_id, stok) " +
                    "VALUES (@cabang, @item, 0) ON DUPLICATE KEY UPDATE id = id";

                using (MySqlCommand perintah = new MySqlCommand(queryBuat, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@cabang", cabangId);
                    perintah.Parameters.AddWithValue("@item", itemId);
                    perintah.ExecuteNonQuery();
                }
            }

            string querySaldo =
                "SELECT stok FROM branch_materials " +
                "WHERE branch_id = @cabang AND raw_material_id = @item" + (kunci ? " FOR UPDATE" : "");

            using (MySqlCommand perintah = new MySqlCommand(querySaldo, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@cabang", cabangId);
                perintah.Parameters.AddWithValue("@item", itemId);
                object saldo = perintah.ExecuteScalar();
                item.Stok = saldo == null || saldo == DBNull.Value ? 0m : Convert.ToDecimal(saldo);
            }

            return item;
        }

        public List<ItemInventaris> AmbilDaftarItem(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangId, string tipeItem)
        {
            List<ItemInventaris> hasil = new List<ItemInventaris>();

            if (tipeItem == "product")
            {
                const string query =
                    "SELECT id, kode_item, nama_produk, stok, is_active FROM products " +
                    "WHERE branch_id = @cabang AND tipe = 'retail' AND is_active = 1 " +
                    "ORDER BY nama_produk, id";

                using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@cabang", cabangId);

                    using (MySqlDataReader pembaca = perintah.ExecuteReader())
                    {
                        while (pembaca.Read())
                        {
                            ItemInventaris item = new ItemInventaris();
                            item.Id = pembaca.GetInt32("id");
                            item.CabangId = cabangId;
                            item.TipeItem = "product";
                            item.Kode = pembaca.GetString("kode_item");
                            item.Nama = pembaca.GetString("nama_produk");
                            item.Satuan = "pcs";
                            item.Stok = pembaca.GetDecimal("stok");
                            item.IsActive = pembaca.GetBoolean("is_active");
                            hasil.Add(item);
                        }
                    }
                }

                return hasil;
            }

            const string queryBahan =
                "SELECT r.id, r.nama_bahan, r.satuan, r.stok_minimum, r.harga_beli_satuan, " +
                "COALESCE(bm.stok, 0) AS stok " +
                "FROM raw_materials r " +
                "LEFT JOIN branch_materials bm ON bm.raw_material_id = r.id AND bm.branch_id = @cabang " +
                "ORDER BY r.nama_bahan, r.id";

            using (MySqlCommand perintah = new MySqlCommand(queryBahan, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@cabang", cabangId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        ItemInventaris item = new ItemInventaris();
                        item.Id = pembaca.GetInt32("id");
                        item.CabangId = cabangId;
                        item.TipeItem = "material";
                        item.Kode = "";
                        item.Nama = pembaca.GetString("nama_bahan");
                        item.Satuan = pembaca.GetString("satuan");
                        item.Stok = pembaca.GetDecimal("stok");
                        item.StokMinimum = pembaca.GetDecimal("stok_minimum");
                        item.HargaBeli = pembaca.GetDecimal("harga_beli_satuan");
                        item.IsActive = true;
                        hasil.Add(item);
                    }
                }
            }

            return hasil;
        }

        public List<ItemInventaris> AmbilPilihanRiwayat(MySqlConnection koneksi,
            MySqlTransaction transaksi, int cabangId, string tipeItem)
        {
            List<ItemInventaris> hasil = new List<ItemInventaris>();

            if (tipeItem == "product")
            {
                const string query =
                    "SELECT id, kode_item, nama_produk, stok, is_active FROM products " +
                    "WHERE branch_id = @cabang AND (tipe = 'retail' OR EXISTS (" +
                    "SELECT 1 FROM stock_movements m WHERE m.branch_id = @cabang " +
                    "AND m.tipe_item = 'product' AND m.item_id = products.id)) " +
                    "ORDER BY nama_produk, id";

                using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@cabang", cabangId);

                    using (MySqlDataReader pembaca = perintah.ExecuteReader())
                    {
                        while (pembaca.Read())
                        {
                            ItemInventaris item = new ItemInventaris();
                            item.Id = pembaca.GetInt32("id");
                            item.CabangId = cabangId;
                            item.TipeItem = "product";
                            item.Kode = pembaca.GetString("kode_item");
                            item.Nama = pembaca.GetString("nama_produk");
                            item.Satuan = "pcs";
                            item.Stok = pembaca.GetDecimal("stok");
                            item.IsActive = pembaca.GetBoolean("is_active");
                            hasil.Add(item);
                        }
                    }
                }

                const string queryYatim =
                    "SELECT DISTINCT m.item_id FROM stock_movements m " +
                    "WHERE m.branch_id = @cabang AND m.tipe_item = 'product' " +
                    "AND NOT EXISTS (SELECT 1 FROM products p WHERE p.id = m.item_id) " +
                    "ORDER BY m.item_id";

                using (MySqlCommand perintah = new MySqlCommand(queryYatim, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@cabang", cabangId);

                    using (MySqlDataReader pembaca = perintah.ExecuteReader())
                    {
                        while (pembaca.Read())
                        {
                            int itemId = pembaca.GetInt32("item_id");
                            ItemInventaris item = new ItemInventaris();
                            item.Id = itemId;
                            item.CabangId = cabangId;
                            item.TipeItem = "product";
                            item.Kode = "";
                            item.Nama = "[Item hilang #" + itemId + "]";
                            item.Satuan = "pcs";
                            item.Stok = 0m;
                            item.IsActive = false;
                            hasil.Add(item);
                        }
                    }
                }
            }
            else
            {
                const string query =
                    "SELECT r.id, r.nama_bahan, r.satuan, r.stok_minimum, r.harga_beli_satuan, " +
                    "COALESCE(bm.stok, 0) AS stok FROM raw_materials r " +
                    "LEFT JOIN branch_materials bm ON bm.raw_material_id = r.id AND bm.branch_id = @cabang " +
                    "ORDER BY r.nama_bahan, r.id";

                using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@cabang", cabangId);

                    using (MySqlDataReader pembaca = perintah.ExecuteReader())
                    {
                        while (pembaca.Read())
                        {
                            ItemInventaris item = new ItemInventaris();
                            item.Id = pembaca.GetInt32("id");
                            item.CabangId = cabangId;
                            item.TipeItem = "material";
                            item.Kode = "";
                            item.Nama = pembaca.GetString("nama_bahan");
                            item.Satuan = pembaca.GetString("satuan");
                            item.Stok = pembaca.GetDecimal("stok");
                            item.StokMinimum = pembaca.GetDecimal("stok_minimum");
                            item.HargaBeli = pembaca.GetDecimal("harga_beli_satuan");
                            item.IsActive = true;
                            hasil.Add(item);
                        }
                    }
                }

                const string queryYatim =
                    "SELECT DISTINCT m.item_id FROM stock_movements m " +
                    "WHERE m.branch_id = @cabang AND m.tipe_item = 'material' " +
                    "AND NOT EXISTS (SELECT 1 FROM raw_materials r WHERE r.id = m.item_id) " +
                    "ORDER BY m.item_id";

                using (MySqlCommand perintah = new MySqlCommand(queryYatim, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@cabang", cabangId);

                    using (MySqlDataReader pembaca = perintah.ExecuteReader())
                    {
                        while (pembaca.Read())
                        {
                            int itemId = pembaca.GetInt32("item_id");
                            ItemInventaris item = new ItemInventaris();
                            item.Id = itemId;
                            item.CabangId = cabangId;
                            item.TipeItem = "material";
                            item.Kode = "";
                            item.Nama = "[Item hilang #" + itemId + "]";
                            item.Satuan = "";
                            item.Stok = 0m;
                            item.IsActive = false;
                            hasil.Add(item);
                        }
                    }
                }
            }

            hasil.Sort(delegate (ItemInventaris kiri, ItemInventaris kanan)
            {
                return string.CompareOrdinal(kiri.Nama, kanan.Nama);
            });

            return hasil;
        }

        public void SimpanSaldo(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangId, string tipeItem, int itemId, decimal sebelum, decimal sesudah)
        {
            string query;

            if (tipeItem == "product")
            {
                query = "UPDATE products SET stok = @sesudah " +
                        "WHERE id = @item AND branch_id = @cabang AND stok = @sebelum";
            }
            else if (tipeItem == "material")
            {
                query = "UPDATE branch_materials SET stok = @sesudah " +
                        "WHERE branch_id = @cabang AND raw_material_id = @item AND stok = @sebelum";
            }
            else
            {
                throw new InvalidOperationException("Tipe item tidak valid.");
            }

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@sesudah", sesudah);
                perintah.Parameters.AddWithValue("@sebelum", sebelum);
                perintah.Parameters.AddWithValue("@item", itemId);
                perintah.Parameters.AddWithValue("@cabang", cabangId);

                if (perintah.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Saldo item berubah saat proses berjalan. Muat ulang data lalu coba lagi.");
                }
            }
        }

        public void SimpanMutasi(MySqlConnection koneksi, MySqlTransaction transaksi,
            MutasiInventaris mutasi)
        {
            const string query =
                "INSERT INTO stock_movements (branch_id, tipe_item, item_id, arah, qty, " +
                "stok_sebelum, stok_sesudah, sumber, ref_id, nomor_dokumen, keterangan, user_id, waktu) " +
                "VALUES (@cabang, @tipe, @item, @arah, @qty, @sebelum, @sesudah, @sumber, " +
                "@ref, @dokumen, @keterangan, @user, @waktu)";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@cabang", mutasi.CabangId);
                perintah.Parameters.AddWithValue("@tipe", mutasi.TipeItem);
                perintah.Parameters.AddWithValue("@item", mutasi.ItemId);
                perintah.Parameters.AddWithValue("@arah", mutasi.Arah);
                perintah.Parameters.AddWithValue("@qty", mutasi.Qty);
                perintah.Parameters.AddWithValue("@sebelum", mutasi.StokSebelum);
                perintah.Parameters.AddWithValue("@sesudah", mutasi.StokSesudah);
                perintah.Parameters.AddWithValue("@sumber", mutasi.Sumber);
                perintah.Parameters.AddWithValue("@ref", mutasi.RefId.HasValue
                    ? (object)mutasi.RefId.Value
                    : DBNull.Value);
                perintah.Parameters.AddWithValue("@dokumen", string.IsNullOrEmpty(mutasi.NomorDokumen)
                    ? (object)DBNull.Value
                    : mutasi.NomorDokumen);
                perintah.Parameters.AddWithValue("@keterangan", string.IsNullOrEmpty(mutasi.Keterangan)
                    ? (object)DBNull.Value
                    : mutasi.Keterangan);
                perintah.Parameters.AddWithValue("@user", mutasi.UserId);
                perintah.Parameters.AddWithValue("@waktu", mutasi.Waktu);
                perintah.ExecuteNonQuery();
            }
        }

        public void SimpanHargaBahan(MySqlConnection koneksi, MySqlTransaction transaksi,
            int bahanId, decimal harga)
        {
            const string query = "UPDATE raw_materials SET harga_beli_satuan = @harga WHERE id = @id";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@harga", harga);
                perintah.Parameters.AddWithValue("@id", bahanId);

                if (perintah.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException("Bahan baku tidak ditemukan saat menyimpan harga.");
                }
            }
        }

        public DateTime AmbilWaktuServer(MySqlConnection koneksi, MySqlTransaction transaksi)
        {
            using (MySqlCommand perintah = new MySqlCommand("SELECT NOW()", koneksi, transaksi))
            {
                return Convert.ToDateTime(perintah.ExecuteScalar());
            }
        }

        public DataTable AmbilMutasi(MySqlConnection koneksi, MySqlTransaction transaksi,
            FilterMutasi filter, DateTime dari, DateTime akhirEksklusif, int halaman, out int jumlahBaris)
        {
            const string queryHitung = "SELECT COUNT(*) FROM stock_movements m ";

            using (MySqlCommand perintah = new MySqlCommand(queryHitung, koneksi, transaksi))
            {
                string where = BangunFilterMutasi(perintah, filter, dari, akhirEksklusif);
                perintah.CommandText = queryHitung + where;
                jumlahBaris = Convert.ToInt32(perintah.ExecuteScalar());
            }

            const string queryHalaman = SelectMutasi;

            using (MySqlCommand perintah = new MySqlCommand(queryHalaman, koneksi, transaksi))
            {
                string where = BangunFilterMutasi(perintah, filter, dari, akhirEksklusif);
                perintah.CommandText = queryHalaman + where +
                    " ORDER BY m.waktu, m.id LIMIT @ambil OFFSET @lewat";
                perintah.Parameters.AddWithValue("@ambil", 100);
                perintah.Parameters.AddWithValue("@lewat", (long)halaman * 100);

                DataTable tabel = new DataTable();
                tabel.Locale = System.Globalization.CultureInfo.InvariantCulture;

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    tabel.Load(pembaca);
                }

                return tabel;
            }
        }

        private static string BangunFilterMutasi(MySqlCommand perintah, FilterMutasi filter,
            DateTime dari, DateTime akhirEksklusif)
        {
            System.Text.StringBuilder where = new System.Text.StringBuilder();
            where.Append("WHERE m.branch_id = @cabang AND m.waktu >= @dari AND m.waktu < @akhir");

            perintah.Parameters.AddWithValue("@cabang", filter.CabangId);
            perintah.Parameters.AddWithValue("@dari", dari);
            perintah.Parameters.AddWithValue("@akhir", akhirEksklusif);

            if (!string.IsNullOrEmpty(filter.TipeItem))
            {
                where.Append(" AND m.tipe_item = @tipe");
                perintah.Parameters.AddWithValue("@tipe", filter.TipeItem);
            }

            if (filter.ItemId.HasValue)
            {
                where.Append(" AND m.item_id = @item");
                perintah.Parameters.AddWithValue("@item", filter.ItemId.Value);
            }

            if (!string.IsNullOrEmpty(filter.Sumber))
            {
                where.Append(" AND m.sumber = @sumber");
                perintah.Parameters.AddWithValue("@sumber", filter.Sumber);
            }

            return where.ToString();
        }

        public DataTable AmbilMutasiTerbaru(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangId, string sumber)
        {
            const string query = SelectMutasi +
                "WHERE m.branch_id = @cabang AND m.sumber = @sumber " +
                "ORDER BY m.waktu DESC, m.id DESC LIMIT 50";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@cabang", cabangId);
                perintah.Parameters.AddWithValue("@sumber", sumber);

                DataTable tabel = new DataTable();
                tabel.Locale = System.Globalization.CultureInfo.InvariantCulture;

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    tabel.Load(pembaca);
                }

                return tabel;
            }
        }

        public DataTable AmbilDaftarTransfer(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangId, int halaman, out int jumlahBaris)
        {
            const string queryHitung =
                "SELECT COUNT(*) FROM stock_transfers t " +
                "WHERE t.dari_branch_id = @cabang OR t.ke_branch_id = @cabang";

            using (MySqlCommand perintah = new MySqlCommand(queryHitung, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@cabang", cabangId);
                jumlahBaris = Convert.ToInt32(perintah.ExecuteScalar());
            }

            const string queryHalaman =
                "SELECT t.id, t.nomor_transfer, t.dari_branch_id, t.ke_branch_id, " +
                "a.nama_cabang AS nama_cabang_asal, b.nama_cabang AS nama_cabang_tujuan, " +
                "t.tanggal, t.status " +
                "FROM stock_transfers t " +
                "INNER JOIN branches a ON a.id = t.dari_branch_id " +
                "INNER JOIN branches b ON b.id = t.ke_branch_id " +
                "WHERE t.dari_branch_id = @cabang OR t.ke_branch_id = @cabang " +
                "ORDER BY t.tanggal DESC, t.id DESC LIMIT @ambil OFFSET @lewat";

            using (MySqlCommand perintah = new MySqlCommand(queryHalaman, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@cabang", cabangId);
                perintah.Parameters.AddWithValue("@ambil", 100);
                perintah.Parameters.AddWithValue("@lewat", (long)halaman * 100);

                DataTable tabel = new DataTable();
                tabel.Locale = System.Globalization.CultureInfo.InvariantCulture;

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    tabel.Load(pembaca);
                }

                return tabel;
            }
        }

        public List<CabangInventaris> AmbilTujuanTransfer(MySqlConnection koneksi,
            MySqlTransaction transaksi, int asalId)
        {
            const string query =
                "SELECT id, nama_cabang, is_pusat FROM branches WHERE id <> @asal ORDER BY id";
            List<CabangInventaris> hasil = new List<CabangInventaris>();

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@asal", asalId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        CabangInventaris cabang = new CabangInventaris();
                        cabang.Id = pembaca.GetInt32("id");
                        cabang.NamaCabang = pembaca.GetString("nama_cabang");
                        cabang.IsPusat = pembaca.GetBoolean("is_pusat");
                        hasil.Add(cabang);
                    }
                }
            }

            return hasil;
        }

        public DataTable AmbilProdukTujuanTransfer(MySqlConnection koneksi,
            MySqlTransaction transaksi, int tujuanId)
        {
            const string query =
                "SELECT id, kode_item, nama_produk FROM products " +
                "WHERE branch_id = @tujuan AND tipe = 'retail' AND is_active = 1 " +
                "ORDER BY nama_produk, id";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@tujuan", tujuanId);

                DataTable tabel = new DataTable();
                tabel.Locale = System.Globalization.CultureInfo.InvariantCulture;

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    tabel.Load(pembaca);
                }

                return tabel;
            }
        }
    }
}
