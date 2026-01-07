using System.Linq;

using MvbaMapper;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousWorkingSetGenerateJudgmentDocumentsWrapper : SubcutaneousWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private JudgmentDocumentGenerationModel _model;

		public SubcutaneousWorkingSetGenerateJudgmentDocumentsWrapper(DocumentSelectorModel2 documentSelectorModel)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousWorkingSetGenerateJudgmentDocumentsWrapper GotoGenerationDetails()
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            var documentGenerationDetailsPageModel = SubcutaneousJudgmentDocumentGenerationControllerWrapper.Edit(request);
			_model = documentGenerationDetailsPageModel.MapTo<JudgmentDocumentGenerationModel>();
			_model.OrderedCases = documentGenerationDetailsPageModel.OrderedCases.Select(x => x.MapTo<JudgmentCase2>()).ToList();
			return this;
		}

		public SubcutaneousWorkingSetGenerateJudgmentDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousWorkingSetGenerateJudgmentDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
			SubcutaneousJudgmentDocumentGenerationControllerWrapper.Generate(_model, expectedMessage, expectSuccess, expectedStatusCode); // implicit

			return this;
		}
	}
}