# Valen v1 Report Seeder Design

**Date:** 2026-12-04  
**Status:** Approved

## Goal

Provide Valencia with repeatable report-test data in the active v1 database (`db_uas_pos`) without changing the v1 schema, resetting existing business data, or using any v2-only fields.

## Current context

- The application connection remains pointed at `db_uas_pos`.
- `database/seed_demo.sql` initializes demo masters but does not provide a representative set of sales, shifts, or varied stock movements for report acceptance testing.
- Valencia owns T-30 (report data/service), T-31 (PDF templates), and T-32 (report page/integration); T-33 covers the top-products dashboard.
- The report contract is defined by `docs/06-SPESIFIKASI.md` §5.6 and §9.2. The v1 schema is `database/schema_pos.sql`.
- Existing uncommitted DB-v2 audit work has been saved in a named stash. Seeder work is isolated on a branch based on `audit-db-v2`.

## Proposed change

Add `database/seed_valen_laporan.sql`, a v1-only, additive fixture script, and document its prerequisites/use in `database/README.md`.

The script will create stable, clearly named report fixture records using only v1 tables and columns. It will cover:

- Sales reports with `paid`, `hold`, and `void` statuses, all supported payment methods, multiple creation dates, and both demo branches.
- Gross-profit cases with discount zero/partial/full, different `hpp_satuan` snapshots, zero revenue with nonzero cost, and cent-level values for rounding checks.
- Closed and open shifts with cash and non-cash paid transactions, so period, shift-specific, and role-filtered report queries have records to select.
- Stock movement report rows across supported v1 sources and both product/material item types, including mixed units. Fixture ledger rows will be explicitly distinguishable and will not modify master stock balances.
- Paid product sales across enough distinct products to exercise dashboard ranking, top-10 truncation, and ties.

The fixture will use reserved identifiers (for example, `VALEN-RPT-...` for invoice/document numbers) and stable natural keys. Re-running it must not duplicate its own headers, details, shifts, or movements. It will not delete or update pre-existing rows, including its own rows, and will not reset stock balances. It assumes `database/setup.ps1` or the documented v1 schema + `seed_demo.sql` has already created the base demo branches, users, products, and customers.

## Explicit boundaries

- No edits to `schema_pos.sql`, `seed_demo.sql`, `database/v2/`, application source, `App.config`, or the business contract.
- No DDL, migration, database drop/reset, master-data rewrite, or live database write as part of authoring or verification.
- No v2-only settlement columns, transfer target mapping, or `transfer_cancel` ledger source. Reports must rely on v1-supported creation time and columns.
- The script is report test data, not a transaction/service integration test and not a migration/reconciliation tool.
- Avoid claiming that ledger-only fixture movements represent current master balances; preserve their fixture label and documented purpose.

## Verification

1. Static review: every referenced table/column and enum value exists in `database/schema_pos.sql`; all foreign-key references point to the v1 demo masters.
2. On an isolated MariaDB server with a temporary data directory, import v1 schema, the standard demo seed, then this seeder twice. The v1 schema fixes the database name as `db_uas_pos`, so that name is disposable only inside the isolated server.
3. Compare counts and fixture values after the first and second run; the second run must add no duplicate fixture rows and must not modify master stock balances.
4. Query fixture slices for status/payment/date, discount/HPP, shifts, dashboard ranking, and stock movement source/unit coverage.
5. Remove only the disposable server and database created for the test. Never connect to the working/shared v1 server.

## Review outcome

The v1-only, additive report fixture and README instructions are approved. Verification will use a new isolated MariaDB server and temporary data directory; it will never connect to the working v1 server or any shared database.
