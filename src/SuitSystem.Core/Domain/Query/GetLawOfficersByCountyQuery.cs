using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetLawOfficersByCountyQuery : IDomainQuery<LawOfficer>
	{
		private readonly County _county;

		public GetLawOfficersByCountyQuery(County county)
		{
			_county = county;
		}

        public Expression<Func<LawOfficer, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.County == _county;
        }
    }
}