using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousWorkingSetGenerateSetListDocumentsWrapper : SubcutaneousWrapperBase
	{
		private readonly DocumentSelectorModel2 _documentSelectorModel;
		private SetListDocumentGenerationModel _model;

		public SubcutaneousWorkingSetGenerateSetListDocumentsWrapper(DocumentSelectorModel2 documentSelectorModel)
		{
			_documentSelectorModel = documentSelectorModel;
		}

		public SubcutaneousWorkingSetGenerateSetListDocumentsWrapper GotoGenerationDetails()
        {
            _model = SubcutaneousSetListDocumentGenerationControllerWrapper.Edit(_documentSelectorModel);
			return this;
		}

		public SubcutaneousWorkingSetGenerateSetListDocumentsWrapper Select(DocumentType documentType)
		{
			_documentSelectorModel.DocumentTypes.Add(documentType.Key);
			return this;
		}

		public SubcutaneousWorkingSetGenerateSetListDocumentsWrapper Generate()
		{
			var result = SubcutaneousSetListDocumentGenerationControllerWrapper.Generate(_model);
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
            catch(Exception exception)
#pragma warning restore CS0168
            {
				throw new ArgumentException("expected message type Success but was Failure with message: Failure: " + nonSuccessListItems);
			}

			return this;
		}
	}
}