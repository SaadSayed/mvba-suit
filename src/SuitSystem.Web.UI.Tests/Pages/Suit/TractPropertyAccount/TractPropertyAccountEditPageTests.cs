using System;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.Pages.Accounts;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.TractPropertyAccount
{
	[UsedImplicitly]
	public class TractPropertyAccountEditPageTests
	{

		[TestFixture]
		public class When_Deactivate_is_clicked : BaseBrowserTestWithoutIsAdminPermission
		{
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
				EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Should_deactivate_the_property_account_and_disable_editable_fields()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewTract().CreateFromEnterpriseSearch()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Petition)
					.Continue()
					.Generate()
					.ReturnToCase()
					.Edit()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.AddDays(-8).Date.ToShortDateString())
					)
					.Save()
					.EditARandomTract()
					.EditARandomPropertyAccount()
					.Deactivate()
					.UiState(
						x => SuitTractPropertyAccountEditPageWrapper.Controls.Save(x).ShouldNotBeVisible(),
						x => x.TextBoxWithLabel("Account Number:").Element.Enabled.ShouldBeFalse(),
						x => x.TextBoxWithLabel("Geo Number:").Element.Enabled.ShouldBeFalse(),
						x => x.DropDownListWithLabel("Property Type:").Element.Enabled.ShouldBeFalse(),
						x => x.DropDownListWithLabel("Jurisdiction:").Element.Enabled.ShouldBeFalse(),
						x => x.TextBoxWithId("addTaxYear").Element.Enabled.ShouldBeFalse(),
						x => SuitTractPropertyAccountEditPageWrapper.Controls.AddTaxYear(x).ShouldBeDisabled(),
						x => SuitTractPropertyAccountEditPageWrapper.Controls.Reactivate(x).ShouldBeVisible(),
						x => SuitTractPropertyAccountEditPageWrapper.Controls.Deactivate(x).ShouldNotBeVisible()
					);
			}
		}

		[TestFixture]
		public class When_a_property_account_has_been_deactivated : BaseBrowserTestWithoutIsAdminPermission
		{
            protected override void BeforeFirstTest()
            {
                base.BeforeFirstTest();
                PreserveRavenDb = true;
				EnterprisePropertyAccountData.Populate("BosqueDataload.data");
			}

			[Test][Retry(2)]
			public void Given_Reactivate_is_clicked__Should_reactivate_the_property_account_and_enable_fields()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFieldsWithCounty("Bosque").Save()
					.ReturnToCaseDetail()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewDefendant().FillMinimalFields().Save().BackToCase()
					.NewTract().CreateFromEnterpriseSearch()
					.SelectDocuments()
					.NewCase()
					.Select(DocumentType.Petition)
					.Continue()
					.Generate()
					.ReturnToCase()
					.Edit()
					.UiState(
						x => x.TextBoxWithLabel("Cause Number:").SetTo("C1234"),
						x => x.DropDownListWithLabel("Court Number:").SelectAnyOptionExcept("Select"),
						x => x.TextBoxWithLabel("Date Filed:").SetTo(DateTime.Now.AddDays(-8).Date.ToShortDateString())
					)
					.Save()
					.EditARandomTract()
					.EditARandomPropertyAccount()
					.Deactivate()
					.Reactivate()
					.UiState(
						x => SuitTractPropertyAccountEditPageWrapper.Controls.Save(x).ShouldBeVisible(),
						x => x.TextBoxWithLabel("Account Number:").Element.Enabled.ShouldBeTrue(),
						x => x.TextBoxWithLabel("Geo Number:").Element.Enabled.ShouldBeTrue(),
						x => x.DropDownListWithLabel("Property Type:").Element.Enabled.ShouldBeTrue(),
						x => x.DropDownListWithLabel("Jurisdiction:").Element.Enabled.ShouldBeFalse(),
						x => x.TextBoxWithId("addTaxYear").Element.Enabled.ShouldBeTrue(),
						x => SuitTractPropertyAccountEditPageWrapper.Controls.AddTaxYear(x).ShouldBeDisabled(),
						x => SuitTractPropertyAccountEditPageWrapper.Controls.Reactivate(x).ShouldNotBeVisible(),
						x => SuitTractPropertyAccountEditPageWrapper.Controls.Deactivate(x).ShouldBeVisible()
					);
			}
		}

		[TestFixture]
		public class When_on_the_TractPropertyAccount_edit_page : BrowserTestBase
		{
			private IBrowserContext _browserContext;

			protected override void BeforeEachTest()
			{
				_browserContext = Start.GetBrowserContext();
				base.BeforeEachTest();
			}

			[Test][Retry(2)]
			public void Given__Add_New__is_clicked()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_TractPropertyAccount_Edit_page)
					.With(click__Add_New__)
					.Should(be_on_the_Tract_Property_Account_New_page)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_the__Save__button_is_clicked()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_TractPropertyAccount_Edit_page)
					.With(set_the_geo_number)
					.With(click_the__Save__button)
					.Should(be_on_the_TractPropertyAccount_Edit_page)
					.Should(get_a_save_TractPropertyAccount_success_message)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_the__Delete__button_is_clicked()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_TractPropertyAccount_Edit_page)
					.With(set_the_geo_number)
					.With(click_the__Save__button)
					.With(click_the__Delete__button)
					.Should(be_on_the_Tract_Edit_page)
					.Should(get_a_delete_TractPropertyAccount_success_message)
					.Verify();
			}

			private void be_on_the_TractPropertyAccount_Edit_page()
			{
				_browserContext.is_on_Edit_Tract_Property_Account_page();
			}

			private void be_on_the_Tract_Edit_page()
			{
				_browserContext.is_on_Edit_Tract_page();
			}

			private void be_on_the_Tract_Property_Account_New_page()
			{
				_browserContext.is_on_page_with_title("New Tract Property Account");
			}

			private void click__Add_New__()
			{
				_browserContext.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular();
			}

			private void click_the__Save__button()
			{
				_browserContext.NavigationControlWithId("btnSave").ClickAndWaitForAngular();
				_browserContext.get_save_success_message_angular<Core.Domain.TractPropertyAccount>();
			}

			private void click_the__Delete__button()
			{
				_browserContext.NavigationControlWithId("btnDelete").ClickAndWaitForAngular();
			}

			private void get_a_save_TractPropertyAccount_success_message()
			{
				_browserContext.get_save_success_message_angular<Core.Domain.TractPropertyAccount>();
			}

			private void get_a_delete_TractPropertyAccount_success_message()
			{
				_browserContext.get_delete_success_message_angular<Core.Domain.TractPropertyAccount>();
			}

			private void set_the_geo_number()
			{
				_browserContext.InputWithLabel("Geo Number: ").SetTo(Guid.NewGuid().ToString());
			}

			private static void start_on_the_TractPropertyAccount_Edit_page()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.AddNew_PropertyAccount().FillMinimalFields().Save();
			}

			private static void the_test_completes()
			{
			}
		}
	}
}