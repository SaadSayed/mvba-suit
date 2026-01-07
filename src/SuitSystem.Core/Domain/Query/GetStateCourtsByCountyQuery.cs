using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetStateCourtsByCountyQuery : IDomainQuery<StateCourt>
	{
		private readonly County _county;

		public GetStateCourtsByCountyQuery(County county)
		{
			_county = county;
		}

        public Expression<Func<StateCourt, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => _county != null && // *** do not replace != with is check here
                        x.Counties.Contains(_county);
        }
    }
}