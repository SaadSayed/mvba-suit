using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MvbaMapper;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousWorkingSetGenerateSuitLetterDocumentsWrapper : SubcutaneousWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private LetterDocumentGenerationModel _model;

		public SubcutaneousWorkingSetGenerateSuitLetterDocumentsWrapper(DocumentSelectorModel2 documentSelectorModel)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousWorkingSetGenerateSuitLetterDocumentsWrapper GotoGenerationDetails()
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            _model = SubcutaneousLetterDocumentGenerationControllerWrapper.Edit(request)
				.MapTo<LetterDocumentGenerationModel>();
			return this;
		}

		public SubcutaneousWorkingSetGenerateSuitLetterDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousWorkingSetGenerateSuitLetterDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousLetterDocumentGenerationControllerWrapper.Generate(_model, expectedMessage, expectSuccess, expectedStatusCode);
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