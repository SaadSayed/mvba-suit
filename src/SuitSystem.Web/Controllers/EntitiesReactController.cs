using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class EntitiesReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public EntitiesReactController(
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
            return AsReactJson(TryCatch(() => _mediator.Send(new ListEntitiesReact.Request()).Result,
                    "list entities"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetEntityReact.Request(id)).Result,
                    "edit entity " + id),
                JsonRequestBehavior.AllowGet);
        }
        
        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateEntityReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save new entity " + request.ContractLongName));
        }

        [RequiresPermissionToManageDataloads(Order = 20)]
        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateEntityReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update entity " + request.Id));
        }
    }
}