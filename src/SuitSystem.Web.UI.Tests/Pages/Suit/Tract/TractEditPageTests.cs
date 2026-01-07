using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using MvbaCore;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Suit.Tract
{
	[UsedImplicitly]
	public class TractEditPageTests
	{
		[TestFixture]
		public class When_on_an_existing_Tract_page : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Should_be_able_to_go_to_the_linked_defendant_page_by_clicking_the_defendant_name_link()
			{
				Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewDefendant().FillMinimalFields()
					.SetDefendantNameTo("Bob","","Jones")
					.Save().BackToCase()
					.NewTract().FillMinimalFields().Save()
					.UiState(
						x => x.LinkWithText("Defendant 1: Bob Jones").ClickAndWaitForAngular()
					)
					.UiState(
						x => x.WaitUntil(y=>y.CheckBoxWithId("tractIds_0").Exists().IsTrue),
						x => x.CheckBoxWithId("tractIds_0").ShouldBeChecked()
					);
			}

			[Test][Retry(2)]
			public void Should_show_non_client_intervenors_in_Add_NonClient_Taxes_ddl()
			{
				Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewIntervenor().AsNonMvbaClient("Non Mvba Client").Save().ReturnToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNonClientTaxes()
					.UiState(
						x=>x.DropDownListWithLabel("Party:").Options.Any(y=>y.Text == "Non Mvba Client").ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Should_not_show_client_intervenors_in_Add_Intervenor_Taxes_ddl()
			{
				Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewIntervenor().AsNonMvbaClient("Non Mvba Client").Save().ReturnToCase()
					.NewIntervenor().AsMvbaClient().Save().ReturnToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNonClientTaxes()
					.UiState(
						x=>x.DropDownListWithLabel("Party:").Options.Any(y=> y.Text != "Select" && y.Text != "Non Mvba Client").ShouldBeFalse()
					);
			}

			[Test][Retry(2)]
			public void Should_show_non_client_plaintiffs_in_Add_NonClient_Taxes_ddl()
			{
				Start.WithANewSuit_click_Create_Case().FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewIntervenor().AsNonMvbaClient("Plaintiff Non Mvba Client").Save().ReturnToCase()
					.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
					.NewTract().FillMinimalFields().Save()
					.AddNonClientTaxes()
					.UiState(
						x=>x.DropDownListWithLabel("Party:").Options.Any(y=> y.Text == "Plaintiff Non Mvba Client").ShouldBeTrue()
					);
			}
		}

		[TestFixture]
		public class When_navigating_to_the_Tract_Edit_page : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_valid_Tract_Id__Should_populate_the_page_from_the_Tract()
			{
				var tractId = 0;
				var tractWrapper = Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save()
					.UiState(x => tractId = int.Parse(x.GetHiddenDataValueWithId("id")));
				var mediator = IoCUtility.GetInstance<IMediator>();
				var tract = mediator.GetTract(tractId);

				tractWrapper.UiState(
					x => x.InputWithId(Reflection.GetCamelCasePropertyName((SuitCaseTractModel2 y) => y.LegalDescription).Replace(".", "_")).ShouldBeEqualTo(tract.LegalDescription ?? ""),
					x => x.InputWithId(Reflection.GetCamelCasePropertyName((SuitCaseTractModel2 y) => y.AssessedName).Replace(".", "_")).ShouldBeEqualTo(tract.AssessedName ?? ""),
					x => x.InputWithId(Reflection.GetCamelCasePropertyName((SuitCaseTractModel2 y) => y.DeedReference).Replace(".", "_")).ShouldBeEqualTo(tract.DeedReference ?? ""),
					x => x.InputWithId(Reflection.GetCamelCasePropertyName((SuitCaseTractModel2 y) => y.MarketValue).Replace(".", "_")).ShouldBeEqualTo(tract.MarketValue.FormatAsDecimalValue(0)),
					x => x.InputWithId("situsAddress_street").ShouldBeEqualTo(tract.SitusAddress?.Street ?? ""),
					x => x.InputWithId("situsAddress_city").ShouldBeEqualTo(tract.SitusAddress?.City ?? ""),
					x => x.InputWithId("situsAddress_state").SelectedOptionShouldBeEqualTo("Select"),
					x => x.InputWithId("situsAddress_zipCode").ShouldBeEqualTo(tract.SitusAddress?.ZipCode ?? ""),
					x => x.InputWithId("situsAddress_zipPlus").ShouldBeEqualTo(tract.SitusAddress?.ZipPlus ?? "")
					);
			}
		}

		[TestFixture]
		public class When_on_the_Tract_edit_page : BrowserTestBase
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
					.With(start_on_the_Tract_Edit_page)
					.With(click__Add_New__tract)
					.Should(be_on_the_Tract_New_page)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_the__Return_To_Case__button_is_clicked()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_Tract_Edit_page)
					.With(click_the__Return_To_Case__button)
					.Should(be_on_the_Case_Details_page)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_the__Mobile_Home_lien_number__is_entered()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_Tract_Edit_page)
					.With(not_show_mobile_home_lien_section)
					.With(update_tract)
					.Should(show_mobile_home_lien_section)
					.Verify();
			}

			[Test][Retry(2)]
			public void Given_the__Save__button_is_clicked()
			{
				Test.Static()
					.When(the_test_completes)
					.With(start_on_the_Tract_Edit_page)
					.With(click_the__Save__button)
					.Should(be_on_the_Tract_Edit_page)
					.Should(get_a_save_Tract_success_message)
					.Verify();
			}

			private void be_on_the_Case_Details_page()
			{
				_browserContext.WaitForSpinnerToHide();
				_browserContext.is_on_Details_page("Case");
			}

			private void be_on_the_Tract_Edit_page()
			{
				_browserContext.is_on_Edit_page<Core.Domain.Tract>();
			}

			private void be_on_the_Tract_New_page()
			{
				_browserContext.is_on_New_Tract_page();
			}

			private void click__Add_New__tract()
			{
				_browserContext.NavigationControlWithId("lnkAddNew").ClickAndWaitForAngular();
			}

			private void click_the__Return_To_Case__button()
			{
				_browserContext.LinkWithId("btnReturnToCase").ClickAndWaitForAngular();
			}

			private void click_the__Save__button()
			{
				_browserContext.ButtonWithText("Save").ClickAndWaitForAngular();
			}

			private void show_mobile_home_lien_section()
			{
				_browserContext.DivWithId("divMobileHomeNumber").IsVisible().ShouldBeTrue();
			}

			private void not_show_mobile_home_lien_section()
			{
				_browserContext.DivWithId("divMobileHomeNumber").IsVisible().ShouldBeFalse();
			}

			private void get_a_save_Tract_success_message()
			{
				_browserContext.get_save_success_message_angular<Core.Domain.Tract>();
			}

			private static void start_on_the_Tract_Edit_page()
			{
				Start.WithANewSuit_click_Create_Case()
					.FillMinimalFields().Save()
					.ReturnToCaseDetail()
					.NewTract().FillMinimalFields().Save();
			}

			private void update_tract()
			{
				_browserContext.NavigationControlWithId("edit_mobileHomeLien").ClickAndWaitForAngular();
				_browserContext.InputWithLabel("Mobile Home Number:").SetTo("123456");
				_browserContext.InputWithLabel("Mobile Home Lien Type:").SelectAnyOptionExcept("Select");
				_browserContext.ButtonWithId("btnSave").ClickAndWaitForAngular();
				_browserContext.WaitForSpinnerToHide(60);
			}

			private static void the_test_completes()
			{
			}
		}
	}
}