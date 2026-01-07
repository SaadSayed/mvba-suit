using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetCaseEventsByCaseId : IDomainQuery<CaseEvent>
	{
		private readonly int _caseId;

		public GetCaseEventsByCaseId(int caseId)
		{
			_caseId = caseId;
		}

        public Expression<Func<CaseEvent, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Case.Id == _caseId;
        }
    }

	public class GetBankruptcyCaseEventsByCaseId : IDomainQuery<BankruptcyCaseEvent>
	{
		private readonly int _bankruptcyCaseId;

		public GetBankruptcyCaseEventsByCaseId(int bankruptcyCaseId)
		{
			_bankruptcyCaseId = bankruptcyCaseId;
		}

        public Expression<Func<BankruptcyCaseEvent, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.BankruptcyCase.Id == _bankruptcyCaseId;
        }
    }
}