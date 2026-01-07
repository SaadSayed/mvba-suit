using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Pages
{
    public class SubcutaneousLegalDocumentsListPageWrapper
    {
        public SubcutaneousLegalDocumentEditPageWrapper Edit(string documentTypeDescription)
        {
            var documentType = DocumentType.GetFor(documentTypeDescription) ?? DocumentType.GetAll().First(x=>x.Description == documentTypeDescription);
            var legalDocument = TestObjects.GetOrCreateLegalDocument(documentType);
            var model = SubcutaneousLegalDocumentsControllerWrapper.Edit(legalDocument.Id.ToString());
            return new SubcutaneousLegalDocumentEditPageWrapper(model);
        }
    }
}