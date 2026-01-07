using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

using JetBrains.Annotations;

using MvbaMapper;

using NHibernate.Criterion;
using NHibernate.Transform;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	[UsedImplicitly]
	public class BankruptcyStatisticBySubjurisdictionPerDistinctPropertySelectClauseBuilder : IBankruptcyStatisticSelectClauseBuilder
	{
		public QueryOver<BankruptcyStatistic> BuildQuery(Expression<Func<BankruptcyStatistic, bool>> whereClause)
		{
			StatisticDto statisticDto = null;

			QueryOver<BankruptcyStatistic> distinctAmountStatQuery = QueryOver
				.Of<BankruptcyStatistic>()
				.SelectList(list => list
					                    .SelectGroup(s => s.JurisdictionCode).WithAlias(() => statisticDto.JurisdictionCode)
					                    .SelectGroup(s => s.SubjurisdictionCode).WithAlias(() => statisticDto.SubjurisdictionCode)
					                    .SelectGroup(s => s.StatisticType).WithAlias(() => statisticDto.StatisticType)
					                    .SelectGroup(s => s.CaseEventType).WithAlias(() => statisticDto.CaseEventType)
					                    .SelectGroup(s => s.DocumentType).WithAlias(() => statisticDto.DocumentType)
					                    .SelectGroup(s => s.CaseNumber).WithAlias(() => statisticDto.CaseControlNumber)
					                    .SelectGroup(s => s.EventDate).WithAlias(() => statisticDto.EventDate)
					                    .SelectGroup(s => s.CreateDate).WithAlias(() => statisticDto.CreateDate)
					                    .SelectGroup(s => s.AccountNumber).WithAlias(() => statisticDto.AccountNumber)
					                    .SelectGroup(s => s.BaseTax).WithAlias(() => statisticDto.BaseTax)
					                    .SelectGroup(s => s.TotalDue).WithAlias(() => statisticDto.TotalDue))
				.Where(whereClause)
				.OrderBy(x => x.JurisdictionCode).Asc
				.ThenBy(x => x.SubjurisdictionCode).Asc
				.ThenBy(x => x.StatisticType).Asc
				.ThenBy(x => x.CaseEventType).Asc
				.ThenBy(x => x.DocumentType).Asc
				.ThenBy(x => x.CaseNumber).Asc
				.ThenBy(x => x.CreateDate).Asc
				.ThenBy(x => x.EventDate).Asc
				.TransformUsing(Transformers.AliasToBean<StatisticDto>());
			return distinctAmountStatQuery;
		}

		public IEnumerable<StatisticDto> GroupOrderAndConvertTo(IEnumerable<BankruptcyStatistic> items)
		{
			return items
				.GroupBy(s => new
				  {
					  s.JurisdictionCode,
					  s.SubjurisdictionCode,
					  s.StatisticType,
					  s.CaseEventType,
					  s.DocumentType,
					  s.CaseNumber,
					  s.EventDate,
					  s.CreateDate,
					  s.AccountNumber,
					  s.BaseTax,
					  s.TotalDue
				  })
				.Select(x => new
				 {
					 First = x.First(),
					 Items = x
				 })
                .OrderBy(x => x.First.JurisdictionCode)
				.ThenBy(x => x.First.SubjurisdictionCode)
				.ThenBy(x => x.First.StatisticType)
				.ThenBy(x => x.First.CaseEventType)
				.ThenBy(x => x.First.DocumentType)
				.ThenBy(x => x.First.CaseNumber)
				.ThenBy(x => x.First.EventDate)
				.ThenBy(x => x.First.CreateDate)
				.Select(x => x.First.MapTo<StatisticDto>());
		}

		public bool Matches(StatisticSelectClauseType statisticSelectClauseType)
		{
			return statisticSelectClauseType == StatisticSelectClauseType.SuitsBySubjurisdiction;
		}
	}
}