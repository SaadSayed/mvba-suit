using System.Web.Mvc;

using MediatR;

using SuitSystem.Core.Persistence.NHibernate;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Web.Controllers.ActionFilters;

namespace SuitSystem.Web.Controllers
{
    public class AddressController : AuditControllerBase
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public AddressController(
            IMediator mediator,
            IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
            _mediator = mediator;
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult AccumailAddress(GetAccumailedAddressForAngular.Request request)
        {
            return AsJson(TryCatch(() => _mediator.Send(request).Result,
                "accumail an address"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoesNotWriteToSqlServer]
        public JsonResult Accumail(GetAccumailedAddressForReact.Request request)
        {
            return AsReactJson(TryCatch(() => _mediator.Send(request).Result,
                "accumail an address"));
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetStatesForCountry(GetStatesForCountryAngular.Request request)
        {
            return AsJson(_mediator.Send(request).Result);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [DoNotLog_LookupData]
        [DoesNotWriteToSqlServer]
        public JsonResult GetStateDropDownForCountry(GetStateDropDownListForCountryAngular.Request request)
        {
            return AsJson(_mediator.Send(request).Result);
        }
    }
}