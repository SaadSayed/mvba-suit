using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class EntitiesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EntitiesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult List()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ListEntitiesAngular.Request()).Result,
                    "list entities"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetEntityAngular.Request(id)).Result,
                    "edit entity " + id),
                JsonRequestBehavior.AllowGet);
        }

        [DoesNotWriteToSqlServer]
        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post | HttpVerbs.Get)]
        public JsonResult New()
        {
            return AsJson(TryCatch(() => _mediator.Send(new SetupEntityAngular.Request()).Result,
                    "load create-new entity page"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateEntityAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save new entity " + request.ContractLongName));
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateEntityAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update entity " + request.Id));
        }
    }
}