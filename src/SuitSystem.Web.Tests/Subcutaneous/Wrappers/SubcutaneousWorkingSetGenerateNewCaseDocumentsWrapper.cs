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
	public class SubcutaneousWorkingSetGenerateNewCaseDocumentsWrapper : SubcutaneousWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private DocumentGenerationRequestModel _model;

		public SubcutaneousWorkingSetGenerateNewCaseDocumentsWrapper(DocumentSelectorModel2 documentSelectorModel)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousWorkingSetGenerateNewCaseDocumentsWrapper GotoGenerationDetails()
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            var editResult = SubcutaneousNewCaseDocumentGenerationControllerWrapper.Edit(request);
            _model = editResult.MapToRequest<DocumentGenerationRequestModel>();
			return this;
		}

		public SubcutaneousWorkingSetGenerateNewCaseDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousWorkingSetGenerateNewCaseDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			var result = SubcutaneousNewCaseDocumentGenerationControllerWrapper.Generate(_model, expectedMessage, expectSuccess, expectedStatusCode);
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
	}
}