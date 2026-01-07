using System;

using SuitSystem.Core.Common.Persistence.Validation.Attributes;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class PropertyAccountTaxRecordModel 
    {
        public string Key { get; set; }
        public decimal BaseTax { get; set; }
        public int? TaxYear { get; set; }
        public decimal PenaltyDue { get; set; }
        public decimal InterestDue { get; set; }
        public decimal FeeDue { get; set; }
        public string Miscellaneous { get; set; }
        public KeyValue UncollectibleType { get; set; }
        public KeyValue SplitPayType { get; set; }
        public KeyValue RollbackIndicator { get; set; }
        public DateTime? DelinquencyDate { get; set; }
        public int SubjurisdictionId { get; set; }
        public Core.Service.SubjurisdictionModel Subjurisdiction { get; set; }
        public decimal TotalDue { get; set; }
        public bool IsSubTotal { get; set; }
        public bool IsTotal { get; set; }
        public bool IsTotal2 { get; set; }
        public bool IsNotTotal => !(IsSubTotal || IsTotal || IsTotal2);
        public string TotalDescription { get; set; }
        public int DisplayOrderNumber { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
        public string DisplayDelinquencyDate { get; set; }
    }

    public class PropertyAccountTaxRecordCreateUpdateModel : IAmValidatable
    {
        public PropertyAccountTaxRecordCreateUpdateModel(PropertyAccountTaxRecordModel source)
        {
            BaseTax = source.BaseTax.ToString();
            TaxYear = source.TaxYear?.ToString();
            SubjurisdictionKey = source.Subjurisdiction?.Key;
            SplitPayType = source.SplitPayType?.Value;         // <---------------------
            UncollectibleType = source.UncollectibleType?.Key;
            RollbackIndicator = source.RollbackIndicator?.Key;
            IsNotTotal = !(source.IsSubTotal || source.IsTotal || source.IsTotal2);
            DelinquencyDate = source.DisplayDelinquencyDate;
        }

        [TsNotNull, ValidationType(FieldValidationType.NonNegativeDollarAmount)]
        public string BaseTax { get; set; }
        [TsNotNull, ValidationType(FieldValidationType.Year)]
        public string TaxYear { get; set; }
        [TsNotNull, ValidationType(typeof(Subjurisdiction), FieldValidationType.DomainTypeKey)]
        public string SubjurisdictionKey { get; set; }
        [TsNotNull, ValidationType(typeof(PaidIndicatorType))]
        public string SplitPayType { get; set; }
        [TsNotNull, ValidationType(typeof(CancelIndicatorType))]
        public string UncollectibleType { get; set; }
        [TsNotNull, ValidationType(typeof(RollbackIndicatorType))]
        public string RollbackIndicator { get; set; }
        public bool IsNotTotal { get; set; }
        [TsNotNull, ValidationType(FieldValidationType.Date)]
        public string DelinquencyDate { get; set; }
    }
}