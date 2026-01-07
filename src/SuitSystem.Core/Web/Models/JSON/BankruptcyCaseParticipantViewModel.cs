using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyCaseParticipantViewModel
    {
        public string Name { get; set; }
        public string SSN { get; set; }
        public string CorporateTaxId { get; set; }
        public string ParticipantType { get; set; }
        public AddressDetailsModel Address { get; set; }
        public List<string> OtherNames { get; set; } = new List<string>();
        public List<BankruptcyAttorneyDetailsModel> RemainingAttorneys { get; set; } = new List<BankruptcyAttorneyDetailsModel>();
        public BankruptcyAttorneyDetailsModel Attorney { get; set; } = new BankruptcyAttorneyDetailsModel();
        public bool HasAttorney { get; set; }
        public int Id { get; set; }
        public string ServiceType { get; set; }
        public string Phone { get; set; }
        public string Fax { get; set; }
        public bool IsDebtor { get; set; }
    }
}