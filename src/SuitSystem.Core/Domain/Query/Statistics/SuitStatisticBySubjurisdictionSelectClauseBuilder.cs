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
	public class SuitStatisticBySubjurisdictionSelectClauseBuilder : ISuitStatisticSelectClauseBuilder
	{
		public QueryOver<Statistic> BuildQuery(Expression<Func<Statistic, bool>> whereClause)
		{
			StatisticDto statisticDto = null;

			Case parent = null;
			QueryOver<Statistic> distinctAmountStatQuery = QueryOver
				.Of<Statistic>().JoinAlias(x => x.Case, () => parent)
				.SelectList(list => list
					.SelectGroup(s => s.JurisdictionCode).WithAlias(() => statisticDto.JurisdictionCode)
					.SelectGroup(s => s.SubjurisdictionCode).WithAlias(() => statisticDto.SubjurisdictionCode)
					.SelectGroup(s => s.StatisticType).WithAlias(() => statisticDto.StatisticType)
					.SelectGroup(s => s.CaseEventType).WithAlias(() => statisticDto.CaseEventType)
					.SelectGroup(s => s.DocumentType).WithAlias(() => statisticDto.DocumentType)
					.SelectGroup(s => s.LetterType).WithAlias(() => statisticDto.LetterType)
					.SelectGroup(s => s.CaseControlNumber).WithAlias(() => statisticDto.CaseControlNumber)
					.SelectGroup(s => s.CauseNumber).WithAlias(() => statisticDto.CauseNumber)
					.SelectGroup(s => s.EventDate).WithAlias(() => statisticDto.EventDate)
					.SelectGroup(s => s.CreateDate).WithAlias(() => statisticDto.CreateDate)
					.SelectGroup(s => s.Defendant.Id).WithAlias(() => statisticDto.DefendantId)
					.SelectGroup(s => s.AccountNumber).WithAlias(() => statisticDto.AccountNumber)
					.SelectGroup(s => s.BaseTax).WithAlias(() => statisticDto.BaseTax)
					.SelectGroup(s => s.SuitType).WithAlias(() => statisticDto.SuitType)
					.SelectGroup(s => s.TotalDue).WithAlias(() => statisticDto.TotalDue)
					.SelectGroup(s => parent.FilingCounty).WithAlias(() => statisticDto.SuitFilingCounty))
				.Where(whereClause)
				.OrderBy(x => x.JurisdictionCode).Asc
				.OrderBy(x => x.SubjurisdictionCode).Asc
				.ThenBy(x => x.StatisticType).Asc
				.ThenBy(x => x.CaseEventType).Asc
				.ThenBy(x => x.DocumentType).Asc
				.ThenBy(x => x.LetterType).Asc
				.ThenBy(x => x.CreateDate).Asc
				.ThenBy(x => x.EventDate).Asc
				.ThenBy(x => x.CaseControlNumber).Asc
				.ThenBy(x => x.CauseNumber).Asc
				.ThenBy(x => x.Defendant.Id).Asc
				.ThenBy(x => x.SuitType).Asc
				.TransformUsing(Transformers.AliasToBean<StatisticDto>());
			return distinctAmountStatQuery;
		}

		public bool Matches(StatisticSelectClauseType statisticSelectClauseType)
		{
			return statisticSelectClauseType == StatisticSelectClauseType.SuitsBySubjurisdiction;
		}

		public IEnumerable<StatisticDto> GroupOrderAndConvertTo(IEnumerable<Statistic> items)
		{
			return items
				.GroupBy(s => new
				  {
					  s.JurisdictionCode,
					  s.SubjurisdictionCode,
					  s.StatisticType,
					  s.CaseEventType,
					  s.DocumentType,
					  s.LetterType,
					  s.EventDate,
					  s.CreateDate,
					  s.CaseControlNumber,
					  s.CauseNumber,
					  s.Defendant?.Id,
					  s.AccountNumber,
					  s.BaseTax,
					  s.SuitType,
					  s.TotalDue,
					  SuitFilingCounty = s.Case.FilingCounty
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
				.ThenBy(x => x.First.LetterType)
				.ThenBy(x => x.First.CreateDate)
				.ThenBy(x => x.First.EventDate)
				.ThenBy(x => x.First.CaseControlNumber)
				.ThenBy(x => x.First.Defendant?.Id)
				.ThenBy(x => x.First.SuitType)
				.Select(x =>
				{
					var dto = x.First.MapTo<StatisticDto>();
					dto.DefendantId = x.First.Defendant?.Id?? 0;
					return dto;
				});
		}
	}
}