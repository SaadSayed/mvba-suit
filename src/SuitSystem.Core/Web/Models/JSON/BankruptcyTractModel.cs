using System.Collections.Generic;

using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyTractModel : NextPreviousModel, IHaveMessage
    {
        public string AccountNumber { get; set; }
        public string AccountNumberWithLegalDescription { get; set; }
        public string AccountType { get; set; }
        public string AssessedName { get; set; }
        public int BankruptcyCaseId { get; set; }
        public List<BankruptcyClaimAngularModel> BankruptcyClaims { get; set; } = new List<BankruptcyClaimAngularModel>();
        public List<PropertyAccountModel> BankruptcyPropertyAccounts { get; set; } = new List<PropertyAccountModel>();
        public decimal BaseTax { get; set; }
        public string GeoNumber { get; set; }
        public int Id { get; set; }
        public bool IsChecked { get; set; }
        public int JurisdictionId { get; set; }
        public string JurisdictionNames { get; set; }
        // [AllowHtml]
        public string LegalDescription { get; set; }
        public AddressModel SitusAddress { get; set; } = new AddressModel();
        public string Status { get; set; }
        public int TaxYear { get; set; }
        public decimal? TotalDue { get; set; }
        public decimal TotalTax { get; set; }
        public string YearsDue { get; set; }
        public int DisplayOrderNumber { get; set; }
        public bool InActive { get; set; }
        public string LastDateOfClaim { get; set; }
        public Message Message { get; set; }
    }
}