using System;
using System.Collections.Generic;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Service.ControllerService.Service;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class GetMassMailDetailStatistics : RequestHandler<GetMassMailDetailStatistics.Request, MassMailStatisticResult>
    {
        private readonly IMediator _mediator;

        [System.Diagnostics.DebuggerStepThrough]
        public GetMassMailDetailStatistics(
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

            var jurisdictionCache = _mediator.GetJurisdictionCache();
            var workOrders = _mediator.Send(new GetMatchingWorkOrders.Request(statisticRequest, selectedJurisdictions)).Result;

            var massMailStatisticResult = new MassMailStatisticResult();
            if (statisticRequest.StatisticReportGranularityType == StatisticReportGranularityType.SubjurisdictionStatistics)
            {
                massMailStatisticResult.SubjurisdictionDetails = ConvertToSubjurisdictionDetail(GetSubjurisdictionDetailStatistics(workOrders, statisticRequest.IncludeHistory), jurisdictionCache);
                return massMailStatisticResult;
            }

            massMailStatisticResult.JurisdictionDetails = ConvertToJurisdictionDetail(GetJurisdictionDetailStatistics(workOrders, statisticRequest.IncludeHistory), jurisdictionCache);
            return massMailStatisticResult;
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

                var last = orderedEvents.Last();
                if (!last.Event.IsRunTypeAddOn())
                {
                    jurisdictionDetailStatistics.Add(last);
                }
                else
                {
                    var reversed = orderedEvents.OrderByDescending(x => x.Event.TransactionDate).ToList();
                    var addOns = reversed.TakeWhile(x => x.Event.IsRunTypeAddOn()).ToList();
                    var mostRecentNonAddOn = reversed.SkipWhile(x => x.Event.IsRunTypeAddOn()).FirstOrDefault();
                    if (!(mostRecentNonAddOn is null))
                    {
                        jurisdictionDetailStatistics.Add(mostRecentNonAddOn);
                    }

                    addOns.Reverse();
                    jurisdictionDetailStatistics.AddRange(addOns);
                }
            }

            return jurisdictionDetailStatistics
                .OrderBy(x => x.WorkOrder.Id, StringComparer.Ordinal);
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

                var last = orderedEvents.Last();
                if (!last.Event.IsRunTypeAddOn())
                {
                    subjurisdictionDetailStatistics.Add(last);
                }
                else
                {
                    var reversed = orderedEvents.OrderByDescending(x => x.Event.TransactionDate).ToList();
                    var addOns = reversed.TakeWhile(x => x.Event.IsRunTypeAddOn()).ToList();
                    var mostRecentNonAddOn = reversed.SkipWhile(x => x.Event.IsRunTypeAddOn()).FirstOrDefault();
                    if (!(mostRecentNonAddOn is null))
                    {
                        subjurisdictionDetailStatistics.Add(mostRecentNonAddOn);
                    }

                    addOns.Reverse();
                    subjurisdictionDetailStatistics.AddRange(addOns);
                }
            }

            return subjurisdictionDetailStatistics
                .OrderBy(x => x.WorkOrder.Id, StringComparer.Ordinal);
        }

        private IList<MassMailStatisticDetail> ConvertToJurisdictionDetail(IEnumerable<StatisticEvent> statisticDetails, JurisdictionCache jurisdictionCache)
        {
            return statisticDetails.Select(x => GetMassMailStatisticDetail(jurisdictionCache, x))
                .ToList();
        }

        private MassMailStatisticDetail GetMassMailStatisticDetail(JurisdictionCache jurisdictionCache, StatisticEvent x)
        {
            return new MassMailStatisticDetail
            {
                JurisdictionName = jurisdictionCache.Get(x.JurisdictionCode).ContractSortName,
                LetterTypeName = WriteMassMailReportOptionsFile.GetTemplateName(x.WorkOrder.LetterTemplate),
                WorkOrderNumber = x.WorkOrder.Number,
                LetterDate = x.WorkOrder.LetterDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("MM/dd/yyyy") ?? "",
                TransactionDate = x.Event.TransactionDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("g"),
                RunType = MassMailRunType.GetFor(x.Event.RunType).Key,
                CalcMonthYear = _mediator.Send(new GetTaxCalculationDate.Request(x.WorkOrder)).Result.DisplayString,
                LetterCount = x.Event.LetterCount,
                PropertyCount = x.Event.PropertyCount,
                TotalBaseTax = x.Event.TotalBaseTax,
                TotalCalculatedTax = x.Event.TotalCalculatedTax
            };
        }

        private IList<MassMailStatisticDetail> ConvertToSubjurisdictionDetail(IEnumerable<StatisticEvent> statisticDetails, JurisdictionCache jurisdictionCache)
        {
            var subjurisdictionCache = _mediator.GetSubjurisdictionCache();
            return statisticDetails.Select(x => GetMassMailStatisticDetail(jurisdictionCache, x, subjurisdictionCache))
                .ToList();
        }

        private MassMailStatisticDetail GetMassMailStatisticDetail(JurisdictionCache jurisdictionCache, StatisticEvent x, SubjurisdictionCache subjurisdictionCache)
        {
            return new MassMailStatisticDetail
            {
                JurisdictionName = jurisdictionCache.Get(x.JurisdictionCode).ContractSortName,
                SubjurisdictionName = x.EventTotal is null ? "" : subjurisdictionCache.Get(Subjurisdiction.CreateKey(x.JurisdictionCode, x.SubjurisdictionCode)).ContractSortName,
                LetterTypeName = WriteMassMailReportOptionsFile.GetTemplateName(x.WorkOrder.LetterTemplate),
                WorkOrderNumber = x.WorkOrder.Number,
                LetterDate = x.WorkOrder.LetterDate?.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("MM/dd/yyyy") ?? "",
                TransactionDate = x.Event.TransactionDate.ConvertToLocalDateTimeIfTimeZoneIsUnspecifiedOrUTC().ToString("g"),
                RunType = MassMailRunType.GetFor(x.Event.RunType).Key,
                CalcMonthYear = _mediator.Send(new GetTaxCalculationDate.Request(x.WorkOrder)).Result.DisplayString,
                LetterCount = x.Event.EventTotals.Where(y => y.SubjurisdictionCode == x.SubjurisdictionCode).Sum(y => y.LetterCount),
                PropertyCount = x.Event.EventTotals.Where(y => y.SubjurisdictionCode == x.SubjurisdictionCode).Sum(y => y.PropertyCount),
                TotalBaseTax = x.Event.EventTotals.Where(y => y.SubjurisdictionCode == x.SubjurisdictionCode).Sum(y => y.TotalBaseTax),
                TotalCalculatedTax = x.Event.EventTotals.Where(y => y.SubjurisdictionCode == x.SubjurisdictionCode).Sum(y => y.TotalCalculatedTax)
            };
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