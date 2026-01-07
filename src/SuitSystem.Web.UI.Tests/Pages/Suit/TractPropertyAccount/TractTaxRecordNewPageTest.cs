using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.TractPropertyAccount
{
	[TestFixture]
	public class TractTaxRecordNewPageTest : BrowserTestBase
	{
		[Test][Retry(2)]
		public void AddTaxRecord()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.UiState(
					x => x.InputWithId("addTaxYear").SetTo(new Random().Next(Core.Constants.Years.MinDateYear, Core.Constants.Years.MaxDateYear).ToString()),
					x => SuitTractPropertyAccountEditPageWrapper.Controls.AddTaxYear(x).Click()
				)
				.UiState(
					x => x.TextBoxWithId("addBaseTax_0").SetTo("121"),
					x => SuitTractPropertyAccountEditPageWrapper.Controls.Save(x).Click(),
					x => x.is_on_Edit_Tract_Property_Account_page(),
					x => x.get_success_message_angular("Property Account was successfully saved.")
				);
		}

		[Test][Retry(2)]
		public void Given_a_tax_year_greater_than_the_max__should_display_an_error_message()
		{
			Start.OnHomePage()
				.Suits()
				.CreateNewCase()
				.FillMinimalFields()
				.Save()
				.ReturnToCaseDetail()
				.NewTract()
				.FillMinimalFields()
				.Save()
				.AddNew_PropertyAccount()
				.FillMinimalFields()
				.Save()
				.UiState(
					x => x.TextBoxWithId("addTaxYear").SetTo("20121"),
					x => x.NavigationControlWithId("add_newTax").Element.GetAttribute("disabled").Contains("true").ShouldBeTrue());
		}

		[Test][Retry(2)]
		public void Given_specific_tax_record_delete_X_is_clicked__should_delete_the_related_tax_record()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.AddTaxRecordsForYear("2013")
				.UiState(
					x => x.TextBoxWithId("addBaseTax_0").SetTo("121"),
					x => SuitTractPropertyAccountEditPageWrapper.Controls.Save(x).Click(),
					x => x.get_success_message_angular("Property Account was successfully saved."),
					x => x.NavigationControlWithId("edit_taxRecords").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.NavigationControlWithId("delete_all_taxes").Exists().IsTrue, errorMessage: "wait for delete tax record total to exist")
				)
				.UiState(x => x.NavigationControlWithId("delete_tax_0").ClickAndWaitForAngular(),
					x =>
					{
						if (x.DivWithId("deleteModal_delete_tax_0").IsNotVisible())
						{
							x.RefreshPage();
							x.NavigationControlWithId("edit_taxRecords").ClickAndWaitForAngular();
							x.WaitUntil(y => y.NavigationControlWithId("delete_all_taxes").Exists().IsTrue, errorMessage: "wait for delete tax record total to exist");
							x.NavigationControlWithId("delete_tax_0").ClickAndWaitForAngular();
							x.WaitUntil(y => y.DivWithId("deleteModal_delete_tax_0").IsVisible().IsTrue);
						}
					},
					x => x.DivWithId("deleteModal_delete_tax_0").Element.FindElement(By.Id("deleteModal_delete_tax_0_btnConfirm")).ClickAndWaitForAngular(x),
					x => x.get_success_message_angular("Tax Record was successfully deleted."),
					x => x.DivWithId("no_tax_records_message").ShouldBeVisible()
				);
		}

		[Test][Retry(2)]
		public void Given_total_delete_X_is_clicked__should_delete_the_related_tax_records()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.AddTaxRecordsForYear("2013")
				.UiState(
					x => x.TextBoxWithId("addBaseTax_0").SetTo("121"),
					x => SuitTractPropertyAccountEditPageWrapper.Controls.Save(x).Click(),
					x => x.get_success_message_angular("Property Account was successfully saved."),
					x => x.NavigationControlWithId("edit_taxRecords").ClickAndWaitForAngular(),
					x => x.WaitUntil(y => y.NavigationControlWithId("delete_all_taxes").Exists().IsTrue, errorMessage: "wait for delete tax record total to exist")
				)
				.UiState(x => x.NavigationControlWithId("delete_all_taxes").ClickAndWaitForAngular(),
					x =>
					{
						if (x.DivWithId("deleteModal_delete_all_taxes").IsNotVisible())
						{
							x.RefreshPage();
							x.NavigationControlWithId("edit_taxRecords").ClickAndWaitForAngular();
							x.WaitUntil(y => y.NavigationControlWithId("delete_all_taxes").Exists().IsTrue, errorMessage:"wait for delete tax record total to exist");
							x.NavigationControlWithId("delete_all_taxes").ClickAndWaitForAngular();
							x.WaitUntil(y=>y.DivWithId("deleteModal_delete_all_taxes").IsVisible().IsTrue);
						}
					},
					x => x.DivWithId("deleteModal_delete_all_taxes").Element.FindElement(By.Id("deleteModal_delete_all_taxes_btnConfirm")).ClickAndWaitForAngular(x),
					x => x.WaitUntil(y => !(y.get_success_message_angular("Tract Tax Records successfully deleted.") is null), errorMessage: "wait for delete success message"),
					x => x.DivWithId("no_tax_records_message").ShouldBeVisible()
				);
		}

		[Test][Retry(2)]
		public void Given_year_total_delete_X_is_clicked__should_delete_the_related_tax_records()
		{
			Start.WithANewSuit_click_Create_Case()
				.FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save()
				.AddTaxRecordsForYear("2013")
				.UiState(
					x => x.TextBoxWithId("addBaseTax_0").SetTo("121"),
					x => SuitTractPropertyAccountEditPageWrapper.Controls.Save(x).Click(),
					x => x.get_success_message_angular("Property Account was successfully saved."),
					x => SuitTractPropertyAccountEditPageWrapper.Controls.EditTaxRecords(x).Click(),
					x => x.WaitUntil(y => SuitTractPropertyAccountEditPageWrapper.Controls.DeleteAllTaxes(y).Exists().IsTrue, errorMessage: "wait for delete tax record total to exist")
				)
				.UiState(
					x => x.NavigationControlWithId("delete_tax_2013").ClickAndWaitForAngular(),
					x =>
					{
						for (var i = 0; i < 3; i++)
						{
							if (x.DivWithId("deleteModal_delete_tax_2013").IsNotVisible())
							{
								x.RefreshPage();
                                SuitTractPropertyAccountEditPageWrapper.Controls.EditTaxRecords(x).Click();
								x.WaitUntil(y => y.NavigationControlWithId("delete_tax_2013").Exists().IsTrue, errorMessage:"wait for delete 2013 tax records to exist");
								x.NavigationControlWithId("delete_tax_2013").ClickAndWaitForAngular();
								x.WaitUntil(y => y.DivWithId("deleteModal_delete_tax_2013").IsVisible().IsTrue);
							}
						}
					},
					x => x.DivWithId("deleteModal_delete_tax_2013").Element.FindElement(By.Id("deleteModal_delete_tax_2013_btnConfirm")).ClickAndWaitForAngular(x),
					x => x.get_success_message_angular("Tract Tax Records for Tax Year 2013 successfully deleted."),
					x => x.TextBoxes().Where(y => y.IsVisible().IsTrue).All(y => !y.HasTextValue("121.00")).ShouldBeTrue()
				);
		}
	}
}