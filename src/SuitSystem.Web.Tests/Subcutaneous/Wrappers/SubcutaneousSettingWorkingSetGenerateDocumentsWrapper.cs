using System.Collections.Generic;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.Converters.DropDownLists;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Core.Web.Models.JSON.DocumentGenerationModel;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers
{
	public class SubcutaneousSettingWorkingSetGenerateDocumentsWrapper : SubcutaneousWrapperBase
	{
		private readonly int _settingId;
		private readonly DocumentCategoriesModel _documentCategoriesModel;
		private DocumentSelectorModel2 _documentSelectorModel;

		public SubcutaneousSettingWorkingSetGenerateDocumentsWrapper(int settingId, DocumentCategoriesModel documentCategoriesModel)
		{
			_settingId = settingId;
			_documentCategoriesModel = documentCategoriesModel;
		}

		public SubcutaneousWorkingSetGenerateSetListDocumentsWrapper SelectSetList()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.SetList);
			_documentSelectorModel = GetModel();
			return new SubcutaneousWorkingSetGenerateSetListDocumentsWrapper(_documentSelectorModel);
		}

		public SubcutaneousWorkingSetGenerateNoticeOfTrialDocumentsWrapper SelectNoticeOfTrial()
		{
			_documentCategoriesModel.DocumentCategory.SelectedValue = DocumentCategoriesDropDownList.GetItem(DocumentCategory.NoticeOfTrial);
			_documentSelectorModel = GetModel();
			return new SubcutaneousWorkingSetGenerateNoticeOfTrialDocumentsWrapper(_documentSelectorModel);
		}

		private DocumentSelectorModel2 GetModel()
		{
			var model = new DocumentSelectorModel2
			{
				DocumentCategory = _documentCategoriesModel.DocumentCategory.SelectedValue?.Key,
				DocumentTypes = new List<string>(),
				EntityId = _settingId,
				EntityType = DocumentSelectionType.Setting.Key
			};
			return model;
		}
	}
}