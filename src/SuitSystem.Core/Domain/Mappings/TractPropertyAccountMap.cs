using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class TractPropertyAccountMap : DomainEntityMap<TractPropertyAccount>
	{
		public const int AccountNumberMaxLength = 255;
		public const int GeoNumberMaxLength = 255;
		public const int AssessedNameMaxLength = 2000;
		public const int DeedReferenceMaxLength = 2000;
		public const int LegalDescriptionMaxLength = 4000;
		public const int EnterprisePropertyAccountIdMaxLength = 255;
		public const int OldAccountNumberMaxLength = 255;
		public const int OldGeoNumberMaxLength = 255;
		public const int MigrationStatusMaxLength = 255;

		public TractPropertyAccountMap()
		{
			Map(x => x.AccountNumber).Length(AccountNumberMaxLength);
			Map(x => x.GeoNumber).Length(GeoNumberMaxLength);
			Map(x => x.AssessedName).Length(AssessedNameMaxLength);
			Map(x => x.LegalDescription).Length(LegalDescriptionMaxLength);
			Map(x => x.DeedReference).Length(DeedReferenceMaxLength);
			Map(x => x.EnterprisePropertyAccountId).Length(AccountNumberMaxLength);
			Map(x => x.AccountType)
				.CustomType(typeof(NamedConstantUserType<PropertyAccountType>));
			Component(x => x.SitusAddress)
				.ColumnPrefix(nameof(TractPropertyAccount.SitusAddress));
			HasMany(x => x.TractTaxRecords)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.JudgmentTaxRecords)
				.Cascade.All()
				.Inverse();
			References(x => x.Tract);
			References(x => x.Jurisdiction);
			Map(x => x.Inactive);
            Map(x => x.OldAccountNumber).Length(AccountNumberMaxLength);
            Map(x => x.OldGeoNumber).Length(GeoNumberMaxLength);
            Map(x => x.MigrationStatus).Length(MigrationStatusMaxLength);
		}
	}
}