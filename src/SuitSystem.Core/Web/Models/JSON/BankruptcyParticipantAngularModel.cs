using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class BankruptcyParticipantAngularModel : NavigationAngularModel, IHaveAlert, IHaveValidation
    {
        public int Id { get; set; }
        public int BankruptcyCaseId { get; set; }
        public string CustomParticipantType { get; set; }
        public string Name { get; set; }
        public string SSN { get; set; }
        public string CorporateTaxId { get; set; }
        public string Email { get; set; }
        public string AKAs { get; set; }
        public string FKAs { get; set; }
        public bool IsProSe { get; set; }
        public AngularUsAddressModel Address { get; set; } = new AngularUsAddressModel();
        public SemanticDropDownListModel ParticipantType { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel ServiceType { get; set; } = new SemanticDropDownListModel();
        public DropDownListModel CommonBankruptcyTrustee { get; set; } = new DropDownListModel();
        public List<KeyValue> Attorneys { get; set; } = new List<KeyValue>();
        public AngularPhoneModel Fax { get; set; } = new AngularPhoneModel();
        public AngularPhoneModel Phone { get; set; } = new AngularPhoneModel();
        public ParticipantRules Rules { get; set; } = new ParticipantRules();
        public Alert Alert { get; set; } = Alert.Success("");
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}