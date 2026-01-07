using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{
    public class TractModel : NextPreviousModel, IHaveMessage
    {
        public string AccountNumber { get; set; }
        public string AccountNumberWithLegalDescription { get; set; }
        public string AccountType { get; set; }
        public NonMvbaClientTractModel AddNonMvbaClientTax { get; set; } = new NonMvbaClientTractModel();
        public string AssessedName { get; set; }
        public decimal BaseTax { get; set; }
        public int CaseId { get; set; }
        public string DeedReference { get; set; }
        public bool DisableSelection { get; set; }
        public string GeoNumber { get; set; }
        public string HasNoDefendantsMessage { get; set; }
        public int Id { get; set; }
        public bool IsChecked { get; set; }
        public string IsResale { get; set; }
        public int JurisdictionId { get; set; }
        // [AllowHtml]
        public string LegalDescription { get; set; }
        public decimal? MarketValue { get; set; }
        public List<NonMvbaClientTractModel> NonMvbaClients { get; set; } = new List<NonMvbaClientTractModel>();
        public decimal OtherAmounts { get; set; }
        public string PartyType { get; set; }
        public PriorSaleAngularModel PriorSale { get; set; } = new PriorSaleAngularModel();
        public int SaleId { get; set; }
        public string SaleName { get; set; }
        public string SaleSummary { get; set; }
        public int SaleTractId { get; set; }
        public List<SaleTractModel> SaleTracts { get; set; }
        public string Status { get; set; }
        public int TaxYear { get; set; }
        public AddressModel SitusAddress { get; set; } = new AddressModel();
        public decimal? TotalDue { get; set; }
        public decimal TotalTax { get; set; }
        public List<TractCoPlaintiffModel> TractCoPlaintiffs { get; set; } = new List<TractCoPlaintiffModel>();
        public List<int> TractDefendantIds { get; set; } = new List<int>();
        public List<PropertyAccountModel> TractPropertyAccounts { get; set; } = new List<PropertyAccountModel>();
        public string TractSaleStatus { get; set; }
        public string YearsDue { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool CaseInactive { get; set; }
        public string CaseStatusDescription { get; set; }
        public bool InActive { get; set; }
        public string CaseDetails { get; set; }
        public string MobileHomeNumber { get; set; }
        public string MobileHomeLienType { get; set; }
        public string MobileHomeLienYears { get; set; }
        public string MobileHomeLienTotal { get; set; }
        public List<string> MobileHomeTractIds { get; set; } = new List<string>();
        /// <summary>
        ///     placeholder for DeactivateCaseTractsModel.SelectedTractIds
        /// </summary>
        public int[] SelectedTractIds { get; set; }
        public Message Message { get; set; }
    }
}