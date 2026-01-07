using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Core.Web.TemplateGeneration.DocumentSelection
{
    public static class DocumentSelectorExtensions
    {
        public static IEnumerable<DocumentType> GetDocumentTypes(this DocumentCategory documentCategory, DocumentSelectionType documentSelectionType)
        {
            if (documentCategory == DocumentCategory.Sales && documentSelectionType != DocumentSelectionType.Sale)
            {
                return new List<DocumentType>
                {
                    DocumentType.OrderOfSale
                };
            }

            return documentCategory.DisplayDocuments.Where(x => x.DisplayOnWeb);
        }
    }
}