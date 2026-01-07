using JetBrains.Annotations;

using SuitSystem.Core.Models;

using TypeGen.Core.TypeAnnotations;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class TaxRecordTaxReactModel
    {
        [NotNull]
        public string BaseTax { get; set; } = "";
        [NotNull]
        public string CancelIndicator { get; set; } = "";
        [NotNull]
        public string DelinquencyDate { get; set; } = "";
        [NotNull]
        public string UpdatedDelinquencyDate { get; set; } = "";
        [NotNull]
        public string DisplayOrderNumber { get; set; } = "";
        /// <summary>
        ///   suit Id + "|" + enterpriseId
        /// </summary>
        [NotNull]
        public string Id { get; set; } = "";
        public bool IsChecked { get; set; }
        [NotNull]
        public string PaidIndicator { get; set; } = "";
        [NotNull]
        public string EnterprisePropertyAccountId { get; set; } = "";
        [NotNull]
        public KeyAndDescriptionReactModel Subjurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [NotNull]
        public string TaxYear { get; set; } = "";
        [NotNull]
        public string UpdatedBaseTax { get; set; } = "";
        [NotNull]
        public string UpdatedInterestSinkingTax { get; set; } = "";
        [NotNull]
        public string UpdatedMaintenanceOperationsTax { get; set; } = "";
        [NotNull]
        public string InterestSinkingTax { get; set; } = "";
        [NotNull]
        public string MaintenanceOperationsTax { get; set; } = "";
        [NotNull]
        public string RawBaseTax { get; set; } = "";
        [NotNull]
        public string TaxRecordState { get; set; } = "";
        [NotNull]
        public string AccountNumber { get; set; } = "";
        [NotNull]
        public KeyAndDescriptionReactModel Jurisdiction { get; set; } = new KeyAndDescriptionReactModel("","");
    }

    [ExportTsInterface]
    public class TaxRecordTaxDisplayReactModel
    {
        [TsNotNull, NotNull]
        public string BaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string UpdatedBaseTax { get; set; } = "";
        [TsNotNull, NotNull]
        public string DelinquencyDate { get; set; } = "";
        [TsNotNull, NotNull]
        public string UpdatedDelinquencyDate { get; set; } = "";
        /// <summary>
        ///   suit Id + "|" + enterpriseId
        /// </summary>
        [TsNotNull, NotNull]
        public string Id { get; set; } = "";
        [TsNotNull, NotNull]
        public KeyAndDescriptionReactModel Subjurisdiction { get; set; } = new KeyAndDescriptionReactModel("", "");
        [TsNotNull, NotNull]
        public string TaxYear { get; set; } = "";
        [TsNotNull, NotNull]
        public string TaxRecordState { get; set; } = "";
    }

}