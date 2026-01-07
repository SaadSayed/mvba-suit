using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetWorkingSetByReferenceId : IDomainQuery<WorkingSet>
	{
		public GetWorkingSetByReferenceId(int referenceId)
		{
			ReferenceId = referenceId;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public int ReferenceId { get; }

        public Expression<Func<WorkingSet, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.ReferenceId == ReferenceId;
        }
    }
}