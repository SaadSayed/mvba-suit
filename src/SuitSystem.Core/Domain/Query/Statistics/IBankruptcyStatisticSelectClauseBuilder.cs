using System;
using System.Collections.Generic;
using System.Linq.Expressions;

using NHibernate.Criterion;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface IBankruptcyStatisticSelectClauseBuilder
	{
		QueryOver<BankruptcyStatistic> BuildQuery(Expression<Func<BankruptcyStatistic, bool>> whereClause);
		IEnumerable<StatisticDto> GroupOrderAndConvertTo(IEnumerable<BankruptcyStatistic> items);
		bool Matches(StatisticSelectClauseType statisticSelectClauseType);
	}
}