using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetBankruptcyCaseEventsByCase : IDomainQuery<BankruptcyCaseEvent>
	{
		private readonly BankruptcyCase _case;

		public GetBankruptcyCaseEventsByCase(BankruptcyCase @case)
		{
			_case = @case;
		}

        public Expression<Func<BankruptcyCaseEvent, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return @event => @event.BankruptcyCase == _case;
        }
    }
}