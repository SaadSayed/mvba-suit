using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Actions.DropDownLists;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetCourtDistrictsForStateAngular : RequestHandler<GetCourtDistrictsForStateAngular.Request, CourtsForState>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCourtDistrictsForStateAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private CourtsForState Get(Request request)
        {
            var state = State.GetFor(request.SelectedStateKey);

            var result = new CourtsForState
            {
                SelectedState = GetStateDropDownListForCountryAngular.GetItem(state).ToKeyValue(),
                CourtDistrict = _mediator.Send(new GetBankruptcyCourtDistrictsDropDownList.Request(state:state, court:null)).Result
            };
            return result;
        }

        protected override CourtsForState Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new CourtsForState
                {
                    Alert = alert
                };
            }
            return Get(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<CourtsForState>
        {
            [TsNotNull, NotNull, ValidationType(typeof(State))]
            public string SelectedStateKey { get; set; } = "";
        }
    }
}