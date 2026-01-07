using System;
using System.Collections.Generic;
using System.Linq.Expressions;

using NHibernate.Criterion;

namespace SuitSystem.Core.Domain.Query.Statistics
{
	public interface ISuitStatisticSelectClauseBuilder
	{
		QueryOver<Statistic> BuildQuery(Expression<Func<Statistic, bool>> whereClause);
		IEnumerable<StatisticDto> GroupOrderAndConvertTo(IEnumerable<Statistic> items);
		bool Matches(StatisticSelectClauseType statisticSelectClauseType);
	}
}