using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class CommonServicePartyAngularModel : IHaveValidation, IHaveMessage, IHaveAlert
    {
        public string Description { get; set; }
        public int Id { get; set; }
        public AngularUsAddressModel ServiceAddress { get; set; }
        public string ServiceParty { get; set; }
        public SemanticDropDownListModel ServicePartyType { get; set; } = new SemanticDropDownListModel();
        public bool CanDownloadLabel { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}