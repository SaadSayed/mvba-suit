using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class CommonDefendantMap : DomainEntityMap<CommonDefendant>
	{
		public const int AliasMaxLength = 2000;
		public const int InformationMaxLength = 4000;
		public const int LienReferenceMaxLength = 4000;
		public const int SpecialInstructionsMaxLength = 4000;
		public const int ServicePartyMaxLength = 2000;
		public const int DescriptionMaxLength = 255;
		public const int NameMaxLength = 2000;

		public CommonDefendantMap()
		{
			Map(x => x.Alias).Length(AliasMaxLength);
			Map(x => x.Capacity)
				.CustomType(typeof(NamedConstantUserType<Capacity>));
			Map(x => x.DefendantType)
				.CustomType(typeof(NamedConstantUserType<SuitDefendantType>));
			Map(x => x.Information).Length(InformationMaxLength);
			Map(x => x.LienReference).Length(LienReferenceMaxLength);
			Map(x => x.SpecialInstructions).Length(SpecialInstructionsMaxLength);
			Map(x => x.ServiceType)
				.CustomType(typeof(NamedConstantUserType<ServiceType>));
			Map(x => x.SecretaryOfStateType)
				.CustomType(typeof(NamedConstantUserType<SecretaryOfStateType>));
			Component(x => x.ServiceAddress)
				.ColumnPrefix(nameof(CommonDefendant.ServiceAddress));
			Map(x => x.ServiceParty).Length(ServicePartyMaxLength);
			Map(x => x.ServicePartyType)
				.CustomType(typeof(NamedConstantUserType<ServicePartyType>));
			Component(x => x.MailingAddress)
				.ColumnPrefix(nameof(CommonDefendant.MailingAddress));
			Map(x => x.Description).Length(DescriptionMaxLength);
			Map(x => x.Name).Length(NameMaxLength);
			Component(x => x.Phone)
				.ColumnPrefix(nameof(CommonDefendant.Phone));
			References(x => x.CommonServiceParty);
			Map(x => x.BusinessStatus)
				.CustomType(typeof(NamedConstantUserType<BusinessStatus>));
			Map(x => x.BusinessState)
				.CustomType(typeof(NamedConstantUserType<State>));
			HasMany(x => x.CommonDefendantFiles)
				.Cascade.All()
				.Inverse();
		}
	}
}