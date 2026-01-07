using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class EFileTexasDamageAmountTypeConfigurationMap : DomainEntityMap<EFileTexasDamageAmountTypeConfiguration>
	{
		public const int CodeMaxLength = 255;
		public const int NameMaxLength = 255;

		public EFileTexasDamageAmountTypeConfigurationMap()
		{
			Map(x => x.Code).Length(CodeMaxLength);
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.FilingType)
				.CustomType(typeof(NamedConstantUserType<EFileTexasFilingType>));
			Map(x => x.DamageAmountType)
				.CustomType(typeof(NamedConstantUserType<DamageAmountType>));
			References(x => x.StateCourt);
			References(x => x.County);
		}
	}
}