namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class AddDocumentModel
    {
        public bool CanAdd { get; set; }
        public string Name { get; set; }
        public string AddName { get; set; }
        public string EFileTexasDocumentType { get; set; }
        public string FilingComponentCode { get; set; }
        public int FilingId { get; set; }
    }
}