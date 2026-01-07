using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class CaseSetController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseSetController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetNormalWorkingSetAngular.Request(id)).Result,
                    "edit case set " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(ChangeWorkingSetName.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "change working set " + request.WorkingSet.Id + " name to " + request.Name));
        }

        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult ShowTaxes(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new ShowCaseSetUpdateTaxes.Request(id)).Result,
                    "check taxes for working set " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Order(OrderCases.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "order cases for case set " + request.Id));
        }
    }
}