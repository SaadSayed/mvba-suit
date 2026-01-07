using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{

    public class DataloadPreVerifySubjurisdictionSumFlatModel
    {
        public int NumBaseTaxesThatIncreased { get; set; }
        public int NumBaseTaxesThatChanged { get; set; }
        public int NumLegalDescriptionsThatChanged { get; set; }
        public int NumOwnersThatChanged { get; set; }
        public string SubjurisdictionCode { get; set; }
        public string SubjurisdictionName { get; set; }
        public string TotalBaseTax => TotalBaseTaxDecimal.FormatAsDollarValue();
        public decimal TotalBaseTaxDecimal { get; set; }
        public string TotalExistingBaseTax => TotalExistingBaseTaxDecimal.FormatAsDollarValue();
        public decimal TotalExistingBaseTaxDecimal { get; set; }
        public string TotalExistingInterestSinkingTax => TotalExistingInterestSinkingTaxDecimal.FormatAsDollarValue();
        public decimal TotalExistingInterestSinkingTaxDecimal { get; set; }
        public string TotalExistingMaintenanceOperationsTax => TotalExistingMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalExistingMaintenanceOperationsTaxDecimal { get; set; }
        public string TotalInterestSinkingTax => TotalInterestSinkingTaxDecimal.FormatAsDollarValue();
        public decimal TotalInterestSinkingTaxDecimal { get; set; }
        public int TotalLegalDescriptions { get; set; }
        public string TotalMaintenanceOperationsTax => TotalMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public int TotalOwners { get; set; }
        public int TotalTaxRecords { get; set; }
    }
}