using FluentBrowserAutomation;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Intervenor
{
	[TestFixture]
	public class IntervenorEditPageTests : BaseBrowserTestWithCanChangeLookupDataPermission
	{
		[Test][Retry(2)]
		public void Should_be_able_to_delete_a_client_intervenor()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewIntervenor().AsMvbaClient().Save()
				.UiState(
					x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.DivWithId("deleteModal_btnDelete").IsVisible().IsTrue),
					x => x.DivWithId("deleteModal_btnDelete").Element.FindElement(By.Id("deleteModal_btnDelete_btnConfirm")).ClickAndWaitForAngular(x),
					x => x.is_on_Detail_page<Core.Domain.Case>(),
					x => x.get_success_message_angular("Intervenor was successfully deleted")
				);
		}

		[Test][Retry(2)]
		public void Should_not_be_able_to_delete_an_intervenor_with_non_mvba_client_taxes()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.ReturnToCase()
				.NewIntervenor().UiState(x => x.InputWithLabel("Name: ").SetTo("Non Mvba Client")).Save().ReturnToCase()
				.EditARandomTract()
				.AddNonClientTaxes().Fill("Non Mvba Client", "2010-2012", "1000.00").Save()
				.ReturnToCase()
				.EditARandomIntervenor()
				.UiState(
					x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.DivWithId("deleteModal_btnDelete").IsVisible().IsTrue),
					x => x.DivWithId("deleteModal_btnDelete").Element.FindElement(By.Id("deleteModal_btnDelete_btnConfirm")).ClickAndWaitForAngular(x),
					x => x.get_error_message_angular(DeleteSuitCasePartyByIdAngular.MessageCannotDeleteAsThereAreIntervenorTaxesAssociatedWithIt)
				);
		}
	}
}