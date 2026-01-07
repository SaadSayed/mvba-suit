using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions.Bankruptcy;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private BankruptcyDocumentGenerationAngularModel _documentGenerationModel;

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsWrapper(SubcutaneousBankruptcyCaseWrapper caseWrapper, DocumentSelectorModel2 documentSelectorModel)
			: base(caseWrapper)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsDetailWrapper GotoGenerationDetails()
		{
            var request = new GetBankruptcyDocumentGenerationAngularModel.Request
            {
                DocumentCategory = _documentSelectorModel.DocumentCategory,
                EntityId = _documentSelectorModel.EntityId.ToString(),
                EntityType = _documentSelectorModel.EntityType,
                DocumentTypes = _documentSelectorModel.DocumentTypes
            };

            _documentGenerationModel = SubcutaneousBankruptcyDocumentGenerationControllerWrapper.Edit(request);
			return new SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsDetailWrapper(_documentGenerationModel, BankruptcyCaseWrapper);
		}

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}
	}
}