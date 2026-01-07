using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Suit.Mediator;

namespace SuitSystem.Core.Web.Service
{
    [UsedImplicitly]
    public sealed class GetCanDismissTract : RequestHandler<GetCanDismissTract.Request, Alert>
    {
        public const string TractCannotBeDismissedReleasedAsItIsBidInTrustWarningMessage = "Tract cannot be dismissed/released as it is in Bid In Trust";
        public const string TractCannotBeDismissedReleasedAsItIsPendingSaleErrorMessage = "Tract cannot be dismissed/released as it is pending sale in: {0}";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetCanDismissTract(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Alert Get(Tract tract)
        {
            var saleTracts = tract.SaleTracts.ToArray();
            if (saleTracts.Any(x => x.Status == TractSaleStatus.SalePending))
            {
                return Alert.Failure(string.Format(TractCannotBeDismissedReleasedAsItIsPendingSaleErrorMessage, _mediator.Send(new GetSaleNames.Request(saleTracts)).Result));
            }

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Get(request.Tract);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(Tract tract)
            {
                Tract = tract;
            }

            public Tract Tract { get; }
        }
    }
}