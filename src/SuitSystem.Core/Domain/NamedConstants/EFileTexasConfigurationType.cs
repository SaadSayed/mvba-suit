using MvbaCore;

namespace SuitSystem.Core.Domain.NamedConstants
{
    public class EFileTexasConfigurationType : NamedConstant<EFileTexasConfigurationType>
    {
        public static readonly EFileTexasConfigurationType BankruptcyCaseType = new EFileTexasConfigurationType("bankruptcycasetype", "Bankruptcy Case Type");
        public static readonly EFileTexasConfigurationType CaseCategory = new EFileTexasConfigurationType("casecategory", "Case Category");
        public static readonly EFileTexasConfigurationType Court = new EFileTexasConfigurationType("court", "Court");
        public static readonly EFileTexasConfigurationType RemedyType = new EFileTexasConfigurationType("remedy", "Remedy Type");
        public static readonly EFileTexasConfigurationType FilerType = new EFileTexasConfigurationType("filertype", "Filer Type");
        public static readonly EFileTexasConfigurationType SuitCaseType = new EFileTexasConfigurationType("suitcasetype", "Suit Case Type");
        public static readonly EFileTexasConfigurationType TaxWarrantCaseType = new EFileTexasConfigurationType("taxwarrantcasetype", "TaxWarrant Case Type");

        private EFileTexasConfigurationType(string key, string description)
        {
            Description = description;
            Add(key, this);
        }

        public string Description { get; }
    }
}