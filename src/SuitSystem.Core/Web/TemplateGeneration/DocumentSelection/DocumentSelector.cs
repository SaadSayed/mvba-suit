using System.Collections.Generic;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentSelection
{
    public class DocumentSelector
    {
        public BankruptcyCase BankruptcyCase { get; set; } = new BankruptcyCase();
        public Case Case { get; set; } = new Case();
        public DocumentCategory DefaultDocumentCategory { get; set; }

        public DocumentSelectionType DocumentSelection { get; set; }
        public DocumentSelectionReferrerType DocumentSelectionReferrer { get; set; }
        public List<DocumentType> DocumentTypes { get; set; } = new List<DocumentType>();
        public int Id { get; set; }
        public Case NextCase { get; set; } = new Case();
        public List<Case> OrderedCases { get; set; } = new List<Case>();
        public bool ShowReturnToReferrer { get; set; }
        public bool ShowSelectDocuments { get; set; }
        public int WorkingSetId { get; set; }
    }
}