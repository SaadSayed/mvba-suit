using System;
using System.Linq.Expressions;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query.Statistics;

namespace SuitSystem.Core.Domain.Query
{
	public class GetClerksByType : IDomainQuery<Clerk>
	{
		private readonly ClerkType _clerkType;

		public GetClerksByType(ClerkType clerkType)
		{
			_clerkType = clerkType;
		}

        public Expression<Func<Clerk, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.ClerkType == _clerkType;
        }
    }

	public class GetActiveClerksByCountyAndType : IDomainQuery<Clerk>
	{
		private County County { get; }
		private readonly ClerkType _clerkType;

		public GetActiveClerksByCountyAndType(County county, ClerkType clerkType)
		{
			County = county;
			_clerkType = clerkType;
		}

        public Expression<Func<Clerk, bool>> GetExpression(QueryProcessorType queryProcessorType)
        {
            return x => x.County == County && x.ClerkType == _clerkType && x.Inactive == false;
        }
    }
}