using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class BankruptcyPropertyAccountMap : DomainEntityMap<BankruptcyPropertyAccount>
	{
		public const int AccountNumberMaxLength = 255;
		public const int GeoNumberMaxLength = 255;
		public const int AssessedNameMaxLength = 2000;
		public const int LegalDescriptionMaxLength = 4000;
		public const int MigrationStatusMaxLength = 255;

		public BankruptcyPropertyAccountMap()
		{
			Map(x => x.AccountNumber).Length(AccountNumberMaxLength);
			Map(x => x.GeoNumber);
			Map(x => x.Inactive);
			Map(x => x.AssessedName).Length(AssessedNameMaxLength);
			Map(x => x.LegalDescription).Length(LegalDescriptionMaxLength);
			Map(x => x.EnterprisePropertyAccountId).Length(AccountNumberMaxLength);
			Map(x => x.AccountType)
				.CustomType(typeof(NamedConstantUserType<PropertyAccountType>));
			Component(x => x.SitusAddress)
				.ColumnPrefix(nameof(BankruptcyPropertyAccount.SitusAddress));
			HasMany(x => x.BankruptcyTaxRecords)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.BankruptcyClaimTaxRecords)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.BankruptcyClaims)
				.Cascade.All()
				.Inverse();
			References(x => x.BankruptcyTract);
			References(x => x.Jurisdiction);
            Map(x => x.OldAccountNumber).Length(AccountNumberMaxLength);
            Map(x => x.OldGeoNumber).Length(GeoNumberMaxLength);
            Map(x => x.MigrationStatus).Length(MigrationStatusMaxLength);
        }
	}
}