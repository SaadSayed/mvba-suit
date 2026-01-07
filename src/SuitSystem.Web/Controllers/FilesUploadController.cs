using System.Web;
using System.Web.Mvc;

using MediatR;

using SuitSystem.Core;
using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class FilesUploadController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public FilesUploadController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToDeleteUploadedFilesWithRedirectOnError(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteUploadedFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete uploaded files"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateUploadedFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete uploaded files"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateUploadedDocumentAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "add new file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadFile()
        {
            if (!Request.Form.HasKeys())
            {
                return Json(TryCatch(() => Alert.Failure("Cannot retrieve the file details. Please refresh the screen and try again"),
                    "upload file"));
            }

            var formKey = Request.Form["key"];
            HttpPostedFileBase file = null;
            if (!(Request.Files is null) && Request.Files.Count > 0)
            {
                file = Request.Files[0];
            }

            return Json(TryCatch(() => _mediator.Send(new UploadDocumentAngular.Request(formKey, new HttpPostedFileBaseWrapper(file))).Result,
                "upload file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult DownloadFile(FileDownloadModel2 model)
        {
            return Json(TryCatch(() => _mediator.Send(new TriggerDownloadSuitFileAngular.Request(model)).Result,
                "download uploaded file"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadUploadedFileAngular.Request()).Result,
                "download file");
        }
    }
}