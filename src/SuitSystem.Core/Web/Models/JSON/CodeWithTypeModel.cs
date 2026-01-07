namespace SuitSystem.Core.Web.Models.JSON
{
    public class CodeWithTypeModel
    {
        public CodeModel Code { get; set; } = new CodeModel();
        public int CodeId { get; set; }
        public string Description { get; set; }
        public EFileTexasModel DocumentType { get; set; }
        public int LegalDocumentId { get; set; }
        public string Type { get; set; }
    }
}