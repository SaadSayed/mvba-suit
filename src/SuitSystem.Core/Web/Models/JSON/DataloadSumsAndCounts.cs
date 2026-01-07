using System.Collections.Generic;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class DataloadSumsAndCounts
    {
        public string TaxYearRange => TaxYears.ToYearRange();

        // [ScriptIgnore]
        [Newtonsoft.Json.JsonIgnore]
        public HashSet<string> TaxYears { get; set; } = new HashSet<string>();

        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public HashSet<string> Accounts { get; } = new HashSet<string>();
        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public HashSet<string> Addresses { get; } = new HashSet<string>();
        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public HashSet<string> Bankruptcies { get; } = new HashSet<string>();
        public string Label { get; set; }
        public int NumAccounts { get; set; }
        public int NumBankruptcies { get; set; }
        public int NumNewAccounts => NewAccounts?.Count ?? 0;

        public int NumOwners { get; set; }
        public int NumSuits { get; set; }
        public int NumTaxRecords { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public HashSet<string> Owners { get; } = new HashSet<string>();
        [Newtonsoft.Json.JsonIgnore]
        // [ScriptIgnore]
        public HashSet<string> Suits { get; } = new HashSet<string>();
        public string TotalBaseTax => TotalBaseTaxDecimal.FormatAsDollarValue();
        public decimal TotalBaseTaxDecimal { get; set; }
        public string TotalInterestSinkingTax => TotalInterestSinkingTaxDecimal.FormatAsDollarValue();
        public decimal TotalInterestSinkingTaxDecimal { get; set; }
        public string TotalMaintenanceOperationsTax => TotalMaintenanceOperationsTaxDecimal.FormatAsDollarValue();
        public decimal TotalMaintenanceOperationsTaxDecimal { get; set; }
        public HashSet<string> NewAccounts { get; set; }
    }
}