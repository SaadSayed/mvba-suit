using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;
using SuitSystem.Core.Service.eFileTexas.MessageHandlers;

namespace SuitSystem.Core.Web.Actions.Mediator
{
    [UsedImplicitly]
    public sealed class SortBankruptcyStatistics : RequestHandler<SortBankruptcyStatistics.Request, IOrderedEnumerable<StatisticDto>>
    {
        private static IOrderedEnumerable<StatisticDto> Sort(IEnumerable<StatisticDto> statisticResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
        {
            return statisticResults
                .OrderBy(statisticDto => GetSectionSortKey(statisticDto).ReportSectionId)
                .ThenBy(x => GetJurisdictionDisplayOrderNumber(x, jurisdictionCache))
                .ThenBy(x => GetJurisdictionSortNameKey(x, jurisdictionCache))
                .ThenBy(x => SuitStatisticsSorter.GetSubjurisdictionSortKey(x, subjurisdictionCache))
                .ThenBy(GetStatisticSortKey)
                .ThenBy(x => x.CreateDate)
                .ThenBy(x => x.EventDate?.Date ?? x.EventDate)
                .ThenBy(x => x.CauseNumber)
                .ThenBy(x => x.CaseControlNumber);
        }

        public static StatisticReportSection GetSectionSortKey(StatisticDto statisticDto)
        {
            if (statisticDto.CaseEventType == SuitCaseEventType.DocumentCreated)
            {
                return StatisticReportSection.Documents;
            }

            return StatisticReportSection.Status;
        }

        private static int GetJurisdictionDisplayOrderNumber(StatisticDto statisticDto, JurisdictionCache jurisdictionCache)
        {
            return jurisdictionCache.TryGet(statisticDto.JurisdictionCode)?.DisplayOrderNumber ?? 0;
        }

        private static string GetJurisdictionSortNameKey(StatisticDto statisticDto, JurisdictionCache jurisdictionCache)
        {
            return jurisdictionCache.TryGet(statisticDto.JurisdictionCode)?.ContractSortName;
        }

        private static int GetStatisticSortKey(StatisticDto statisticDto)
        {
            if (!(statisticDto.BankruptcyCaseEventStatusChangeDescription is null))
            {
                // ReSharper disable once PossibleNullReferenceException
                return BankruptcyStatisticStatusType.GetFor(statisticDto.BankruptcyCaseEventStatusChangeDescription).DisplayOrderNumber;
            }

            if (!(statisticDto.CaseEventType is null) && statisticDto.CaseEventType != SuitCaseEventType.DocumentCreated)
            {
                return statisticDto.CaseEventType.StatisticDisplayOrderNumber;
            }

            if (statisticDto.DocumentType is null)
            {
                return int.MaxValue;
            }

            var statisticSortKey = statisticDto.DocumentType.StatisticDisplayOrderNumber * 10;
            return statisticSortKey;
        }

        protected override IOrderedEnumerable<StatisticDto> Handle(Request request)
        {
            return Sort(request.StatisticResults, request.JurisdictionCache, request.SubjurisdictionCache);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IOrderedEnumerable<StatisticDto>>
        {
            public Request(IEnumerable<StatisticDto> statisticResults, JurisdictionCache jurisdictionCache, SubjurisdictionCache subjurisdictionCache)
            {
                StatisticResults = statisticResults;
                JurisdictionCache = jurisdictionCache;
                SubjurisdictionCache = subjurisdictionCache;
            }

            public IEnumerable<StatisticDto> StatisticResults { get; }
            public JurisdictionCache JurisdictionCache { get; }
            public SubjurisdictionCache SubjurisdictionCache { get; }
        }
    }
}