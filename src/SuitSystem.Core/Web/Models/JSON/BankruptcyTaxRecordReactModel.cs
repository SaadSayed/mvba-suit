using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    [ExportTsInterface]
    public class BankruptcyTaxRecordReactModel
    {
        [TsNotNull, NotNull]
        public string BaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string MaintenanceOperationsTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string InterestSinkingTax { get; set; } = "";
        // [TsNotNull, NotNull]
        // public string BaseTaxType { get; set; } = "";
        // [TsNotNull, NotNull]
        // public string DefaultTaxYear { get; set; } = "";
        [TsNotNull, NotNull]
        public string DelinquencyDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string FeeDue { get; set; } = "";
        // [TsNotNull, NotNull]
        // public string FeeSource { get; set; } = "";
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public string Key { get; set; } = "";
        [TsNotNull, NotNull]
        public string InterestDue { get; set; } = "";
        [TsNotNull, NotNull]
        public string PenaltyDue { get; set; } = "";
        // [TsNotNull, NotNull]
        // public string PropertyAccountId { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Subjurisdiction { get; set; } = new KeyAndDescriptionReactModel((Subjurisdiction)null);
        // [TsNotNull, NotNull]
        // public string TaxCalculationMonth { get; set; } = "";
        // [TsNotNull, NotNull]
        // public string TaxCalculationYear { get; set; } = "";
        [TsNotNull, NotNull]
        public string TaxYear { get; set; } = "";
        [TsNotNull, NotNull]
        public string TotalDue { get; set; } = "";
        public bool IsSubTotal { get; set; }
        public bool IsTotal { get; set; }
        [TsNotNull, NotNull]
        public string TotalDescription { get; set; } = "";
        public bool IsEstimate { get; set; }
    }
}