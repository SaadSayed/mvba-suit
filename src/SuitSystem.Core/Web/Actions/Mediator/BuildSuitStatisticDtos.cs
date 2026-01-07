using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class BuildSuitStatisticDtos : RequestHandler<BuildSuitStatisticDtos.Request, IEnumerable<StatisticDto>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public BuildSuitStatisticDtos(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<StatisticDto> Build(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType, IEnumerable<Jurisdiction> selectedJurisdictions)
        {
            IEnumerable<StatisticDto> statisticDtos = new List<StatisticDto>();
            if (statisticRequest.StatisticReportSystemType != StatisticReportSystemType.Suit ||
                !(systemGranularityType == StatisticReportSystemGranularityType.SuitSummary || statisticRequest.IncludeDetails))
            {
                return statisticDtos;
            }

            foreach (var jurisdiction in selectedJurisdictions.OrderBy(x => x.DisplayOrderNumber))
            {
                statisticRequest.Jurisdiction = jurisdiction;

                var result = statisticRequest
                    .StatisticReportGranularityType.GetSuitStatistics(statisticRequest, systemGranularityType, _mediator)
                    .ToList(); // this .ToList() prevents an NHibernate exception re: > 2100 parameters, see bugz: 24986
                statisticDtos = statisticDtos.Concat(result);
            }

            return statisticDtos;
        }

        protected override IEnumerable<StatisticDto> Handle(Request request)
        {
            return Build(request.StatisticRequest, request.SystemGranularityType, request.SelectedJurisdictions);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<StatisticDto>>
        {
            public Request([NotNull] StatisticRequest statisticRequest, [NotNull] StatisticReportSystemGranularityType systemGranularityType, [NotNull] IEnumerable<Jurisdiction> selectedJurisdictions)
            {
                StatisticRequest = statisticRequest;
                SystemGranularityType = systemGranularityType;
                SelectedJurisdictions = selectedJurisdictions;
            }

            public StatisticRequest StatisticRequest { get; }
            public StatisticReportSystemGranularityType SystemGranularityType { get; }
            public IEnumerable<Jurisdiction> SelectedJurisdictions { get; }
        }
    }
}