using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	/// <summary>
	/// might return multiple case sets linked to the given case
	/// </summary>
	public class GetCaseSetCasesByCaseQuery : IDomainQuery<CaseSetCase>
	{
		public GetCaseSetCasesByCaseQuery(Case @case)
		{
			Case = @case;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public Case Case { get; }

        public Expression<Func<CaseSetCase, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Case == Case;
        }
    }
}