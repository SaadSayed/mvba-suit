using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseGenerateCauseListDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private CauseListDocumentGenerationModel _model;

		public SubcutaneousCaseGenerateCauseListDocumentsWrapper(string caseIdentifier, DocumentSelectorModel2 documentSelectorModel)
			: base(caseIdentifier)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousCaseGenerateCauseListDocumentsWrapper GotoGenerationDetails()
        {
            var request = _documentSelectorModel.MapToRequest<GetCauseListDocumentGenerationModel.Request>();
            _model = SubcutaneousCauseListDocumentGenerationControllerWrapper.Edit(request);
			return this;
		}

		public SubcutaneousCaseGenerateCauseListDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousCaseGenerateCauseListDocumentsWrapper Generate()
        {
            var request = _model.MapToRequest<GenerateCauseList.Request>();
			var result = SubcutaneousCauseListDocumentGenerationControllerWrapper.Generate(request);
			var nonSuccessListItems = result.DocumentTypeResults
				.Where(x => !x.Alert.IsSuccess())
				.Select(x => x.Alert.Text)
				.Join("|");
			Subcutaneous.ProcessMessages();
			nonSuccessListItems.Length.ShouldBeEqualTo(0, nonSuccessListItems);
			return this;
		}
	}
}