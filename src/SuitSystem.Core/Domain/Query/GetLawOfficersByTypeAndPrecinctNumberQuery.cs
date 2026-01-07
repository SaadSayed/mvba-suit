using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetLawOfficersByTypeAndPrecinctNumberQuery : IDomainQuery<LawOfficer>
	{
		private readonly LawOfficerType _lawOfficerType;
		private readonly int? _precinctNumber;

		public GetLawOfficersByTypeAndPrecinctNumberQuery(LawOfficerType lawOfficerType, int? precinctNumber)
		{
			_lawOfficerType = lawOfficerType;
			_precinctNumber = precinctNumber;
		}

        public Expression<Func<LawOfficer, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.LawOfficerType == _lawOfficerType && x.PrecinctNumber == _precinctNumber;
        }
    }
}