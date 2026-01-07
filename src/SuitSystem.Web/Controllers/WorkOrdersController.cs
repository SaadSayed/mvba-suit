using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class WorkOrdersController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public WorkOrdersController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        //todo check the id
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Get(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetWorkOrder.Request(id)).Result,
                    "edit existing work order"),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Delete)]
        public JsonResult Delete(string id)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new DeleteWorkOrder.Request(id)).Result,
                "delete WorkOrder " + id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Search(SearchWorkOrders.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "search work orders"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Create(CreateWorkOrder.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "save new work order"));
        }

        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult UpdateStatus(UpdateWorkOrderStatus.Request workOrderRequest)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(workOrderRequest).Result,
                "update work order status"));
        }

        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult Update(UpdateWorkOrder.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update work order"));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Export()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ExportWorkOrdersAngular.Request()).Result,
                    "export work orders"),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresAdminPermissionFor("import work orders", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Import()
        {
            return AsJson(TryCatch(() => _mediator.Send(new ImportWorkOrdersAngular.Request()).Result,
                    "import work orders"),
                JsonRequestBehavior.AllowGet);
        }

    }
}