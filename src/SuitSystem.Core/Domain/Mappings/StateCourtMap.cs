using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class StateCourtMap : DomainEntityMap<StateCourt>
	{
		public const int CourtNumberMaxLength = 255;

		public StateCourtMap()
		{
			Map(x => x.CourtNumber).Length(CourtNumberMaxLength);
			Map(x => x.Inactive);
			Map(x => x.CourtType)
				.CustomType(typeof(NamedConstantUserType<CourtType>));
			HasManyToMany(x => x.Counties)
				.Cascade.SaveUpdate()
				.Table("StateCourtCounty");
			HasMany(x => x.EFileTexasConfigurations)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.EFileTexasFilingCodeConfigurations)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.EFileTexasPartyTypeConfigurations)
				.Cascade.All()
				.Inverse();
		}
	}
}