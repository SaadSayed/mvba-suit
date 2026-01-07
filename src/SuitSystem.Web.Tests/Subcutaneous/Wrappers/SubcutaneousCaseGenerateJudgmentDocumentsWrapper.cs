using System;
using System.Linq;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseGenerateJudgmentDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private JudgmentDocumentGenerationModel _model;

		public SubcutaneousCaseGenerateJudgmentDocumentsWrapper(string caseIdentifier, DocumentSelectorModel2 documentSelectorModel)
			: base(caseIdentifier)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousCaseGenerateJudgmentDocumentsWrapper GotoGenerationDetails()
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            var documentGenerationDetailsPageModel = SubcutaneousJudgmentDocumentGenerationControllerWrapper.Edit(request);
			_model = documentGenerationDetailsPageModel.MapToRequest<JudgmentDocumentGenerationModel>();
			_model.OrderedCases = documentGenerationDetailsPageModel.OrderedCases
				.Select(x => new JudgmentCase2
				{
					Id = x.Id
				})
				.ToList();
			return this;
		}

		public SubcutaneousCaseGenerateJudgmentDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousCaseGenerateJudgmentDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			SubcutaneousJudgmentDocumentGenerationControllerWrapper.Generate(_model, expectedMessage, expectSuccess, expectedStatusCode); // implicit

			return this;
		}

		public SubcutaneousCaseGenerateJudgmentDocumentsWrapper Set(Action<JudgmentDocumentGenerationModel> action)
		{
			action(_model);
			return this;
		}
	}
}