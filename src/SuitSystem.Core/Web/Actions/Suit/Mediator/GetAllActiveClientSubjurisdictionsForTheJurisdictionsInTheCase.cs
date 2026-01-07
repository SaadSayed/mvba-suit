using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Actions.Suit.Mediator
{
    [UsedImplicitly]
    public sealed class GetAllActiveClientSubjurisdictionsForTheJurisdictionsInTheCase : RequestHandler<GetAllActiveClientSubjurisdictionsForTheJurisdictionsInTheCase.Request, IEnumerable<KeyValuePair<string, string>>>
    {
        private const string IntervenorSubjurisdictionNameSeparator = ": ";
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetAllActiveClientSubjurisdictionsForTheJurisdictionsInTheCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<KeyValuePair<string, string>> Get(Case @case)
        {
            var filingCounty = @case.FilingCounty;
            var hasFilingCounty = !(filingCounty is null);
            var subjurisdictions = new List<Subjurisdiction>();

            if (!hasFilingCounty)
            {
                var enumerable = _mediator.GetAllSubjurisdictions();
                subjurisdictions.AddRange(enumerable);
            }
            else
            {
                var enumerable = filingCounty
                    .CollectableJurisdictions
                    .SelectMany(x => x.Subjurisdictions);
                subjurisdictions.AddRange(enumerable);
            }

            var clientSubjurisdictions = subjurisdictions
                .Distinct()
                .Where(x => x.IsClient && !x.Jurisdiction.Inactive && x.Active)
                .ToArray();
            var nameIdPairs = clientSubjurisdictions
                .GroupBy(x => x.ContractLongName)
                .SelectMany(GetObjects)
                .ToList();

            return nameIdPairs;
        }

        private static IEnumerable<KeyValuePair<string, string>> GetObjects(IGrouping<string, Subjurisdiction> subjurisdictions)
        {
            var hasMultiple = subjurisdictions.Skip(1).Any();
            return subjurisdictions.Select(result => new KeyValuePair<string, string>(
                result.Jurisdiction.County.Name + IntervenorSubjurisdictionNameSeparator + result.ContractLongName + (hasMultiple ? " (" + result.Jurisdiction.ContractSortName + ")" : ""),
                result.Id.ToString()));
        }

        protected override IEnumerable<KeyValuePair<string, string>> Handle(Request request)
        {
            return Get(request.Case);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<KeyValuePair<string, string>>>
        {
            public Request(Case @case)
            {
                Case = @case;
            }

            public Case Case { get; }
        }
    }
}