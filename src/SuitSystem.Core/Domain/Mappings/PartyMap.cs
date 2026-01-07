using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class PartyMap : DomainEntityMap<Party>
	{
		public const int NameMaxLength = 2000;
		public const int EFileTexasGuidMaxLength = 255;

		public PartyMap()
		{
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.ClientType)
				.CustomType(typeof(NamedConstantUserType<ClientType>));
			Map(x => x.DisplayOrderNumber);
			Map(x => x.Inactive, "InActive");
			Map(x => x.EFileTexasGuid).Length(EFileTexasGuidMaxLength);
			Map(x => x.AttachedServiceParty);
			Map(x => x.InterventionDate);
			Map(x => x.InterventionWasFiled);
			Map(x => x.PartyType)
				.CustomType(typeof(NamedConstantUserType<SuitCaseEntityType>));
			Component(x => x.ExternalAttorney)
				.ColumnPrefix(nameof(Party.ExternalAttorney));
			References(x => x.Case);
			References(x => x.ClientSubjurisdiction);
			References(x => x.CoPlaintiff);
			HasMany(x => x.Tracts)
				.Cascade.All()
				.Inverse();
		}
	}
}