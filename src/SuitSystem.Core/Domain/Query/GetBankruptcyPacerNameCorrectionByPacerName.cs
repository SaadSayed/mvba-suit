using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetBankruptcyPacerNameCorrectionByPacerName : IDomainQuery<BankruptcyPacerNameCorrection>
	{
		private readonly string _name;

		public GetBankruptcyPacerNameCorrectionByPacerName(string name)
		{
			_name = name;
		}

        public Expression<Func<BankruptcyPacerNameCorrection, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.PacerName == _name;
        }
    }
}