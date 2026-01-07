using System;

using FluentBrowserAutomation;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Plaintiff
{
	[TestFixture]
	public class PlaintiffEditPageTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Should_be_able_to_delete_MvbaClient_Plaintiff()
		{
			Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewPlaintiff()
				.UiState(
					x => x.Set("Client:").SelectAnyOptionExcept(ClientType.NonMvbaClient.Description)
				)
				.Save()
				.UiState(
					x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.DivWithId("deleteModal_btnDelete").IsVisible().IsTrue),
					x => x.DivWithId("deleteModal_btnDelete").Element.FindElement(By.Id("deleteModal_btnDelete_btnConfirm")).ClickAndWaitForAngular(x),
					x => x.is_on_Detail_page<Core.Domain.Case>(),
					x => x.get_success_message_angular("Plaintiff was successfully deleted")
					);
		}

		
		[Test][Retry(2)]
		public void Should_be_able_to_delete_NonMvbaClient_Plaintiff()
		{
			Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewPlaintiff()
				.UiState(
					x => x.Set("Client:").SetTo(ClientType.NonMvbaClient.Description),
					x => x.Set("Name:").SetTo("Bob P " + DateTime.Today.DayOfWeek)
				)
				.Save()
				.UiState(
					x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.DivWithId("deleteModal_btnDelete").IsVisible().IsTrue),
					x => x.DivWithId("deleteModal_btnDelete").Element.FindElement(By.Id("deleteModal_btnDelete_btnConfirm")).ClickAndWaitForAngular(x),
					x => x.is_on_Detail_page<Core.Domain.Case>(),
					x => x.get_success_message_angular("Plaintiff was successfully deleted")
				);
		}
	}
}