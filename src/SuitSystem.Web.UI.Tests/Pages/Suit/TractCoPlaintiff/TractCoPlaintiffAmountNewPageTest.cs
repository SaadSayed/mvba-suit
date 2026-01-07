using System;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.TractCoPlaintiff
{
	[UsedImplicitly]
	public class TractCoPlaintiffAmountNewPageTest
	{
		[TestFixture]
		public class When_asked_to_delete_a_year_subtotal : BaseBrowserTestWithCanChangeLookupDataPermission
		{
            private readonly string _commonCoPlaintiffName = Guid.NewGuid().ToString();

			protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                MenuWrapper.CreateCommonCoPlaintiff(_commonCoPlaintiffName, "Anderson");
            }


            [Test][Retry(2)]
			public void Given_year_total_delete_X_is_clicked__should_delete_the_related_tax_records()
			{
				Start.OnHomePage()
                    .Suits().CreateNewCase().FillMinimalFieldsWithCounty("Anderson")
					.Save()
					.ReturnToCaseDetail()
					.NewCoPlaintiff()
					.UiState(
						x => x.DropDownListWithLabel("Co-Plaintiff:").SetTo(_commonCoPlaintiffName),
						x => x.WaitForSpinnerToHide()
					)
					.Save()
					.ReturnToCase()
					.NewTract()
					.UiState(
	                    x => x.WaitForSpinnerToHide(),
						x => x.Set("Account Number:").SetTo("280155000037001")
					)
					.Save()
					.AddNew_CoPlaintiff()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Set("Account Number:").SetTo(Guid.NewGuid().ToString()),
						x => x.Set("Co Plaintiff:").SetTo(_commonCoPlaintiffName)
					)
					.Save()
					.AddCoPlaintiffAmountsForYear("2013")
					.UiState(
						x => x.TextBoxWithId("addBaseAmount_0").SetTo("121"),
						x => SuitTractCoPlaintiffEditPageWrapper.Controls.Save(x).Click(),
						x => x.WaitUntil(y => !(y.get_success_message_angular("Co-Plaintiff with amounts was successfully saved.") is null), errorMessage:"wait for save Co-Plaintiff success message")
					)
					.UiState(
						x => SuitTractCoPlaintiffEditPageWrapper.Controls.EditAmounts(x).Click(),
						x => x.NavigationControlWithId("delete_amount_2013").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.DivWithId("deleteModal_delete_amount_2013").IsVisible().IsTrue),
						x => x.DivWithId("deleteModal_delete_amount_2013").Element.FindElement(By.Id("deleteModal_delete_amount_2013_btnConfirm")).ClickAndWaitForAngular(x),
						x => x.WaitUntil(y => !(y.get_success_message_angular("Tract co-plaintiff amounts for Tax Year 2013 successfully deleted.") is null), errorMessage:"wait for delete Tract co-plaintiff amounts success"),
						x => x.TextBoxes().Where(y => y.IsVisible().IsTrue).All(y => !y.HasTextValue("121.00")).ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Should_be_able_to_add_a_co_plaintiff_amount_containing_a_comma()
			{
				Start.OnHomePage()
                    .Suits().CreateNewCase().FillMinimalFieldsWithCounty("Anderson")
					.Save()
					.ReturnToCaseDetail()
					.NewCoPlaintiff()
					.UiState(
						x => x.DropDownListWithLabel("Co-Plaintiff:").SetTo(_commonCoPlaintiffName),
						x => x.WaitForSpinnerToHide()
					)
					.Save()
					.ReturnToCase()
					.NewTract()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Set("Account Number:").SetTo("280155000037001")
					)
					.Save()
					.AddNew_CoPlaintiff()
					.UiState(
	                    x => x.WaitForSpinnerToHide(),
						x => x.Set("Account Number:").SetTo(Guid.NewGuid().ToString()),
						x => x.Set("Co Plaintiff:").SetTo(_commonCoPlaintiffName)
					)
					.Save()
					.AddCoPlaintiffAmountsForYear("2013")
					.UiState(
						x => x.TextBoxWithId("addBaseAmount_0").SetTo("1,211"),
						x => SuitTractCoPlaintiffEditPageWrapper.Controls.Save(x).Click(),
						x => x.WaitUntil(y => !(y.get_success_message_angular("Co-Plaintiff with amounts was successfully saved.") is null), errorMessage:"wait for save Co-Plaintiff success message"),
						x => x.SpanWithId("baseAmount_0").ShouldContainText("1,211.00")
					);
			}
		}

		[TestFixture]
		public class When_asked_to_delete_all_amounts : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void Given_total_delete_X_is_clicked__should_delete_the_related_tax_records()
			{
				var commonCoPlaintiffName = Guid.NewGuid().ToString();
                MenuWrapper.CreateCommonCoPlaintiff(commonCoPlaintiffName, "Anderson");

				Start.OnHomePage()
                    .Suits().CreateNewCase().FillMinimalFieldsWithCounty("Anderson")
					.Save()
					.ReturnToCaseDetail()
					.NewCoPlaintiff()
					.UiState(
						x => x.DropDownListWithLabel("Co-Plaintiff:").SetTo(commonCoPlaintiffName),
						x => x.WaitForSpinnerToHide()
					)
					.Save()
					.ReturnToCase()
					.NewTract()
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Set("Account Number:").SetTo("280155000037001")
					)
					.Save()
					.AddNew_CoPlaintiff()
					.UiState(
	                    x => x.WaitForSpinnerToHide(),
						x => x.Set("Account Number:").SetTo(Guid.NewGuid().ToString()),
						x => x.Set("Co Plaintiff:").SetTo(commonCoPlaintiffName)
					)
					.Save().AddCoPlaintiffAmountsForYear("2013")
					.UiState(
						x => x.TextBoxWithId("addBaseAmount_0").SetTo("121"),
						x => SuitTractCoPlaintiffEditPageWrapper.Controls.Save(x).Click(),
						x => x.WaitUntil(y => !(y.get_success_message_angular("Co-Plaintiff with amounts was successfully saved.") is null), errorMessage:"wait for Co-Plaintiff amounts saved success")
					)
					.UiState(
						x => SuitTractCoPlaintiffEditPageWrapper.Controls.EditAmounts(x).Click(),
						x => x.NavigationControlWithId("delete_all_amounts").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.DivWithId("deleteModal_delete_all_amounts").IsVisible().IsTrue),
						x => x.DivWithId("deleteModal_delete_all_amounts").Element.FindElement(By.Id("deleteModal_delete_all_amounts_btnConfirm")).ClickAndWaitForAngular(x),
						x => x.WaitUntil(y => !(y.get_success_message_angular("Tract co-plaintiff amounts successfully deleted.") is null), errorMessage:"wait for Tract co-plaintiff amounts deleted success"),
						x => x.TextBoxes().Where(y => y.IsVisible().IsTrue).All(y => !y.HasTextValue("121.00")).ShouldBeTrue()
					);
			}
		}
	}
}