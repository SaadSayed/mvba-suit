using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Utilities;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class DataloadPreVerifySubjurisdictionSum : IHaveTaxRecordModels
    {
        public int NumBaseTaxesThatIncreased => TaxRecordsWhereBaseTaxChanged.GroupBy(x => x.AccountNumber).Count(x => x.Sum(y => y.BaseTax) > x.Sum(y => y.ExistingBaseTax));
        public int NumBaseTaxesThatChanged => TaxRecordsWhereBaseTaxChanged.GroupBy(x => x.AccountNumber).Count();
        public int NumLegalDescriptionsThatChanged
        {
            get { return TaxRecordsWhereLegalDescriptionChanged.Select(x => (x.Legal ?? "") + (x.ExistingLegal ?? "")).Distinct().Count(); }
        }
        public int NumOwnersThatChanged => TaxRecordsWhereOwnerChanged.Select(x => (x.Owner ?? "") + (x.ExistingOwner ?? "")).Distinct().Count();
        [Newtonsoft.Json.JsonIgnore]
        public int PctBaseTaxesThatChanged => Numeric.IntegerPercentage(NumBaseTaxesThatChanged, TotalTaxRecords);
        [Newtonsoft.Json.JsonIgnore]
        public int PctLegalDescriptionsThatChanged => Numeric.IntegerPercentage(NumLegalDescriptionsThatChanged, TotalLegalDescriptions);
        [Newtonsoft.Json.JsonIgnore]
        public int PctOwnersThatChanged => Numeric.IntegerPercentage(NumOwnersThatChanged, TotalOwners);

        public string SubjurisdictionCode { get; set; }
        public string SubjurisdictionName { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public IEnumerable<DataloadPreVerifyTaxRecordModel> TaxRecordsWhereBaseTaxChanged
        {
            get { return TaxRecords.Values.Where(x => !(x.EnterprisePropertyAccountId is null) && x.FileLineIds.Count > 0).Where(x => x.BaseTax != x.ExistingBaseTax); }
        }
        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public IEnumerable<DataloadPreVerifyTaxRecordModel> TaxRecordsWhereLegalDescriptionChanged
        {
            get { return TaxRecords.Values.Where(x => !(x.EnterprisePropertyAccountId is null) && x.FileLineIds.Count > 0).Where(x => x.Legal is null != x.ExistingLegal is null || (!(x.Legal is null) && !(x.ExistingLegal is null) && !x.Legal.Replace(" ", "").Equals(x.ExistingLegal.Replace(" ", "")))); }
        }
        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public IEnumerable<DataloadPreVerifyTaxRecordModel> TaxRecordsWhereOwnerChanged
        {
            get { return TaxRecords.Values.Where(x => !(x.EnterprisePropertyAccountId is null) && x.FileLineIds.Count > 0).Where(x => x.Owner != x.ExistingOwner); }
        }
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
        // [ScriptIgnore]
        public IDictionary<string, DataloadPreVerifyTaxRecordModel> TaxRecords { get; set; } = new Dictionary<string, DataloadPreVerifyTaxRecordModel>();
    }
}