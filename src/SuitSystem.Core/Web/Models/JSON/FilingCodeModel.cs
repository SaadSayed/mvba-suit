using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class FilingCodeModel
    {
        public Alert Alert { get; set; } = Alert.Success("");
        public CodeModel Code { get; set; } = new CodeModel();
        public EFileTexasModel DocumentType { get; set; } = new EFileTexasModel();
        public KeyValue County { get; set; } = new KeyValue();
        public KeyValue StateCourt { get; set; }
        public string Description { get; set; }
        public string CourtCode { get; set; }
        public int LegalDocumentId { get; set; }
        public List<CodeModel> Values { get; set; } = new List<CodeModel>();
    }
}