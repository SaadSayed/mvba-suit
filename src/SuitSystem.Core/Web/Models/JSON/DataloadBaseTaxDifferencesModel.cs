using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DataloadBaseTaxDifferencesModel
    {
        public string AccountNumber { get; set; }
        public string BaseTax => BaseTaxDecimal.FormatAsDollarValue();
        public decimal BaseTaxDecimal { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public string ExistingBaseTax => ExistingBaseTaxDecimal.FormatAsDollarValue();
        public decimal ExistingBaseTaxDecimal { get; set; }
        public string SubjurisdictionCode { get; set; }
        public string TaxYear { get; set; }
    }
}