using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetBankruptcyCourtByCity : IDomainQuery<BankruptcyCourt>
	{
		private readonly string _city;

		public GetBankruptcyCourtByCity(string city)
		{
			_city = city;
		}

        public Expression<Func<BankruptcyCourt, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.City == _city;
        }
    }
}