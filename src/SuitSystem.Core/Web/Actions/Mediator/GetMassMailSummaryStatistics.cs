using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.ControllerService.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetMassMailSummaryStatistics : RequestHandler<GetMassMailSummaryStatistics.Request, MassMailStatisticResult>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetMassMailSummaryStatistics(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private MassMailStatisticResult Get(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType, IEnumerable<Jurisdiction> selectedJurisdictions)
        {
            if (statisticRequest.StatisticReportSystemType != StatisticReportSystemType.MassMail ||
                !(systemGranularityType == StatisticReportSystemGranularityType.MassMailSummary || statisticRequest.IncludeDetails))
            {
                return new MassMailStatisticResult();
            }

            var workOrders = _mediator.Send(new GetMatchingWorkOrders.Request(statisticRequest, selectedJurisdictions)).Result;

            foreach (var workOrder in workOrders)
            {
                if (workOrder.Events is null)
                {
                    continue;
                }
                foreach (var @event in workOrder.Events)
                {
                    if (@event.RunType is null)
                    {
                        @event.RunType = MassMailRunType.Run.Key; // fix it temporarily
                    }
                }
            }

            var massMailStatisticResult = new MassMailStatisticResult();
            var jurisdictionCache = _mediator.GetJurisdictionCache();
            if (statisticRequest.StatisticReportGranularityType == StatisticReportGranularityType.SubjurisdictionStatistics)
            {
                var subjurisdictionDetailStatistics = GetMassMailDetailStatistics.GetSubjurisdictionDetailStatistics(workOrders, statisticRequest.IncludeHistory);
                massMailStatisticResult.SubjurisdictionSummary = GetSubjurisdictionSummaryStatistics(subjurisdictionDetailStatistics, jurisdictionCache);
                if (massMailStatisticResult.SubjurisdictionSummary.Count == 0)
                {
                    massMailStatisticResult.Alert = Alert.Failure("No Subjurisdiction Stats Found For Selected Criteria");
                }

                return massMailStatisticResult;
            }

            var jurisdictionDetailStatistics = GetMassMailDetailStatistics.GetJurisdictionDetailStatistics(workOrders, statisticRequest.IncludeHistory);
            massMailStatisticResult.JurisdictionSummary = GetJurisdictionSummaryStatistics(jurisdictionDetailStatistics, jurisdictionCache);
            if (massMailStatisticResult.JurisdictionSummary.Count == 0)
            {
                massMailStatisticResult.Alert = Alert.Failure("No Jurisdiction Stats Found For Selected Criteria");
            }

            return massMailStatisticResult;
        }

        private static IList<MassMailStatisticSummary> GetJurisdictionSummaryStatistics(IEnumerable<StatisticEvent> jurisdictionDetailStatistics, JurisdictionCache jurisdictionCache)
        {
            var jurisdictionSummaryStatistics = jurisdictionDetailStatistics
                .GroupBy(@event => new
                {
                    @event.JurisdictionCode,
                    LetterTypeName = WriteMassMailReportOptionsFile.GetTemplateName(@event.WorkOrder.LetterTemplate)
                })
                .Select(group => new MassMailStatisticSummary
                {
                    JurisdictionName = jurisdictionCache.Get(group.Key.JurisdictionCode).ContractSortName,
                    LetterTypeName = group.Key.LetterTypeName,
                    LetterCount = group.Sum(x => x.Event.LetterCount),
                    PropertyCount = group.Sum(x => x.Event.PropertyCount),
                    TotalBaseTax = group.Sum(x => x.Event.TotalBaseTax),
                    TotalCalculatedTax = group.Sum(x => x.Event.TotalCalculatedTax)
                })
                .OrderBy(group => group.JurisdictionName)
                .ThenBy(group => group.LetterTypeName)
                .ToList();

            return jurisdictionSummaryStatistics;
        }

        private IList<MassMailStatisticSummary> GetSubjurisdictionSummaryStatistics(IEnumerable<StatisticEvent> subjurisdictionDetailStatistics, JurisdictionCache jurisdictionCache)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();

            var subjurisdictionSummaryStats = new List<MassMailStatisticSummary>();
            var enumerable = subjurisdictionDetailStatistics.GroupBy(x => new
            {
                x.JurisdictionCode,
                x.SubjurisdictionCode,
                LetterTypeName = WriteMassMailReportOptionsFile.GetTemplateName(x.WorkOrder.LetterTemplate)
            });
            subjurisdictionSummaryStats.AddRange(enumerable
                .Select(group => new MassMailStatisticSummary
                {
                    JurisdictionName = jurisdictionCache.Get(group.Key.JurisdictionCode).ContractSortName,
                    SubjurisdictionName = subjurisdictionCache.Get(Subjurisdiction.CreateKey(group.Key.JurisdictionCode, group.Key.SubjurisdictionCode)).ContractSortName,
                    LetterTypeName = group.Key.LetterTypeName,
                    LetterCount = group.Sum(x => x.EventTotal.LetterCount == 0 ? x.EventTotal.PropertyCount : x.EventTotal.LetterCount),
                    PropertyCount = group.Sum(x => x.EventTotal.PropertyCount),
                    TotalBaseTax = group.Sum(x => x.EventTotal.TotalBaseTax),
                    TotalCalculatedTax = group.Sum(x => x.EventTotal.TotalCalculatedTax)
                })
                .OrderBy(group => group.JurisdictionName)
                .ThenBy(group => group.SubjurisdictionName)
                .ThenBy(group => group.LetterTypeName)
                .ToList());
            return subjurisdictionSummaryStats;
        }

        protected override MassMailStatisticResult Handle(Request request)
        {
            return Get(request.StatisticRequest, request.SystemGranularityType, request.SelectedJurisdictions);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MassMailStatisticResult>
        {
            public Request(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType, IEnumerable<Jurisdiction> selectedJurisdictions)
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