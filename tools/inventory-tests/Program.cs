using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace InventoryChecks
{
    internal sealed class TestCase
    {
        public string Group;
        public string Name;
        public Action Run;
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Parse(args);
            if(args.Length > 0 && args[0] == "--catalog-worker") return ProductCatalogChecks.Worker(args);
            if (args.Length > 0 && args[0] == "--master-worker")
                return MasterIntegrationChecks.Worker(args);
            if (args.Length > 0 && args[0] == "--stock-price-worker")
                return StockChecks.RunPriceWorker();

            if (args.Length > 0 && args[0] == "--worker")
            {
                return ProcessChecks.RunWorker(args);
            }

            List<TestCase> cases = BuildCases();
            if (string.IsNullOrEmpty(Ctx.Group))
            {
                Console.Error.WriteLine("Gunakan --group migration|stock|transfer|history|ui|all.");
                return 2;
            }

            int ran = 0;
            int failed = 0;
            foreach (TestCase test in cases)
            {
                if (Ctx.Group != "all" && test.Group != Ctx.Group) continue;
                if (!string.IsNullOrEmpty(Ctx.Case) && !string.Equals(Ctx.Case, test.Name, StringComparison.OrdinalIgnoreCase)) continue;
                Ctx.CurrentCase = test.Group + "/" + test.Name;
                Console.WriteLine("START " + Ctx.CurrentCase);
                Console.Out.Flush();

                try
                {
                    if (test.Group != "migration" && test.Group != "migration-catalog") PrepareAppDatabase();
                    if (test.Group == "ui")
                    {
                        using (DialogPlan fallback = new DialogPlan())
                        {
                            test.Run();
                            lock (fallback.TidakDikenal)
                                Check.Sama(0, fallback.TidakDikenal.Count,
                                    "unexpected UI dialog: " + string.Join(" | ", fallback.TidakDikenal.ToArray()));
                        }
                    }
                    else
                    {
                        test.Run();
                    }
                    Console.WriteLine("PASS " + Ctx.CurrentCase);
                }
                catch (Exception ex)
                {
                    failed++;
                    Console.Error.WriteLine("FAIL " + Ctx.CurrentCase + " " + ex);
                }
                ran++;
            }

            if (ran == 0)
            {
                Console.Error.WriteLine("Tidak ada kasus cocok untuk group/case yang diminta.");
                return 2;
            }

            Console.WriteLine("SUMMARY group=" + Ctx.Group + " cases=" + ran +
                " failed=" + failed + " seconds-sized=target");
            return failed == 0 ? 0 : 1;
        }

        private static List<TestCase> BuildCases()
        {
            return new List<TestCase>
            {
                C("raymond", "payments-and-blind-close", RaymondChecks.Payments),
                C("raymond", "atomic-failure-rollback", RaymondChecks.Rollback),
                C("raymond", "hold-settle-void-once", RaymondChecks.HoldVoid),
                C("raymond", "bom-original-void-ledger", RaymondChecks.Bom),
                C("raymond", "service-lifecycle-and-branch", RaymondChecks.ServiceLifecycle),
                C("raymond", "disabled-user-stale-session", RaymondChecks.DisabledUser),
                C("raymond", "disabled-feature-stale-catalog", RaymondChecks.StaleFlags),
                C("raymond", "fractional-retail-rejected", RaymondChecks.FractionalRetail),
                C("raymond", "checkout-shift-branch-match", RaymondChecks.ShiftBranch),
                C("raymond", "void-closed-reconciliation", RaymondChecks.VoidClosedShift),
                C("raymond", "receipt-two-widths-no-write", RaymondChecks.Reprint),
                C("raymond", "ui-cashier-shift-journey", RaymondChecks.UiJourney),
                C("raymond", "ui-cashier-shift-pdf", RaymondChecks.ShiftPdf),
                C("raymond", "ui-zero-tax-hold-preserved", RaymondChecks.ZeroTaxHoldUi),
                C("raymond", "void-service-cancels-work", RaymondChecks.VoidService),
                C("raymond", "money-precision-reconciles", RaymondChecks.MoneyPrecision),
                C("raymond", "fractional-sale-void-no-drift", RaymondChecks.FractionalStockDrift),
                C("raymond", "close-during-checkout", RaymondChecks.CloseDuringCheckout),
                C("raymond", "ui-service-lifecycle", RaymondChecks.ServiceUi),
                C("raymond", "receipt-multiline-fits", RaymondChecks.MultilineReceipt),
                C("raymond", "postcommit-read-failure-is-not-sale-failure", RaymondChecks.PostCommitFailure),
                C("raymond", "repair-recipe-race", RaymondRepairChecks.RecipeRace),
                C("raymond", "repair-fallback-complete", RaymondRepairChecks.Fallback),
                C("raymond", "repair-cross-branch-member", RaymondRepairChecks.MemberHold),
                C("raymond", "repair-phone-search", RaymondRepairChecks.Phone),
                C("raymond", "repair-page-201", RaymondRepairChecks.Pages),
                C("raymond", "repair-invoice-10001", RaymondRepairChecks.Numbers),
                C("raymond", "repair-branch-invoice-lock-order", RaymondRepairChecks.BranchInvoiceLockOrder),
                C("integration", "bagas-stale-sessions", BagasChecks.StaleSessions),
                C("integration", "bagas-live-multi-branch", BagasChecks.MultiBranch),
                C("integration", "bagas-last-admin", BagasChecks.LastAdmin),
                C("integration", "bagas-revoke-during-save", BagasChecks.RevokeDuringSave),
                C("integration", "bagas-branch-read-failure", BagasChecks.BranchReadFailure),
                C("integration", "bagas-expired-ui", BagasChecks.ExpiredUi),
                C("integration", "bagas-stale-target", BagasChecks.StaleTarget),
                C("integration", "bagas-settings-inventory-lock-order", BagasChecks.SettingsInventoryLockOrder),
                C("integration", "bagas-settings-checkout-lock-order", BagasChecks.CheckoutSettingsLockOrder),
                C("integration", "bagas-branch-checkout-lock-order", BagasChecks.BranchCheckoutLockOrder),
                C("integration", "bagas-user-checkout-lock-order", BagasChecks.UserCheckoutLockOrder),
                C("integration", "bagas-admin-cross-branch-revocation", BagasChecks.CrossBranchAdmins),
                C("integration", "bagas-flag-disable-first", BagasChecks.FlagDisableFirst),
                C("integration", "onboarding-once-and-rollback", IntegrationChecks.Onboarding),
                C("integration", "onboarding-concurrent-wizards", IntegrationChecks.OnboardingRace),
                C("integration", "settings-users-and-access", IntegrationChecks.Settings),
                C("integration", "reports-totals-filters-pdf", IntegrationChecks.Reports),
                C("integration", "collaborator-ui-journey", IntegrationChecks.UiJourney),
                C("migration", "fresh-plan-apply-rerun", MigrationChecks.FreshPlanApplyRerun),
                C("migration", "preserves-all-tables", MigrationChecks.PreservesTables),
                C("migration", "rejects-partial-schema", MigrationChecks.RejectsPartialSchema),
                C("migration", "rejects-invalid-mappings", MigrationChecks.RejectsInvalidMappings),
                C("migration", "rejects-existing-wrong-targets", MigrationChecks.RejectsExistingWrongTargets),
                C("migration", "accepts-inactive-legitimate-target", MigrationChecks.AcceptsInactiveLegitimateTarget),
                C("migration", "pure-v1-apply-preserves-history", MigrationChecks.PureV1ApplyPreservesHistory),
                C("migration", "no-csv-blocks-before-ddl", MigrationChecks.NoCsvBlocksBeforeDdl),
                C("migration", "pure-v1-invalid-mapping-matrix", MigrationChecks.PureV1MappingRejections),
                C("migration", "pending-material-without-csv", MigrationChecks.PendingMaterialWithoutCsv),
                C("migration", "apply-rerun-idempotence", MigrationChecks.RerunApplyIsIdempotent),
                C("migration", "rejects-wrong-type-and-enum", MigrationChecks.RejectsWrongTypeAndEnum),
                C("migration", "foreign-key-rejects-invalid-target", MigrationChecks.ForeignKeyRejectsInvalidTarget),
                C("migration", "restricted-user-alter-failure", MigrationChecks.RestrictedUserAlterFails),
                C("migration", "inactive-existing-target-apply", MigrationChecks.InactiveExistingTargetApplyIsValid),
                C("catalog", "catalog-create-authorize-normalize", ProductCatalogChecks.CreateAndAuthorize),
                C("catalog", "catalog-master-association", ProductCatalogChecks.MasterAssociation),
                C("catalog", "catalog-used-identity-protected", ProductCatalogChecks.UsedIdentityProtected),
                C("catalog", "catalog-missing-inactive-stale-matrix", ProductCatalogChecks.TransferMatrix),
                C("catalog", "catalog-snapshot-legacy-mismatch", ProductCatalogChecks.SnapshotAndLegacy),
                C("catalog", "catalog-branch-duplicate-race", ProductCatalogChecks.DuplicateRace),
                C("catalog", "catalog-master-transfer-race", ProductCatalogChecks.MasterTransferRace),
                C("migration-catalog", "catalog-migration-preview", CatalogMigrationChecks.Preview),
                C("migration-catalog", "catalog-migration-apply-preserves-data", CatalogMigrationChecks.ApplyPreserves),
                C("migration-catalog", "catalog-migration-rerun", CatalogMigrationChecks.Rerun),
                C("migration-catalog", "catalog-migration-pending", CatalogMigrationChecks.PendingMapping),
                C("migration-catalog", "catalog-migration-csv-rejections", CatalogMigrationChecks.CsvRejections),
                C("migration-catalog", "catalog-migration-partial", CatalogMigrationChecks.PartialSchema),
                C("migration-catalog", "catalog-migration-ddl-privilege-failure", CatalogMigrationChecks.DdlPrivilegeFailure),
                C("migration-catalog", "catalog-migration-null-final-history", CatalogMigrationChecks.LegacyFinalNull),
                C("catalog", "catalog-seed-new-install-rerun", ProductCatalogChecks.SeedCatalogRerun),
                C("catalog", "legacy-catalog-definition-protected", ProductCatalogChecks.LegacyCatalogDefinition),
                C("migration-catalog", "pending-material-missing-rejected", CatalogMigrationChecks.MissingPendingMaterial),
                C("migration-catalog", "pending-retail-ledger-integer", CatalogMigrationChecks.FractionalPendingLedger),
                C("migration-catalog", "catalog-fk-schema-update-exact", CatalogMigrationChecks.ForeignSchemaConstraint),
                C("ui", "catalog-editor-preserves-selection", UiChecks.CatalogEditorSelection),
                C("ui", "catalog-master-automatic-target-journey", UiChecks.CatalogIdentityJourney),
                C("ui", "customer-management-role-journey", UiChecks.CustomerJourney),
                C("customer", "customer-read-scope-search", CustomerChecks.ReadScopeSearch),
                C("customer", "customer-validation-crud", CustomerChecks.ValidationAndCrud),
                C("customer", "customer-role-branch-authorization", CustomerChecks.RoleAndBranchAuthorization),
                C("customer", "customer-delete-linked-transaction", CustomerChecks.DeleteLinkedCustomer),
                C("master", "hpp-midpoint-preview-save", MasterIntegrationChecks.Midpoint),
                C("master", "master-stock-preserved", MasterIntegrationChecks.StockPreserved),
                C("master", "hpp-master-stale", MasterIntegrationChecks.StaleHpp),
                C("master", "material-delete-guards", MasterIntegrationChecks.DeleteGuards),
                C("master", "product-type-and-unit-guards", MasterIntegrationChecks.TypeUnitGuards),
                C("master", "master-authorization", MasterIntegrationChecks.Authorization),
                C("master", "recipe-quantity-validation", MasterIntegrationChecks.RecipeValidation),
                C("master", "hpp-recipe-price-race", MasterIntegrationChecks.RecipePriceRace),
                C("master", "material-delete-restock-race", MasterIntegrationChecks.DeleteRestockRace),
                C("master", "recipe-price-atomic-rollback", MasterIntegrationChecks.AtomicRollback),
                C("master", "read-authorization-technical-boundary", MasterIntegrationChecks.ReadTechnicalBoundary),
                C("ui", "recipe-preview-overflow-recovery", UiChecks.PreviewOverflow),
                C("ui", "master-recipe-restock-journey", UiChecks.MasterJourney),
                C("stock", "product-restock-ledger", StockChecks.ProductRestock),
                C("stock", "material-restock-hpp-branches", StockChecks.MaterialRestockHpp),
                C("stock", "material-hpp-atomic-rollback", StockChecks.MaterialHppRollback),
                C("stock", "opname-adjustment-and-stale", StockChecks.Opname),
                C("stock", "authorization-and-flags", StockChecks.Authorization),
                C("stock", "numeric-text-price-boundaries", StockChecks.NumericTextPriceBoundaries),
                C("stock", "opname-matrix-stale-bom-overflow", StockChecks.OpnameMatrixAndStaleBom),
                C("transfer", "reject-different-retail-item", TransferChecks.RejectDifferentRetailItem),
                C("transfer", "send-receive-state-ledger", TransferChecks.SendReceive),
                C("transfer", "cancel-restores-origin", TransferChecks.CancelRestores),
                C("transfer", "validates-target-and-insufficient-stock", TransferChecks.ValidationAtomicity),
                C("transfer", "cancel-invalid-destination", TransferChecks.CancelRestoresWhenDestinationInvalid),
                C("transfer", "two-process-stock-race", ProcessChecks.ConcurrentRace),
                C("transfer", "distinct-items-distinct-targets", TransferChecks.DistinctSourcesKeepDistinctTargets),
                C("transfer", "normalize-duplicate-source", TransferChecks.NormalizesDuplicateSources),
                C("transfer", "reject-invalid-draft", TransferChecks.RejectsInvalidDraft),
                C("transfer", "create-material-target-balance", TransferChecks.MaterialTargetWithoutBalance),
                C("transfer", "terminal-repeat-rejection", TransferChecks.FinalRepeatRejected),
                C("transfer", "receive-cancel-overflow", TransferChecks.OverflowReceiveCancel),
                C("transfer", "corrupt-original-ledger", TransferChecks.RejectsCorruptOriginalLedger),
                C("transfer", "inactive-after-dispatch", TransferChecks.AllowsInactiveAfterDispatch),
                C("transfer", "cancel-current-balance", TransferChecks.CancellationUsesCurrentBalance),
                C("transfer", "sql-rollback-atomicity", TransferChecks.SqlRollbackAtomicity),
                C("transfer", "changed-source-identity", TransferChecks.RejectsChangedSourceIdentity),
                C("transfer", "concurrent-unique-numbers", ProcessChecks.ConcurrentSendNumbers),
                C("transfer", "double-receive-race", ProcessChecks.DoubleReceiveRace),
                C("transfer", "receive-cancel-race", ProcessChecks.ReceiveCancelRace),
                C("history", "date-boundaries-inclusive", HistoryChecks.DateBoundaries),
                C("history", "100-row-page-boundaries", HistoryChecks.Pages),
                C("history", "authorization-and-invalid-page", HistoryChecks.Validation),
                C("history", "projection-latest-filter-and-scope", HistoryChecks.ProjectionAndScope),
                C("ui", "inventory-standalone-page-dispatch", UiChecks.StandaloneDispatch),
                C("ui", "inventory-control-state-and-low-stock", UiChecks.ControlState),
                C("ui", "draft-guard-navigation-close-logout", UiChecks.DraftGuards),
                C("ui", "shell-dispatch-roles-and-audit-surface", UiChecks.ShellSurface),
                C("ui", "login-restock-opname-transfer-history-e2e", UiChecks.InventoryJourney),
                C("ui", "save-confirm-before-refresh", UiChecks.SaveFlow)
            };
        }

        private static TestCase C(string group, string name, Action run)
        {
            return new TestCase { Group = group, Name = name, Run = run };
        }

        private static void PrepareAppDatabase()
        {
            Db.LoadNew();
            Fixture.Reset();
        }

        private static void Parse(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                string key = args[i];
                if (key == "--group" && i + 1 < args.Length) Ctx.Group = args[++i].ToLowerInvariant();
                else if (key == "--case" && i + 1 < args.Length) Ctx.Case = args[++i];
                else if (key == "--root" && i + 1 < args.Length) Ctx.RootDir = args[++i];
                else if (key == "--schema-v1" && i + 1 < args.Length) Ctx.SchemaV1 = args[++i];
                else if (key == "--schema-new" && i + 1 < args.Length) Ctx.SchemaNew = args[++i];
                else if (key == "--migration" && i + 1 < args.Length) Ctx.MigrationScript = args[++i];
                else if (key == "--config" && i + 1 < args.Length) Ctx.ConfigPath = args[++i];
                else if (key == "--engine-root" && i + 1 < args.Length) Ctx.EngineRoot = args[++i];
                else if (key == "--port" && i + 1 < args.Length) Ctx.Port = int.Parse(args[++i], CultureInfo.InvariantCulture);
                else if (key == "--work" && i + 1 < args.Length) Ctx.WorkDir = args[++i];
                else if (key == "--artifacts" && i + 1 < args.Length) Ctx.ArtifactDir = args[++i];
            }
            if (string.IsNullOrEmpty(Ctx.WorkDir)) Ctx.WorkDir = Path.GetTempPath();
            if (string.IsNullOrEmpty(Ctx.ConfigPath))
                Ctx.ConfigPath = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            if (string.IsNullOrEmpty(Ctx.ExePath))
                Ctx.ExePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InventoryChecks.exe");
        }
    }
}