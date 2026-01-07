using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using JetBrains.Annotations;

using log4net;

using MediatR;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Service;

namespace SuitSystem.Core.Domain.Query.Statistics
{
    [UsedImplicitly]
    public sealed class GetBankruptcyStatisticsByJurisdiction : RequestHandler<GetBankruptcyStatisticsByJurisdiction.Request, IEnumerable<StatisticDto>>
    {
        private static readonly ILog aeridyAndDeveloperLogger = LogManager.GetLogger(ChatAeridyAndDevAppender.ConfigLabel);
        private readonly IMediator _mediator;
        private readonly IRepository _repository;

        [DebuggerStepThrough]
        public GetBankruptcyStatisticsByJurisdiction(
            IMediator mediator,
            IRepository repository)
        {
            _mediator = mediator;
            _repository = repository;
        }

        private IEnumerable<StatisticDto> Get(StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType)
        {
            IEnumerable<StatisticDto> results = new List<StatisticDto>();
            if (systemGranularityType == StatisticReportSystemGranularityType.BankruptcyStatusDetails ||
                systemGranularityType == StatisticReportSystemGranularityType.BankruptcySummary)
            {
                var list = GetBankruptcyStatusStatisticsByJurisdiction(statisticRequest)
                    .OrderBy(x => x.JurisdictionCode)
                    .ThenBy(x => x.SubjurisdictionCode)
                    .ThenBy(x => x.BankruptcyCaseEventStatusChangeDescription)
                    .ThenBy(x => x.CreateDate)
                    .ThenBy(x => x.CaseControlNumber)
                    .ThenBy(x => x.AccountNumber);
                // ReSharper disable once ConvertIfStatementToConditionalTernaryExpression
                if (systemGranularityType == StatisticReportSystemGranularityType.BankruptcySummary)
                {
                    results = StatisticAggregationType.BankruptcySumStatistics.StatisticAggregator.Aggregate(list, systemGranularityType == StatisticReportSystemGranularityType.BankruptcySummary);
                }
                else
                {
                    results = list;
                }
            }

            if (systemGranularityType == StatisticReportSystemGranularityType.BankruptcyDocumentDetails ||
                systemGranularityType == StatisticReportSystemGranularityType.BankruptcySummary)
            {
                var list = _mediator.Send(new RunBankruptcyStatisticsQuery.Request(statisticRequest,
                    systemGranularityType,
                    StatisticSelectClauseType.SuitsByJurisdiction,
                    StatisticPreAggregationFilterType.RollUpDefendantsAndPropertiesPerCase,
                    systemGranularityType == StatisticReportSystemGranularityType.BankruptcyDocumentDetails ? StatisticAggregationType.None : StatisticAggregationType.BankruptcySumStatistics,
                    StatisticPostAggregationFilterType.GetFor(statisticRequest.IncludeHistory))).Result;
                results = results.Concat(list);
            }

            return results;
        }

        private IEnumerable<StatisticDto> GetBankruptcyStatusStatisticsByJurisdiction(StatisticRequest statisticRequest)
        {
            var queryParameters = new List<KeyValuePair<string, object>>
            {
                new KeyValuePair<string, object>("jurisdictionId", statisticRequest.Jurisdiction.Id)
            };
            var query = "select * from vw_BankruptcyStatusByJurisdictionStatistics"
                        + " where Jurisdiction_id = :jurisdictionId";
            if (!(statisticRequest.CreateDateFrom is null))
            {
                query += " and CreateDate >= :createDateFrom";
                queryParameters.Add(new KeyValuePair<string, object>("createDateFrom", statisticRequest.CreateDateFrom.Value));
            }

            if (!(statisticRequest.CreateDateTo is null))
            {
                query += " and CreateDate <= :createDateTo";
                queryParameters.Add(new KeyValuePair<string, object>("createDateTo", statisticRequest.CreateDateTo.Value));
            }

            if (!(statisticRequest.EventDateFrom is null))
            {
                query += " and EventDate >= :eventDateFrom";
                queryParameters.Add(new KeyValuePair<string, object>("eventDateFrom", statisticRequest.EventDateFrom.Value));
            }

            if (!(statisticRequest.EventDateTo is null))
            {
                query += " and EventDate <= :eventDateTo";
                queryParameters.Add(new KeyValuePair<string, object>("eventDateTo", statisticRequest.EventDateTo.Value));
            }

            if (!(statisticRequest.BankruptcyStatusDescriptions is null) && statisticRequest.StatisticReportTypeGranularity != StatisticReportTypeGranularity.AllReportTypes && statisticRequest.BankruptcyStatusDescriptions.Any())
            {
                var index = 1;
                query += " and (";
                foreach (var statusDescription in statisticRequest.BankruptcyStatusDescriptions)
                {
                    if (index > 1)
                    {
                        query += " OR ";
                    }

                    query += " [details] = :details" + index;
                    queryParameters.Add(new KeyValuePair<string, object>("details" + index, statusDescription));
                    index++;
                }

                query += ")";
            }

            var statistics = _repository
                .GetAll<BankruptcyStatusByJurisdictionStatistic>(query, queryParameters.ToArray());

            var results = new List<StatisticDto>();
            // ReSharper disable once LoopCanBeConvertedToQuery
            foreach (var statistic in statistics)
            {
                if (statistic.Details is null || statistic.Details.IndexOf("Date Filed", StringComparison.CurrentCulture) == 0)
                {
                    continue; // don't report on those in statistics
                }

                // see BankruptcyStatusEvent class
                var namedConstantDescription = statistic.Details;
                var statisticDetailsIndex = statistic.Details.IndexOf(" Date changed", StringComparison.CurrentCulture);
                if (statisticDetailsIndex != -1)
                {
                    namedConstantDescription = statistic.Details.Substring(0, statisticDetailsIndex);
                }

                if (BankruptcyStatusType.GetFor(namedConstantDescription) is null)
                {
                    aeridyAndDeveloperLogger.Warn($"Expected a {nameof(BankruptcyStatusType)} in statistic detail but found '" + statistic.Details + "' for Jurisdiction: " + statisticRequest.Jurisdiction.ContractSortName);
                }

                var statisticDto = new StatisticDto
                {
                    AccountNumber = statistic.AccountNumber,
                    CaseControlNumber = statistic.CaseNumber,
                    JurisdictionCode = statisticRequest.Jurisdiction.JurisdictionCode,
                    NumberOfAccounts = 1,
                    BaseTax = statistic.BaseTax,
                    SubjurisdictionCode = null,
                    TotalDue = statistic.TotalDue,
                    // ReSharper disable once PossibleInvalidOperationException
                    CreateDate = statistic.CreateDate.Value,
                    EventDate = statistic.EventDate,
                    StatisticType = StatisticType.CaseStatusChanged,
                    BankruptcyCaseEventStatusChangeDescription = namedConstantDescription,
                    // ReSharper disable once PossibleNullReferenceException
                    BankruptcyCurrentStatusDescription = BankruptcyStatusType.GetFor(statistic.Status).Description
                };

                results.Add(statisticDto);
            }

            return results;
        }

        protected override IEnumerable<StatisticDto> Handle(Request request)
        {
            return Get(request.StatisticRequest, request.SystemGranularityType);
        }

        [DebuggerStepThrough]
        public sealed class Request : IRequest<IEnumerable<StatisticDto>>
        {
            public Request([NotNull] StatisticRequest statisticRequest, StatisticReportSystemGranularityType systemGranularityType)
            {
                StatisticRequest = statisticRequest;
                SystemGranularityType = systemGranularityType;
            }

            [NotNull]
            public StatisticRequest StatisticRequest { get; }
            public StatisticReportSystemGranularityType SystemGranularityType { get; }
        }
    }
}