using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class EFileTexasCaseType : NamedConstant<EFileTexasCaseType>
    {
        public static readonly EFileTexasCaseType Bankruptcy = new EFileTexasCaseType(EFileTexasConfigurationType.BankruptcyCaseType.Key, "Bankruptcy", "Bankruptcy", 2, false, false);
        [DefaultKey]
        public static readonly EFileTexasCaseType Suit = new EFileTexasCaseType(EFileTexasConfigurationType.SuitCaseType.Key, "Suit", "Suit", 1, true, false);
        public static readonly EFileTexasCaseType TaxWarrant = new EFileTexasCaseType(EFileTexasConfigurationType.TaxWarrantCaseType.Key, "TaxWarrant", "Tax Warrant", 2, false, true);

        private EFileTexasCaseType(string key, string description, string displayDescription, int displayOrder, bool isSuitCaseType, bool isTaxWarrantCaseType)
        {
            Description = description;
            DisplayDescription = displayDescription;
            DisplayOrder = displayOrder;
            IsSuitCaseType = isSuitCaseType;
            IsTaxWarrantCaseType = isTaxWarrantCaseType;
            Add(key, this);
        }

        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public string Description { get; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public string DisplayDescription { get; }
        // ReSharper disable once UnusedAutoPropertyAccessor.Global
        // ReSharper disable once MemberCanBePrivate.Global
        public int DisplayOrder { get; }
        public bool IsSuitCaseType { get; }
        public bool IsTaxWarrantCaseType { get; }
    }
}