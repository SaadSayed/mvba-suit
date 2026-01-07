using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllCoPlaintiffsForTheCountiesInTheCase : RequestHandler<GetAllCoPlaintiffsForTheCountiesInTheCase.Request, IEnumerable<CommonCoPlaintiff>>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllCoPlaintiffsForTheCountiesInTheCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<CommonCoPlaintiff> Get([NotNull] Case @case, [CanBeNull] Party party)
        {
            var filingCounty = @case.FilingCounty;
            var coPlaintiffs = new List<CommonCoPlaintiff>();
            var potentialCounties = @case.Plaintiffs
                .Select(x => x.ClientSubjurisdiction)
                .Where(x => !(x is null))
                .Select(x => x.Jurisdiction)
                .SelectMany(x => x.FilingCounties)
                .ToHashSet();
            if (!(filingCounty is null))
            {
                potentialCounties.Add(filingCounty);
            }

            var currentCoPlaintiffs = @case.CoPlaintiffs
                .Where(x => x != party)
                .Select(x => x.CoPlaintiff)
                .ToHashSet();
            var allCoPlaintiffs = _mediator
                .GetAllCommonCoPlaintiffs()
                .Where(x => !currentCoPlaintiffs.Contains(x))
                .ToList();

            if (!potentialCounties.Any())
            {
                coPlaintiffs.AddRange(allCoPlaintiffs);
            }
            else
            {
                var inSameCounty = allCoPlaintiffs
                    .Where(x => potentialCounties.Intersect(x.Counties).Any())
                    .ToList();
                coPlaintiffs.AddRange(inSameCounty);
            }

            return coPlaintiffs;
        }

        protected override IEnumerable<CommonCoPlaintiff> Handle(Request request)
        {
            return Get(request.Case, request.Party);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<CommonCoPlaintiff>>
        {
            public Request(Case @case, Party party = null)
            {
                Case = @case;
                Party = party;
            }

            public Case Case { get; }
            public Party Party { get; }
        }
    }
}