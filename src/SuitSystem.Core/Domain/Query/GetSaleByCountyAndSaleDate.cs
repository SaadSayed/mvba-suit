using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetSaleByCountyAndSaleDate : IDomainQuery<Sale>
	{
		private readonly County _county;
		private readonly DateTime _saleDate;

		public GetSaleByCountyAndSaleDate(County county, DateTime saleDate)
		{
			_county = county;
			_saleDate = saleDate;
		}

        public Expression<Func<Sale, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.County == _county && x.SaleDate.Date == _saleDate.Date;
        }
    }
}