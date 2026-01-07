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
    public sealed class BuildBankruptcyStatisticDtos : RequestHandler<BuildBankruptcyStatisticDtos.Request, IEnumerable<StatisticDto>>
    {
        private readonly IMediator _mediator;

        [DebuggerStepThrough]
        public BuildBankruptcyStatisticDtos(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IEnumerable<StatisticDto> Build(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType, IEnumerable<Jurisdiction> selectedJurisdictions)
        {
            IEnumerable<StatisticDto> statisticDtos = new List<StatisticDto>();
            if (statisticRequest.StatisticReportSystemType != StatisticReportSystemType.Bankruptcy ||
                !(systemGranularityType == StatisticReportSystemGranularityType.BankruptcySummary || statisticRequest.IncludeDetails))
            {
                return statisticDtos;
            }

            if (systemGranularityType == StatisticReportSystemGranularityType.BankruptcyDocumentDetails && !statisticRequest.StatisticReportTypes.Contains(StatisticReportType.BankruptcyDocuments))
            {
                return statisticDtos;
            }

            if (systemGranularityType == StatisticReportSystemGranularityType.BankruptcyStatusDetails && !statisticRequest.StatisticReportTypes.Contains(StatisticReportType.BankruptcyStatus))
            {
                return statisticDtos;
            }

            foreach (var jurisdiction in selectedJurisdictions.OrderBy(x => x.DisplayOrderNumber))
            {
                statisticRequest.Jurisdiction = jurisdiction;

                var result = statisticRequest.StatisticReportGranularityType.GetBankruptcyStatistics(statisticRequest, systemGranularityType, _mediator);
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