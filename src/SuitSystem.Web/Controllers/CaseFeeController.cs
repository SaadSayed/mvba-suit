using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class CaseFeeController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CaseFeeController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Delete(DeleteCaseFeeByIdAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "delete case fee " + request.Id));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult Edit(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new GetCaseFeeAngular.Request(id)).Result,
                    "edit case fee " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetCaseFeeDetails(GetCaseFeeDetailsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "populate case fee details"));
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult New(string id)
        {
            return Json(TryCatch(() => _mediator.Send(new SetupCaseFeeAngular.Request(id)).Result,
                    "load new case fee page for case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Save(CreateCaseFeeAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "save a new case fee on case " + request.CaseId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateCaseFeeAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "update case fee " + request.Id));
        }
    }
}