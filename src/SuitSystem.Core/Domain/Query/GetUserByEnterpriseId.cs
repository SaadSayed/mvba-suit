using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetUserByEnterpriseId : IDomainQuery<User>
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public int EnterpriseId { get; }

		public GetUserByEnterpriseId(int enterpriseId)
		{
			EnterpriseId = enterpriseId;
		}

        public Expression<Func<User, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.EnterpriseId == EnterpriseId;
        }
    }

	public class GetLegalAssistantByEnterpriseId : IDomainQuery<LegalAssistant>
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public int EnterpriseId { get; }

		public GetLegalAssistantByEnterpriseId(int enterpriseId)
		{
			EnterpriseId = enterpriseId;
		}

        public Expression<Func<LegalAssistant, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.EnterpriseId == EnterpriseId;
        }
    }
	public class GetAttorneyByEnterpriseId : IDomainQuery<Attorney>
	{
		// ReSharper disable once MemberCanBePrivate.Global
		public int EnterpriseId { get; }

		public GetAttorneyByEnterpriseId(int enterpriseId)
		{
			EnterpriseId = enterpriseId;
		}

        public Expression<Func<Attorney, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.EnterpriseId == EnterpriseId;
        }
    }
}