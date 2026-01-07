using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetWorkingSetByUserQuery : IDomainQuery<WorkingSet>
	{
		public GetWorkingSetByUserQuery(User user)
		{
			User = user;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public User User { get; }

        public Expression<Func<WorkingSet, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Owner == User;
        }
    }
}