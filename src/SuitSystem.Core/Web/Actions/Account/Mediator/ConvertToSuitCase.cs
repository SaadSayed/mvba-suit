using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;

namespace SuitSystem.Core.Web.Actions.Account.Mediator
{
    [UsedImplicitly]
    public sealed class ConvertToSuitCase : RequestHandler<ConvertToSuitCase.Request, Case>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public ConvertToSuitCase(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private Case Convert(IEnumerable<EnterprisePropertyAccount> source, [CanBeNull] string suitType)
        {
            var tracts = _mediator.Send(new ConvertToSuitCaseTractList.Request(source.ToList())).Result;
            return Convert(tracts, suitType);
        }

        private Case Convert(IList<Tract> tracts, [CanBeNull] string suitType)
        {
            var @case = new Case
            {
                SuitType = suitType is null ? SuitType.GetDefault() : SuitType.GetFor(suitType),
                LegalAssistant = _mediator.Send(new TryGetLegalAssistant.Request(tracts)).Result ?? _mediator.Send(new GetAllLegalAssistantsResolveAliases.Request()).Result.First(),
                ControlNumber = _mediator.Send(new GetNewControlNumber.Request()).Result,
                DateCreated = _mediator.CurrentDateTime()
            };

            _mediator.Send(new SetTitleResearchFee.Request(tracts, @case)).Wait();

            foreach (var tract in tracts)
            {
                tract.SetTractPropertyType();
            }

            tracts.ForEach(@case.Tracts.Add);
            _mediator.Send(new ConvertToPartiesAction.Request(tracts)).Result.ForEach(@case.Parties.Add);
            if (@case.SuitType == SuitType.Suit || @case.SuitType == SuitType.TaxWarrant)
            {
                @case.PlaintiffStyling = _mediator.Send(new GeneratePlaintiffStyling.Request(@case.Plaintiffs.ToList())).Result;
            }

            var firstJurisdiction = tracts
                .SelectMany(x => TractPropertyAccountFilter.Active.GetFrom(x))
                .Select(x => x.Jurisdiction)
                .Distinct()
                .OrderBy(x => x.DisplayOrderNumber)
                .First();
            var filingCounty = firstJurisdiction.County;
            @case.FilingCounty = filingCounty;
            var courts = filingCounty.Courts;
            if (courts.Count == 1)
            {
                var court = courts.First();
                @case.FilingCourt = court;
                @case.FilingCourtType = court.CourtType;
            }

            return @case;
        }

        protected override Case Handle(Request request)
        {
            return Convert(request.Source, request.SuitType);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<Case>
        {
            public Request([NotNull] IEnumerable<EnterprisePropertyAccount> source, [CanBeNull] string suitType)
            {
                Source = source;
                SuitType = suitType;
            }

            [NotNull]
            public IEnumerable<EnterprisePropertyAccount> Source { get; }
            [CanBeNull]
            public string SuitType { get; }
        }
    }
}