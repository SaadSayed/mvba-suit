using System;
using System.Collections.Generic;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class DataloadPreVerifyModel : IHaveAlert, IHaveValidation
    {
        public DateTime DataloadFileDate { get; set; }
        public string DataloadFileName { get; set; }
        public string FileName { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public DropDownListModel Jurisdiction { get; set; }
        public string MostRecentDataloadFileName { get; set; }
        public List<DataloadPreVerifyResultItemModel> PreVerifyErrorMessages { get; set; }
        [CanBeNull]
        public List<DataloadPreVerifyPropertyTypeSum> PropertyTypeSums { get; set; }
        [CanBeNull]
        public List<DataloadPreVerifySubjurisdictionSum> SubjurisdictionSums { get; set; }
        [CanBeNull]
        public List<DataloadSumsAndCounts> SumsAndCounts { get; set; }
        [CanBeNull]
        public List<DataloadPreVerifyYearSumModel> SumsByYear { get; set; }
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
        public string TotalMaintenanceOperationsTax => TotalMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public int JurisdictionId { get; set; }
        public string JurisdictionContractSortName { get; set; }
        public string MostRecentDataloadFileDate { get; set; }
        public SemanticDropDownListModel PrimaryOrSecondary { get; set; }
        public bool AllowLoad { get; set; }
        public string YearsInFile { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }

    public class DataloadVerifyResultModel : IHaveAlert, IHaveValidation
    {
        public DateTime DataloadFileDate { get; set; }
        public string DataloadFileName { get; set; }
        public string FileName { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public DropDownListModel Jurisdiction { get; set; }
        public string MostRecentDataloadFileName { get; set; }
        public List<DataloadPreVerifyResultItemModel> PreVerifyErrorMessages { get; set; }
        public List<DataloadPreVerifyPropertyTypeSumFlatModel> PropertyTypeSums { get; set; }
        public List<DataloadPreVerifySubjurisdictionSumFlatModel> SubjurisdictionSums { get; set; }
        public List<DataloadSumsAndCounts> SumsAndCounts { get; set; }
        public List<DataloadPreVerifyYearSumFlatModel> SumsByYear { get; set; }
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
        public string TotalMaintenanceOperationsTax => TotalMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public int JurisdictionId { get; set; }
        public string JurisdictionContractSortName { get; set; }
        public string MostRecentDataloadFileDate { get; set; }
        public SemanticDropDownListModel PrimaryOrSecondary { get; set; }
        public bool AllowLoad { get; set; }
        public string YearsInFile { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; }
        public string ClassName { get; set; }
    }
}