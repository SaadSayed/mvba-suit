using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class TractMap : DomainEntityMap<Tract>
	{
		public const int AccountNumberMaxLength = 255;
		public const int AssessedNameMaxLength = 2000;
		public const int DeedReferenceMaxLength = 2000;
		public const int LegalDescriptionMaxLength = 4000;

		public TractMap()
		{
			Map(x => x.AccountNumber).Length(AccountNumberMaxLength);
			Map(x => x.LegalDescription).Length(LegalDescriptionMaxLength);
			Map(x => x.MarketValue);
			Map(x => x.Inactive, "InActive");
			Map(x => x.DisplayOrderNumber);
			Component(x => x.SitusAddress)
				.ColumnPrefix(nameof(Tract.SitusAddress));
			Map(x => x.AssessedName).Length(AssessedNameMaxLength);
			Map(x => x.DeedReference).Length(DeedReferenceMaxLength);
			Map(x => x.MobileHomeNumber);
			Map(x => x.MobileHomeLienType)
				.CustomType(typeof(NamedConstantUserType<MobileHomeLienType>));
			Map(x => x.AccountType)
				.CustomType(typeof(NamedConstantUserType<PropertyAccountType>));
			References(x => x.Case);
			HasMany(x => x.TractPropertyAccounts)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.TractCoPlaintiffs)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.NonMvbaClients)
				.Cascade.All()
				.Inverse();
			HasMany(x => x.SaleTracts)
				.Cascade.None()
				.Inverse();
			HasManyToMany(x => x.Defendants)
				.Cascade.SaveUpdate()
				.Table("DefendantTract");
		}
	}
}