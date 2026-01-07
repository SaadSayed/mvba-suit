using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Suit
{
	[UsedImplicitly]
	public class YearTotalsPageTests
	{
		[TestFixture]
		public class When_Generate_is_clicked_for_YearTotals : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var jurisdiction = mediator.GetJurisdiction("L061");
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 14);
			}

			[Test][Retry(2)]
			[Explicit]
			public void Given_a_bad_jurisdiction_key__should_return_null()
			{
				var mediator = IoCUtility.GetInstance<IMediator>();
				var jurisdiction = mediator.GetJurisdiction("L99X99");
				Assert.That(jurisdiction, Is.Null);
			}

			[Test][Retry(2)]
			public void Should_change_button_label_to__Processing()
			{
				const string dentonCounty = "Denton County";
				Start
					.OnHomePage().Menu().Reports().YearTotals()
					.UiState(
						x => x.DropDownListWithLabel("Jurisdiction:").Select(dentonCounty),
						x => x.RadioOptionWithNameAndValue("reportType", "subjurisdiction").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.DropDownListWithId("subjurisdictionIds"+AngularMultiSelectWrapper.Suffix_SelectedOptions).HasOption(dentonCounty)),
						x => x.MultiSelectWithLabel("Subjurisdictions:").RemoveAll().Select("Dish, Town of")
					)
					.Generate()
					.UiState(
						x =>
						{
							x.WaitUntil(y => y.DivWithId("pageSpinnerModal").IsVisible().IsTrue);
						});
			}
		}

		[TestFixture]
		public class When_a_Jurisdiction_is_selected : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var jurisdiction = mediator.GetJurisdiction("L061");
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 15);
			}

			[Test][Retry(2)]
			public void Generate_button_should_be_visible()
			{
				const string dentonCounty = "Denton County";
				Start
					.OnHomePage().Menu().Reports().YearTotals()
					.UiState(
						x => x.DropDownListWithLabel("Jurisdiction:").Select(dentonCounty),
						x => YearTotalsReportPageWrapper.Controls.Download(x).Exists().ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Subjurisdictions_drop_down_should_become_visible()
			{
				Start
					.OnHomePage().Menu().Reports().YearTotals()
					.UiState(
						x => x.DropDownListWithLabel("Jurisdiction:").Select("Denton County"),
						x => x.RadioOptionWithNameAndValue("reportType", "subjurisdiction").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.MultiSelectWithLabel("Subjurisdictions:").IsVisible().IsTrue)
					);
			}
		}

		[TestFixture]
		public class Year_totals_menu_without_permission_ToChangeLookUpData : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Year_totals_report_link_should_be_visible_to_everyone()
			{
				Start
					.OnHomePage().Menu().Reports()
					.UiState(
						x => MenuReportsWrapper.Controls.YearTotals(x).ShouldBeVisible()
					);
			}
		}

		[TestFixture]
		public class When_the_page_loads : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			protected override void BeforeEachTest()
			{
				base.BeforeEachTest();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var jurisdiction = mediator.GetJurisdiction("L018"); // bosque
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction,16);
			}

			[Test][Retry(2)]
			public void Generate_button_should_not_be_visible()
			{
				Start
					.OnHomePage().Menu().Reports().YearTotals()
					.UiState(
						x => x.WaitUntil(y => y.InputWithLabel("Jurisdiction:").IsVisible().IsTrue, errorMessage:"wait for Jurisdiction ddl to display"),
						x => x.WaitUntil(y => y.NavigationControlWithText("Generate").IsNotVisible(), errorMessage:"wait for Generate button to hide")
					);
			}

			[Test][Retry(2)]
			public void Include_Insolvent_option_should_be_set_to__No()
			{
				Start
					.OnHomePage().Menu().Reports().YearTotals()
					.UiState(
						x => x.RadioOptionWithNameAndValue("insolvent", "exclude").ShouldBeSelected()
					);
			}

			[Test][Retry(2)]
			public void Jurisdiction_should_not_be_selected()
			{
				Start
					.OnHomePage().Menu().Reports().YearTotals()
					.UiState(
						x => x.DropDownListWithLabel("Jurisdiction:").GetSelectedText().ShouldBeEqualTo("Select")
					);
			}

			[Test][Retry(2)]
			public void Subjurisdictions_drop_down_should_not_be_visible()
			{
				Start
					.OnHomePage().Menu().Reports().YearTotals()
					.UiState(
						x => x.WaitUntil(y => y.DropDownListWithLabel("Jurisdiction:").IsVisible().IsTrue, errorMessage:"wait for jurisdiction list to be visible"),
						x => x.WaitUntil(y => y.DropDownListWithLabel("Jurisdiction:").HasOption("Bosque County"), errorMessage:"wait for Jurisdiction ddl to be populated"),
						x => x.WaitUntil(y => y.MultiSelectWithLabel("Subjurisdictions:").IsVisible().IsFalse, errorMessage: "wait for subjurisdictions to hide"),
						x => x.SpanWithId("subjurisdictionIds").ShouldNotBeVisible()
					);
			}
		}
	}
}