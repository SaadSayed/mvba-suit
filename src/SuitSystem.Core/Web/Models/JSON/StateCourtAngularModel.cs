using SuitSystem.Core.Common;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class StateCourtAngularModel : IHaveMessage, IHaveAlert, IHaveValidation
    {
        public MultiSelectModel County { get; set; } = new MultiSelectModel();
        public string CourtNumber { get; set; }
        public SemanticDropDownListModel CourtTypes { get; set; } = new SemanticDropDownListModel();
        public int Id { get; set; }

        public Alert Alert { get; set; } = Alert.Success("");
        public Message Message { get; set; }
        public ValidationModel Validation { get; set; } = new ValidationModel();
        public string ClassName { get; set; }
    }
}