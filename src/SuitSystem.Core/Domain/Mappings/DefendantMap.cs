using JetBrains.Annotations;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class DefendantMap : DomainEntityMap<Defendant>
	{
		public const int AliasMaxLength = 2000;
		public const int InformationMaxLength = 4000;
		public const int LienReferenceMaxLength = 4000;
		public const int SpecialInstructionsMaxLength = 4000;
		public const int ServicePartyMaxLength = 2000;
		public const int NameMaxLength = 500;
		public const int GivenNameMaxLength = 255;
		public const int MiddleNameMaxLength = 255;
		public const int SurnameMaxLength = 255;
		public const int NameSuffixMaxLength = 255;
		public const int ServiceEmailMaxLength = 255;

		public DefendantMap()
		{
			Map(x => x.Alias).Length(AliasMaxLength);

			Map(x => x.ServiceEmail).Length(ServiceEmailMaxLength);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.BusinessStatus)
				.CustomType(typeof(NamedConstantUserType<BusinessStatus>));
			Map(x => x.BusinessState)
				.CustomType(typeof(NamedConstantUserType<State>));
			Map(x => x.Capacity)
				.CustomType(typeof(NamedConstantUserType<Capacity>));
			Map(x => x.DefendantType)
				.CustomType(typeof(NamedConstantUserType<SuitDefendantType>));
			Map(x => x.Information).Length(InformationMaxLength);
			Map(x => x.LienReference).Length(LienReferenceMaxLength);
			Map(x => x.SpecialInstructions).Length(SpecialInstructionsMaxLength);
			Map(x => x.Inactive, "InActive");
			Map(x => x.ServiceType)
				.CustomType(typeof(NamedConstantUserType<ServiceType>));
			Map(x => x.SecretaryOfStateType)
				.CustomType(typeof(NamedConstantUserType<SecretaryOfStateType>));
			Component(x => x.ServiceAddress)
				.ColumnPrefix(nameof(Defendant.ServiceAddress));
			Map(x => x.ServiceParty).Length(ServicePartyMaxLength);
			Map(x => x.ServicePartyType)
				.CustomType(typeof(NamedConstantUserType<ServicePartyType>));
			Component(x => x.MailingAddress)
				.ColumnPrefix(nameof(Defendant.MailingAddress));
			HasMany(x => x.CitationHistory)
				.Cascade.All()
				.Inverse();
			// HasManyToMany(x => x.Tracts)  access defendant tracts from defendant.GetLinkedTracts()
			// 	.Cascade.SaveUpdate()
			// 	.Table("DefendantTract");
			Map(x => x.Name).Length(NameMaxLength);
			Map(x => x.GivenName).Length(GivenNameMaxLength);
			Map(x => x.MiddleName).Length(MiddleNameMaxLength);
			Map(x => x.Surname).Length(SurnameMaxLength);
			Map(x => x.NameSuffix).Length(NameSuffixMaxLength);
			References(x => x.Case);
			Component(x => x.Phone)
				.ColumnPrefix(nameof(Defendant.Phone));
			HasManyToMany(x => x.Answers)
				.Cascade.SaveUpdate()
				.Table("DefendantAnswer");
		}
	}
}