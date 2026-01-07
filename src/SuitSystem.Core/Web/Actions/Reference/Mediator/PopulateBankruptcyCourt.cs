using JetBrains.Annotations;

using MediatR;

using MvbaMapper;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;

namespace SuitSystem.Core.Web.Actions.Reference.Mediator
{
    [UsedImplicitly]
    public sealed class PopulateBankruptcyCourt : RequestHandler<PopulateBankruptcyCourt.Request, Alert>
    {
        private static Alert Populate(IHavePopulateBankruptcyCourtFields source, BankruptcyCourt court)
        {
            if (!source.IsValid<BankruptcyCourt>(out var alert))
            {
                return alert;
            }

            court.MapFrom(source, x => x.Id);
            court.State = State.GetFor(source.StateKey);

            return Alert.Empty();
        }

        protected override Alert Handle(Request request)
        {
            return Populate(request.Source, request.BankruptcyCourt);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Alert>
        {
            public Request(IHavePopulateBankruptcyCourtFields source, BankruptcyCourt bankruptcyCourt)
            {
                Source = source;
                BankruptcyCourt = bankruptcyCourt;
            }

            public IHavePopulateBankruptcyCourtFields Source { get; }
            public BankruptcyCourt BankruptcyCourt { get; }
        }
    }
}