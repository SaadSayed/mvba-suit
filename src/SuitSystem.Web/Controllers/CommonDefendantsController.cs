using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CommonDefendantsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CommonDefendantsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete common defendant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteCommonDefendantByIdAngular.Request(id)).Result,
                "delete common defendant " + id));
        }

        [RequiresPermissionToChangeLookupDataFor("delete common defendants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteMultiple(DeleteMultipleCommonDefendantsByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple common defendants"));
        }

        [RequiresPermissionToChangeLookupDataFor("edit common defendant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetCommonDefendantAngular.Request(id)).Result,
                    "edit common defendant " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("edit common defendant files", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult ListFiles(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListCommonDefendantFilesAngular.Request(id)).Result,
                    "list common defendant files" + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCommonServicePartyInfo(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetCommonServicePartyInfoAngular.Request(id)).Result,
                    "get info for common service party " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateAddressLabel.SessionKey, "Address Label")).Result,
                "download clerk address label");
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabel(GenerateCommonDefendantAddressLabelAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "print label for common defendant " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabels(GenerateMultipleCommonDefendantAddressLabelsInOneFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "print labels for multiple common defendants at once"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListCommonDefendantsAngular.Request()).Result,
                    "load common defendant list page"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("create new common defendants", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupCommonDefendantAngular.Request()).Result,
                    "load new common defendant page"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("save common defendant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateCommonDefendantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new common defendant"));
        }

        [RequiresPermissionToChangeLookupDataFor("update common defendant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateCommonDefendantAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update common defendant" + request.Id));
        }

        [RequiresPermissionToChangeLookupDataFor("prepare to upload common defendant file", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult PrepareDefendantFileToUpload(PrepareToUploadFile.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result, "prepare to upload file"));
        }

        [RequiresPermissionToChangeLookupDataFor("upload file to common defendant info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadDefendantFile()
        {
            return Json(TryCatch(() => _mediator.Send(new UploadCommonDefendantFileAngular.Request(Request.Form["key"], new HttpPostedFileBaseWrapper(Request.Files[0]))).Result,
                "upload file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrepareDefendantFileToDownload(FileDownloadModel2 model)
        {
            return Json(TryCatch(() => _mediator.Send(new PrepareToDownloadFile.Request(nameof(CommonDefendantFile), model)).Result,
                "prepare to download file"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadDefendantFile()
        {
            return TryCatch(() => _mediator.Send(new DownloadEntityFile.Request(Core.Constants.FilePaths.UploadCommonDefendantDocumentsDirectory, nameof(CommonDefendantFile))).Result,
                "download file");
        }

        [RequiresPermissionToDeleteUploadedFilesWithRedirectOnError(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteFiles(DeleteCommonDefendantFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete uploaded files"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateFile(UpdateCommonDefendantFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update common defendant file"));
        }
    }
}