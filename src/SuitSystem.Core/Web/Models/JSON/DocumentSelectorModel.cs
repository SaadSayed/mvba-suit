using System.Collections.Generic;

namespace SuitSystem.Core.Web.Models.JSON
{

    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
    public class DocumentSelectorModel : IHaveAlert
    {
        public string ContinueAction { get; set; }
        public int CurrentCase { get; set; }

        public string DocumentCategory { get; set; }
        public string DocumentSelectionType { get; set; }
        public IList<string> DocumentTypes { get; set; } = new List<string>();
        public IList<DocumentTypeModel> DocumentTypesForDocumentCategory { get; set; } = new List<DocumentTypeModel>();
        public string Id { get; set; }
        public int NextCaseInWorkingSet { get; set; }
        public string Referrer { get; set; }
        public int ShowNextCaseButton { get; set; }
        public bool ShowReturnToReferrer { get; set; }
        public bool ShowSelectDocuments { get; set; }
        public IList<int> WorkingSetCaseIds { get; set; } = new List<int>();
        public int WorkingSetId { get; set; }
        public Alert Alert { get; set; } = Alert.Success("");
    }
}