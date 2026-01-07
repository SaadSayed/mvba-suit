using System;
using System.Linq;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetSettingsForCase : IDomainQuery<Setting>
	{
		public GetSettingsForCase(Case @case)
		{
			Case = @case;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public Case Case { get; }

        public Expression<Func<Setting, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Cases.Select(y => y.Case).Any(y => y == Case);
        }
    }
}