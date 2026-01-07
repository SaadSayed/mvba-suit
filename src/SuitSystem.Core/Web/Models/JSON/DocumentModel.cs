namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentModel
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string CreateDate { get; set; }
        public string CreatedBy { get; set; }
        public string Description { get; set; }
        public string DocumentDetails { get; set; }
    }
}