using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetCommonTrusteeByNameAndCity : IDomainQuery<CommonBankruptcyTrustee>
	{
		private readonly string _city;
		private readonly string _name;

		public GetCommonTrusteeByNameAndCity(string name, string city)
		{
			_name = name;
			_city = city;
		}

        public Expression<Func<CommonBankruptcyTrustee, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Name == _name && x.Address.City == _city;
        }
    }
}