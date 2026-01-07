using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetDefaultBankruptcySigningAttorney : IDomainQuery<Attorney>
	{
        public Expression<Func<Attorney, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.IsDefaultBankruptcyAttorney;
        }
    }
}