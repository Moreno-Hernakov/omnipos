# T-15 Customer Management Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Deliver role- and branch-safe customer CRUD in OmniPOS with no schema change and no regression to optional walk-in checkout.

**Architecture:** Add a complete `Pelanggan` model, a parameterized `PelangganRepository`, and a `PelangganService` that validates input and derives effective branch and permissions from the live database user. Add a Designer-backed `UcPelanggan` master-detail screen, dispatch it through the existing shell menu, and cover the service and WinForms screen in the existing isolated MariaDB harness.

**Tech Stack:** C# 7.3, .NET Framework 4.7.2, Windows Forms, MySql.Data 8.4.0, MSBuild, existing `tools/inventory-tests` integration runner and isolated MariaDB setup.

**Spec:** `docs/superpowers/specs/2026-12-14-customer-management-design.md`

## Global Constraints

- Stack: .NET Framework 4.7.2, C# 7.3, Windows Forms.
- MySQL via `MySql.Data` 8.4.0, ADO.NET, parameterized query.
- UI only calls Service; Service does not touch WinForms; Repository only accesses database.
- All connections, commands, and readers use `using`.
- Do not add NuGet packages or new architectural patterns.
- UI constructor calls only `InitializeComponent()`; static controls live in Designer files.
- Preserve current walk-in behavior and leave the schema unchanged.
- Do not edit local `src/OmniPos/App.config` changes.
- Use branch `T-15-pelanggan-moreno`; never commit directly to `main`.
- Do not mark T-15 complete before build, service tests, role UI tests, cashier regression, and visual UI verification pass.

## Review Focus

- Forged or stale role/branch session attempts to read or mutate another branch — service must reload the active actor and derive branch from that live row.
- Cashier changes points through a direct service call or edited UI control — reject point changes and preserve the stored value.
- Customer is inactive or belongs to another branch at checkout — customer list contains only active customers for the selected authorized branch; walk-in remains valid.
- Hard-delete customer linked to old transactions — transaction rows remain and `customer_id` becomes `NULL` through the existing FK.
- Empty, malformed, oversized, or nullable form values — reject invalid required/email/range data without partial DB changes; accept blank optional values.

---

## File Map

### Create
- `src/OmniPos/Models/Pelanggan.cs` — complete customer row used by management screen and service.
- `src/OmniPos/Repositories/PelangganRepository.cs` — list, branch lookup, row lock, insert, update, deactivate, and delete SQL.
- `src/OmniPos/Services/PelangganService.cs` — validation, live authorization, branch scoping, safe service results.
- `src/OmniPos/Controls/UcPelanggan.cs` — page behavior, filtering, row selection, save/delete, role-dependent controls.
- `src/OmniPos/Controls/UcPelanggan.Designer.cs` — static master-detail layout matching `docs/08-MOCKUP-HALAMAN.md` §7.
- `tools/inventory-tests/CustomerChecks.cs` — deterministic integration and UI checks using the existing isolated DB harness.

### Modify
- `src/OmniPos/OmniPos.csproj` — register model, repository, service, and control source files.
- `src/OmniPos/Forms/MainForm.cs` — dispatch existing `pelanggan` menu to `UcPelanggan.AturData(pengguna, pengaturan)`.
- `tools/inventory-tests/InventoryChecks.csproj` — include `CustomerChecks.cs`.
- `tools/inventory-tests/Program.cs` — register customer test cases and prepare the standard fixture.
- `tools/inventory-tests/run.ps1` — accept group `customer`.
- `tools/inventory-tests/UiChecks.cs` — test customer screen and shell dispatch by role.
- `docs/02-TASKS.md` — transfer T-15 owner to Moreno, keep `⬜`, record actual GitHub issue link/number.
- `docs/03-CONVENTIONS.md` — assign customer feature file ownership to Moreno.
- `docs/05-UI-SHELL.md` — update customer page owner to Moreno.
- `.gitignore` — explicitly unignore this spec and plan because `docs/superpowers/*` is ignored.
- `ctx/uas.md` — record scope, decisions, artifacts, exact tests, issue state, and any remaining verification gap.

### Do not modify
- `database/schema_pos.sql`, `database/seed_demo.sql`, `docs/06-SPESIFIKASI.md`, `docs/07-ALUR-PENGGUNA.md`, `docs/08-MOCKUP-HALAMAN.md`, transaction service, cashier page, shared connection code, or project dependencies unless a failing regression proves a concrete existing integration defect.

---

## Shared API Contract

Use these exact public types and signatures in every task:

```csharp
// Models/Pelanggan.cs
public int Id { get; set; }
public int BranchId { get; set; }
public string Nama { get; set; }
public string NoTelp { get; set; }
public string Email { get; set; }
public int Poin { get; set; }
public bool IsActive { get; set; }
public string NamaCabang { get; set; }

// Services/PelangganService.cs
public List<Pelanggan> AmbilDaftar(
    User pengguna, int branchId, bool tampilkanNonaktif, string kataKunci, out string pesan);
public List<Cabang> AmbilDaftarCabang(User pengguna, out string pesan);
public HasilOperasi Simpan(User pengguna, Pelanggan calon);
public HasilOperasi Nonaktifkan(User pengguna, int pelangganId);
public HasilOperasi Hapus(User pengguna, int pelangganId);

// Controls/UcPelanggan.cs
public void AturData(User pengguna, PengaturanAplikasi pengaturan);
```

Repository methods remain internal to feature/service implementation and consume an open connection plus transaction for mutations. `PelangganService` allows all three roles (`super_admin`, `branch_manager`, `cashier`) to read/manage customer records. Only `super_admin` may request a branch; `branch_manager` and `cashier` always use the live actor’s branch. Existing customer `branch_id` is immutable on edit; cross-branch customer moves are out of scope. `cashier` may create a customer only with zero points and may update other fields only if submitted points equal the currently stored points.

---

## Task 1: Add Failing Customer Service Tests

**Files:**
- Create: `tools/inventory-tests/CustomerChecks.cs`
- Modify: `tools/inventory-tests/InventoryChecks.csproj`
- Modify: `tools/inventory-tests/Program.cs`
- Modify: `tools/inventory-tests/run.ps1`

**Produces:** Registered group `customer` with test methods `ReadScopeSearch`, `ValidationAndCrud`, `RoleAndBranchAuthorization`, and `DeleteLinkedCustomer`; service code for later tasks must satisfy the Shared API Contract.

- [ ] **Step 1: Create service tests against the missing public API.** Add the following test methods in `CustomerChecks.cs`; use existing `Api.Admin()`, `Api.Bm1()`, `Api.Bm2()`, `Api.Kasir()`, `Db.Exec`, `Db.Bulat`, `Db.Teks`, and `Check` helpers. Each test may insert unique fixture rows directly through parameterized `Db.Exec`; never use the developer DB.

```csharp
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
```

Keep this test code aligned with the current fixture helper signatures; `Db.Scalar` and `Db.P` are defined in `TestSupport.cs`. If a helper differs, adapt the test to the existing helper before running it; do not add another DB helper for one assertion.

- [ ] **Step 2: Register the customer test source and case group.** Add `CustomerChecks.cs` to the harness project; append these four entries to `Program.BuildCases()`:

```csharp
C("customer", "customer-read-scope-search", CustomerChecks.ReadScopeSearch),
C("customer", "customer-validation-crud", CustomerChecks.ValidationAndCrud),
C("customer", "customer-role-branch-authorization", CustomerChecks.RoleAndBranchAuthorization),
C("customer", "customer-delete-linked-transaction", CustomerChecks.DeleteLinkedCustomer),
```

Add `customer` to the `ValidateSet` for `-Group` in `run.ps1`. Existing `PrepareAppDatabase()` already resets the disposable schema and seeds `customers`; do not add a second fixture reset path.

- [ ] **Step 3: Run the customer test group before implementation.** From `UAS_POS`, run `powershell -ExecutionPolicy Bypass -File tools\inventory-tests\run.ps1 -Group customer -MsBuildPath "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe"`. Expected: the harness project fails with missing `PelangganService`/`Pelanggan` symbols after the application project builds, proving the new cases cannot pass before implementation. If the isolated MariaDB engine prerequisite is unavailable, stop after the expected compile failure and record the exact prerequisite; never point the harness at `App.config` or the developer DB.

## Task 2: Customer Model, Repository, and Service

**Files:**
- Create: `src/OmniPos/Models/Pelanggan.cs`
- Create: `src/OmniPos/Repositories/PelangganRepository.cs`
- Create: `src/OmniPos/Services/PelangganService.cs`
- Modify: `src/OmniPos/OmniPos.csproj`
- Test: `tools/inventory-tests/CustomerChecks.cs`

**Consumes:** Shared API Contract and Task 1 failing service tests.

**Produces:** Service and repository behavior required by the four customer service test methods.

- [ ] **Step 1: Add `Pelanggan` with the exact Shared API Contract properties.** Keep it a plain C# 7.3 model with no validation, DB, or UI code.
- [ ] **Step 2: Implement repository reads.** `AmbilDaftar(branchId, tampilkanNonaktif, kataKunci)` selects `customers` and `branches.nama_cabang`, filters `branch_id`, optionally filters active status, and applies one parameterized partial-search parameter to `nama LIKE @kataKunci OR no_telp LIKE @kataKunci`. Blank search disables the name/phone predicate. Sort by `nama ASC, id ASC`. Map nullable phone/email to empty strings.
- [ ] **Step 3: Implement repository mutations accepting an existing transaction.** Insert columns `branch_id,nama,no_telp,email,poin,is_active`; update exactly one row by `id`; set `is_active=0` by `id`; delete one customer by `id`; lookup customer by `id` with `FOR UPDATE` for update/deactivate/delete. Bind empty optional phone/email as `DBNull.Value`. Each command is disposed with `using`; no SQL is concatenated from user data.
- [ ] **Step 4: Implement read service methods.** Reload actor using `UserRepository.CariBerdasarkanId`; reject null/inactive/unsupported roles with safe message. For non-SA, ignore requested branch and require actor `BranchId > 0`; for SA use requested branch if positive, otherwise live actor branch; reject nonexistent branch. `AmbilDaftarCabang` returns all real branches only for SA; BM/Kasir receive only the live branch. Catch DB/configuration exceptions, log detail with `Debug.WriteLine`, and return a safe message without leaking SQL.
- [ ] **Step 5: Implement validation in `Simpan`.** Trim name, phone, and email. Reject missing name, name >100, phone >20, email >100, malformed nonblank email (use `System.Net.Mail.MailAddress` and require the parsed address equal the trimmed input case-insensitively), points <0, and invalid branch. Normalize blank phone/email to null at repository boundary. Do not add phone uniqueness or phone-format restrictions.
- [ ] **Step 6: Implement atomic, live-authorized writes.** In `ReadCommitted`, lock the existing configuration gate with `PengaturanRepository.KunciKonfigurasi`, read actor identity; resolve target branch from the live actor/request; lock target branch; lock and reload actor; reject if actor is inactive, role/branch changed since the initial read, or role unsupported. Lock target customer row after actor; reject missing, cross-branch, or attempted branch move. For cashier create require `Poin == 0`; for cashier edit require proposed points equal the locked stored points. Commit only after repository reports one affected row; rollback on validation/DB failure. Use safe `HasilOperasi.Gagal` and `HasilOperasi.Sukses` messages.
- [ ] **Step 7: Preserve live actor changes in caller object only after a successful authorization check.** Follow `AksesService`/`UserRepository` patterns without modifying shared authorization classes; never trust role or branch supplied in `User`.
- [ ] **Step 8: Register the model, repository, and service in `OmniPos.csproj`.**
- [ ] **Step 9: Run the red customer service group again.** Expected: build succeeds and all four service tests pass on isolated MariaDB; no test touches persistent developer data.

## Task 3: Designer-backed Customer Screen and Shell Wiring

**Files:**
- Create: `src/OmniPos/Controls/UcPelanggan.cs`
- Create: `src/OmniPos/Controls/UcPelanggan.Designer.cs`
- Modify: `src/OmniPos/OmniPos.csproj`
- Modify: `src/OmniPos/Forms/MainForm.cs`
- Modify: `tools/inventory-tests/UiChecks.cs`
- Test: `tools/inventory-tests/CustomerChecks.cs` and UI group

**Consumes:** Working `PelangganService` from Task 2.

**Produces:** Shell menu `pelanggan` opens the master-detail control and role-specific behavior is testable through named controls.

- [ ] **Step 1: Add failing UI assertions before adding the control.** Extend `UiChecks` with `CustomerJourney` and register `C("ui", "customer-management-role-journey", UiChecks.CustomerJourney)` in `Program.BuildCases()`. The case must assert `UcPelanggan` is dispatched for Super Admin, BM, and cashier; one control occupies `panelKonten`; SA branch selector has branches 1/2; BM/cashier selector is disabled with branch 1 only; cashier points NumericUpDown is disabled; save/create is enabled for cashier; selecting the nonactive checkbox exposes inactive data; selecting/searching by phone narrows the grid; cancelling the delete confirmation leaves the customer row intact.
- [ ] **Step 2: Run the targeted UI case before creating `UcPelanggan`.** Run the harness `-Group ui -Case customer-management-role-journey` with the same amd64 MSBuild path. Expected: build fails with missing `UcPelanggan` symbol after test registration or when dispatch assertion is compiled.
- [ ] **Step 3: Create static Designer controls** matching `docs/08-MOCKUP-HALAMAN.md` §7. Required `Name` values for harness use: `textBoxCariPelanggan`, `checkBoxTampilkanNonaktif`, `dataGridViewPelanggan`, `textBoxNamaPelanggan`, `textBoxTeleponPelanggan`, `textBoxEmailPelanggan`, `numericUpDownPoinPelanggan`, `checkBoxAktifPelanggan`, `comboBoxCabangPelanggan`, `buttonSimpanPelanggan`, `buttonNonaktifkanPelanggan`, `buttonBaruPelanggan`, `buttonHapusPelanggan`, `labelStatusPelanggan`. Grid columns: Nama, Telepon, Poin, Status; grid read-only, full-row select, no add/delete rows. Use existing `Tema` and WinForms control conventions.
- [ ] **Step 4: Implement `UcPelanggan` loading and role setup.** Constructor only `InitializeComponent()`. `AturData` stores user/settings and calls service. SA loads all branches, selects login branch when present or the first branch; BM/Kasir bind only the live branch and disable the branch selector. For Kasir disable `numericUpDownPoinPelanggan`; new form starts with 0. Load active customers by default and show separate empty/error messages.
- [ ] **Step 5: Implement filtering and selection.** Search text change calls `AmbilDaftar` with the current search string; inactive checkbox controls include-inactive. Bind rows through `Tag` or a read-only list; selection fills every field and records selected customer ID. Selecting inactive row must permit reactivation through Save; `Nonaktifkan` disabled for an already inactive row.
- [ ] **Step 6: Implement New, Save, Deactivate, and Delete.** New clears ID and all editable fields, sets active true, points 0, and retains authorized branch. Save builds `Pelanggan` and delegates all validation to service; on failure show safe service message and retain form values; on success reload and select saved row. Deactivate calls service then reloads. Delete requires `MessageBoxButtons.YesNo` with default No, calls service only on Yes, and reloads only on success.
- [ ] **Step 7: Register control files and wire shell.** Add `UcPelanggan.cs` as `SubType UserControl`, its Designer with `DependentUpon`, and a `pelanggan` branch in `MainForm.BuatHalaman()` that creates the control, calls `AturData(pengguna, pengaturan)`, and returns it. Do not change menu visibility or role gates.
- [ ] **Step 8: Run `UiChecks.CustomerJourney`** through the isolated `ui` harness group. Expected: role access, branch lock, cashier point lock, save, search, inactive filter, and delete confirmation behavior pass; no unexpected dialogs.

## Task 4: Ownership, GitHub Issue, and Final Verification

**Files:**
- Modify: `docs/02-TASKS.md`
- Modify: `docs/03-CONVENTIONS.md`
- Modify: `docs/05-UI-SHELL.md`
- Modify: `ctx/uas.md`
- Modify: `.gitignore`
- External: GitHub issue `[T-15]` in `Moreno-Hernakov/omnipos`

**Consumes:** Completed Tasks 1–3.

**Produces:** Single existing/new T-15 issue assigned to `Moreno-Hernakov`; repository ownership documents updated; verified build, service, UI, cashier regression, and visual screen.

- [ ] **Step 1: Query the repository for all open and closed issues whose title begins `[T-15]`.** If one exists, update that same issue’s assignee to `Moreno-Hernakov` and replace/add the implementation scope without changing open/closed state. If none exists, create title `[T-15] Pengelolaan pelanggan/member`, assign `Moreno-Hernakov`, and include acceptance criteria from the design spec. Do not create duplicates or update unrelated issues. If GitHub access is unavailable, preserve local work and record the exact error; do not claim the issue was made.
- [ ] **Step 2: Update owner docs without changing status.** Change the T-15 owner in `02-TASKS.md` to `Moreno`; update the customer ownership row in `03-CONVENTIONS.md`; update the owner cell in `05-UI-SHELL.md`. Add issue number/link to the T-15 task note only after verified GitHub response. Keep status `⬜` until DoD passes.
- [ ] **Step 3: Update `.gitignore`** with exact negations for `docs/superpowers/specs/2026-12-14-customer-management-design.md` and `docs/superpowers/plans/2026-12-14-customer-management.md`; keep other generated/scratch contents ignored.
- [ ] **Step 4: Run final service checks** after the final code edit: `tools/inventory-tests/run.ps1 -Group customer -MsBuildPath "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe"`. Expected: 4 customer cases pass.
- [ ] **Step 5: Run final UI checks** after the final code edit: `tools/inventory-tests/run.ps1 -Group ui -Case customer-management-role-journey -MsBuildPath "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe"`. Expected: customer role journey passes with no unexpected dialogs.
- [ ] **Step 6: Run cashier regression cases** after the final code edit: execute existing cases `repair-cross-branch-member`, `repair-phone-search`, and `ui-cashier-shift-journey` individually with `-Group raymond -Case <case>`. These correspond to delegates `RaymondRepairChecks.MemberHold`, `RaymondRepairChecks.Phone`, and `RaymondChecks.UiJourney` registered in `Program.BuildCases()`. Expected: customer selection remains branch-safe, search-by-phone works, and a walk-in checkout stores `customer_id = NULL` without blocking payment.
- [ ] **Step 7: Restore/build the application** using MSBuild amd64 from repo root: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" "src\OmniPos\OmniPos.csproj" -t:Restore -p:RuntimeIdentifier=win`; then `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\amd64\MSBuild.exe" "src\OmniPos\OmniPos.csproj" -t:Build -p:RestorePackages=false -p:RuntimeIdentifier=win`. Expected: 0 errors.
- [ ] **Step 8: Capture and inspect the WinForms customer page** at the supported 100% scaling and shell size 1100×700 through the existing UI harness. Confirm the master-detail form fits, all buttons/inputs are visible, and there is no overlap; keep the screenshot in harness artifacts, not in the repo unless project docs require it.
- [ ] **Step 9: Record actual outcomes in `ctx/uas.md`.** Include issue number/assignee only if confirmed by API, exact test command summaries, visual result, file list, and any missing verification. Keep task status `⬜` if any check failed or could not be run.

## Execution Notes

- Current checkout is a normal `main` checkout with a user-owned `App.config` modification. Do not overwrite, stage, or commit it. Create an isolated worktree only after user chooses that option; otherwise create feature branch in place and preserve unrelated changes.
- Harness `run.ps1` defaults to x86 MSBuild; every call in this plan explicitly passes the amd64 executable.
- Harness starts a disposable MariaDB on a local test port, imports fixture/schema, runs the selected group, and cleans its temporary datadir. Never use the developer database for feature tests.
- Do not run the full legacy harness suite; run only group `customer`, the named UI case, and the named cashier regression cases.
- No customer behavior is complete until tests after the final code edit and actual visual UI verification pass.
