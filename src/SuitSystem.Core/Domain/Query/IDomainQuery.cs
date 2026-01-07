using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public interface IDomainQuery<T>
	{
        Expression<Func<T, bool>> GetExpression(QueryProcessorType queryProcessorType);
    }
}