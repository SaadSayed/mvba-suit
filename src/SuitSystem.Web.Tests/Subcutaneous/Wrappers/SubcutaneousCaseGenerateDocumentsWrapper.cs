using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousCaseGenerateDocumentsWrapper : SubcutaneousCaseWrapperBase
	{
		private readonly string _suitCaseIdentifier;
		private readonly DocumentCategoriesModel _documentCategoriesModel;
		private DocumentSelectorModel2 _documentSelectorModel;

		public SubcutaneousCaseGenerateDocumentsWrapper(string suitCaseIdentifier, DocumentCategoriesModel documentCategoriesModel) :base(suitCaseIdentifier)
		{
			_suitCaseIdentifier = suitCaseIdentifier;
			_documentCategoriesModel = documentCategoriesModel;
		}

		public SubcutaneousCaseGenerateSaleDocumentsWrapper SelectSale()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.Sales);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateSaleDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateCauseListDocumentsWrapper SelectCauseList()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.CauseList);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateCauseListDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper SelectDismissalsAndReleases()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.DismissalsAndReleases);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateDismissalsAndReleasesDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateJudgmentDocumentsWrapper SelectJudgment()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.Judgments);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateJudgmentDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateTaxWarrantDocumentsWrapper SelectTaxWarrant()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.TaxWarrants);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateTaxWarrantDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateNewCaseDocumentsWrapper SelectNewCase()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.NewCases);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateNewCaseDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGeneratePreSuitLetterDocumentsWrapper SelectPreSuitLetter()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.PreSuitLetters);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGeneratePreSuitLetterDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateSuitLetterDocumentsWrapper SelectSuitLetter()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.SuitLetters);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateSuitLetterDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateSuitMiscellaneousDocumentsWrapper SelectSuitMiscellaneous()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.Miscellaneous);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateSuitMiscellaneousDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateCertifiedMailDocumentsWrapper SelectCertifiedMail()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.CertifiedMail);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateCertifiedMailDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		public SubcutaneousCaseGenerateNoticeOfTrialDocumentsWrapper SelectNoticeOfTrial()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.NoticeOfTrial);
			_documentSelectorModel = GetModel();
			return new SubcutaneousCaseGenerateNoticeOfTrialDocumentsWrapper(_suitCaseIdentifier, _documentSelectorModel);
		}

		private DocumentSelectorModel2 GetModel()
		{
			var model = new DocumentSelectorModel2
			{
				DocumentCategory = _documentCategoriesModel.DocumentCategory.SelectedValue?.Key,
				DocumentTypes = new List<string>(),
				EntityId = int.Parse(CaseIdentifier),
				EntityType = DocumentSelectionType.Case.Key
			};
			return model;
		}
	}
}