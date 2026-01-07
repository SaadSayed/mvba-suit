using System;

using JetBrains.Annotations;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxRecordAngularModel : IHaveAlert
    {
        public decimal? BaseTax { get; set; }
        public decimal? MaintenanceOperationsTax { get; set; }
        public decimal? InterestSinkingTax { get; set; }
        public string BaseTaxType { get; set; }
        public int DefaultTaxYear { get; set; }
        public DateTime? DelinquencyDate { get; set; }
        public decimal FeeDue { get; set; }
        public string FeeSource { get; set; }
        public int Id { get; set; }
        public string Key { get; set; }
        public decimal InterestDue { get; set; }
        public decimal PenaltyDue { get; set; }
        public int PropertyAccountId { get; set; }
        public int SubjurisdictionId { get; set; }
        public string SubjurisdictionName { get; set; }
        public int TaxCalculationMonth { get; set; }
        public int TaxCalculationYear { get; set; }
        public int TaxYear { get; set; }
        public decimal TotalDue { get; set; }
        public bool IsSubTotal { get; set; }
        public bool IsTotal { get; set; }
        public string TotalDescription { get; set; }
        public bool IsEstimate { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }

    [ExportTsInterface, TsIgnoreBase]
    public class RequestAddTaxRecordModel : IAmValidatable
    {
        [TsNull,CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        public string BaseTax { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string DelinquencyDate { get; set; }
        [TsNotNull, NotNull, ValidationType(typeof(Subjurisdiction), FieldValidationType.DomainTypeKey), ValidationIsNotPrimaryKeyForThisRequest]
        public string SubjurisdictionKey { get; set; } = "";
        [TsNotNull, NotNull, ValidationType(FieldValidationType.Year)]
        public string TaxYear { get; set; } = "";
        public bool IsEstimate { get; set; }
    }

    [ExportTsInterface, TsIgnoreBase]
    public class RequestUpdateTaxRecordModel : IAmValidatable
    {
        [TsNotNull, NotNull, ValidationType(typeof(BankruptcyTaxRecord))]
        public string Id { get; set; } = "";
        [TsNull,CanBeNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        public string BaseTax { get; set; }
        [TsNull, CanBeNull, ValidationType(FieldValidationType.Date)]
        public string DelinquencyDate { get; set; }
        public bool IsEstimate { get; set; }
    }
}