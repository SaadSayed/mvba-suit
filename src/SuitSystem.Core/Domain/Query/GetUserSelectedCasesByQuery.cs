using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetUserSelectedCasesByQuery : IDomainQuery<UserSelectedCase>
	{
		private readonly User _user;

		public GetUserSelectedCasesByQuery(User user)
		{
			_user = user;
		}

        public Expression<Func<UserSelectedCase, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.User == _user;
        }
    }
}