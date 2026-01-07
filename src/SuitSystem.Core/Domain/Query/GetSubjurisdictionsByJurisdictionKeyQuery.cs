using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetSubjurisdictionsByJurisdictionKeyQuery : IDomainQuery<Subjurisdiction>
	{
		private readonly string _key;

		public GetSubjurisdictionsByJurisdictionKeyQuery(string key)
		{
			_key = key;
		}

        public Expression<Func<Subjurisdiction, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => _key == x.Jurisdiction.Key;
        }
    }
}