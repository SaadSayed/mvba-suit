using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SelectSettingDocumentCategoryPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SettingWorkingSetWrapper _settingWorkingSetWrapper;

		public SelectSettingDocumentCategoryPageWrapper(IPageWrapper pageWrapper, SettingWorkingSetWrapper settingWorkingSetWrapper)
		{
			_settingWorkingSetWrapper = settingWorkingSetWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		private void PickDocumentCategory(DocumentCategory documentCategory)
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.DropDownListWithId("documentCategory").Select(documentCategory.Description),
				x => x.WaitUntil(z => z.CheckBoxWithNameAndDataAttribute("documentTypes", "value", documentCategory.Documents.First(y => y.DisplayOnWeb).Key)
						.IsVisible().IsTrue, errorMessage: "wait for " + documentCategory.Description + " options to exist"));
		}

		public SettingSelectDocumentsPageWrapper SetList()
		{
			PickDocumentCategory(DocumentCategory.SetList);
			return new SettingSelectDocumentsPageWrapper(this, _settingWorkingSetWrapper);
		}
	}
}