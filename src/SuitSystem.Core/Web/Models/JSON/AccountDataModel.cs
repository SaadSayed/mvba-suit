using System;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AccountDataModel
    {
        public string AccountNumber { get; set; }
        public KeyValue AddressType { get; set; }
        public string AssessedName { get; set; }
        public bool IsForAPersonalPropertyAccount { get; set; }
        public string GeoNumber { get; set; }
        public string LegalDescription { get; set; }
        public AngularUsAddressModel OwnerAddress { get; set; } = new AngularUsAddressModel();
        public DateTime? ReturnDate { get; set; }
        public EnterprisePropertyRequestModel Request { get; set; } = new EnterprisePropertyRequestModel();
        public SemanticDropDownListModel PropertyType { get; set; } = new SemanticDropDownListModel();
        public string JurisdictionKey { get; set; }
        public DateTime? EffectiveDate { get; set; }
    }
}