using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseGenerateSaleDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private SaleDocumentGenerationModel _model;

		public SubcutaneousCaseGenerateSaleDocumentsWrapper(string suitCaseIdentifier, DocumentSelectorModel2 documentSelectorModel)
			: base(suitCaseIdentifier)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousCaseGenerateSaleDocumentsWrapper GotoGenerationDetails()
		{
            var result = SubcutaneousSaleDocumentGenerationControllerWrapper.Edit(_documentSelectorModel);
            _model = result;
			return this;
		}

		public SubcutaneousCaseGenerateSaleDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousCaseGenerateSaleDocumentsWrapper Generate(string expectedMessage = null, bool expectSuccess = true)
		{
			var result = SubcutaneousSaleDocumentGenerationControllerWrapper.Generate2(_model, expectedMessage, expectSuccess);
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

		public SubcutaneousCaseGenerateSaleDocumentsWrapper Set(Action<SaleDocumentGenerationModel> action)
		{
			action(_model);
			return this;
		}
	}
}