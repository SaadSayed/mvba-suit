using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class ClerkMap : DomainEntityMap<Clerk>
	{
		public const int NameMaxLength = 255;
		public ClerkMap()
		{
			Component(x => x.Address);
			Map(x => x.ClerkType)
				.CustomType(typeof(NamedConstantUserType<ClerkType>));
			Map(x => x.CourtesyTitle)
				.CustomType(typeof(NamedConstantUserType<CourtesyTitleType>));
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.Inactive);
			Map(x => x.DateLastUpdated);
			References(x => x.LastUpdatedBy);
			Component(x => x.Phone)
				.ColumnPrefix(nameof(Clerk.Phone));
			Component(x => x.Fax)
				.ColumnPrefix(nameof(Clerk.Fax));
			References(x => x.County)
				.Not.Nullable();
		}
	}
}