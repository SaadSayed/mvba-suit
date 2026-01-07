using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Tests.Core.Persistence
{
	public class GetJurisdictionByJurisdictionCodeQuery : IDomainQuery<Jurisdiction>
	{
		public GetJurisdictionByJurisdictionCodeQuery(string jurisdictionCode)
		{
			JurisdictionCode = jurisdictionCode;
		}

		public string JurisdictionCode { get; }

        public Expression<Func<Jurisdiction, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.JurisdictionCode == JurisdictionCode;
        }
    }
}