using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetUserByAlias : IDomainQuery<User>
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public string Alias { get; }

		public GetUserByAlias(string alias)
		{
			Alias = alias;
		}

        public Expression<Func<User, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Alias == Alias;
        }
    }
}