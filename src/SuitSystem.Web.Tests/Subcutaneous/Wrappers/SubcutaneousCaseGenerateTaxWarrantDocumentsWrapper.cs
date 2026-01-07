using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using JetBrains.Annotations;

using MvbaMapper;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Actions;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	[UsedImplicitly]
	public class SubcutaneousCaseGenerateTaxWarrantDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private TaxWarrantDocumentGenerationModel _model;

		public SubcutaneousCaseGenerateTaxWarrantDocumentsWrapper(string caseIdentifier, DocumentSelectorModel2 documentSelectorModel)
			: base(caseIdentifier)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousCaseGenerateTaxWarrantDocumentsWrapper GotoGenerationDetails()
		{
            var request = _documentSelectorModel.MapToRequest<GetDocumentGenerationDetailsPageModel.Request>();
            _model = SubcutaneousTaxWarrantDocumentGenerationControllerWrapper.Edit(request)
				.MapTo<TaxWarrantDocumentGenerationModel>();
			return this;
		}

		public SubcutaneousCaseGenerateTaxWarrantDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousCaseGenerateTaxWarrantDocumentsWrapper Generate()
		{
			var result = SubcutaneousTaxWarrantDocumentGenerationControllerWrapper.Generate(_model);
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