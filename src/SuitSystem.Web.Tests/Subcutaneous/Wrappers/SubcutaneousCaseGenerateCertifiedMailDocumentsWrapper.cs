using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using MvbaMapper;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseGenerateCertifiedMailDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private CertifiedMailGenerationModel _model;

		public SubcutaneousCaseGenerateCertifiedMailDocumentsWrapper(string caseIdentifier, DocumentSelectorModel2 documentSelectorModel)
			: base(caseIdentifier)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousCaseGenerateCertifiedMailDocumentsWrapper GotoGenerationDetails()
        {
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
			_model = SubcutaneousCertifiedMailDocumentGenerationControllerWrapper.Edit(request)
				.MapTo<CertifiedMailGenerationModel>();
			return this;
		}

		public SubcutaneousCaseGenerateCertifiedMailDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousCaseGenerateCertifiedMailDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = _model.MapToRequest<GenerateCertifiedMail.Request>();
			var result = SubcutaneousCertifiedMailDocumentGenerationControllerWrapper.Generate(request, expectedMessage, expectSuccess, expectedStatusCode);
			var nonSuccessListItems = result.DocumentTypeResults
				.Where(x => !x.Alert.IsSuccess())
				.Select(x => x.Alert.Text)
				.Join("|");
			Subcutaneous.ProcessMessages();
			try
			{
				nonSuccessListItems.Length.ShouldBeEqualTo(0, nonSuccessListItems);
			}
			catch(Exception ex)
			{

				throw new ArgumentException("expected message type Success but was Failure with message: Failure: " + nonSuccessListItems, ex);
			}
			return this;
		}

		public SubcutaneousCaseGenerateCertifiedMailDocumentsWrapper Set(Action<CertifiedMailGenerationModel> action)
		{
			action(_model);
			return this;
		}
	}
}