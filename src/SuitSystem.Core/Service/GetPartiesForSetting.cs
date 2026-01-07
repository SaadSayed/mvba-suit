using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Service
{
    [UsedImplicitly]
    public sealed class GetPartiesForSetting : RequestHandler<GetPartiesForSetting.Request, IEnumerable<string>>
    {
        public static IEnumerable<string> Get(Case @case)
        {
            if (@case.JudgmentType == JudgmentType.CourtCostsJudgment)
            {
                return new List<string>();
            }

            return @case.Parties
                .Where(x => (x.PartyType == SuitCaseEntityType.Plaintiff && x.ClientType == ClientType.NonMvbaClient) || x.PartyType == SuitCaseEntityType.Intervenor)
                .Select(x => $"{x.Name}, " + (x.Case.SuitType == SuitType.Suit && x.PartyType == SuitCaseEntityType.Intervenor && !x.InterventionWasFiled ? "Potential " : string.Empty) + $"{x.PartyType.Description}");
        }

        protected override IEnumerable<string> Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<string>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}