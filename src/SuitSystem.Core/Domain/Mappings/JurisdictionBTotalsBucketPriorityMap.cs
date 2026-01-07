using JetBrains.Annotations;

using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class JurisdictionBTotalsBucketPriorityMap : DomainEntityMap<JurisdictionBTotalsBucketPriority>
	{
		public JurisdictionBTotalsBucketPriorityMap()
		{
			References(x => x.Jurisdiction);
			Map(x => x.BTotalsBucketType)
				.CustomType(typeof(NamedConstantUserType<BTotalsBucketType>));
			Map(x => x.DisplayOrderNumber);
		}
	}
}