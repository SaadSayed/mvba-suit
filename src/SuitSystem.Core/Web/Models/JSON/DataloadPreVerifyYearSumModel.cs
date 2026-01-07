using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Utilities;

namespace SuitSystem.Core.Web.Models.JSON
{

    [SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    public class DataloadPreVerifyYearSumModel : IHaveTaxRecordModels
    {
        public int NumBaseTaxesThatIncreased => TaxRecordsWhereBaseTaxChanged.Count(x => x.BaseTax > x.ExistingBaseTax);

        public int NumBaseTaxesThatChanged => TaxRecordsWhereBaseTaxChanged.Count();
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
        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public IEnumerable<DataloadPreVerifyTaxRecordModel> TaxRecordsWhereBaseTaxChanged
        {
            get { return TaxRecords.Values.Where(x => !(x.EnterprisePropertyAccountId is null) && x.FileLineIds.Count > 0).Where(x => x.BaseTax != x.ExistingBaseTax); }
        }
        // [ScriptIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public IEnumerable<DataloadPreVerifyTaxRecordModel> TaxRecordsWhereLegalDescriptionChanged
        {
            get { return TaxRecords.Values.Where(x => !(x.EnterprisePropertyAccountId is null) && x.FileLineIds.Count > 0).Where(x => x.Legal is null != x.ExistingLegal is null || (!(x.Legal is null) && !(x.ExistingLegal is null) && !x.Legal.Replace(" ", "").Equals(x.ExistingLegal.Replace(" ", "")))); }
        }
        // [ScriptIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public IEnumerable<DataloadPreVerifyTaxRecordModel> TaxRecordsWhereOwnerChanged
        {
            get { return TaxRecords.Values.Where(x => !(x.EnterprisePropertyAccountId is null) && x.FileLineIds.Count > 0).Where(x => x.Owner != x.ExistingOwner); }
        }

        public string TaxYear { get; set; }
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
        // [Newtonsoft.Json.JsonIgnore]  field used when viewing changes on mapout page
        public List<DataloadPreVerifyTaxRecordModel> NewTaxRecords { get; set; }
        // [ScriptIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public IDictionary<string, DataloadPreVerifyTaxRecordModel> TaxRecords { get; set; } = new Dictionary<string, DataloadPreVerifyTaxRecordModel>();
    }
}