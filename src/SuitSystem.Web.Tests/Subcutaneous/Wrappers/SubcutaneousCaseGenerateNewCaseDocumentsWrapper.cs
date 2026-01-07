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
	public class SubcutaneousCaseGenerateNewCaseDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private DocumentGenerationRequestModel _model;

		public SubcutaneousCaseGenerateNewCaseDocumentsWrapper(string caseIdentifier, DocumentSelectorModel2 documentSelectorModel)
			: base(caseIdentifier)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousCaseGenerateNewCaseDocumentsWrapper GotoGenerationDetails()
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            var editResult = SubcutaneousNewCaseDocumentGenerationControllerWrapper.Edit(request);
            _model = editResult.MapToRequest<DocumentGenerationRequestModel>();
			return this;
		}

		public SubcutaneousCaseGenerateNewCaseDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousCaseGenerateNewCaseDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true)
        {
            var result = SubcutaneousNewCaseDocumentGenerationControllerWrapper.Generate(_model, expectedMessage, expectSuccess);
			var nonSuccessListItems = result.DocumentTypeResults
				.Where(x => !x.Alert.IsSuccess())
				.Select(x => x.Alert.Text)
				.Join("|");
			Subcutaneous.ProcessMessages();
			try
			{
				nonSuccessListItems.Length.ShouldBeEqualTo(0, nonSuccessListItems);
			}
#pragma warning disable CS0168
			catch(Exception ex)
#pragma warning restore CS0168
			{
				throw new ArgumentException("expected message type Success but was Failure with message: Failure: " + nonSuccessListItems);
			}
			return this;
		}

		public SubcutaneousCaseGenerateNewCaseDocumentsWrapper Set(Action<DocumentGenerationRequestModel> action)
		{
			action(_model);
			return this;
		}
	}
}