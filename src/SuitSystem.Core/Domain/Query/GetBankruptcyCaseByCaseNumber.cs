using System;
using System.Linq.Expressions;

using JetBrains.Annotations;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	[UsedImplicitly]
	public class GetBankruptcyCaseByCaseNumber : IDomainQuery<BankruptcyCase>
	{
		private readonly string _caseNumber;

		public GetBankruptcyCaseByCaseNumber(string caseNumber)
		{
			_caseNumber = caseNumber;
		}

        public Expression<Func<BankruptcyCase, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return @case => @case.CaseNumber == _caseNumber;
        }
    }
}