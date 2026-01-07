using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousWorkingSetGenerateDocumentsWrapper : SubcutaneousWrapperBase
	{
		private readonly int _workingSetId;
		private readonly IList<string> _selectedCaseIds;
		private readonly DocumentCategoriesModel _documentCategoriesModel;
		private DocumentSelectorModel2 _documentSelectorModel;
	
		public SubcutaneousWorkingSetGenerateDocumentsWrapper(int workingSetId, IList<string> selectedCaseIds, DocumentCategoriesModel documentCategoriesModel)
		{
			_workingSetId = workingSetId;
			_selectedCaseIds = selectedCaseIds;
			_documentCategoriesModel = documentCategoriesModel;
		}

		private DocumentSelectorModel2 GetModel()
		{
			var model = new DocumentSelectorModel2
			{
				DocumentCategory = _documentCategoriesModel.DocumentCategory.SelectedValue?.Key,
				DocumentTypes = new List<string>(),
				EntityId = _workingSetId,
				EntityType = DocumentSelectionType.CaseSet.Key,
				SelectedItems = _selectedCaseIds
			};
			return model;
		}

		public SubcutaneousWorkingSetGenerateDismissalsAndReleasesDocumentsWrapper SelectDismissalsAndReleases()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.DismissalsAndReleases);
			_documentSelectorModel = GetModel();
			return new SubcutaneousWorkingSetGenerateDismissalsAndReleasesDocumentsWrapper(_documentSelectorModel);
		}

		public SubcutaneousWorkingSetGenerateJudgmentDocumentsWrapper SelectJudgment()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.Judgments);
			_documentSelectorModel = GetModel();
			return new SubcutaneousWorkingSetGenerateJudgmentDocumentsWrapper(_documentSelectorModel);
		}

		public SubcutaneousWorkingSetGenerateNewCaseDocumentsWrapper SelectNewCase()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.NewCases);
			_documentSelectorModel = GetModel();
			return new SubcutaneousWorkingSetGenerateNewCaseDocumentsWrapper(_documentSelectorModel);
		}

		public SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper SelectSale()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.Sales);
			_documentSelectorModel = GetModel();
			return new SubcutaneousWorkingSetGenerateSaleDocumentsDetailWrapper(_documentSelectorModel);
		}

		public SubcutaneousWorkingSetGenerateSuitLetterDocumentsWrapper SelectSuitLetter()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.SuitLetters);
			_documentSelectorModel = GetModel();
			return new SubcutaneousWorkingSetGenerateSuitLetterDocumentsWrapper(_documentSelectorModel);
		}
	}
}