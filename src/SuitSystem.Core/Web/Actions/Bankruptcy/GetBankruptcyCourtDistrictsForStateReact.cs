using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions.Bankruptcy
{
    [UsedImplicitly]
    public sealed class GetBankruptcyCourtDistrictsForStateReact : RequestHandler<GetBankruptcyCourtDistrictsForStateReact.Request, ListModel>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetBankruptcyCourtDistrictsForStateReact(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private ListModel Get(Request request)
        {
            var state = State.GetFor(request.StateKey);

            var districts = _mediator.Send(new GetBankruptcyCourtDistrictsDropDownList.Request(state:state, court:null)).Result;
            var result = new ListModel(districts.Values, Alert.Empty());
            return result;
        }

        protected override ListModel Handle(Request request)
        {
            if (!request.IsValidRequest(out var alert))
            {
                return new ListModel
                {
                    Alert = alert
                };
            }
            return Get(request);
        }

        [System.Diagnostics.DebuggerStepThrough]
        [ExportTsInterface]
        public sealed class Request : IRequest<ListModel>
        {
            public Request([NotNull] string stateKey)
            {
                StateKey = stateKey;
            }

            [TsNotNull, NotNull, ValidationType(typeof(State))]
            public string StateKey { get; }
        }
    }
}