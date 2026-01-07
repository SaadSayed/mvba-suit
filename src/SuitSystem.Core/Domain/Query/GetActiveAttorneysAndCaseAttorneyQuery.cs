using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetActiveAttorneysAndCaseAttorneyQuery : IDomainQuery<Attorney>
	{
		public GetActiveAttorneysAndCaseAttorneyQuery([CanBeNull] Attorney caseAttorney)
		{
			CaseAttorney = caseAttorney ?? new Attorney();
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public Attorney CaseAttorney { get; }

        public Expression<Func<Attorney, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Active && x.BarNumber != null || // *** do not replace != with is check here
                        x.Id == CaseAttorney.Id;
        }
    }
}