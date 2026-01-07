using System;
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
	public class SubcutaneousCaseGenerateSuitMiscellaneousDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private DocumentGenerationRequestModel _model;

		public SubcutaneousCaseGenerateSuitMiscellaneousDocumentsWrapper(string caseIdentifier, DocumentSelectorModel2 documentSelectorModel)
			: base(caseIdentifier)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousCaseGenerateSuitMiscellaneousDocumentsWrapper GotoGenerationDetails(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            var editResult = SubcutaneousMiscellaneousDocumentGenerationControllerWrapper.Edit(request, expectedMessage, expectSuccess, expectedStatusCode);
            _model = editResult.MapToRequest<DocumentGenerationRequestModel>();
			return this;
		}

		public SubcutaneousCaseGenerateSuitMiscellaneousDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousCaseGenerateSuitMiscellaneousDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			var result = SubcutaneousMiscellaneousDocumentGenerationControllerWrapper.Generate(_model, expectedMessage, expectSuccess, expectedStatusCode);
			var nonSuccessListItems = result.DocumentTypeResults
				.Where(x => !x.Alert.IsSuccess())
				.Select(x => x.Alert.Text)
				.Join("|");
			Subcutaneous.ProcessMessages();
			try
			{
				nonSuccessListItems.Length.ShouldBeEqualTo(0, nonSuccessListItems);
			}
			catch
			{

				throw new ArgumentException("expected message type Success but was Failure with message: Failure: " + nonSuccessListItems);
			}
			return this;
		}

		public SubcutaneousCaseGenerateSuitMiscellaneousDocumentsWrapper Set(Action<DocumentGenerationRequestModel> action)
		{
			action(_model);
			return this;
		}
	}
}