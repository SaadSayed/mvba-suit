using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CommonDefendantAngularModel : IHaveValidation, IHaveMessage, IHaveAlert
    {
        public string Alias { get; set; }
        public SemanticDropDownListModel BusinessIncorporationState { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel BusinessStatus { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel Capacity { get; set; } = new SemanticDropDownListModel();
        public int? CommonServicePartyId { get; set; }
        public SemanticDropDownListModel DefendantType { get; set; } = new SemanticDropDownListModel();
        public string Description { get; set; }
        public int Id { get; set; }
        public string Information { get; set; }
        public string LienReference { get; set; }
        public AngularUsAddressModel MailingAddress { get; set; }
        public string Name { get; set; }
        public AngularPhoneModel Phone { get; set; }
        public SemanticDropDownListModel SecretaryOfStateType { get; set; } = new SemanticDropDownListModel();
        public AngularUsAddressModel ServiceAddress { get; set; }
        public DropDownListModel CommonServiceParty { get; set; } = new DropDownListModel();
        public string ServiceParty { get; set; }
        public SemanticDropDownListModel ServicePartyType { get; set; } = new SemanticDropDownListModel();
        public SemanticDropDownListModel ServiceType { get; set; } = new SemanticDropDownListModel();
        public string SpecialInstructions { get; set; }
        public DefendantRules Rules { get; set; } = new DefendantRules();
        public bool HasMailingAddress { get; set; }
        public bool CanDownloadLabel { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}