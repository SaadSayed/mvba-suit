using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class SetListDocumentsModel
    {
        public List<JudgmentCaseDetailsListModel> CaseDetailsListForEachCase { get; set; } = new List<JudgmentCaseDetailsListModel>();
        public string DocumentCategory { get; set; }
        public string DocumentTypes { get; set; }
        public string County { get; set; }
        public string SetDate { get; set; }
        public string SetTime { get; set; }
        public string Court { get; set; }
        public string DocumentsToGenerate { get; set; }
        public DocumentSelectorModel DocumentSelectorModel { get; set; } = new DocumentSelectorModel();
        public bool IncludeAccountNumbers { get; set; }
    }
}