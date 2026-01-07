using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	// ReSharper disable once ClassNeverInstantiated.Global
	public class GetPenaltyAndInterestRateByNameQuery : IDomainQuery<PenaltyAndInterestRate>
	{
		public GetPenaltyAndInterestRateByNameQuery(string rateName)
		{
			Name = rateName;
		}

		public string Name { get; }

        public Expression<Func<PenaltyAndInterestRate, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Name == Name;
        }
    }
}