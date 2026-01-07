using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public class EFileTexasConfigurationMap : DomainEntityMap<EFileTexasConfiguration>
	{
		public const int CodeMaxLength = 255;
		public const int NameMaxLength = 255;

		public EFileTexasConfigurationMap()
		{
			Map(x => x.Code).Length(CodeMaxLength);
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.FilingType)
				.CustomType(typeof(NamedConstantUserType<EFileTexasFilingType>));
			Map(x => x.ConfigurationType)
				.CustomType(typeof(NamedConstantUserType<EFileTexasConfigurationType>));
			References(x => x.StateCourt);
			References(x => x.County);
		}
	}
}