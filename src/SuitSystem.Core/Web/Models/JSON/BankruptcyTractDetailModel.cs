using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyTractDetailModel
    {
        public int Id { get; set; }
        public List<LabelValueAngularModel> Descriptions { get; set; } = new List<LabelValueAngularModel>();
        public string JurisdictionNames { get; set; }
        public string SitusAddress { get; set; }
        public int DisplayOrderNumber { get; set; }
        public string DateOfLastClaim { get; set; }
        public string YearsDue { get; set; }
        public string AssessedName { get; set; }
        public string AccountNumber { get; set; }
        public bool Disabled { get; set; }
        public string LegalDescription { get; set; }
        public string SaleSummary { get; set; }
        public string ReSale { get; set; }
        public string HasNoDefendantsMessage { get; set; }
        public string OtherAmounts { get; set; }
        public string BaseTax { get; set; }
        public string TotalTax { get; set; }
    }
}