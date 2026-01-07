using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class DropDownListController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public DropDownListController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Get)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetActiveClientSubjurisdictionsForWorkOrderJurisdictionMultiSelect(string id)
        {
            return AsJson(TryCatch(() => _mediator.Send(new GetSubjurisdictionsForJurisdictionMultiSelectAngular.Request(id)).Result,
                    "get active client subjurisdictions for work order - jurisdiction " + id),
                JsonRequestBehavior.AllowGet);
        }
    }
}