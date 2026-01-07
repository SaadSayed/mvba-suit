using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	/// <summary>
	/// can return same case in multiple judgments
	/// </summary>
	public class GetJudgmentCasesByCaseQuery : IDomainQuery<SettingCase>
	{
		public GetJudgmentCasesByCaseQuery(Case @case)
		{
			Case = @case;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public Case Case { get; }

        public Expression<Func<SettingCase, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Case == Case;
        }
    }
}