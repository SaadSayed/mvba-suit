using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetSaleCasesByCaseQuery : IDomainQuery<SaleCase>
	{
		public GetSaleCasesByCaseQuery(Case @case)
		{
			Case = @case;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public Case Case { get; }

        public Expression<Func<SaleCase, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Case == Case;
        }
    }
}