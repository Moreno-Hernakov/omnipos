# Report Seeder v1 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add repeatable v1-compatible report fixtures without modifying schema, base demo data, stock balances, or the v2 workstream.

**Architecture:** A standalone additive SQL fixture script targets only `db_uas_pos` v1 and uses reserved invoice/document identifiers plus `NOT EXISTS` guards for rows whose tables lack unique fixture keys. The database README documents prerequisites, invocation, expected query slices, and that synthetic ledger rows do not change or certify master stock balances.

**Tech Stack:** MySQL 8 / MariaDB SQL; PowerShell 5.1 and bundled MariaDB 11.4.5 client/server for isolated verification; Markdown.

**Spec:** `docs/superpowers/specs/2026-12-04-valen-v1-report-seeder-design.md`

## Global Constraints

- Active application database remains v1: `db_uas_pos`.
- No schema changes, migrations, resets, drops, or edits to `schema_pos.sql`, `seed_demo.sql`, `database/v2/`, application code, or `App.config`.
- Fixture DML must be additive and idempotent; it must neither delete nor update existing rows or mutate product/material balance columns.
- Use only v1 tables, columns, and ENUM values; never use `waktu_bayar`, `pelunas_user_id`, `tujuan_product_id`, or `transfer_cancel`.
- Verify against a fresh isolated MariaDB datadir and port, not the machine’s existing server/database.
- Selectively commit only the feature’s own files; preserve all pre-existing user WIP.

## Review Focus

1. Running the seeder twice must not add duplicate headers, details, shifts, or movements; verify per-fixture counts before and after run two.
2. Seeded dashboard sales must have at least 11 distinct paid product rows and deterministic quantity ties; query ranking using the contract tie-break `product.id ASC`.
3. Gross-profit fixtures must distinguish line-level HPP snapshots, discount allocation, full discount with nonzero cost, and three one-cent lines with a two-cent discount; query expected `omzet`/`hpp` source values.
4. Closed/open shift cases must have a closed shift whose expected cash, non-cash, opening funds, system amount, physical amount, and difference can be derived from `transactions.total_akhir`; include two branches/cashiers and one open shift.
5. Stock ledger fixtures must span all six v1 source enums and both item types while keeping `products.stok` and `branch_materials.stok` unchanged; query source, item type, unit, and the sentinel explanation.

---

### Task 1: Add v1 report fixture SQL

**Files:**
- Create: `database/seed_laporan.sql`
- Read-only reference: `database/schema_pos.sql`, `database/seed_demo.sql`, `docs/06-SPESIFIKASI.md` §5.5–5.6, §9.2

**Interfaces:**
- Consumes: standard v1 setup (`database/schema_pos.sql` + `database/seed_demo.sql`), with seeded branch IDs 1–2, users 1–5, products 1–11, customers 1–3.
- Produces: SQL that inserts stable fixture shifts, transactions, transaction details, and `stock_movements` under `VALEN-RPT-*` identifiers.

- [ ] **Step 1: Define fixture keys and report scenarios in SQL comments.** Use dates spanning 2026-11-01 through 2026-11-30. Reserve unique nota IDs `VALEN-RPT-20261120-001` onward and unique `VALEN-RPT-MOV-*` document IDs. Clearly state: v1 only, run after base seed, not a migration, additive, no stock master changes, and ledger rows are synthetic report fixtures.
- [ ] **Step 2: Insert three shifts idempotently.** Use stable `(branch_id, user_id, waktu_buka)` natural keys: a closed Pusat shift for cashier 3, a closed Darmo shift for cashier 4, and a Pusat open shift for cashier 3 on a distinct non-overlapping date. Insert each only when that natural key is absent. Populate closed totals to match planned paid cash/noncash invoices and set physical/difference to deterministic values.
- [ ] **Step 3: Insert stable transaction headers idempotently.** Create invoice cases: at least 11 distinct paid product IDs across both branches for dashboard; enough distinct products to populate top 10; deliberate equal-quantity paid products; payment methods cash/QRIS/transfer; a walk-in and member case; `hold` and `void`; zero/partial/full discount; multiple creation dates. Use fixed `nomor_nota` uniqueness and join the fixture shift by branch/user/open-time natural key (or set NULL for Hold where appropriate). Do not add v2 settlement fields.
- [ ] **Step 4: Insert transaction details idempotently.** Resolve `transaction_id` by fixture invoice number and `product_id` from the v1 demo master. Include ordinary positive whole-unit details for ranking; one transaction with repeated same product lines and differing `hpp_satuan`; a fully discounted detail with nonzero HPP; and one transaction with three different details of subtotal `0.01` each and header discount `0.02`. Guard each line by exact `(transaction_id, product_id, qty, harga_satuan, hpp_satuan, subtotal)` existence so identical fixture rows do not duplicate.
- [ ] **Step 5: Insert ledger-only movement fixture rows.** Insert only rows with unique `VALEN-RPT-MOV-*` `nomor_dokumen`; span all v1 sources (`sale`, `restock`, `opname`, `transfer_in`, `transfer_out`, `void`) and product/material. Set `keterangan='REPORT-SEED fixture only; does not change master stock'`; do not update `products.stok` or `branch_materials.stok`. Use only v1 enum values.
- [ ] **Step 6: Static-check SQL shape against the schema.** Confirm every identifier/table/column/FK enum above appears in `schema_pos.sql`; there is no `DELETE`, `UPDATE`, DDL, v2-only column, or unsupported source value in the new file.

### Task 2: Document report seeder usage

**Files:**
- Modify: `database/README.md`

**Interfaces:**
- Consumes: `database/seed_laporan.sql` and the current manual import instructions.
- Produces: documented prerequisite and invocation that makes clear it targets the configured v1 database.

- [ ] **Step 1: Add the fixture to the file inventory.** Label it as report-test fixtures only; do not describe it as the standard/demo seed or schema setup.
- [ ] **Step 2: Add an explicit run section after base setup.** Show `mysql.exe` import after `setup.ps1`/`seed_demo.sql`, with the working directory assumption and an equivalent `cmd /c` invocation following existing examples. State the target is v1 `db_uas_pos`.
- [ ] **Step 3: Document coverage and safety.** List status/payment/date, discounts/HPP, shift, dashboard, and ledger coverage. Warn that ledger-only rows do not update master stock balances and must not be treated as live inventory or a migration.

### Task 3: Verify the fixture on isolated MariaDB

**Files:**
- Test only: disposable temp directory, disposable MariaDB process and its `db_uas_pos` database; no persistent repo changes.

**Interfaces:**
- Consumes: new seeder SQL, v1 schema, standard seed.
- Produces: observed query output proving fixture content, unchanged balances, and idempotent second import.

- [ ] **Step 1: Create a new unique temp datadir and initialize it.** Use MariaDB `mariadb-install-db.exe`/`mysql_install_db.exe`; select an unused loopback port and bind only `127.0.0.1`. Never point to the existing `%LOCALAPPDATA%\omnipos-db\data` or port 3306.
- [ ] **Step 2: Start only that server and prove its identity.** Connect with the paired MariaDB client; verify server version, TCP port, and datadir through server variables before importing. If the isolated server cannot start, stop without connecting to a shared DB.
- [ ] **Step 3: Import schema, standard demo seed, and report seeder.** Execute in order; capture nonzero client exit codes as failure.
- [ ] **Step 4: Query first-run fixture counts and balances.** Count rows under reserved invoice/document keys; capture all product/material balances. Query coverage for statuses, methods, dates, product ranking/ties, discounts/HPP inputs, shifts, and six stock sources/two item types.
- [ ] **Step 5: Import report seeder a second time and compare.** Every fixture count and all master balances must remain identical to first-run values. No row may be removed/replaced.
- [ ] **Step 6: Stop the temp server and remove only its temp datadir.** Confirm process termination before cleanup; do not touch the existing server or database.

### Task 4: Update context and selectively commit feature files

**Files:**
- Modify: `ctx/uas.md` (outside repo, as required by workspace instructions)
- Commit only: `database/seed_laporan.sql`, `database/README.md`, `docs/superpowers/specs/2026-12-04-valen-v1-report-seeder-design.md`, and this implementation plan if committed by the chosen workflow.

- [ ] **Step 1: Record completed fixture, its v1 boundary, files, and verification outcome in `ctx/uas.md`.** Preserve earlier history.
- [ ] **Step 2: Draft a selective commit and inspect the selection.** Exclude the restored audit-v2 WIP (`docs/01-README.md`–`docs/08-MOCKUP-HALAMAN.md`, `src/OmniPos/*`, `audit-plan-dan-ui.md`, `database/v2/*`). Commit only intended Valen feature/docs files.
