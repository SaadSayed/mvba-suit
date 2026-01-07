using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    [AddPermissionInfoToTheMap(Order = 50)]
    public class CoPlaintiffAmountTypesController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public CoPlaintiffAmountTypesController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult AddAmountType(AddCoPlaintiffAmountType.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "add amount type to common coplaintiff " + request.CoPlaintiffId));
        }

        [AcceptVerbs(HttpVerbs.Put)]
        public JsonResult UpdateAmountType(UpdateCoPlaintiffAmountType.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "update common coplaintiff amount type " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateAmountTypeFee(UpdateCoPlaintiffAmountTypeFee.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update fee on common coplaintiff amount type " + request.Id));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public JsonResult UpdateAmountTypeStatus(UpdateCoPlaintiffAmountTypeStatus.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "update status on common coplaintiff amount type " + request.Id));
        }
    }
}