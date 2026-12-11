# Standalone Inventory User Controls Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use executing-plans to implement this plan task-by-task.

**Goal:** Make each inventory sidebar item display its own UserControl while preserving current inventory behavior.

**Architecture:** Four direct UserControl classes, each with its own Designer and AturData API. MainForm maps each key directly and consults only the three writable page guards before navigation/close. InventoryService, repositories, models, schema and stock transaction paths remain unchanged. Remove the combined UcInventaris host after all internal callers are migrated.

**Tech Stack:** C# 7.3, .NET Framework 4.7.2, Windows Forms, existing MSBuild/MariaDB isolated integration runner.

**Spec:** `docs/superpowers/specs/2026-12-11-inventory-standalone-ucs-design.md`; behavior authority `docs/06-SPESIFIKASI.md` §5.4.

## Global Constraints

- Follow `AGENTS.md`: .NET Framework 4.7.2, C# 7.3; no new NuGet, async/await, DI, base/interface/abstract class, or production reflection.
- Each new UserControl constructor calls only `InitializeComponent()`; initialize business data from public `AturData(User, PengaturanAplikasi)`.
- `MainForm.cs` and `OmniPos.csproj` are shared shell files, but this approved task explicitly includes them; do not change their unrelated behavior.
- Do not touch `src/OmniPos/App.config`, credentials, live/working DB, schema, migrations, seed, InventoryService, InventoryRepository, TransferStokRepository, domain models, frozen proposal, or proposal generator.
- Preserve current service contracts, transactions, status/error messages where not structurally tied to the retired host, control names where relevant, role/branch/feature gates, and post-commit refresh semantics.
- No commit to `main`, merge, push, issue/task-board status change, or production DB mutation.
- Do not delete `UcInventaris` before all active code and tests stop referring to it.

## Review Focus and Owning Verification

1. Dirty restock, opname, or transfer drafts remain intact when the user rejects navigation/logout/close; targeted UI case `draft-guard-navigation-close-logout`.
2. Branch Manager stays locked to its branch while Super Admin can choose an allowed branch; target `control-state-and-low-stock` and shell dispatch case.
3. Direct transfer UI with multi-branch disabled makes no transfer-service query/action and reports access unavailable; target control-state test.
4. Transfer selection/detail survives branch changes and refresh; preserve its existing E2E assertions in `login-restock-opname-transfer-history-e2e`.
5. A committed restock whose following refresh fails still reports “saved, refresh failed” and never retries the write; target `save-confirm-before-refresh`.
6. The transfer page retains one content scroller and the history filter does not gain a vertical scrollbar at narrow width; target `shell-dispatch-roles-and-audit-surface` with DrawToBitmap inspection.

## File Map

- `src/OmniPos/Controls/UcStokMasuk.cs` / `.Designer.cs`: restock-only state, events, layout; existing partial extraction is unintegrated.
- `src/OmniPos/Controls/UcStokOpname.cs` / `.Designer.cs`: opname-only state, events, layout; existing partial extraction is unintegrated.
- `src/OmniPos/Controls/UcTransferStok.cs` / `.Designer.cs`: transfer-only state/events/layout; verify the already-created source and Designer before use.
- `src/OmniPos/Controls/UcRiwayatMutasi.cs` / `.Designer.cs`: read-only history filter, paging, layout; existing partial extraction is unintegrated.
- `src/OmniPos/Forms/MainForm.cs`: direct menu dispatch and active-page draft guard.
- `src/OmniPos/OmniPos.csproj`: register four `.cs`/Designer pairs with correct `SubType` and `DependentUpon`.
- `tools/inventory-tests/UiChecks.cs`: migrate tests from combined-tab assumptions to four page APIs without dropping business assertions.
- `docs/03-CONVENTIONS.md`, `04-ARSITEKTUR.md`, `05-UI-SHELL.md`, `08-MOCKUP-HALAMAN.md`: document the approved architecture.
- Delete `src/OmniPos/Controls/UcInventaris.cs` and `.Designer.cs` only after `rg` shows no active references.
- Outside the sub-repo: update `ctx/uas.md` after final verification with actual changed paths/results; do not update task completion status.

## Task 1: Migrate UI Contract Assertions and Register the New Pages

**Files:** `tools/inventory-tests/UiChecks.cs`; `src/OmniPos/OmniPos.csproj`; four extracted control pairs.

- Review the four partial extraction files for accidental cross-page fields/events and dead helpers. Correct only issues required to match the approved design; do not alter service/repository logic.
- Register all eight control source/Designer files in the non-SDK project; each main file gets `<SubType>UserControl</SubType>` and its Designer gets correct `<DependentUpon>ClassName.cs</DependentUpon>`.
- Migrate `ControlState` to separate UcStokMasuk, UcStokOpname, UcTransferStok and UcRiwayatMutasi instances. Keep current stock precision, low-stock, branch restriction and grid read-only assertions. Replace hidden-tab assertions with standalone control state and multi-branch-disabled transfer denial/action-disabled assertions.
- Migrate direct transfer tests (`CatalogIdentityJourney`) to UcTransferStok; preserve target identity and invalid-target assertions.
- Migrate `SaveFlow` to UcStokMasuk and keep exact commit-before-refresh, read privilege failure, stored status, cleared form and one-ledger assertions.
- Migrate UI helpers to typed lookups or a plain `Control`/`UserControl` lookup. Remove `CurrentInventory` and every UcInventaris use from UiChecks.
- Keep assertions meaningful and verify each standalone UC has exactly its own page body; never assert merely file names or line counts.

**Acceptance:** runner compiles with all four new classes; standalone-page assertions exercise the existing service-backed behavior; `UiChecks.cs` contains no UcInventaris, PilihTab, TabControlInventaris or tabPage references.

## Task 2: Rewire MainForm and Remove the Combined Control

**Files:** `src/OmniPos/Forms/MainForm.cs`; `src/OmniPos/Controls/UcInventaris.cs`; `UcInventaris.Designer.cs`; `OmniPos.csproj`.

- Replace the combined inventory key branch in `BuatHalaman` with a one-key/one-class map: `stok-masuk`→UcStokMasuk, `stok-opname`→UcStokOpname, `stok-transfer`→UcTransferStok, `stok-mutasi`→UcRiwayatMutasi. Call each page's `AturData` before return.
- Add one small `BolehTinggalkanHalamanAktif()` helper that calls `BolehTinggalkanHalaman()` only for UcStokMasuk, UcStokOpname and UcTransferStok; returns true for history/other pages. Use it in `BukaMenu` and `OnFormClosing` so denied prompts leave the active page, title and selected menu unchanged.
- Preserve role menu visibility and `enable_multi_branch` filtering in `SusunMenu` exactly.
- After active references have migrated, remove old class/Designer from `OmniPos.csproj` and delete both old files. No compatibility alias/shim.
- Search active `src`, `tools`, and docs for `UcInventaris`, `PilihTab`, `tabControlInventaris`, and old TabPage names; only historical proposal text may remain, and proposal stays unedited.

**Acceptance:** one click constructs exactly the mapped standalone UC, active write-page guard prevents data loss on menu and close, and the retired combined class has no active consumer.

## Task 3: Update UI Shell Docs and Local Context

**Files:** `docs/03-CONVENTIONS.md`, `04-ARSITEKTUR.md`, `05-UI-SHELL.md`, `08-MOCKUP-HALAMAN.md`; external `ctx/uas.md`.

- Replace the inventory ownership row with four class names while keeping T-22 owner/support unchanged.
- Replace the architecture/control map and shell table entries with one class per menu. State that the three writable pages expose leave-page guard; history is read-only.
- Replace `PilihTab`/hidden-strip text with direct shell dispatch and describe transfer-disabled defensive behavior.
- Update §10 introduction and each mockup caption from UcInventaris to its new control. State that each control owns a branch/status header and no tab strip exists.
- Update `ctx/uas.md` to record approved design, files changed, decisions, and actual test results only after verification. Do not claim tests/build succeeded before they run.
- Do not change proposal, generator, task board or issue status.

**Acceptance:** active engineering/UI docs describe the exact four direct UCs; repo `rg` finds no active docs describing UcInventaris as the page host.

## Task 4: Final Scoped Verification

Run only after all source, tests, shell, docs and removal edits are complete.

- Build app and checks through `tools/inventory-tests/run.ps1` (it builds both projects and creates an isolated temporary MariaDB datadir); do not connect to configured port 3306 or change App.config.
- Run these existing cases individually so failures remain attributable:
  - `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/inventory-tests/run.ps1 -Group ui -Case control-state-and-low-stock -Port 33540`
  - `... -Group ui -Case draft-guard-navigation-close-logout -Port 33541`
  - `... -Group ui -Case shell-dispatch-roles-and-audit-surface -Port 33542`
  - `... -Group ui -Case login-restock-opname-transfer-history-e2e -Port 33543`
  - `... -Group ui -Case save-confirm-before-refresh -Port 33544`
- Run only named stock/transfer/history service cases if source/call contracts were changed or new failures indicate caller impact; production services are explicitly out of scope.
- Inspect the UI artifacts generated by the shell case for each role and all four pages; the runner uses DrawToBitmap, not framebuffer evidence. At narrow and normal window widths, verify no clipped primary controls, one transfer content scroller, and horizontal-only mutasi filter scrolling.
- Confirm the final build and each scoped runner process exit code/output after the final source edit. Do not say “pass” without observed output.

**Acceptance:** both projects build without errors, all five scoped UI cases exit 0, visual artifact inspection finds all four pages present and usable, and no production DB/config or unrelated working-tree edit was touched.

## Self-Review

- **Spec coverage:** direct UC ownership, shell routing, typed draft guard, multi-branch transfer denial, unchanged service/ledger behavior, tests, docs and local context are covered by Tasks 1–4.
- **No extra architecture:** duplicated header controls stay in each page; no host, base, new service, interface or dependency.
- **No destructive cutover before callers migrate:** removal of UcInventaris occurs only in Task 2 after Task 1 tests are migrated and registered.
- **Risk controls:** preserve commit-vs-refresh semantics, transfer selection restoration, branch-scoped access, unsaved drafts, scroll behavior, and local App.config.
- **Known platform limit:** visual proof is generated DrawToBitmap on WinForms; no framebuffer/printer test is claimed.
