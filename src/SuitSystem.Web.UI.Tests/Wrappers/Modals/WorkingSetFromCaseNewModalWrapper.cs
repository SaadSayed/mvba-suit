using System;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class WorkingSetFromCaseNewModalWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SuitCaseDetailPageWrapper _suitCaseDetailPageWrapper;

		public WorkingSetFromCaseNewModalWrapper(IPageWrapper pageWrapper, SuitCaseDetailPageWrapper suitCaseDetailPageWrapper = null)
		{
			_suitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
			SetName(Guid.NewGuid().ToString());
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SuitCaseDetailPageWrapper Save()
		{
			this.UiState(x => x.ButtonWithText("Add").ClickAndWaitForAngular(),
				x => x.get_success_message_angular("Working Set was successfully saved."));
			return _suitCaseDetailPageWrapper;
		}

		public WorkingSetFromCaseNewModalWrapper SetName(string name)
		{
			this.UiState(x => x.InputWithId("workingSetsMenuModel_WorkingSetModel_Name").SetTo(name));
			return this;
		}
	}
}