using System;
using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousBankruptcyCaseGenerateDocumentsWrapper : SubcutaneousBankruptcyCaseWrapperBase
	{
		private string _bankruptcyCaseId { get; }
		private readonly DocumentCategoriesModel _documentCategoriesModel;

		public SubcutaneousBankruptcyCaseGenerateDocumentsWrapper(SubcutaneousBankruptcyCaseWrapper caseWrapper, string bankruptcyCaseId, DocumentCategoriesModel documentCategoriesModel)
			: base(caseWrapper)
		{
			_bankruptcyCaseId = bankruptcyCaseId;
			_documentCategoriesModel = documentCategoriesModel;
		}

		public SubcutaneousBankruptcyCaseGenerateClaimsDocumentsWrapper SelectClaims()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.BankruptcyClaims);
			return new SubcutaneousBankruptcyCaseGenerateClaimsDocumentsWrapper(BankruptcyCaseWrapper, GetModel());
		}

		public SubcutaneousBankruptcyCaseGenerateClientLettersDocumentsWrapper SelectClientLetters()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.BankruptcyClientLetters);
			return new SubcutaneousBankruptcyCaseGenerateClientLettersDocumentsWrapper(BankruptcyCaseWrapper, GetModel());
		}

		public SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsWrapper SelectObjectionsAndMotions()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.BankruptcyObjectionsAndMotions);
			return new SubcutaneousBankruptcyCaseGenerateObjectionsAndMotionsDocumentsWrapper(BankruptcyCaseWrapper, GetModel());
		}

		private DocumentSelectorModel2 GetModel()
		{
			var model = new DocumentSelectorModel2
			{
				DocumentCategory = _documentCategoriesModel.DocumentCategory.SelectedValue?.Key,
				DocumentTypes = new List<string>(),
				EntityId = _bankruptcyCaseId.ToInt32(),
				EntityType = DocumentSelectionType.BankruptcyCase.Key
			};
			return model;
		}
	}
}