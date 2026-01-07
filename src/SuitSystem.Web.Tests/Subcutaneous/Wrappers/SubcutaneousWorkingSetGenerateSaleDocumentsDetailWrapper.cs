using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper : SubcutaneousWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private SaleDocumentGenerationModel _model;

		public SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper(DocumentSelectorModel2 documentSelectorModel)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper GotoGenerationDetails()
		{
            _model = SubcutaneousSaleDocumentGenerationControllerWrapper.Edit(_documentSelectorModel);

			return this;
		}

		public SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper Generate(string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
		{
            var result = SubcutaneousSaleDocumentGenerationControllerWrapper.Generate2(_model, expectedMessage, expectSuccess, expectedStatusCode);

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

		public SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper Set(Action<SaleDocumentGenerationModel> action)
		{
			action(_model);
			return this;
		}
	}
}