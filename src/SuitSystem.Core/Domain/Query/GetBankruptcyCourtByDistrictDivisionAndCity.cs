using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetBankruptcyCourtByDistrictDivisionAndCity : IDomainQuery<BankruptcyCourt>
	{
		private readonly string _city;
		private readonly string _district;
		private readonly string _division;

		public GetBankruptcyCourtByDistrictDivisionAndCity(string district, string division, string city)
		{
			_city = city;
			if (!string.IsNullOrEmpty(district))
			{
				_district = district;
			}
			if (!string.IsNullOrEmpty(division))
			{
				_division = division;
			}
		}

        public Expression<Func<BankruptcyCourt, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => (_district == null || x.District == _district) && // *** do not replace == with is here
                        (_division == null || x.Division == _division) && // *** do not replace == with is here
                        _city == x.City;
        }
    }
}