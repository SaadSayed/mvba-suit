using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetCommonCoPlaintiffByStatus : IDomainQuery<CommonCoPlaintiff>
	{
		public GetCommonCoPlaintiffByStatus(bool inactive)
		{
			Inactive = inactive;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public bool Inactive { get; }

        public Expression<Func<CommonCoPlaintiff, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.Inactive == Inactive;
        }
    }

	public class GetTractCoPlaintiffsByCommonCoPlaintiff : IDomainQuery<TractCoPlaintiff>
	{
		public GetTractCoPlaintiffsByCommonCoPlaintiff(CommonCoPlaintiff commonCoPlaintiff)
		{
			CommonCoPlaintiff = commonCoPlaintiff;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public CommonCoPlaintiff CommonCoPlaintiff { get; }

        public Expression<Func<TractCoPlaintiff, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.CommonCoPlaintiff == CommonCoPlaintiff;
        }
    }

	public class GetPartiesByCommonCoPlaintiff : IDomainQuery<Party>
	{
		public GetPartiesByCommonCoPlaintiff(CommonCoPlaintiff commonCoPlaintiff)
		{
			CommonCoPlaintiff = commonCoPlaintiff;
		}

		// ReSharper disable once MemberCanBePrivate.Global
		public CommonCoPlaintiff CommonCoPlaintiff { get; }

        public Expression<Func<Party, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.CoPlaintiff == CommonCoPlaintiff;
        }
    }
}