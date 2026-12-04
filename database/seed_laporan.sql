-- ========================================================
-- SEEDER LAPORAN: OMNIPOS DB V1
--
-- Target      : db_uas_pos (database aktif aplikasi)
-- Jalankan    : setelah schema_pos.sql dan seed_demo.sql
-- Sifat       : additive, idempotent, bukan migration atau reset data
--
-- Semua invoice/document memakai prefix VALEN-RPT- sebagai kunci stabil
-- kompatibilitas rerun. Baris mutasi stok baru memakai marker REPORT-SEED;
-- fixture sintetis ini hanya untuk laporan dan tidak mengubah products.stok
-- atau branch_materials.stok, serta bukan saldo inventaris aktif.
--
-- Cakupan fixture:
--   * paid, hold, dan void; cash, qris, dan transfer
--   * tanggal 2026-11-01 s.d. 2026-11-26, dua cabang, pelanggan dan walk-in
--   * ranking 11 produk, kuantitas seri, diskon nol/sebagian/penuh
--   * snapshot HPP berbeda pada detail, termasuk tiga baris sen
--   * shift closed/open dan mutasi stok seluruh sumber v1
--
-- Database v1 tidak memiliki kolom settlement DB v2. Skrip ini hanya memakai
-- tabel, kolom, dan ENUM dari database/schema_pos.sql.
-- ========================================================

USE `db_uas_pos`;

-- --------------------------------------------------------
-- Shift fixture
-- --------------------------------------------------------
-- Shift 1: cash paid = 125400.01, non-cash dihitung dari qris/transfer.
-- Shift 2: cash paid = 14850.00, non-cash paid = 52800.00.
INSERT INTO `shifts`
(`branch_id`, `user_id`, `waktu_buka`, `waktu_tutup`, `modal_awal`, `uang_sistem`, `uang_fisik`, `selisih`, `status`)
SELECT f.`branch_id`, f.`user_id`, f.`waktu_buka`, f.`waktu_tutup`, f.`modal_awal`, f.`uang_sistem`, f.`uang_fisik`, f.`selisih`, f.`status`
FROM (
    SELECT 1 AS `branch_id`, 3 AS `user_id`, '2026-11-20 08:00:00' AS `waktu_buka`, '2026-11-20 18:00:00' AS `waktu_tutup`, 100000.00 AS `modal_awal`, 225400.01 AS `uang_sistem`, 225500.01 AS `uang_fisik`, 100.00 AS `selisih`, 'closed' AS `status`
    UNION ALL
    SELECT 2, 4, '2026-11-21 09:00:00', '2026-11-21 17:00:00', 150000.00, 164850.00, 164800.00, -50.00, 'closed'
    UNION ALL
    SELECT 1, 3, '2026-11-30 08:00:00', NULL, 50000.00, 50000.00, 0.00, 0.00, 'open'
) AS f
WHERE NOT EXISTS (
    SELECT 1
    FROM `shifts` AS s
    WHERE s.`branch_id` = f.`branch_id`
      AND s.`user_id` = f.`user_id`
      AND s.`waktu_buka` = f.`waktu_buka`
);

-- --------------------------------------------------------
-- Transaction header fixture
-- --------------------------------------------------------
-- Shift references are resolved by their stable natural key. Hold deliberately
-- has NULL shift_id because it has not received money yet. The 2026-11-01 case
-- anchors the low end of the report period and also has NULL shift_id, so it
-- cannot leak into any shift aggregation or open/close total.
INSERT INTO `transactions`
(`nomor_nota`, `branch_id`, `user_id`, `customer_id`, `shift_id`, `waktu`, `subtotal`, `diskon`, `pajak`, `total_akhir`, `uang_bayar`, `kembalian`, `tipe_bayar`, `status`, `label_meja_pelanggan`)
SELECT f.`nomor_nota`, f.`branch_id`, f.`user_id`, f.`customer_id`,
       CASE WHEN f.`shift_kind` = 'shift1' THEN (
           SELECT s.`id` FROM `shifts` AS s
           WHERE s.`branch_id` = 1 AND s.`user_id` = 3 AND s.`waktu_buka` = '2026-11-20 08:00:00'
           LIMIT 1
       )
       WHEN f.`shift_kind` = 'shift2' THEN (
           SELECT s.`id` FROM `shifts` AS s
           WHERE s.`branch_id` = 2 AND s.`user_id` = 4 AND s.`waktu_buka` = '2026-11-21 09:00:00'
           LIMIT 1
       )
       ELSE NULL END,
       f.`waktu`, f.`subtotal`, f.`diskon`, f.`pajak`, f.`total_akhir`, f.`uang_bayar`, f.`kembalian`, f.`tipe_bayar`, f.`status`, f.`label_meja_pelanggan`
FROM (
    SELECT 'VALEN-RPT-20261101-001' AS `nomor_nota`, 1 AS `branch_id`, 3 AS `user_id`, NULL AS `customer_id`, NULL AS `shift_kind`, '2026-11-01 08:15:00' AS `waktu`, 12000.00 AS `subtotal`, 0.00 AS `diskon`, 1200.00 AS `pajak`, 13200.00 AS `total_akhir`, 15000.00 AS `uang_bayar`, 1800.00 AS `kembalian`, 'cash' AS `tipe_bayar`, 'paid' AS `status`, NULL AS `label_meja_pelanggan`
    UNION ALL SELECT 'VALEN-RPT-20261120-001', 1, 3, NULL, 'shift1', '2026-11-20 09:00:00', 8000.00, 0.00, 800.00, 8800.00, 10000.00, 1200.00, 'cash', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261120-002', 1, 3, 1, 'shift1', '2026-11-20 09:30:00', 5000.00, 0.00, 500.00, 5500.00, 5500.00, 0.00, 'qris', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261120-003', 1, 3, 2, 'shift1', '2026-11-20 10:00:00', 12000.00, 1000.00, 1100.00, 12100.00, 12100.00, 0.00, 'transfer', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261120-004', 1, 3, NULL, 'shift1', '2026-11-20 10:30:00', 15000.00, 0.00, 1500.00, 16500.00, 20000.00, 3500.00, 'cash', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261120-005', 1, 3, 1, 'shift1', '2026-11-20 11:00:00', 22000.00, 0.00, 2200.00, 24200.00, 25000.00, 800.00, 'cash', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261120-006', 1, 3, NULL, 'shift1', '2026-11-20 11:30:00', 36000.00, 0.00, 3600.00, 39600.00, 39600.00, 0.00, 'qris', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261120-007', 1, 3, 2, 'shift1', '2026-11-20 12:00:00', 25000.00, 500.00, 2450.00, 26950.00, 26950.00, 0.00, 'transfer', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261120-008', 1, 3, NULL, 'shift1', '2026-11-20 13:00:00', 60000.00, 0.00, 6000.00, 66000.00, 70000.00, 4000.00, 'cash', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261120-009', 1, 3, NULL, 'shift1', '2026-11-20 14:00:00', 50000.00, 0.00, 5000.00, 55000.00, 55000.00, 0.00, 'qris', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261121-010', 2, 4, 3, 'shift2', '2026-11-21 10:00:00', 13500.00, 0.00, 1350.00, 14850.00, 15000.00, 150.00, 'cash', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261121-011', 2, 4, 3, 'shift2', '2026-11-21 11:00:00', 48000.00, 0.00, 4800.00, 52800.00, 52800.00, 0.00, 'qris', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261122-012', 1, 3, 1, NULL, '2026-11-22 12:00:00', 4000.00, 0.00, 400.00, 4400.00, 0.00, 0.00, 'cash', 'hold', 'Meja A1'
    UNION ALL SELECT 'VALEN-RPT-20261122-013', 1, 3, NULL, 'shift1', '2026-11-22 13:00:00', 18000.00, 0.00, 1800.00, 19800.00, 19800.00, 0.00, 'qris', 'void', NULL
    UNION ALL SELECT 'VALEN-RPT-20261123-014', 1, 3, NULL, 'shift1', '2026-11-23 09:00:00', 0.03, 0.02, 0.00, 0.01, 0.01, 0.00, 'cash', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261125-015', 1, 3, NULL, 'shift1', '2026-11-25 09:00:00', 10000.00, 1000.00, 900.00, 9900.00, 10000.00, 100.00, 'cash', 'paid', NULL
    UNION ALL SELECT 'VALEN-RPT-20261126-016', 1, 3, NULL, 'shift1', '2026-11-26 09:00:00', 10000.00, 10000.00, 0.00, 0.00, 0.00, 0.00, 'cash', 'paid', NULL
) AS f
WHERE NOT EXISTS (
    SELECT 1 FROM `transactions` AS t WHERE t.`nomor_nota` = f.`nomor_nota`
);

-- --------------------------------------------------------
-- Transaction detail fixture
-- --------------------------------------------------------
-- Exact-value guards make the detail rows repeatable without replacing or
-- changing any existing row. The two product-2 lines on invoice 015 preserve
-- different HPP snapshots for the same product.
INSERT INTO `transaction_details`
(`transaction_id`, `product_id`, `qty`, `harga_satuan`, `hpp_satuan`, `subtotal`)
SELECT t.`id`, f.`product_id`, f.`qty`, f.`harga_satuan`, f.`hpp_satuan`, f.`subtotal`
FROM (
    SELECT 'VALEN-RPT-20261101-001' AS `nomor_nota`, 1 AS `product_id`, 3.00 AS `qty`, 4000.00 AS `harga_satuan`, 2200.00 AS `hpp_satuan`, 12000.00 AS `subtotal`
    UNION ALL SELECT 'VALEN-RPT-20261120-001', 1, 2.00, 4000.00, 2200.00, 8000.00
    UNION ALL SELECT 'VALEN-RPT-20261120-002', 2, 1.00, 5000.00, 3000.00, 5000.00
    UNION ALL SELECT 'VALEN-RPT-20261120-003', 3, 1.00, 12000.00, 7500.00, 12000.00
    UNION ALL SELECT 'VALEN-RPT-20261120-004', 4, 1.00, 15000.00, 9500.00, 15000.00
    UNION ALL SELECT 'VALEN-RPT-20261120-005', 5, 1.00, 22000.00, 9500.00, 22000.00
    UNION ALL SELECT 'VALEN-RPT-20261120-006', 6, 2.00, 18000.00, 6300.00, 36000.00
    UNION ALL SELECT 'VALEN-RPT-20261120-007', 7, 1.00, 25000.00, 4640.00, 25000.00
    UNION ALL SELECT 'VALEN-RPT-20261120-008', 8, 1.00, 60000.00, 25000.00, 60000.00
    UNION ALL SELECT 'VALEN-RPT-20261120-009', 9, 2.00, 25000.00, 8000.00, 50000.00
    UNION ALL SELECT 'VALEN-RPT-20261121-010', 10, 3.00, 4500.00, 2400.00, 13500.00
    UNION ALL SELECT 'VALEN-RPT-20261121-011', 11, 2.00, 24000.00, 9500.00, 48000.00
    UNION ALL SELECT 'VALEN-RPT-20261122-012', 1, 1.00, 4000.00, 2200.00, 4000.00
    UNION ALL SELECT 'VALEN-RPT-20261122-013', 6, 1.00, 18000.00, 6300.00, 18000.00
    UNION ALL SELECT 'VALEN-RPT-20261123-014', 1, 1.00, 0.01, 0.01, 0.01
    UNION ALL SELECT 'VALEN-RPT-20261123-014', 2, 1.00, 0.01, 0.02, 0.01
    UNION ALL SELECT 'VALEN-RPT-20261123-014', 3, 1.00, 0.01, 0.03, 0.01
    UNION ALL SELECT 'VALEN-RPT-20261125-015', 2, 1.00, 5000.00, 3000.00, 5000.00
    UNION ALL SELECT 'VALEN-RPT-20261125-015', 2, 1.00, 5000.00, 3100.00, 5000.00
    UNION ALL SELECT 'VALEN-RPT-20261126-016', 3, 1.00, 10000.00, 7500.00, 10000.00
) AS f
INNER JOIN `transactions` AS t ON t.`nomor_nota` = f.`nomor_nota`
WHERE NOT EXISTS (
    SELECT 1
    FROM `transaction_details` AS d
    WHERE d.`transaction_id` = t.`id`
      AND d.`product_id` = f.`product_id`
      AND d.`qty` = f.`qty`
      AND d.`harga_satuan` = f.`harga_satuan`
      AND d.`hpp_satuan` = f.`hpp_satuan`
      AND d.`subtotal` = f.`subtotal`
);

-- --------------------------------------------------------
-- Synthetic stock movement fixture
-- --------------------------------------------------------
-- These rows intentionally do not change product/material master balances.
-- Each document number is a reserved idempotency key.
INSERT INTO `stock_movements`
(`branch_id`, `tipe_item`, `item_id`, `arah`, `qty`, `stok_sebelum`, `stok_sesudah`, `sumber`, `ref_id`, `nomor_dokumen`, `keterangan`, `user_id`, `waktu`)
SELECT f.`branch_id`, f.`tipe_item`, f.`item_id`, f.`arah`, f.`qty`, f.`stok_sebelum`, f.`stok_sesudah`, f.`sumber`, f.`ref_id`, f.`nomor_dokumen`, f.`keterangan`, f.`user_id`, f.`waktu`
FROM (
    SELECT 1 AS `branch_id`, 'product' AS `tipe_item`, 1 AS `item_id`, 'out' AS `arah`, 2.00 AS `qty`, 120.00 AS `stok_sebelum`, 118.00 AS `stok_sesudah`, 'sale' AS `sumber`, NULL AS `ref_id`, 'VALEN-RPT-MOV-SALE-P01' AS `nomor_dokumen`, 'REPORT-SEED fixture only; does not change master stock' AS `keterangan`, 3 AS `user_id`, '2026-11-20 09:00:00' AS `waktu`
    UNION ALL SELECT 1, 'product', 2, 'in', 10.00, 80.00, 90.00, 'restock', NULL, 'VALEN-RPT-MOV-RESTOCK-P02', 'REPORT-SEED fixture only; does not change master stock', 1, '2026-11-20 08:30:00'
    UNION ALL SELECT 1, 'material', 1, 'in', 500.00, 5000.00, 5500.00, 'opname', NULL, 'VALEN-RPT-MOV-OPNAME-M01', 'REPORT-SEED fixture only; does not change master stock', 1, '2026-11-20 08:45:00'
    UNION ALL SELECT 2, 'material', 2, 'in', 250.00, 6000.00, 6250.00, 'transfer_in', NULL, 'VALEN-RPT-MOV-TRANSFER-IN-M02', 'REPORT-SEED fixture only; does not change master stock', 4, '2026-11-21 09:15:00'
    UNION ALL SELECT 2, 'product', 10, 'out', 5.00, 60.00, 55.00, 'transfer_out', NULL, 'VALEN-RPT-MOV-TRANSFER-OUT-P10', 'REPORT-SEED fixture only; does not change master stock', 1, '2026-11-21 09:00:00'
    UNION ALL SELECT 1, 'product', 4, 'in', 2.00, 30.00, 32.00, 'void', NULL, 'VALEN-RPT-MOV-VOID-P04', 'REPORT-SEED fixture only; does not change master stock', 1, '2026-11-22 13:30:00'
) AS f
WHERE NOT EXISTS (
    SELECT 1 FROM `stock_movements` AS m WHERE m.`nomor_dokumen` = f.`nomor_dokumen`
);
