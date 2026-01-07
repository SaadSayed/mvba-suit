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
    public class USAttorneysController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public USAttorneysController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("delete U.S. attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteUSAttorneyByIdAngular.Request(id)).Result,
                "delete U.S. attorney " + id));
        }

        [RequiresPermissionToChangeLookupDataFor("delete U.S. attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteMultiple(DeleteMultipleUSAttorneysByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple U.S. attorneys"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public ActionResult Download()
        {
            return TryCatch(() => _mediator.Send(new DownloadAndDeleteFromFileDownloadInfoStoredInSessionAngular.Request(GenerateAddressLabel.SessionKey, "Address Label")).Result,
                "download address label");
        }

        [RequiresPermissionToChangeLookupDataFor("edit U.S. attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetUSAttorneyAngular.Request(id)).Result,
                    "load edit U.S. attorney " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("list U.S. attorneys", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListUSAttorneysAngular.Request()).Result,
                    "list U.S. attorneys"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("add new U.S. attorneys", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ConvertToUsAttorneyAngularModel.Request()).Result,
                    "load new U.S. attorney page"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabel(GenerateUSAttorneyAddressLabelAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate address label for U.S. attorney " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult PrintLabels(GenerateMultipleUSAttorneyAddressLabelsInOneFileAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "generate address labels for multiple U.S. attorneys in one file"));
        }

        [RequiresPermissionToChangeLookupDataFor("save U.S. attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateUSAttorneyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new U.S. attorney"));
        }

        [RequiresPermissionToChangeLookupDataFor("update U.S. attorney info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateUSAttorneyAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update U.S. attorney " + request.Id));
        }
    }
}