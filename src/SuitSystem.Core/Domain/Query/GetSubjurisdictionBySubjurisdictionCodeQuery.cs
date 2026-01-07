using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetSubjurisdictionBySubjurisdictionCodeQuery : IDomainQuery<Subjurisdiction>
	{
		public GetSubjurisdictionBySubjurisdictionCodeQuery(string subjurisdictionCode, string jurisdictionCode)
		{
			SubjurisdictionCode = subjurisdictionCode;
			JurisdictionCode = jurisdictionCode;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		protected string JurisdictionCode { get; }

		// ReSharper disable once MemberCanBePrivate.Global
		public string SubjurisdictionCode { get; }

        public Expression<Func<Subjurisdiction, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.SubjurisdictionCode == SubjurisdictionCode && x.Jurisdiction.JurisdictionCode == JurisdictionCode;
        }
    }
}