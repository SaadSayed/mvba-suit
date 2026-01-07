using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Utilities;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class DataloadPreVerifyPropertyTypeSum : IHaveTaxRecordModels
    {
        public int NumBaseTaxesThatIncreased => TaxRecordsWhereBaseTaxChanged.Count(x => x.BaseTax > x.ExistingBaseTax);

        public int NumBaseTaxesThatChanged => TaxRecordsWhereBaseTaxChanged.Count();
        public int NumLegalDescriptionsThatChanged
        {
            get { return TaxRecordsWhereLegalDescriptionChanged.Select(x => (x.Legal ?? "") + (x.ExistingLegal ?? "")).Distinct().Count(); }
        }
        public int NumOwnersThatChanged
        {
            get { return TaxRecordsWhereOwnerChanged.Select(x => (x.Owner ?? "") + (x.ExistingOwner ?? "")).Distinct().Count(); }
        }
        [Newtonsoft.Json.JsonIgnore]
        public int PctBaseTaxesThatChanged => Numeric.IntegerPercentage(NumBaseTaxesThatChanged, TotalTaxRecords);
        [Newtonsoft.Json.JsonIgnore]
        public int PctLegalDescriptionsThatChanged => Numeric.IntegerPercentage(NumLegalDescriptionsThatChanged, TotalLegalDescriptions);
        [Newtonsoft.Json.JsonIgnore]
        public int PctOwnersThatChanged => Numeric.IntegerPercentage(NumOwnersThatChanged, TotalOwners);

        public string PropertyTypeCode { get; set; }
        public string PropertyTypeDescription { get; set; }
        // [ScriptIgnore]
        [Newtonsoft.Json.JsonIgnore]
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
        public decimal TotalBaseTaxDecimal { get; set; }
        public decimal TotalExistingBaseTaxDecimal { get; set; }
        public decimal TotalExistingInterestSinkingTaxDecimal { get; set; }
        public decimal TotalExistingMaintenanceOperationsTaxDecimal { get; set; }
        public decimal TotalInterestSinkingTaxDecimal { get; set; }
        public int TotalLegalDescriptions { get; set; }
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public int TotalOwners { get; set; }
        public int TotalTaxRecords { get; set; }
        // [ScriptIgnore]
        public IDictionary<string, DataloadPreVerifyTaxRecordModel> TaxRecords { get; set; } = new Dictionary<string, DataloadPreVerifyTaxRecordModel>();
    }
}