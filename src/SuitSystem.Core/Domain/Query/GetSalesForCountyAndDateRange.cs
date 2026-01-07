using System;
using System.Linq;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetSalesForCountyAndDateRange : IDomainQuery<Sale>
	{
		private readonly County _county;
		private readonly DateTime? _eventDateFrom;
		private readonly DateTime? _eventDateTo;

		public GetSalesForCountyAndDateRange(County county, DateTime? eventDateFrom, DateTime? eventDateTo)
		{
			_county = county;
			_eventDateFrom = eventDateFrom;
			_eventDateTo = eventDateTo;
		}

        public Expression<Func<Sale, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return sale => (_eventDateFrom == null || // *** do not replace == with is here
                            sale.SaleDate >= _eventDateFrom) &&
                           (_eventDateTo == null || // *** do not replace == with is here
                            sale.SaleDate <= _eventDateTo) &&
                           sale.Tracts.Any(x => x.Tract.TractPropertyAccounts.Any(y => y.Jurisdiction.County == _county));
        }
    }
}