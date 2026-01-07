using System;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class TaxRecordTaxAngularModel
    {
        public decimal BaseTax { get; set; }
        public string CancelIndicator { get; set; }
        public DateTime? DelinquencyDate { get; set; }
        public DateTime? UpdatedDelinquencyDate { get; set; }
        public int DisplayOrderNumber { get; set; }
        /// <summary>
        ///   suit Id + "|" + enterpriseId
        /// </summary>
        public string Id { get; set; }
        public bool IsChecked { get; set; }
        public string PaidIndicator { get; set; }
        public string EnterprisePropertyAccountId { get; set; }
        public string SubjurisdictionKey { get; set; }
        public string SubjurisdictionName { get; set; }
        public int TaxYear { get; set; }
        public decimal UpdatedBaseTax { get; set; }
        public decimal UpdatedInterestSinkingTax { get; set; }
        public decimal UpdatedMaintenanceOperationsTax { get; set; }
        public bool IsMobileHome { get; set; }
        public decimal InterestSinkingTax { get; set; }
        public decimal MaintenanceOperationsTax { get; set; }
        public decimal RawBaseTax { get; set; }
        public string DisplayUpdatedDelinquencyDate { get; set; }
        public string DisplayDelinquencyDate { get; set; }
        public string DisplayUpdatedBaseTax { get; set; }
        public string DisplayBaseTax { get; set; }
        public string TaxRecordState { get; set; }
        public string AccountNumber { get; set; }
        public string JurisdictionKey { get; set; }
    }
}