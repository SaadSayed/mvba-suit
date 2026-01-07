using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class HoldsController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public HoldsController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresAdminPermissionFor("edit Hold info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new EditHold.Request(id)).Result,
                    "edit Hold " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new ListHolds.Request()).Result,
                    "list active Holds"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("edit Hold info", Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateHold.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update Hold " + request.Id));
        }

        [RequiresAdminPermissionFor("create Holds", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateHold.Request requestModel)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(requestModel).Result,
                "save new Hold " + requestModel.Name));
        }

        [RequiresAdminPermissionFor("change Hold priorities", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult NormalizePriorities(NormalizeHoldPriorities.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "normalize hold priorities"));
        }

    }
}