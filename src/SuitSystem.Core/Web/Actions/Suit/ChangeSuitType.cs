using System.Linq;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Suit
{
    [UsedImplicitly]
    public sealed class ChangeSuitType : RequestHandler<ChangeSuitType.Request, Notification>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ChangeSuitType(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private void Exec(Case @case, SuitType newSuitType)
        {
            var oldSuitType = @case.SuitType;
            @case.SuitType = newSuitType;
            if (@case.SuitType == SuitType.TaxWarrant || @case.SuitType == SuitType.Intervention)
            {
                var caseFee = @case.CaseFees.FirstOrDefault(x => x.Type == SuitCaseFeeType.TitleResearchFee);
                if (!(caseFee is null))
                {
                    _mediator.DeleteFromSqlServer(caseFee);
                }
            }
            else if (@case.SuitType == SuitType.Suit)
            {
                var caseFee = _mediator.Send(new GetSuitCaseTractTitleResearchFee.Request(@case.Tracts)).Result;
                if (@case.SuitType == SuitType.Suit && caseFee.Amount > 0)
                {
                    _mediator.SaveToSqlServer(caseFee);
                    @case.CaseFees.Add(caseFee);
                }
            }

            if ((oldSuitType == SuitType.Intervention && (@case.SuitType == SuitType.Suit || @case.SuitType == SuitType.TaxWarrant)) ||
                (@case.SuitType == SuitType.Intervention && (oldSuitType == SuitType.Suit || oldSuitType == SuitType.TaxWarrant)))
            {
                foreach (var party in @case.Parties)
                {
                    if (party.PartyType == SuitCaseEntityType.Plaintiff)
                    {
                        party.PartyType = SuitCaseEntityType.Intervenor;
                    }
                    else if (party.PartyType == SuitCaseEntityType.Intervenor)
                    {
                        party.PartyType = SuitCaseEntityType.Plaintiff;
                    }
                }
            }
        }

        protected override Notification Handle(Request request)
        {
            Exec(
                request.Case,
                request.NewSuitType);
            return Notification.Empty;
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Notification>
        {
            public Request(Case @case, SuitType newSuitType)
            {
                Case = @case;
                NewSuitType = newSuitType;
            }

            public Case Case { get; }
            public SuitType NewSuitType { get; }
        }
    }
}