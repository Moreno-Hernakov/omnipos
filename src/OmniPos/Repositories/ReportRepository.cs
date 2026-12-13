using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    // Akses data laporan. Hanya query parameterized + mapping; tidak menghitung total, tidak MessageBox.
    public class ReportRepository
    {
        // ---------- Penjualan ----------
        public DataTable AmbilPenjualan(
            DateTime dari, DateTime sampaiAkhir,
            int? branchId, int? userId, string status, string tipeBayar)
        {
            DataTable tabel = new DataTable();
            tabel.Columns.Add("nomor_nota", typeof(string));
            tabel.Columns.Add("waktu", typeof(DateTime));
            tabel.Columns.Add("nama_cabang", typeof(string));
            tabel.Columns.Add("nama_kasir", typeof(string));
            tabel.Columns.Add("nama_pelanggan", typeof(string));
            tabel.Columns.Add("tipe_bayar", typeof(string));
            tabel.Columns.Add("status", typeof(string));
            tabel.Columns.Add("subtotal", typeof(decimal));
            tabel.Columns.Add("diskon", typeof(decimal));
            tabel.Columns.Add("pajak", typeof(decimal));
            tabel.Columns.Add("total_akhir", typeof(decimal));

            const string query =
                "SELECT t.nomor_nota, t.waktu, b.nama_cabang, u.nama_lengkap AS nama_kasir, " +
                "COALESCE(NULLIF(c.nama, ''), 'Umum') AS nama_pelanggan, t.tipe_bayar, t.status, " +
                "t.subtotal, t.diskon, t.pajak, t.total_akhir " +
                "FROM transactions t " +
                "JOIN branches b ON b.id = t.branch_id " +
                "JOIN users u ON u.id = t.user_id " +
                "LEFT JOIN customers c ON c.id = t.customer_id " +
                "WHERE t.waktu >= @dari AND t.waktu < @sampai " +
                "AND (@branchId IS NULL OR t.branch_id = @branchId) " +
                "AND (@userId IS NULL OR t.user_id = @userId) " +
                "AND (@status IS NULL OR t.status = @status) " +
                "AND (@tipeBayar IS NULL OR t.tipe_bayar = @tipeBayar) " +
                "ORDER BY t.waktu DESC, t.id DESC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@dari", dari);
                perintah.Parameters.AddWithValue("@sampai", sampaiAkhir);
                AddNullable(perintah, "@branchId", branchId);
                AddNullable(perintah, "@userId", userId);
                AddNullable(perintah, "@status", NullIfSemua(status));
                AddNullable(perintah, "@tipeBayar", NullIfSemua(tipeBayar));

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        DataRow baris = tabel.NewRow();
                        baris["nomor_nota"] = BacaTeks(pembaca, "nomor_nota");
                        baris["waktu"] = pembaca.GetDateTime(pembaca.GetOrdinal("waktu"));
                        baris["nama_cabang"] = BacaTeks(pembaca, "nama_cabang");
                        baris["nama_kasir"] = BacaTeks(pembaca, "nama_kasir");
                        baris["nama_pelanggan"] = BacaTeks(pembaca, "nama_pelanggan");
                        baris["tipe_bayar"] = BacaTeks(pembaca, "tipe_bayar");
                        baris["status"] = BacaTeks(pembaca, "status");
                        baris["subtotal"] = BacaDesimal(pembaca, "subtotal");
                        baris["diskon"] = BacaDesimal(pembaca, "diskon");
                        baris["pajak"] = BacaDesimal(pembaca, "pajak");
                        baris["total_akhir"] = BacaDesimal(pembaca, "total_akhir");
                        tabel.Rows.Add(baris);
                    }
                }
            }

            return tabel;
        }

        // ---------- Laba kotor: baris mentah transaction_details (status paid) ----------
        public DataTable AmbilLabaKotorBaris(DateTime dari, DateTime sampaiAkhir, int? branchId)
        {
            DataTable tabel = new DataTable();
            tabel.Columns.Add("product_id", typeof(int));
            tabel.Columns.Add("kode_item", typeof(string));
            tabel.Columns.Add("nama_produk", typeof(string));
            tabel.Columns.Add("nama_kategori", typeof(string));
            tabel.Columns.Add("qty", typeof(decimal));
            tabel.Columns.Add("omzet", typeof(decimal));
            tabel.Columns.Add("hpp", typeof(decimal));

            // Omzet per baris = subtotal baris dikurangi porsi diskon header yang proporsional.
            // Pajak tidak pernah masuk omzet (06 §9.2). Diskon dialokasikan agar total omzet
            // seluruh baris sama dengan dpp header (subtotal - diskon).
            const string query =
                "SELECT td.product_id, p.kode_item, p.nama_produk, " +
                "COALESCE(cat.nama_kategori, '') AS nama_kategori, td.qty, " +
                "td.subtotal - CASE WHEN t.subtotal > 0 " +
                "THEN (t.diskon * td.subtotal / t.subtotal) ELSE 0 END AS omzet, " +
                "(td.hpp_satuan * td.qty) AS hpp " +
                "FROM transaction_details td " +
                "JOIN transactions t ON t.id = td.transaction_id " +
                "JOIN products p ON p.id = td.product_id " +
                "LEFT JOIN categories cat ON cat.id = p.category_id " +
                "WHERE t.status = 'paid' " +
                "AND t.waktu >= @dari AND t.waktu < @sampai " +
                "AND (@branchId IS NULL OR t.branch_id = @branchId)";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@dari", dari);
                perintah.Parameters.AddWithValue("@sampai", sampaiAkhir);
                AddNullable(perintah, "@branchId", branchId);

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        DataRow baris = tabel.NewRow();
                        baris["product_id"] = pembaca.GetInt32(pembaca.GetOrdinal("product_id"));
                        baris["kode_item"] = BacaTeks(pembaca, "kode_item");
                        baris["nama_produk"] = BacaTeks(pembaca, "nama_produk");
                        baris["nama_kategori"] = BacaTeks(pembaca, "nama_kategori");
                        baris["qty"] = BacaDesimal(pembaca, "qty");
                        baris["omzet"] = BacaDesimal(pembaca, "omzet");
                        baris["hpp"] = BacaDesimal(pembaca, "hpp");
                        tabel.Rows.Add(baris);
                    }
                }
            }

            return tabel;
        }

        // ---------- Mutasi stok ----------
        public DataTable AmbilMutasiStok(
            DateTime dari, DateTime sampaiAkhir, int? branchId, string tipeItem, string sumber)
        {
            DataTable tabel = new DataTable();
            tabel.Columns.Add("waktu", typeof(DateTime));
            tabel.Columns.Add("nomor_dokumen", typeof(string));
            tabel.Columns.Add("nama_item", typeof(string));
            tabel.Columns.Add("tipe_item", typeof(string));
            tabel.Columns.Add("satuan", typeof(string));
            tabel.Columns.Add("masuk", typeof(decimal));
            tabel.Columns.Add("keluar", typeof(decimal));
            tabel.Columns.Add("saldo", typeof(decimal));
            tabel.Columns.Add("sumber", typeof(string));
            tabel.Columns.Add("keterangan", typeof(string));
            tabel.Columns.Add("nama_user", typeof(string));

            const string query =
                "SELECT sm.waktu, COALESCE(sm.nomor_dokumen, '') AS nomor_dokumen, " +
                "COALESCE(CASE WHEN sm.tipe_item = 'product' THEN p.nama_produk ELSE rm.nama_bahan END, '') AS nama_item, " +
                "sm.tipe_item, " +
                "COALESCE(CASE WHEN sm.tipe_item = 'material' THEN rm.satuan ELSE '' END, '') AS satuan, " +
                "sm.arah, sm.qty, sm.stok_sesudah AS saldo, sm.sumber, " +
                "COALESCE(sm.keterangan, '') AS keterangan, COALESCE(u.nama_lengkap, '') AS nama_user " +
                "FROM stock_movements sm " +
                "LEFT JOIN products p ON p.id = sm.item_id AND sm.tipe_item = 'product' " +
                "LEFT JOIN raw_materials rm ON rm.id = sm.item_id AND sm.tipe_item = 'material' " +
                "LEFT JOIN users u ON u.id = sm.user_id " +
                "WHERE sm.waktu >= @dari AND sm.waktu < @sampai " +
                "AND (@branchId IS NULL OR sm.branch_id = @branchId) " +
                "AND (@tipeItem IS NULL OR sm.tipe_item = @tipeItem) " +
                "AND (@sumber IS NULL OR sm.sumber = @sumber) " +
                "ORDER BY sm.waktu DESC, sm.id DESC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@dari", dari);
                perintah.Parameters.AddWithValue("@sampai", sampaiAkhir);
                AddNullable(perintah, "@branchId", branchId);
                AddNullable(perintah, "@tipeItem", NullIfSemua(tipeItem));
                AddNullable(perintah, "@sumber", NullIfSemua(sumber));

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        bool masuk = string.Equals(BacaTeks(pembaca, "arah"), "in", StringComparison.Ordinal);
                        decimal qty = BacaDesimal(pembaca, "qty");

                        DataRow baris = tabel.NewRow();
                        baris["waktu"] = pembaca.GetDateTime(pembaca.GetOrdinal("waktu"));
                        baris["nomor_dokumen"] = BacaTeks(pembaca, "nomor_dokumen");
                        baris["nama_item"] = BacaTeks(pembaca, "nama_item");
                        baris["tipe_item"] = BacaTeks(pembaca, "tipe_item");
                        baris["satuan"] = BacaTeks(pembaca, "satuan");
                        baris["masuk"] = masuk ? qty : 0m;
                        baris["keluar"] = masuk ? 0m : qty;
                        baris["saldo"] = BacaDesimal(pembaca, "saldo");
                        baris["sumber"] = BacaTeks(pembaca, "sumber");
                        baris["keterangan"] = BacaTeks(pembaca, "keterangan");
                        baris["nama_user"] = BacaTeks(pembaca, "nama_user");
                        tabel.Rows.Add(baris);
                    }
                }
            }

            return tabel;
        }

        // ---------- Rekap shift ----------
        public DataTable AmbilRekapShift(DateTime dari, DateTime sampaiAkhir, int? branchId, int? userId)
        {
            const string query =
                "SELECT b.nama_cabang, u.nama_lengkap AS nama_kasir, s.waktu_buka, s.waktu_tutup, " +
                "s.modal_awal, s.uang_sistem, s.uang_fisik, s.selisih, s.status, " +
                "(SELECT COALESCE(SUM(t.total_akhir), 0) FROM transactions t " +
                " WHERE t.shift_id = s.id AND t.status = 'paid' AND t.tipe_bayar <> 'cash') AS total_non_tunai " +
                "FROM shifts s " +
                "JOIN branches b ON b.id = s.branch_id " +
                "JOIN users u ON u.id = s.user_id " +
                "WHERE s.waktu_buka >= @dari AND s.waktu_buka < @sampai " +
                "AND s.status = 'closed' " +
                "AND (@branchId IS NULL OR s.branch_id = @branchId) " +
                "AND (@userId IS NULL OR s.user_id = @userId) " +
                "ORDER BY s.waktu_buka DESC, s.id DESC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@dari", dari);
                perintah.Parameters.AddWithValue("@sampai", sampaiAkhir);
                AddNullable(perintah, "@branchId", branchId);
                AddNullable(perintah, "@userId", userId);

                koneksi.Open();
                return BacaTabelRekapShift(perintah);
            }
        }

        public DataTable AmbilRekapShiftById(int shiftId, int? branchId, int? userId)
        {
            const string query =
                "SELECT b.nama_cabang, u.nama_lengkap AS nama_kasir, s.waktu_buka, s.waktu_tutup, " +
                "s.modal_awal, s.uang_sistem, s.uang_fisik, s.selisih, s.status, " +
                "(SELECT COALESCE(SUM(t.total_akhir), 0) FROM transactions t " +
                " WHERE t.shift_id = s.id AND t.status = 'paid' AND t.tipe_bayar <> 'cash') AS total_non_tunai " +
                "FROM shifts s " +
                "JOIN branches b ON b.id = s.branch_id " +
                "JOIN users u ON u.id = s.user_id " +
                "WHERE s.id = @shiftId " +
                "AND s.status = 'closed' " +
                "AND (@branchId IS NULL OR s.branch_id = @branchId) " +
                "AND (@userId IS NULL OR s.user_id = @userId) " +
                "LIMIT 1";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@shiftId", shiftId);
                AddNullable(perintah, "@branchId", branchId);
                AddNullable(perintah, "@userId", userId);

                koneksi.Open();
                return BacaTabelRekapShift(perintah);
            }
        }

        private DataTable BacaTabelRekapShift(MySqlCommand perintah)
        {
            DataTable tabel = new DataTable();
            tabel.Columns.Add("nama_cabang", typeof(string));
            tabel.Columns.Add("nama_kasir", typeof(string));
            tabel.Columns.Add("waktu_buka", typeof(DateTime));
            tabel.Columns.Add("waktu_tutup", typeof(DateTime));
            tabel.Columns.Add("modal_awal", typeof(decimal));
            tabel.Columns.Add("total_tunai", typeof(decimal));
            tabel.Columns.Add("total_non_tunai", typeof(decimal));
            tabel.Columns.Add("uang_sistem", typeof(decimal));
            tabel.Columns.Add("uang_fisik", typeof(decimal));
            tabel.Columns.Add("selisih", typeof(decimal));
            tabel.Columns.Add("status", typeof(string));

            // waktu_tutup nullable -> kolom allow null.
            tabel.Columns["waktu_tutup"].AllowDBNull = true;

            using (MySqlDataReader pembaca = perintah.ExecuteReader())
            {
                while (pembaca.Read())
                {
                    decimal modalAwal = BacaDesimal(pembaca, "modal_awal");
                    decimal uangSistem = BacaDesimal(pembaca, "uang_sistem");
                    decimal totalTunai = uangSistem - modalAwal;
                    if (totalTunai < 0m)
                    {
                        totalTunai = 0m;
                    }

                    DataRow baris = tabel.NewRow();
                    baris["nama_cabang"] = BacaTeks(pembaca, "nama_cabang");
                    baris["nama_kasir"] = BacaTeks(pembaca, "nama_kasir");
                    baris["waktu_buka"] = pembaca.GetDateTime(pembaca.GetOrdinal("waktu_buka"));
                    int ordinalTutup = pembaca.GetOrdinal("waktu_tutup");
                    baris["waktu_tutup"] = pembaca.IsDBNull(ordinalTutup)
                        ? (object)DBNull.Value
                        : pembaca.GetDateTime(ordinalTutup);
                    baris["modal_awal"] = modalAwal;
                    baris["total_tunai"] = totalTunai;
                    baris["total_non_tunai"] = BacaDesimal(pembaca, "total_non_tunai");
                    baris["uang_sistem"] = uangSistem;
                    baris["uang_fisik"] = BacaDesimal(pembaca, "uang_fisik");
                    baris["selisih"] = BacaDesimal(pembaca, "selisih");
                    baris["status"] = BacaTeks(pembaca, "status");
                    tabel.Rows.Add(baris);
                }
            }

            return tabel;
        }

        // ---------- Dashboard produk terlaris ----------
        public List<ProdukTerlaris> AmbilProdukTerlaris(
            DateTime dari, DateTime sampaiAkhir, int? branchId, string urutan, int batas)
        {
            List<ProdukTerlaris> hasil = new List<ProdukTerlaris>();

            // 'qty' => urut jumlah terjual; selain itu => omzet. Dihitung di SQL hanya urutan, total di C#.
            string kolomUrut = urutan == "omzet" ? "omzet" : "qty_terjual";

            string query =
                "SELECT td.product_id, p.kode_item, p.nama_produk, SUM(td.qty) AS qty_terjual, " +
                "ROUND(SUM(td.subtotal - CASE WHEN t.subtotal > 0 " +
                "THEN (t.diskon * td.subtotal / t.subtotal) ELSE 0 END), 2) AS omzet " +
                "FROM transaction_details td " +
                "JOIN transactions t ON t.id = td.transaction_id " +
                "JOIN products p ON p.id = td.product_id " +
                "WHERE t.status = 'paid' " +
                "AND t.waktu >= @dari AND t.waktu < @sampai " +
                "AND (@branchId IS NULL OR t.branch_id = @branchId) " +
                "GROUP BY td.product_id, p.nama_produk, p.kode_item " +
                "ORDER BY " + kolomUrut + " DESC, p.nama_produk ASC, p.kode_item ASC " +
                "LIMIT @batas";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@dari", dari);
                perintah.Parameters.AddWithValue("@sampai", sampaiAkhir);
                AddNullable(perintah, "@branchId", branchId);
                perintah.Parameters.AddWithValue("@batas", batas);

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(new ProdukTerlaris
                        {
                            NamaProduk = BacaTeks(pembaca, "nama_produk"),
                            KodeItem = BacaTeks(pembaca, "kode_item"),
                            QtyTerjual = BacaDesimal(pembaca, "qty_terjual"),
                            Omzet = BacaDesimal(pembaca, "omzet")
                        });
                    }
                }
            }

            for (int i = 0; i < hasil.Count; i++)
            {
                hasil[i].No = i + 1;
            }

            return hasil;
        }

        // ---------- Pilihan filter ----------
        public List<Cabang> AmbilCabang()
        {
            List<Cabang> hasil = new List<Cabang>();
            const string query = "SELECT id, nama_cabang, is_pusat FROM branches ORDER BY is_pusat DESC, nama_cabang ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(new Cabang
                        {
                            Id = pembaca.GetInt32(pembaca.GetOrdinal("id")),
                            NamaCabang = BacaTeks(pembaca, "nama_cabang"),
                            IsPusat = Convert.ToInt32(pembaca["is_pusat"]) == 1
                        });
                    }
                }
            }

            return hasil;
        }

        public List<User> AmbilKasir(int? branchId)
        {
            List<User> hasil = new List<User>();

            // Kasir nonaktif tetap ditampilkan bila punya riwayat transaksi/shift,
            // supaya laporan historis tidak kehilangan filter kasir (Valen, minor).
            const string query =
                "SELECT u.id, u.branch_id, u.username, u.nama_lengkap, u.role, u.is_active FROM users u " +
                "WHERE (@branchId IS NULL OR u.branch_id = @branchId) " +
                "AND (u.is_active = 1 " +
                "OR EXISTS (SELECT 1 FROM transactions t WHERE t.user_id = u.id) " +
                "OR EXISTS (SELECT 1 FROM shifts s WHERE s.user_id = u.id)) " +
                "ORDER BY u.nama_lengkap ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                AddNullable(perintah, "@branchId", branchId);
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        int ordinalBranch = pembaca.GetOrdinal("branch_id");
                        hasil.Add(new User
                        {
                            Id = pembaca.GetInt32(pembaca.GetOrdinal("id")),
                            BranchId = pembaca.IsDBNull(ordinalBranch) ? (int?)null : pembaca.GetInt32(ordinalBranch),
                            Username = BacaTeks(pembaca, "username"),
                            NamaLengkap = BacaTeks(pembaca, "nama_lengkap"),
                            Role = BacaTeks(pembaca, "role"),
                            IsActive = Convert.ToInt32(pembaca["is_active"]) == 1
                        });
                    }
                }
            }

            return hasil;
        }

        // ---------- helper ----------
        private static void AddNullable(MySqlCommand perintah, string nama, object nilai)
        {
            perintah.Parameters.AddWithValue(nama, nilai == null ? (object)DBNull.Value : nilai);
        }

        private static string NullIfSemua(string nilai)
        {
            if (string.IsNullOrEmpty(nilai) || nilai == "Semua")
            {
                return null;
            }

            return nilai;
        }

        private static string BacaTeks(MySqlDataReader pembaca, string kolom)
        {
            int ordinal = pembaca.GetOrdinal(kolom);
            if (pembaca.IsDBNull(ordinal))
            {
                return "";
            }

            return pembaca.GetString(ordinal);
        }

        private static decimal BacaDesimal(MySqlDataReader pembaca, string kolom)
        {
            int ordinal = pembaca.GetOrdinal(kolom);
            if (pembaca.IsDBNull(ordinal))
            {
                return 0m;
            }

            return Convert.ToDecimal(pembaca[ordinal]);
        }
    }
}
