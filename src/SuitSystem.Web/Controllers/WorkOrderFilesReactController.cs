using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Wrappers;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class WorkOrderFilesReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WorkOrderFilesReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToDeleteUploadedFiles(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteSelectedWorkOrderFilesReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "delete WorkOrder files"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(GetWorkOrderFileDetailsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "get details for WorkOrder "+request.WorkOrderNumber+" file " + request.FileId));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListWorkOrderFilesReact.Request(id)).Result,
                    "list WorkOrder files for " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateWorkOrderFileReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update WorkOrder file " + request.FileId));
        }

        [RequiresPermissionToChangeLookupDataFor("upload work order file", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UploadFile()
        {
            var files = Request.Files;
            var firstFile = files[0];

            var fileDescription = Request.Form[nameof(UploadWorkOrderFileReact.Request.FileDescription)];
            bool.TryParse(Request.Form[nameof(UploadWorkOrderFileReact.Request.IsPublic)], out var isPublic);
            var workOrderId = Request.Form[nameof(UploadWorkOrderFileReact.Request.WorkOrderNumber)];

            var wrapper = new HttpPostedFileBaseWrapper(firstFile);
            return AsReactJson(TryCatch(() => _mediator.Send(new UploadWorkOrderFileReact.Request(fileDescription, workOrderId, isPublic, wrapper)).Result,
                "upload file"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public ActionResult DownloadFile(DownloadWorkOrderFileReact.Request request)
        {
            return TryCatch(() => _mediator.Send(request).Result,
                "download WorkOrder file");
        }
    }
}