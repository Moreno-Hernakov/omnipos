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
2. Branch Manager stays locked to its branch while Super Admin can choose an allowed branch; target `inventory-control-state-and-low-stock` and shell dispatch case.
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

## Task 1: Make All Inventory Menus Standalone

**Files:** four inventory UC pairs; `src/OmniPos/Forms/MainForm.cs`; `src/OmniPos/OmniPos.csproj`; `tools/inventory-tests/Program.cs`; `tools/inventory-tests/UiChecks.cs`; remove `UcInventaris.cs` and `.Designer.cs`.

- First add a focused UI regression case proving that each sidebar key displays the correct direct UC type in `panelKonten`, with one active page. Register it in `Program.BuildCases` and migrate the existing inventory UI assertions while preserving real service-backed scenarios. Do not alter production UI before running this test against the old shell and observing expected failure (`UcInventaris` rather than the requested standalone type).
- Register the four extracted UC `.cs` / Designer pairs in the non-SDK project using proper `SubType` and `DependentUpon`; keep each new UC direct and page-scoped. Review the four existing extraction pairs for control/event consistency and remove dead helpers only when clearly unused.
- Replace `MainForm.BuatHalaman` combined `UcInventaris` branch with direct routing: `stok-masuk`→`UcStokMasuk`, `stok-opname`→`UcStokOpname`, `stok-transfer`→`UcTransferStok`, `stok-mutasi`→`UcRiwayatMutasi`. Call `AturData` then return.
- Add small `BolehTinggalkanHalamanAktif()` helper that calls `BolehTinggalkanHalaman()` only for the three write pages and returns true for history/other pages. Use it in `BukaMenu` and `OnFormClosing`; denied prompts preserve page, title and menu selection.
- Migrate `ControlState` to independent controls; assert retail/material qty precision, low-stock display, branch restrictions, grid read-only, history columns/filter, and direct transfer with multi-branch disabled denies and disables actions without running a transfer query.
- Migrate `DraftGuards`, `ShellSurface`, `MasterJourney`, `CatalogIdentityJourney`, `SaveFlow`, and `InventoryJourney` to typed direct controls. Retain all behavioral assertions for discard/no-discard, role visibility, transfer target identity, post-commit refresh failure, stock and ledger, transfer receipt/cancel, and history. Replace only structural hidden-tab assertions with meaningful direct UC checks.
- Remove `CurrentInventory` and every active `UcInventaris`, `PilihTab`, `tabControlInventaris`, `tabPage*` assertion/reference from test source. Do not delete behavioral assertions or narrow test journeys.
- Remove the old UcInventaris registration from the csproj and delete both `.cs` / `.Designer.cs` only after `rg` confirms all active source/test callers have migrated. Preserve unrelated `.resx`/other files unless the project proves them generated or unused and the deletion scope is clear.

**Acceptance:** one key opens its exact standalone UC; role gates and draft/close guards remain; direct transfer-off path is unavailable without transfer service calls; all inventory UI journeys compile and assert real behavior; no active combined host/reference remains.

## Task 2: Update UI Shell Docs and Local Context

**Files:** `docs/03-CONVENTIONS.md`, `04-ARSITEKTUR.md`, `05-UI-SHELL.md`, `08-MOCKUP-HALAMAN.md`; external `ctx/uas.md`.

- Replace inventory ownership with four class names; T-22 ownership/support stay unchanged.
- Update the architecture tree, shell menu table, direct dispatch contract, and leave-page guard ownership (three write pages; history read-only). Remove old `PilihTab`/hidden-strip contract.
- Update §10 mockup intro and screen captions; each page owns its branch/status header and has no tab strip.
- Add a concise local context history entry only after implementation results are observed; don't mark issue/task completion.
- Do not modify the proposal, generator, task board, or database.

**Acceptance:** active docs accurately describe four standalone UCs; proposal remains untouched.

## Task 3: Final Scoped Verification

Run only after all source, tests, shell, docs and removal edits are complete.

- Build app and checks through `tools/inventory-tests/run.ps1`; it builds both projects and uses an isolated temporary MariaDB datadir. Do not use configured port 3306 or change App.config.
- Run these cases individually:
  - `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools/inventory-tests/run.ps1 -Group ui -Case inventory-control-state-and-low-stock -Port 33540`
  - `... -Group ui -Case draft-guard-navigation-close-logout -Port 33541`
  - `... -Group ui -Case shell-dispatch-roles-and-audit-surface -Port 33542`
  - `... -Group ui -Case login-restock-opname-transfer-history-e2e -Port 33543`
  - `... -Group ui -Case save-confirm-before-refresh -Port 33544`
- Run stock/transfer/history service checks only if source/API changes or a scoped test demonstrates caller impact; service production code is out of scope.
- Inspect DrawToBitmap artifacts for four pages and roles, at normal/narrow layout. Verify no clipped primary controls, one transfer scroller, and horizontal-only history filter scroll. DrawToBitmap is not framebuffer/printer proof.
- Confirm actual build/case outputs after the final edit; report only observed outcomes.

**Acceptance:** both projects build, all five scoped UI cases exit 0, artifacts show four usable pages, and App.config/live database remain untouched.

## Self-Review

- **Spec coverage:** direct UC ownership, shell routing, typed draft guard, transfer feature-gate denial, unchanged service/ledger behavior, docs and context are covered by Tasks 1–3.
- **No extra architecture:** branch/status headers stay duplicated; no host, base, new service, interface or dependency.
- **Safe cutover:** tests are migrated and project entries wired before deleting the combined class; no compatibility shim.
- **Risk controls:** preserve post-commit error handling, transfer selection, branch access, unsaved drafts and scroll behavior.
- **Known UI evidence limit:** artifacts come from DrawToBitmap; no framebuffer/printer result claimed.

