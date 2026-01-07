using System.Collections.Generic;

using SuitSystem.Core.Models;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class LegalDocumentConfigureModel : IHaveAlert
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public KeyValue FilingType { get; set; }
        public KeyValue DocumentType { get; set; }
        public List<FilingCodeModel> SuitFilingCodes { get; set; } = new List<FilingCodeModel>();
        public List<FilingCodeModel> TaxWarrantFilingCodes { get; set; } = new List<FilingCodeModel>();
        public bool IsSubsequent { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}