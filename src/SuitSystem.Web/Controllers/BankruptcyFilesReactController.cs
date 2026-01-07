using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyFilesReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyFilesReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToDeleteUploadedFiles(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSelectedBankruptcyFilesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete bankruptcy files"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(GetBankruptcyFileDetailsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                    "get details for bankruptcy "+request.BankruptcyCaseId+" file " + request.Key));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListBankruptcyFilesReact.Request(id)).Result,
                    "list bankruptcy files for " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateBankruptcyFileReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update bankruptcy file " + request.Key));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadFile()
        {
            var files = Request.Files;
            var firstFile = files[0];

            var fileDescription = Request.Form[nameof(UploadBankruptcyFileReact.Request.FileDescription)];
            bool.TryParse(Request.Form[nameof(UploadBankruptcyFileReact.Request.IsPublic)], out var isPublic);
            bool.TryParse(Request.Form[nameof(UploadBankruptcyFileReact.Request.IsStamped)], out var isStamped);
            var fileTypeId = Request.Form[nameof(UploadBankruptcyFileReact.Request.FileTypeId)];
            var bankruptcyCaseId = Request.Form[nameof(UploadBankruptcyFileReact.Request.BankruptcyCaseId)];

            var wrapper = new HttpPostedFileBaseWrapper(firstFile);
            return AsReactJson(TryCatch(() => _mediator.Send(new UploadBankruptcyFileReact.Request(fileDescription, bankruptcyCaseId, isPublic, isStamped, fileTypeId, wrapper)).Result,
                "upload file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadFile(DownloadBankruptcyFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "download bankruptcy file");
        }
    }
}