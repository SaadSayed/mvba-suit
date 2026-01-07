using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.ControllerService.Service;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Actions
{
    [UsedImplicitly]
    public sealed class FetchMassMailStatisticsAngular : RequestHandler<FetchMassMailStatisticsAngular.Request, MassMailStatisticResult>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public FetchMassMailStatisticsAngular(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        private IList<MassMailStatisticDetail> ConvertToJurisdictionDetail(IEnumerable<StatisticEvent> statisticDetails)
        {
            return statisticDetails.Select(GetMassMailStatisticDetail)
                .ToList();
        }

        private MassMailStatisticDetail GetMassMailStatisticDetail(StatisticEvent x)
        {
            return new MassMailStatisticDetail
            {
                JurisdictionName = _mediator.GetJurisdiction(x.JurisdictionCode).ContractSortName,
                LetterTypeName = WriteMassMailReportOptionsFile.GetTemplateName(x.WorkOrder.LetterTemplate),
                WorkOrderNumber = x.WorkOrder.Number,
                LetterDate = x.WorkOrder.LetterDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("MM/dd/yyyy") ?? "",
                TransactionDate = x.Event.TransactionDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("g"),
                RunType = MassMailRunType.GetFor(x.Event.RunType).Key, // to normalize
                CalcMonthYear = _mediator.Send(new GetTaxCalculationDate.Request(x.WorkOrder)).Result.DisplayString,
                PropertyCount = x.Event.PropertyCount,
                TotalBaseTax = x.Event.TotalBaseTax,
                TotalCalculatedTax = x.Event.TotalCalculatedTax
            };
        }

        private IList<MassMailStatisticDetail> ConvertToSubjurisdictionDetail(IEnumerable<StatisticEvent> statisticDetails, SubjurisdictionCache subjurisdictionCache)
        {
            return statisticDetails.Select(x => GetMassMailStatisticDetail(subjurisdictionCache, x))
                .ToList();
        }

        private MassMailStatisticDetail GetMassMailStatisticDetail(SubjurisdictionCache subjurisdictionCache, StatisticEvent x)
        {
            return new MassMailStatisticDetail
            {
                JurisdictionName = _mediator.GetJurisdiction(x.JurisdictionCode).ContractSortName,
                SubjurisdictionName = x.EventTotal is null ? "" : subjurisdictionCache.Get(Subjurisdiction.CreateKey(x.JurisdictionCode, x.SubjurisdictionCode)).ContractSortName,
                LetterTypeName = WriteMassMailReportOptionsFile.GetTemplateName(x.WorkOrder.LetterTemplate),
                WorkOrderNumber = x.WorkOrder.Number,
                LetterDate = x.WorkOrder.LetterDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("MM/dd/yyyy") ?? "",
                TransactionDate = x.Event.TransactionDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("g"),
                RunType = MassMailRunType.GetFor(x.Event.RunType).Key,
                CalcMonthYear = _mediator.Send(new GetTaxCalculationDate.Request(x.WorkOrder)).Result.DisplayString,
                PropertyCount = x.Event.EventTotals.Where(y => y.SubjurisdictionCode == x.SubjurisdictionCode).Sum(y => y.PropertyCount),
                TotalBaseTax = x.Event.EventTotals.Where(y => y.SubjurisdictionCode == x.SubjurisdictionCode).Sum(y => y.TotalBaseTax),
                TotalCalculatedTax = x.Event.EventTotals.Where(y => y.SubjurisdictionCode == x.SubjurisdictionCode).Sum(y => y.TotalCalculatedTax)
            };
        }

        private MassMailStatisticResult Fetch(MassMailingStatisticsRequestComponentModel massMailingStatisticsRequestModel)
        {
            var workOrders = _mediator.Send(new GetMatchingWorkOrdersForMassMailStatistics.Request(massMailingStatisticsRequestModel)).Result.ToList();
            return GetStatistics(workOrders, massMailingStatisticsRequestModel.ReportType, massMailingStatisticsRequestModel.IncludeHistory);
        }

        public static IEnumerable<StatisticEvent> GetJurisdictionDetailStatistics(IEnumerable<RavenWorkOrder> workOrders, bool includeHistory)
        {
            var jurisdictionEvents = (
                    from workOrder in workOrders
                    from @event in workOrder.Events
                    select new StatisticEvent
                    {
                        WorkOrder = workOrder,
                        Event = @event
                    })
                .OrderBy(x => x.WorkOrder.Id, StringComparer.Ordinal)
                .ToList();

            if (includeHistory)
            {
                return jurisdictionEvents;
            }

            var jurisdictionDetailStatistics = new List<StatisticEvent>();

            foreach (var distinctJurisdictionWorkOrderGroup in jurisdictionEvents.GroupBy(x => new
                     {
                         x.JurisdictionCode,
                         x.WorkOrder.Id
                     }))
            {
                var orderedEvents = distinctJurisdictionWorkOrderGroup
                    .Where(x => !x.Event.IsRunTypeTestRun())
                    .OrderBy(x => x.Event.TransactionDate)
                    .ToList();

                if (!orderedEvents.Any())
                {
                    continue;
                }

                if (orderedEvents.Last().Event.IsRunTypeAddOn())
                {
                    const int count = 2;
                    jurisdictionDetailStatistics.AddRange(orderedEvents.Skip(orderedEvents.Count - count).Take(count));
                    continue;
                }

                jurisdictionDetailStatistics.Add(orderedEvents.Last());
            }

            return jurisdictionDetailStatistics
                .OrderBy(x => x.WorkOrder.Id, StringComparer.Ordinal);
        }

        private void GetJurisdictionStatistics(IEnumerable<RavenWorkOrder> workOrders, bool includeHistory, MassMailStatisticResult massMailStatisticResult)
        {
            var jurisdictionDetailStatistics = GetJurisdictionDetailStatistics(workOrders, includeHistory).ToList();
            var jurisdictionSummaryStatistics = GetJurisdictionSummaryStatistics(jurisdictionDetailStatistics);
            if (jurisdictionSummaryStatistics.Count == 0)
            {
                massMailStatisticResult.Alert = Alert.Failure("No Jurisdiction Stats Found For Selected Criteria");
            }

            massMailStatisticResult.JurisdictionSummary = jurisdictionSummaryStatistics;
            massMailStatisticResult.JurisdictionDetails = ConvertToJurisdictionDetail(jurisdictionDetailStatistics);
        }

        public IList<MassMailStatisticSummary> GetJurisdictionSummaryStatistics(IEnumerable<StatisticEvent> jurisdictionDetailStatistics)
        {
            var jurisdictionSummaryStatistics = jurisdictionDetailStatistics
                .GroupBy(@event => new
                {
                    @event.JurisdictionCode,
                    LetterTypeName = WriteMassMailReportOptionsFile.GetTemplateName(@event.WorkOrder.LetterTemplate)
                })
                .Select(group => new MassMailStatisticSummary
                {
                    JurisdictionName = _mediator.GetJurisdiction(group.Key.JurisdictionCode).ContractSortName,
                    LetterTypeName = group.Key.LetterTypeName,
                    PropertyCount = group.Sum(x => x.Event.PropertyCount),
                    TotalBaseTax = group.Sum(x => x.Event.TotalBaseTax),
                    TotalCalculatedTax = group.Sum(x => x.Event.TotalCalculatedTax)
                })
                .OrderBy(group => group.JurisdictionName)
                .ThenBy(group => group.LetterTypeName)
                .ToList();

            return jurisdictionSummaryStatistics;
        }

        public MassMailStatisticResult GetStatistics(IList<RavenWorkOrder> workOrders, string reportType, bool includeHistory)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            var massMailStatisticResult = new MassMailStatisticResult();
            switch (reportType)
            {
                case "jurisdiction":
                    GetJurisdictionStatistics(workOrders, includeHistory, massMailStatisticResult);
                    break;
                case "subjurisdiction":
                    GetSubjurisdictionStatistics(workOrders, includeHistory, massMailStatisticResult, subjurisdictionCache);
                    break;
                default: // all
                    GetJurisdictionStatistics(workOrders, includeHistory, massMailStatisticResult);
                    GetSubjurisdictionStatistics(workOrders, includeHistory, massMailStatisticResult, subjurisdictionCache);
                    break;
            }

            return massMailStatisticResult;
        }

        public static IEnumerable<StatisticEvent> GetSubjurisdictionDetailStatistics(IEnumerable<RavenWorkOrder> workOrders, bool includeHistory)
        {
            var subjurisdictionEvents = (
                    from workOrder in workOrders
                    from @event in workOrder.Events
                    from eventTotal in @event.EventTotals
                    select new StatisticEvent
                    {
                        WorkOrder = workOrder,
                        Event = @event,
                        EventTotal = eventTotal
                    })
                .OrderBy(x => x.WorkOrder.Id, StringComparer.Ordinal)
                .ToList();

            if (includeHistory)
            {
                return subjurisdictionEvents;
            }

            var subjurisdictionDetailStatistics = new List<StatisticEvent>();

            foreach (var distinctSubjurisdictionWorkOrderGroup in subjurisdictionEvents.GroupBy(x => new
                     {
                         x.SubjurisdictionCode,
                         x.WorkOrder.Number
                     }))
            {
                var orderedEvents = distinctSubjurisdictionWorkOrderGroup
                    .Where(x => x.Event?.IsRunTypeTestRun() == false)
                    .OrderBy(x => x.Event.TransactionDate)
                    .ToList();

                if (!orderedEvents.Any())
                {
                    continue;
                }

                var @event = orderedEvents.Last().Event;
                if (@event.IsRunTypeAddOn())
                {
                    const int count = 2;
                    subjurisdictionDetailStatistics.AddRange(orderedEvents.Skip(orderedEvents.Count - count).Take(count));
                    continue;
                }

                subjurisdictionDetailStatistics.Add(orderedEvents.Last());
            }

            return subjurisdictionDetailStatistics
                .OrderBy(x => x.WorkOrder.Id, StringComparer.Ordinal);
        }

        private void GetSubjurisdictionStatistics(IEnumerable<RavenWorkOrder> workOrders, bool includeHistory, MassMailStatisticResult massMailStatisticResult, SubjurisdictionCache subjurisdictionCache)
        {
            var subjurisdictionDetailStatistics = GetSubjurisdictionDetailStatistics(workOrders, includeHistory).ToList();
            var subjurisdictionSummaryStatistics = GetSubjurisdictionSummaryStatistics(subjurisdictionDetailStatistics);

            if (subjurisdictionSummaryStatistics.Count == 0)
            {
                massMailStatisticResult.Alert = Alert.Failure("No Subjurisdiction Stats Found For Selected Criteria");
            }

            massMailStatisticResult.SubjurisdictionSummary = subjurisdictionSummaryStatistics;
            massMailStatisticResult.SubjurisdictionDetails = ConvertToSubjurisdictionDetail(subjurisdictionDetailStatistics, subjurisdictionCache);
        }

        public IList<MassMailStatisticSummary> GetSubjurisdictionSummaryStatistics(IEnumerable<StatisticEvent> subjurisdictionDetailStatistics)
        {
            var subjurisdictionSummaryStats = new List<MassMailStatisticSummary>();
            var enumerable = subjurisdictionDetailStatistics.GroupBy(x => new
            {
                x.JurisdictionCode,
                x.SubjurisdictionCode,
                LetterTypeName = WriteMassMailReportOptionsFile.GetTemplateName(x.WorkOrder.LetterTemplate)
            });
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            subjurisdictionSummaryStats.AddRange(enumerable
                .Select(group => new MassMailStatisticSummary
                {
                    JurisdictionName = _mediator.GetJurisdiction(group.Key.JurisdictionCode).ContractSortName,
                    SubjurisdictionName = subjurisdictionCache.Get(Subjurisdiction.CreateKey(group.Key.JurisdictionCode, group.Key.SubjurisdictionCode)).ContractSortName,
                    LetterTypeName = group.Key.LetterTypeName,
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
            if (!request.IsValidRequest(out var alert))
            {
                return new MassMailStatisticResult
                {
                    Alert = alert
                };
            }

            if (!request.MassMailingStatisticsRequestModel.IsValidRequestComponent(out var componentAlert))
            {
                return new MassMailStatisticResult
                {
                    Alert = componentAlert
                };
            }
            return Fetch(request.MassMailingStatisticsRequestModel);
        }

        [System.Diagnostics.DebuggerStepThrough]
        public sealed class Request : IRequest<MassMailStatisticResult>
        {
            public Request(MassMailingStatisticsRequestComponentModel massMailingStatisticsRequestModel)
            {
                MassMailingStatisticsRequestModel = massMailingStatisticsRequestModel;
            }

            [TsNotNull, NotNull]
            public MassMailingStatisticsRequestComponentModel MassMailingStatisticsRequestModel { get; }
        }
    }
}