using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetStateCourtsByTypeAndNumberQuery : IDomainQuery<StateCourt>
	{
		private readonly string _courtNumber;
		private readonly CourtType _courtType;

		public GetStateCourtsByTypeAndNumberQuery(CourtType courtType, string courtNumber)
		{
			_courtType = courtType;
			_courtNumber = courtNumber;
		}

        public Expression<Func<StateCourt, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.CourtType == _courtType && x.CourtNumber == _courtNumber;
        }
    }
}