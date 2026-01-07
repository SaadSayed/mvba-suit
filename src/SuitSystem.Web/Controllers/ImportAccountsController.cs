using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Account;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class ImportAccountsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ImportAccountsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        [RequiresPermissionToImportAccounts("import accounts", Order = 20)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupImportAccountsAngular.Request()).Result,
                    "import holds - new"),
                JsonRequestBehavior.AllowGet);
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToImportAccounts("list matching accounts", Order = 20)]
        public JsonResult ListMatchingAccounts(GetImportAccountsAndCreateBatchAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "import holds - list matching accounts"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GenerateAccountExport(GenerateImportAccountsExportAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "Generate Import Holds Account Export"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadAccountExport()
        {
            return TryCatch(() => _mediator.Send(new DownloadImportAccountsAngular.Request()).Result,
                "Download Import Holds Account Export");
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Post)]
        [RequiresPermissionToImportAccounts("update holds", Order = 20)]
        public JsonResult UpdateHolds(UpdateHoldsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "import holds"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult ImportAccountsFromFile(ImportAccountsModel model)
        {
            return Json(TryCatch(() => _mediator.Send(new ImportAccountsFromFileAngular.Request(model)).Result, "import accounts from file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadFile()
        {
            var fileKey = Request.Form["key"];
            var file = Request.Files[0];

            return Json(TryCatch(() => _mediator.Send(new ImportAccountsUploadFileAngular.Request(fileKey, new HttpPostedFileBaseWrapper(file))).Result,
                "upload file"));
        }
    }
}