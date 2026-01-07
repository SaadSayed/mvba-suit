using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class BankruptcyDocumentGenerationReactController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public BankruptcyDocumentGenerationReactController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [DoesNotWriteToSqlServer]
        [AcceptVerbs(HttpVerbs.Get)]
        public JsonResult GetSetup()
        {
            return AsReactJson(TryCatch(() => _mediator.Send(new GetBankruptcyDocumentGenerationSetupReactModel.Request()).Result,
                "get setup info for bankruptcy document generation page"), JsonRequestBehavior.AllowGet);
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Generate(GenerateBankruptcyDocumentReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "generate bankruptcy document(s)"));
        }
        
        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult ListClaimantTracts(ListBankruptcyClaimantTractsReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "list bankruptcy claimant tracts"));
        }
    }
}