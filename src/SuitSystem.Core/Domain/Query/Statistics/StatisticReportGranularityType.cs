using System;
using System.Collections.Generic;

using MediatR;

using MvbaCore;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public class StatisticReportGranularityType : NamedConstant<StatisticReportGranularityType>
	{
		[DefaultKey]
		public static readonly StatisticReportGranularityType JurisdictionStatistics = new StatisticReportGranularityType("jurisdiction", "Jurisdiction", (request, systemGranularityType, mediator) => mediator.Send(new GetSuitStatisticsByJurisdiction.Request(request, systemGranularityType)).Result, (request, isResale, mediator) => mediator.Send(new GetSaleStatisticsByJurisdiction.Request(request, isResale)).Result, (request, systemGranularityType, mediator) => mediator.Send(new GetBankruptcyStatisticsByJurisdiction.Request(request, systemGranularityType)).Result);
		public static readonly StatisticReportGranularityType SubjurisdictionStatistics = new StatisticReportGranularityType("subjurisdiction", "Subjurisdiction", (request, systemGranularityType, mediator) => mediator.Send(new GetSuitStatisticsBySubjurisdiction.Request(request, systemGranularityType)).Result, (request, isResale, mediator) => mediator.Send(new GetSaleStatisticsBySubjurisdiction.Request(request, isResale)).Result, (request, systemGranularityType, mediator) => mediator.Send(new GetBankruptcyStatisticsBySubjurisdiction.Request(request, systemGranularityType)).Result);

		private StatisticReportGranularityType(string key, string description, Func<StatisticRequest, StatisticReportSystemGranularityType, IMediator, IEnumerable<StatisticDto>> getSuitStats, Func<StatisticRequest, bool, IMediator, IEnumerable<SaleStatisticDto>> getSaleStats, Func<StatisticRequest, StatisticReportSystemGranularityType, IMediator, IEnumerable<StatisticDto>> getBankruptcyStats)
		{
			Description = description;
			GetSuitStatistics = getSuitStats;
			GetSaleStatistics = getSaleStats;
			GetBankruptcyStatistics = getBankruptcyStats;
			Add(key, this);
		}

		public string Description { get; }

		public Func<StatisticRequest, StatisticReportSystemGranularityType, IMediator, IEnumerable<StatisticDto>> GetBankruptcyStatistics { get; }
		public Func<StatisticRequest, bool, IMediator, IEnumerable<SaleStatisticDto>> GetSaleStatistics { get; }
		public Func<StatisticRequest, StatisticReportSystemGranularityType, IMediator, IEnumerable<StatisticDto>> GetSuitStatistics { get; }
	}
}