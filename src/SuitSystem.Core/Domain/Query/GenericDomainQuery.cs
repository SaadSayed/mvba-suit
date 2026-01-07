using System;
using System.Linq.Expressions;

using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GenericDomainQuery<T> : IDomainQuery<T>
		where T : DomainEntity<T>
	{
        private readonly Expression<Func<T, bool>> _expression;

        public GenericDomainQuery(Expression<Func<T, bool>> whereClause)
		{
			_expression = whereClause;
		}

        public Expression<Func<T, bool>> GetExpression(QueryProcessorType queryProcessorType) => _expression;
    }
}