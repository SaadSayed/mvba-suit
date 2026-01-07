using System.Linq;

using MvbaCore;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Domain.NamedConstants
{

    [ExportTsEnum]
    public enum Option_AccountsOrTaxRecords
    {
        Accounts,
        TaxRecords
    }

    public class AccountsOrTaxRecords : NamedConstant<AccountsOrTaxRecords>
	{
		public static readonly AccountsOrTaxRecords Accounts = new AccountsOrTaxRecords("accounts", "Accounts", 2, Option_AccountsOrTaxRecords.Accounts);
		public static readonly AccountsOrTaxRecords TaxRecords = new AccountsOrTaxRecords("taxrecords", "Tax Records", 1, Option_AccountsOrTaxRecords.TaxRecords);

		private AccountsOrTaxRecords(string key, string description, int displayOrderNumber, Option_AccountsOrTaxRecords enumValue)
		{
			Add(key, this);
			Description = description;
			DisplayOrderNumber = displayOrderNumber;
            EnumValue = enumValue;
        }

		public string Description { get; }
		// ReSharper disable once UnusedAutoPropertyAccessor.Global
		// ReSharper disable once MemberCanBePrivate.Global
		public int DisplayOrderNumber { get; }
        public Option_AccountsOrTaxRecords EnumValue { get; }


        public static AccountsOrTaxRecords GetFor(Option_AccountsOrTaxRecords option)
        {
            return GetAll().First(x => x.EnumValue == option);
        }
    }
}