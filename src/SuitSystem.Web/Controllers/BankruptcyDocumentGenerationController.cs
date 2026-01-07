using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyDocumentGenerationController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyDocumentGenerationController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Edit(GetBankruptcyDocumentGenerationAngularModel.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "load bankruptcy document generation page for " + request.EntityId));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(GenerateBankruptcyDocumentAngular.Request request)
        {
            return Json(TryCatch(() => _mediator.Send(request).Result,
                "generate bankruptcy document(s)"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult GetTracts(GetClaimantTractsAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "get tracts for bankruptcy document generation page"));
        }
    }
}