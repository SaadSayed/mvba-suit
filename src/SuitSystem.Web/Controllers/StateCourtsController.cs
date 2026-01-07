using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class StateCourtsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public StateCourtsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeLookupDataFor("edit county configuration", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Configure(string id, string referrerId)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetConfigureStateCourtEFilingAngular.Request(id, referrerId)).Result,
                    "edit efiling configuration for county " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("delete state court info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new DeleteStateCourtByIdAngular.Request(id)).Result,
                "delete configuration for state court " + id));
        }

        [RequiresPermissionToChangeLookupDataFor("delete state courts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult DeleteMultiple(DeleteMultipleStateCourtsByIdAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "delete multiple state courts"));
        }

        [RequiresPermissionToChangeLookupDataFor("edit state court info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetStateCourtAngular.Request(id)).Result,
                    "edit configuration for state court " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get | HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListStateCourtsAngular.Request()).Result,
                    "list state courts"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("create new state courts", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ConvertToStateCourtAngularModel.Request()).Result,
                    "start configuration new state court"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeLookupDataFor("create state court info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateStateCourtAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save configuration for new state court"));
        }

        [RequiresPermissionToChangeLookupDataFor("update county", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult RefreshCodesForStateCourt(RefreshEfileTexasCodesForStateCourtAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "clear code cache for county " + request.Id));
        }

        [RequiresPermissionToChangeLookupDataFor("update state court info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateStateCourtAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update configuration for state court " + request.Id));
        }
    }
}