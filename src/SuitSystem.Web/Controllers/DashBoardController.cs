using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class DashBoardController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DashBoardController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresAdminPermissionFor("access dashboard", Order = 20)]
        public JsonResult Index()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupDashboardAngular.Request()).Result,
                    "access dashboard"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("rebuild RavenDB indexes", Order = 20)]
        public JsonResult RebuildIndex()
        {
            return AsJson(TryCatch(() => _mediator.Send(new RebuildRavenDbIndexes.Request()).Result,
                    "rebuild RavenDB indexes"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("export suits to RavenDB", Order = 20)]
        [DoesNotWriteToSqlServer]
        public JsonResult ExportSuits()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ExportSuitsToRavenDb.Request()).Result,
                    "export suits to RavenDB"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("export zero hash suits to RavenDB", Order = 20)]
        public JsonResult ExportZeroHashSuits()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ExportZeroHashSuitsToRavenDb.Request()).Result,
                    "export zero hash suits to RavenDB"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("force export Bankruptcies to RavenDB", Order = 20)]
        public JsonResult ForceExportBankruptcies()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ExportBankruptciesToRavenDb.Request(true)).Result,
                    "force export Bankruptcies to RavenDB"),
                JsonRequestBehavior.AllowGet);
        }

        public JsonResult BackupLetterTemplates()
        {
            return AsJson(TryCatch(() => _mediator.Send(new BackupLetterTemplates.Request()).Result,
                    "backup letter templates"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("restore letter templates", Order = 20)]
        public JsonResult RestoreLetterTemplates()
        {
            return AsJson(TryCatch(() => _mediator.Send(new RestoreLetterTemplates.Request()).Result,
                    "restore letter templates"),
                JsonRequestBehavior.AllowGet);
        }

        public JsonResult BackupJurisdictionMassMailDefaults()
        {
            return AsJson(TryCatch(() => _mediator.Send(new BackupJurisdictionMassMailDefaults.Request()).Result,
                    "backup jurisdiction mass mail defaults"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("restore jurisdiction mass mail defaults", Order = 20)]
        public JsonResult RestoreJurisdictionMassMailDefaults()
        {
            return AsJson(TryCatch(() => _mediator.Send(new RestoreJurisdictionMassMailDefaults.Request()).Result,
                    "restore jurisdiction mass mail defaults"),
                JsonRequestBehavior.AllowGet);
        }

        public JsonResult BackupBatches()
        {
            return AsJson(TryCatch(() => _mediator.Send(new BackupBatches.Request()).Result,
                    "backup Batches"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("restore Batches", Order = 20)]
        public JsonResult RestoreBatches()
        {
            return AsJson(TryCatch(() => _mediator.Send(new RestoreBatches.Request()).Result,
                    "restore Batches"),
                JsonRequestBehavior.AllowGet);
        }

        public JsonResult BackupAccounts()
        {
            return AsJson(TryCatch(() => _mediator.Send(new BackupAccounts.Request()).Result,
                    "backup Accounts"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("restore Accounts", Order = 20)]
        public JsonResult RestoreAccounts()
        {
            return AsJson(TryCatch(() => _mediator.Send(new RestoreAccounts.Request()).Result,
                    "restore Accounts"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("export bankruptcies to RavenDB", Order = 20)]
        public JsonResult ExportBankruptcies()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ExportBankruptciesToRavenDb.Request()).Result,
                    "export bankruptcies to RavenDB"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("export suits with EFilings to RavenDB", Order = 20)]
        [DoesNotWriteToSqlServer]
        public JsonResult ExportSuitsWithEfilings()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ExportSuitsWithEfilingsToRavenDb.Request()).Result,
                    "export suits with EFilings to RavenDB"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadDuplicateSuits()
        {
            return TryCatch(() => _mediator.Send(new DownloadDuplicateSuits.Request()).Result,
                "Download duplicate suits report");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult DuplicateSuits()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetDuplicateSuits.Request()).Result,
                    "duplicate suits report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult SuitsMissingFilingCounty()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSuitsMissingFilingCounty.Request()).Result,
                    "suit missing filing county report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadSuitsMissingFilingCounty()
        {
            return TryCatch(() => _mediator.Send(new DownloadSuitsMissingFilingCounty.Request()).Result,
                "Download suits that have no filing county report");
        }

        [RequiresAdminPermissionFor("Migrate RavenDB Data", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult MigrateRavenDbData()
        {
            return AsJson(TryCatch(() => _mediator.Send(new MigrateRavenDbData.Request()).Result,
                    "Migrate RavenDB Data"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("Populate Dataload Summary Data", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult PopulateDataloadSummaryData()
        {
            return AsJson(TryCatch(() => _mediator.Send(new PopulateDataloadSummariesAction.Request()).Result,
                    "Populate Dataload Summary Data"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("Repopulate eFileTexas code cache", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult RepopulateEfileTexasCodes()
        {
            return AsJson(TryCatch(() => _mediator.Send(new RepopulateEfileTexasCodes.Request()).Result,
                    "Repopulate eFileTexas code cache"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("Disable eFiling", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult DisableEFiling()
        {
            return AsJson(TryCatch(() => _mediator.Send(new DisableEFiling.Request()).Result,
                    "Disable eFiling"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("Enable eFiling", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult EnableEFiling()
        {
            return AsJson(TryCatch(() => _mediator.Send(new EnableEFiling.Request()).Result,
                    "Enable eFiling"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("Update RavenDB Taxes", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult UpdateRavenDbTaxes()
        {
            return AsJson(TryCatch(() => _mediator.Send(new QueueUpdateRavenDbTaxes.Request()).Result,
                    "Update RavenDB Taxes"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("Process Mobile Home Liens", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult ProcessMobileHomeLiens()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ProcessMobileHomeLiens.Request()).Result,
                    "Process Mobile Home Liens"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult AuditSuitsInSqlServerVsSuitsInRavenDb()
        {
            return AsJson(TryCatch(() => _mediator.Send(new AuditSuitsInSqlServerVsSuitsInRavenDb.Request()).Result,
                    "Audit Suits in SqlServer vs Suits in RavenDB"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("Create New Suit Account Audit Files", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult NewSuitAccountAudit()
        {
            return AsJson(TryCatch(() => _mediator.Send(new CreateNewSuitAccountAuditFiles.Request()).Result,
                    "Create New Suit Account Audit Files"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSuitAccountAuditReport()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSuitAccountAuditReport.Request()).Result,
                    "Generate suit-account audit report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadSuitAccountAuditReport()
        {
            return TryCatch(() => _mediator.Send(new DownloadSuitAccountAuditReport.Request()).Result,
                "Download suit-account audit report");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSuitAccountMissingTpaEpaIdAuditReport()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSuitAccountMissingTpaEpaIdAuditReport.Request()).Result,
                    "Generate suit-account missing Tpa EpaId audit report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadInsolventTaxRecordReport()
        {
            return TryCatch(() => _mediator.Send(new DownloadInsolventTaxRecordReport.Request()).Result,
                "Download insolvent tax record report");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateInsolventTaxRecordReport()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateInsolventTaxRecordReport.Request()).Result,
                    "Generate insolvent tax record report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateBankruptcyAccountMissingTpaEpaIdAuditReport()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateBankruptcyAccountMissingTpaEpaIdAuditReport.Request()).Result,
                    "Generate bankruptcy-account missing Tpa EpaId audit report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadSuitAccountMissingTpaEpaIdAuditReport()
        {
            return TryCatch(() => _mediator.Send(new DownloadSuitAccountMissingTpaEpaIdAuditReport.Request()).Result,
                "Download suit-account missing Tpa EpaId audit report");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadBankruptcyAccountMissingTpaEpaIdAuditReport()
        {
            return TryCatch(() => _mediator.Send(new DownloadBankruptcyAccountMissingTpaEpaIdAuditReport.Request()).Result,
                "Download bankruptcy-account missing Tpa EpaId audit report");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateSuitJudgmentAccountAuditReport()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateSuitJudgmentAccountAuditReport.Request()).Result,
                    "Generate suit judgment-account audit report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadSuitJudgmentAccountAuditReport()
        {
            return TryCatch(() => _mediator.Send(new DownloadSuitJudgmentAccountAuditReport.Request()).Result,
                "Download suit judgment-account audit report");
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateBankruptcyAccountAuditReport()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateBankruptcyAccountAuditReport.Request()).Result,
                    "Generate Bankruptcy-account audit report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadBankruptcyAccountAuditReport()
        {
            return TryCatch(() => _mediator.Send(new DownloadBankruptcyAccountAuditReport.Request()).Result,
                "Download Bankruptcy-account audit report");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateEarlyJudgmentReport()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateEarlyJudgmentReport.Request()).Result,
                    "Generate early judgment report"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadEarlyJudgmentReport()
        {
            return TryCatch(() => _mediator.Send(new DownloadEarlyJudgmentReport.Request()).Result,
                "Download early judgment report");
        }

        [RequiresAdminPermissionFor("Remove early judgments from accounts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult RemoveEarlyJudgmentsFromAccounts()
        {
            return AsJson(TryCatch(() => _mediator.Send(new RemoveEarlyJudgmentsFromAccounts.Request()).Result.Alert,
                    "Remove early judgments from accounts"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult GenerateTestDataScripts()
        {
            return AsJson(TryCatch(() => _mediator.Send(new GenerateTestDataImportScripts.Request()).Result,
                    "generate test data scripts"),
                JsonRequestBehavior.AllowGet);
        }
    }
}