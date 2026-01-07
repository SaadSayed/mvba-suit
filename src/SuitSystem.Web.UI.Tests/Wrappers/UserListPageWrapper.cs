using System.Linq;

using FluentBrowserAutomation;

using OpenQA.Selenium;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class UserListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public UserListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public UserEditPageWrapper EditFirstUser()
		{
			this.UiState(x =>
			{
				x.ListWithId("lstUsers").Rows().First().Element.FindElement(By.ClassName("link")).ClickAndWaitForAngular(x);
				x.WaitForSpinnerToHide();
				x.WaitForPendingRequests();
			});
			return new UserEditPageWrapper(this);
		}

		public UserEditPageWrapper EditUserWithId(User user)
		{
			// searchByUserName
			this.UiState(x =>
			{
				x.TextBoxWithId("searchByUserName").SetTo(user.DisplayName);
				x.WaitForPendingRequests();
				x.ListWithId("lstUsers").RowWithId(BrowserTestBase.GetListItemId(user.Id)).ClickAndWaitForAngular();
				x.WaitForSpinnerToHide();
				x.WaitForPendingRequests();
			});
			return new UserEditPageWrapper(this);
		}
	}
}