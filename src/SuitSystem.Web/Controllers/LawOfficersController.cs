using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class LawOfficersController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public LawOfficersController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete law officer", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteLawOfficerByIdAngular.Request(id)).Result,
                "delete law officer " + id));
        }

        [RequiresPermissionToChangeLookupDataFor("delete law officers", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteMultiple(DeleteMultipleLawOfficersByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple law officers"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateAddressLabel.SessionKey, "Address Label")).Result,
                "download address label");
        }

        [RequiresPermissionToChangeLookupDataFor("edit law officer", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetLawOfficerAngular.Request(id)).Result,
                    "edit law office " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListLawOfficersAngular.Request()).Result,
                    "list law officers"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("add new law officer", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ConvertToLawOfficerAngularModel.Request()).Result,
                    "setup new law officer page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabel(GenerateLawOfficerAddressLabelAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "print law officer label"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabels(GenerateMultipleLawOfficerAddressLabelsInOneFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "print multiple law officer address labels"));
        }

        [RequiresPermissionToChangeLookupDataFor("save law officer", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateLawOfficerAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save a new law officer"));
        }

        [RequiresPermissionToChangeLookupDataFor("update law officer", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateLawOfficerAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update law officer " + request.Id));
        }
    }
}