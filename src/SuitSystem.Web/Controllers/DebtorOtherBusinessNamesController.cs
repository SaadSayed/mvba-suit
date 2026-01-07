using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class DebtorOtherBusinessNamesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DebtorOtherBusinessNamesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change debtor business names", Order = 20)]
        [AcceptVerbs(HttpVerbs.Get)]
        [DoesNotWriteToSqlServer]
        public JsonResult Edit(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetDebtorOtherBusinessNameAngular.Request(id)).Result,
                    "edit debtor other business names for bankruptcy case " + id),
                JsonRequestBehavior.AllowGet);
        }

        [RequiresPermissionToChangeBankruptciesWithRedirectOnError("change debtor business names", Order = 20)]
        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult Update(UpdateDebtorOtherBusinessNamesAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "save debtor other business names for bankruptcy case " + request.BankruptcyCaseId));
        }
    }
}