using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetStatisticsForCase : IDomainQuery<Statistic>
	{
		public GetStatisticsForCase(int caseId)
		{
			CaseId = caseId;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public int CaseId { get; }

        public Expression<Func<Statistic, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Case.Id == CaseId;
        }
    }
}