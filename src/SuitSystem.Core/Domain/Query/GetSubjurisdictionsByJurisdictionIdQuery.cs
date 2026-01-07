using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetSubjurisdictionsByJurisdictionIdQuery : IDomainQuery<Subjurisdiction>
	{
        private readonly int _jurisdictionId;

        public GetSubjurisdictionsByJurisdictionIdQuery(int jurisdictionId)
		{
			_jurisdictionId = jurisdictionId;
		}

        public Expression<Func<Subjurisdiction, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => _jurisdictionId == x.Jurisdiction.Id;
        }
    }
}