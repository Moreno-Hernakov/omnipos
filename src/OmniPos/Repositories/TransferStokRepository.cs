using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using OmniPos.Models;

namespace OmniPos.Repositories
{
    // Header/detail transfer, penomoran, dan transisi status. Tidak commit sendiri.
    public class TransferStokRepository
    {
        public TransferStok AmbilHeader(MySqlConnection koneksi, MySqlTransaction transaksi,
            int transferId, bool kunci)
        {
            string query =
                "SELECT id, nomor_transfer, dari_branch_id, ke_branch_id, user_id, tanggal, status " +
                "FROM stock_transfers WHERE id = @id" + (kunci ? " FOR UPDATE" : "");

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", transferId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    if (!pembaca.Read())
                    {
                        return null;
                    }

                    TransferStok header = new TransferStok();
                    header.Id = pembaca.GetInt32("id");
                    header.NomorTransfer = pembaca.GetString("nomor_transfer");
                    header.CabangAsalId = pembaca.GetInt32("dari_branch_id");
                    header.CabangTujuanId = pembaca.GetInt32("ke_branch_id");
                    header.UserId = pembaca.GetInt32("user_id");
                    header.Tanggal = pembaca.GetDateTime("tanggal");
                    header.Status = pembaca.GetString("status");
                    return header;
                }
            }
        }

        public List<BarisTransferStok> AmbilDetail(MySqlConnection koneksi,
            MySqlTransaction transaksi, int transferId)
        {
            const string query =
                "SELECT d.tipe_item, d.item_id, d.tujuan_product_id, d.catalog_product_id, c.sku, d.qty, " +
                "COALESCE(p.nama_produk, r.nama_bahan, CONCAT('[Item hilang #', d.item_id, ']')) AS nama_asal, " +
                "t.nama_produk AS nama_tujuan " +
                "FROM stock_transfer_details d " +
                "LEFT JOIN products p ON d.tipe_item = 'product' AND p.id = d.item_id " +
                "LEFT JOIN raw_materials r ON d.tipe_item = 'material' AND r.id = d.item_id " +
                "LEFT JOIN products t ON t.id = d.tujuan_product_id " +
                "LEFT JOIN product_catalog c ON c.id=d.catalog_product_id " +
                "WHERE d.transfer_id = @id ORDER BY d.id";

            List<BarisTransferStok> hasil = new List<BarisTransferStok>();

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@id", transferId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        BarisTransferStok baris = new BarisTransferStok();
                        baris.TipeItem = pembaca.GetString("tipe_item");
                        baris.ItemAsalId = pembaca.GetInt32("item_id");
                        baris.ProdukTujuanId = pembaca.IsDBNull(pembaca.GetOrdinal("tujuan_product_id"))
                            ? (int?)null
                            : pembaca.GetInt32("tujuan_product_id");
                        baris.Qty = pembaca.GetDecimal("qty");
                        baris.NamaItemAsal = pembaca.GetString("nama_asal");
                        baris.NamaProdukTujuan = pembaca.IsDBNull(pembaca.GetOrdinal("nama_tujuan"))
                            ? null
                            : pembaca.GetString("nama_tujuan");
                        baris.KatalogId = pembaca.IsDBNull(pembaca.GetOrdinal("catalog_product_id"))
                            ? (int?)null : pembaca.GetInt32("catalog_product_id");
                        baris.SkuKatalog = pembaca.IsDBNull(pembaca.GetOrdinal("sku")) ? null : pembaca.GetString("sku");
                        baris.IdentitasTerverifikasi = baris.TipeItem == "material" || baris.KatalogId.HasValue;
                        hasil.Add(baris);
                    }
                }
            }

            return hasil;
        }

        public string AmbilNomorBerikut(MySqlConnection koneksi, MySqlTransaction transaksi,
            int cabangAsalId, DateTime waktu)
        {
            string prefix = "TRF-" + cabangAsalId.ToString("D2") + "-" + waktu.ToString("yyyyMMdd") + "-";

            const string query =
                "SELECT nomor_transfer FROM stock_transfers " +
                "WHERE nomor_transfer LIKE @pola " +
                "AND SUBSTRING(nomor_transfer, @panjang + 1) REGEXP '^[0-9]+$' " +
                "ORDER BY CAST(SUBSTRING(nomor_transfer, @panjang + 1) AS UNSIGNED) DESC LIMIT 1";

            long urut = 0;

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@pola", prefix + "%");
                perintah.Parameters.AddWithValue("@panjang", prefix.Length);

                object hasil = perintah.ExecuteScalar();

                if (hasil != null && hasil != DBNull.Value)
                {
                    string nomor = hasil.ToString();
                    string suffix = nomor.Substring(prefix.Length);
                    long nilai;

                    if (!long.TryParse(suffix, System.Globalization.NumberStyles.None,
                        System.Globalization.CultureInfo.InvariantCulture, out nilai) || nilai <= 0)
                    {
                        throw new InvalidOperationException("Urutan nomor transfer tidak valid.");
                    }

                    if (nilai == long.MaxValue)
                    {
                        throw new InvalidOperationException("Nomor transfer telah mencapai batas.");
                    }

                    urut = nilai;
                }
            }

            return prefix + (urut + 1).ToString("D4", System.Globalization.CultureInfo.InvariantCulture);

        }

        public int SimpanTransfer(MySqlConnection koneksi, MySqlTransaction transaksi,
            string nomor, int cabangAsalId, int cabangTujuanId,
            List<BarisTransferStok> detailTerselesaikan, int userId, DateTime waktu)
        {
            const string queryHeader =
                "INSERT INTO stock_transfers (nomor_transfer, dari_branch_id, ke_branch_id, user_id, tanggal, status) " +
                "VALUES (@nomor, @asal, @tujuan, @user, @waktu, 'pending')";

            int transferId;

            using (MySqlCommand perintah = new MySqlCommand(queryHeader, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@nomor", nomor);
                perintah.Parameters.AddWithValue("@asal", cabangAsalId);
                perintah.Parameters.AddWithValue("@tujuan", cabangTujuanId);
                perintah.Parameters.AddWithValue("@user", userId);
                perintah.Parameters.AddWithValue("@waktu", waktu);
                perintah.ExecuteNonQuery();
                transferId = (int)perintah.LastInsertedId;
            }

            const string queryDetail =
                "INSERT INTO stock_transfer_details (transfer_id, tipe_item, item_id, tujuan_product_id, catalog_product_id, qty) " +
                "VALUES (@transfer, @tipe, @item, @tujuan, @katalog, @qty)";

            foreach (BarisTransferStok baris in detailTerselesaikan)
            {
                using (MySqlCommand perintah = new MySqlCommand(queryDetail, koneksi, transaksi))
                {
                    perintah.Parameters.AddWithValue("@transfer", transferId);
                    perintah.Parameters.AddWithValue("@tipe", baris.TipeItem);
                    perintah.Parameters.AddWithValue("@item", baris.ItemAsalId);
                    perintah.Parameters.AddWithValue("@tujuan", baris.ProdukTujuanId.HasValue
                        ? (object)baris.ProdukTujuanId.Value
                        : DBNull.Value);
                    perintah.Parameters.AddWithValue("@qty", baris.Qty);
                    perintah.Parameters.AddWithValue("@katalog", (object)baris.KatalogId ?? DBNull.Value);
                    perintah.ExecuteNonQuery();
                }
            }

            return transferId;
        }

        public void UbahStatusPending(MySqlConnection koneksi, MySqlTransaction transaksi,
            int transferId, string statusBaru)
        {
            const string query =
                "UPDATE stock_transfers SET status = @baru WHERE id = @id AND status = 'pending'";

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@baru", statusBaru);
                perintah.Parameters.AddWithValue("@id", transferId);

                if (perintah.ExecuteNonQuery() != 1)
                {
                    throw new InvalidOperationException(
                        "Status transfer sudah berubah. Muat ulang daftar transfer.");
                }
            }
        }

        public List<MutasiInventaris> AmbilMutasiKirim(MySqlConnection koneksi,
            MySqlTransaction transaksi, int transferId)
        {
            const string query =
                "SELECT branch_id, tipe_item, item_id, arah, qty, stok_sebelum, stok_sesudah, " +
                "sumber, ref_id, nomor_dokumen, keterangan, user_id, waktu " +
                "FROM stock_movements WHERE sumber = 'transfer_out' AND ref_id = @ref " +
                "ORDER BY id";

            List<MutasiInventaris> hasil = new List<MutasiInventaris>();

            using (MySqlCommand perintah = new MySqlCommand(query, koneksi, transaksi))
            {
                perintah.Parameters.AddWithValue("@ref", transferId);

                using (MySqlDataReader pembaca = perintah.ExecuteReader())
                {
                    while (pembaca.Read())
                    {
                        MutasiInventaris mutasi = new MutasiInventaris();
                        mutasi.CabangId = pembaca.GetInt32("branch_id");
                        mutasi.TipeItem = pembaca.GetString("tipe_item");
                        mutasi.ItemId = pembaca.GetInt32("item_id");
                        mutasi.Arah = pembaca.GetString("arah");
                        mutasi.Qty = pembaca.GetDecimal("qty");
                        mutasi.StokSebelum = pembaca.GetDecimal("stok_sebelum");
                        mutasi.StokSesudah = pembaca.GetDecimal("stok_sesudah");
                        mutasi.Sumber = pembaca.GetString("sumber");
                        mutasi.RefId = pembaca.IsDBNull(pembaca.GetOrdinal("ref_id"))
                            ? (int?)null
                            : pembaca.GetInt32("ref_id");
                        mutasi.NomorDokumen = pembaca.IsDBNull(pembaca.GetOrdinal("nomor_dokumen"))
                            ? null
                            : pembaca.GetString("nomor_dokumen");
                        mutasi.Keterangan = pembaca.IsDBNull(pembaca.GetOrdinal("keterangan"))
                            ? null
                            : pembaca.GetString("keterangan");
                        mutasi.UserId = pembaca.IsDBNull(pembaca.GetOrdinal("user_id"))
                            ? 0
                            : pembaca.GetInt32("user_id");
                        mutasi.Waktu = pembaca.GetDateTime("waktu");
                        hasil.Add(mutasi);
                    }
                }
            }

            return hasil;
        }
    }
}
