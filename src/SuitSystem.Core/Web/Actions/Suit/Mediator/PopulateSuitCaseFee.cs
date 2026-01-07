using JetBrains.Annotations;

using MediatR;

using MvbaCore.Extensions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateSuitCaseFee : RequestHandler<PopulateSuitCaseFee.Request, Alert>
    {
        public static Alert Populate(IHavePopulateCaseFeeFields source, CaseFee caseFee)
        {
            if (!source.IsValid<CaseFee>(out var alert))
            {
                return alert;
            }

            caseFee.Description = source.Description?.Trim();
            caseFee.Type = SuitCaseFeeType.GetFor(source.CaseFeeTypeKey).OrDefault();
            caseFee.Amount = source.Amount.GetDollarAmount();
            caseFee.Paid = source.Paid;
            caseFee.Payee = source.Payee;

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.CaseFee);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateCaseFeeFields source, CaseFee caseFee)
            {
                Source = source;
                CaseFee = caseFee;
            }

            public IHavePopulateCaseFeeFields Source { get; }
            public CaseFee CaseFee { get; }
        }
    }
}