using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetSuitStatisticDtos : RequestHandler<GetSuitStatisticDtos.Request, IEnumerable<StatisticDto>>
    {
        private readonly IMediator _mediator;
        private readonly ISuitStatisticsSorter _suitStatisticsSorter;

        [DebuggerStepThrough]
        public GetSuitStatisticDtos(
            ISuitStatisticsSorter suitStatisticsSorter,
            IMediator mediator)
        {
            _mediator = mediator;
            _suitStatisticsSorter = suitStatisticsSorter;
        }

        private IEnumerable<StatisticDto> Get(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType, IEnumerable<Jurisdiction> selectedJurisdictions, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
        {
            var results = _mediator.Send(new BuildSuitStatisticDtos.Request(statisticRequest, systemGranularityType, selectedJurisdictions)).Result.ToList();
            foreach (var statisticDto in _suitStatisticsSorter.Sort(results, jurisdictionCache, subjurisdictionCache))
            {
                statisticDto.Section = _suitStatisticsSorter.GetSectionSortKey(statisticDto);
            }

            return results;
        }

        protected override IEnumerable<StatisticDto> Handle(Request request)
        {
            return Get(request.StatisticRequest, request.SystemGranularityType, request.SelectedJurisdictions, request.JurisdictionCache, request.SubjurisdictionCache);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<StatisticDto>>
        {
            public Request([NotNull] StatisticRequest statisticRequest, [NotNull] StatisticReportSystemGranularityType systemGranularityType, [NotNull] IEnumerable<Jurisdiction> selectedJurisdictions, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
            {
                StatisticRequest = statisticRequest;
                SystemGranularityType = systemGranularityType;
                SelectedJurisdictions = selectedJurisdictions;
                JurisdictionCache = jurisdictionCache;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public StatisticRequest StatisticRequest { get; }
            public StatisticReportSystemGranularityType SystemGranularityType { get; }
            public IEnumerable<Jurisdiction> SelectedJurisdictions { get; }
            public JurisdictionCache JurisdictionCache { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
        }
    }
}