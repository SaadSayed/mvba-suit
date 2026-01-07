using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CommonServicePartyMap : DomainEntityMap<CommonServiceParty>
	{
		public const int ServicePartyMaxLength = 2000;
		public const int DescriptionMaxLength = 50;

		public CommonServicePartyMap()
		{
			Map(x => x.Description).Length(DescriptionMaxLength);
			Component(x => x.ServiceAddress)
				.ColumnPrefix(nameof(CommonServiceParty.ServiceAddress));
			Map(x => x.ServiceParty).Length(ServicePartyMaxLength);
			Map(x => x.ServicePartyType)
				.CustomType(typeof(NamedConstantUserType<ServicePartyType>));
		}
	}
}