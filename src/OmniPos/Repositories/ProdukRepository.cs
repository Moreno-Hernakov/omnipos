using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    public class ProdukRepository
    {
        public List<Branch> AmbilSemuaCabang()
        {
            List<Branch> hasil = new List<Branch>();
            const string query =
                "SELECT id, nama_cabang, is_pusat " +
                "FROM branches " +
                "ORDER BY is_pusat DESC, nama_cabang ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        Branch cabang = new Branch();
                        cabang.Id = pembaca.GetInt32("id");
                        cabang.NamaCabang = pembaca.GetString("nama_cabang");
                        cabang.IsPusat = pembaca.GetBoolean("is_pusat");
                        hasil.Add(cabang);
                    }
                }
            }

            return hasil;
        }

        public List<Produk> AmbilBerdasarkanBranch(
            int branchId,
            string kataKunci,
            int? categoryId,
            string tipe,
            bool tampilkanNonaktif)
        {
            List<Produk> hasil = new List<Produk>();
            string query =
                "SELECT p.id, p.branch_id, p.category_id, p.catalog_product_id, c.nama_kategori, " +
                "p.kode_item, p.nama_produk, p.tipe, p.harga_jual, p.hpp_manual, p.stok, p.is_active " +
                "FROM products p " +
                "LEFT JOIN categories c ON c.id = p.category_id " +
                "WHERE p.branch_id = @branchId ";

            if (!tampilkanNonaktif)
            {
                query += "AND p.is_active = 1 ";
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query += "AND p.category_id = @categoryId ";
            }

            if (!string.IsNullOrEmpty(tipe) && tipe != "Semua")
            {
                query += "AND p.tipe = @tipe ";
            }

            if (!string.IsNullOrWhiteSpace(kataKunci))
            {
                query += "AND (p.kode_item LIKE @kata OR p.nama_produk LIKE @kata) ";
            }

            query += "ORDER BY p.is_active DESC, p.nama_produk ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);

                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    perintah.Parameters.AddWithValue("@categoryId", categoryId.Value);
                }

                if (!string.IsNullOrEmpty(tipe) && tipe != "Semua")
                {
                    perintah.Parameters.AddWithValue("@tipe", tipe);
                }

                if (!string.IsNullOrWhiteSpace(kataKunci))
                {
                    perintah.Parameters.AddWithValue("@kata", "%" + kataKunci.Trim() + "%");
                }

                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(MapProduk(pembaca));
                    }
                }
            }

            return hasil;
        }

        public List<Produk> AmbilMenuFnbBerdasarkanBranch(int branchId)
        {
            List<Produk> hasil = new List<Produk>();
            const string query =
                "SELECT p.id, p.branch_id, p.category_id, p.catalog_product_id, c.nama_kategori, " +
                "p.kode_item, p.nama_produk, p.tipe, p.harga_jual, p.hpp_manual, p.stok, p.is_active " +
                "FROM products p " +
                "LEFT JOIN categories c ON c.id = p.category_id " +
                "WHERE p.branch_id = @branchId AND p.tipe = 'fnb' " +
                "ORDER BY p.is_active DESC, p.nama_produk ASC";

            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi))
            {
                perintah.Parameters.AddWithValue("@branchId", branchId);
                koneksi.Open();

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        hasil.Add(MapProduk(pembaca));
                    }
                }
            }

            return hasil;
        }

        public Produk AmbilById(int id)
        {
            using (MySqlConnection koneksi = KoneksiDB.GetConnection())
            {
                koneksi.Open();
                return AmbilById(koneksi, null, id, false);
            }
        }

        public Produk AmbilById(MySqlConnection koneksi, MySqlTransaction transaksi,
            int id, bool kunci)
        {
            string query =
                "SELECT p.id,p.branch_id,p.category_id,p.catalog_product_id,c.nama_kategori,p.kode_item,p.nama_produk," +
                "p.tipe,p.harga_jual,p.hpp_manual,p.stok,p.is_active FROM products p " +
                "LEFT JOIN categories c ON c.id=p.category_id WHERE p.id=@id LIMIT 1" +
                (kunci ? " FOR UPDATE" : "");
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", id);
                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                    return pembaca.Read() ? MapProduk(pembaca) : null;
            }
        }

        public bool CekKodeItemAda(MySqlConnection koneksi, MySqlTransaction transaksi,
            int branchId, string kodeItem, int excludeId)
        {
            const string query = "SELECT COUNT(*) FROM products WHERE branch_id=@cabang " +
                "AND LOWER(kode_item)=LOWER(@kode) AND id<>@id";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@cabang", branchId);
                perintah.Parameters.AddWithValue("@kode", kodeItem);
                perintah.Parameters.AddWithValue("@id", excludeId);
                return Convert.ToInt32(perintah.ExecuteScalar()) > 0;
            }
        }

        public int Tambah(MySqlConnection koneksi, MySqlTransaction transaksi, Produk produk)
        {
            const string query = "INSERT INTO products(branch_id,category_id,catalog_product_id,kode_item,nama_produk," +
                "tipe,harga_jual,hpp_manual,stok,is_active) VALUES(@cabang,@kategori,@katalog,@kode,@nama," +
                "@tipe,@harga,@hpp,0,@aktif); SELECT LAST_INSERT_ID();";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                IsiParameter(perintah, produk);
                perintah.Parameters.AddWithValue("@cabang", produk.BranchId);
                return Convert.ToInt32(perintah.ExecuteScalar());
            }
        }

        public void Ubah(MySqlConnection koneksi, MySqlTransaction transaksi,
            Produk produk, bool hppOtomatis)
        {
            // HPP otomatis tidak pernah ditulis ulang oleh master; stok/cabang juga tidak diedit.
            string query = "UPDATE products SET category_id=@kategori,catalog_product_id=@katalog,kode_item=@kode," +
                "nama_produk=@nama,tipe=@tipe,harga_jual=@harga,is_active=@aktif" +
                (hppOtomatis ? "" : ",hpp_manual=@hpp") + " WHERE id=@id";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                IsiParameter(perintah, produk);
                perintah.Parameters.AddWithValue("@id", produk.Id);
                perintah.ExecuteNonQuery();
            }
        }

        private void IsiParameter(MySqlCommand perintah, Produk produk)
        {
            perintah.Parameters.AddWithValue("@kategori", (object)produk.CategoryId ?? DBNull.Value);
            perintah.Parameters.AddWithValue("@katalog", (object)produk.KatalogId ?? DBNull.Value);
            perintah.Parameters.AddWithValue("@kode", produk.KodeItem);
            perintah.Parameters.AddWithValue("@nama", produk.NamaProduk);
            perintah.Parameters.AddWithValue("@tipe", produk.Tipe);
            perintah.Parameters.AddWithValue("@harga", produk.HargaJual);
            perintah.Parameters.AddWithValue("@hpp", produk.HppManual);
            perintah.Parameters.AddWithValue("@aktif", produk.IsActive ? 1 : 0);
        }

        public bool SudahDipakai(MySqlConnection koneksi, MySqlTransaction transaksi, int id)
        {
            const string query = "SELECT EXISTS(SELECT 1 FROM product_recipes WHERE product_id=@id) " +
                "OR EXISTS(SELECT 1 FROM transaction_details WHERE product_id=@id) " +
                "OR EXISTS(SELECT 1 FROM stock_movements WHERE tipe_item='product' AND item_id=@id) " +
                "OR EXISTS(SELECT 1 FROM stock_transfer_details WHERE tipe_item='product' " +
                "AND (item_id=@id OR tujuan_product_id=@id))";
            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", id);
                return Convert.ToInt32(perintah.ExecuteScalar()) != 0;
            }
        }

        public void UbahStatusAktif(MySqlConnection koneksi, MySqlTransaction transaksi,
            int id, bool isActive)
        {
            using (MySqlCommand perintah = new MySqlCommand(
                "UPDATE products SET is_active=@aktif WHERE id=@id", koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", id);
                perintah.Parameters.AddWithValue("@aktif", isActive ? 1 : 0);
                perintah.ExecuteNonQuery();
            }
        }

        private Produk MapProduk(MySqlDataReader pembaca)
        {
            Produk item = new Produk();
            item.Id = pembaca.GetInt32("id");
            item.BranchId = pembaca.GetInt32("branch_id");
            item.CategoryId = pembaca.IsDBNull(pembaca.GetOrdinal("category_id"))
                ? (int?)null
                : pembaca.GetInt32("category_id");
            item.KatalogId = pembaca.IsDBNull(pembaca.GetOrdinal("catalog_product_id"))
                ? (int?)null : pembaca.GetInt32("catalog_product_id");
            item.NamaKategori = pembaca.IsDBNull(pembaca.GetOrdinal("nama_kategori"))
                ? "-"
                : pembaca.GetString("nama_kategori");
            item.KodeItem = pembaca.GetString("kode_item");
            item.NamaProduk = pembaca.GetString("nama_produk");
            item.Tipe = pembaca.GetString("tipe");
            item.HargaJual = pembaca.GetDecimal("harga_jual");
            item.HppManual = pembaca.GetDecimal("hpp_manual");
            item.Stok = pembaca.GetDecimal("stok");
            item.IsActive = pembaca.GetBoolean("is_active");
            return item;
        }
    }
}
