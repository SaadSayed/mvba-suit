namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentTypeModel : IHaveAlert
    {
        public string Key { get; set; }
        public string Text { get; set; }
        public int FilingId { get; set; }
        public string CaseId { get; set; }

        public DropDownListModel DocumentType { get; set; } = new DropDownListModel();
        public Alert Alert { get; set; } = Alert.Success("");
    }
}