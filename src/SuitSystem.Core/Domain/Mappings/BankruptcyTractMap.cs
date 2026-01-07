using JetBrains.Annotations;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.UserTypes;

namespace SuitSystem.Core.Domain.Mappings
{
	[UsedImplicitly]
	public sealed class BankruptcyTractMap : DomainEntityMap<BankruptcyTract>
	{
		public const int AccountNumberMaxLength = 255;
		public const int AssessedNameMaxLength = 2000;
		public const int LegalDescriptionMaxLength = 4000;

		public BankruptcyTractMap()
		{
			Map(x => x.AccountNumber).Length(AccountNumberMaxLength);
			Map(x => x.LegalDescription).Length(LegalDescriptionMaxLength);
			Map(x => x.DisplayOrderNumber);
			Map(x => x.Inactive);
			Component(x => x.SitusAddress)
				.ColumnPrefix(nameof(BankruptcyTract.SitusAddress));
			Map(x => x.AssessedName).Length(AssessedNameMaxLength);
			Map(x => x.AccountType)
				.CustomType(typeof(NamedConstantUserType<PropertyAccountType>));
			References(x => x.BankruptcyCase);
			HasMany(x => x.BankruptcyPropertyAccounts)
				.Cascade.All()
				.Inverse();
		}
	}
}