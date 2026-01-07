using System;
using System.Threading;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Jurisdictions
{
	[UsedImplicitly]
	public class SubjurisdictionEditPageTests
	{
		[TestFixture]
		public class When_asked_to_change_the_display_order_number : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			[Test][Retry(2)]
			public void Given_the_number_is_reduced__should_set_it_to_The_requested_value()
			{
				var firstSubjurisdiction = "";
				var secondSubjurisdiction = "";

				Start
					.OnHomePage().Menu().Reference().Jurisdiction()
					.SelectJurisdiction("Anderson County")
					.UiState(
						x =>
						{
							firstSubjurisdiction = x.DivWithId("div_1").Text();
							secondSubjurisdiction = x.DivWithId("div_2").Text();
							x.NavigationControlWithId("lnkSortSubjurisdictions").ClickAndWaitForAngular();
							x.WaitForSpinnerToHide();
							x.TextBoxWithId("sort_1").SetTo("2 \n");
							x.WaitForSpinnerToHide();
							x.get_success_message_angular("Subjurisdictions were successfully ordered");
							x.LinkWithId("btnReturnToJurisdiction").ClickAndWaitForAngular();
						}
					)
					.UiState(
						x =>
						{
							x.DivWithId("div_1").Text().ShouldBeEqualTo(secondSubjurisdiction);
							x.DivWithId("div_2").Text().ShouldBeEqualTo(firstSubjurisdiction);
						});
			}

            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_the_number_is_increased__should_set_it_to_The_requested_value()
			{
				var firstSubjurisdiction = "";
				var secondSubjurisdiction = "";

				Start
					.OnHomePage().Menu().Reference().Jurisdiction()
					.SelectJurisdiction("Anderson County")
					.UiState(
						x =>
						{
							firstSubjurisdiction = x.DivWithId("div_1").Text();
							secondSubjurisdiction = x.DivWithId("div_2").Text();
							x.NavigationControlWithId("lnkSortSubjurisdictions").ClickAndWaitForAngular();
							x.WaitForSpinnerToHide();
							new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(5));
							x.WaitUntil(y => y.TextBoxWithId("sort_2").HasTextValue("2"));
							x.TextBoxWithId("sort_2").SetTo("1 \n");
							x.WaitForSpinnerToHide();
							new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(5));
							x.get_success_message_angular("Subjurisdictions were successfully ordered");
							x.LinkWithId("btnReturnToJurisdiction").ClickAndWaitForAngular();
						}
					)
					.UiState(
						x =>
						{
							x.DivWithId("div_1").Text().ShouldBeEqualTo(secondSubjurisdiction);
							x.DivWithId("div_2").Text().ShouldBeEqualTo(firstSubjurisdiction);
						});
			}
		}
	}
}
