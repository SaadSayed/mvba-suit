using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetAllCasesWithCauseListControlNumberQuery : IDomainQuery<Case>
	{
		public GetAllCasesWithCauseListControlNumberQuery(string causeListControlNumber)
		{
			CauseListControlNumber = causeListControlNumber;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public string CauseListControlNumber { get; }

        public Expression<Func<Case, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.CauseListControlNumber == CauseListControlNumber;
        }
    }
}