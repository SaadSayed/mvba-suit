using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetCommonBankruptcyAttorneyByNameAndCity : IDomainQuery<CommonBankruptcyAttorney>
	{
		private readonly string _city;
		private readonly string _name;

		public GetCommonBankruptcyAttorneyByNameAndCity(string name, string city)
		{
			_name = name;
			_city = city;
		}

        public Expression<Func<CommonBankruptcyAttorney, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Name == _name && x.Address.City == _city;
        }
    }
}