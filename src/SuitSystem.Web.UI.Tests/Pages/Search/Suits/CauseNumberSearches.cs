using System;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Search.Suits
{
	[UsedImplicitly]
	public class CauseNumberSearches
	{
		
		[TestFixture]
		public class When_asked_to_search_cases_using_CauseNumber_info : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_known_cause_number__should_find_the_case()
			{
				var causeNumber = Guid.NewGuid().ToString();
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.SetCauseNumber(causeNumber)
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.Menu()
					.SearchCases(causeNumber)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Page().Title().EndsWith("Suit").ShouldBeTrue(x.Page().Title()),
						x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_the_case_cause_number_does_not_have_COMMAs__searching_with_punctuation_should_find_the_case()
			{
				const string causeNumber = "10991";
				const string causeNumberSearch = "10,991";
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.SetCauseNumber(causeNumber)
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.Menu()
					.SearchCases(causeNumberSearch)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Page().Title().EndsWith("Suit").ShouldBeTrue(x.Page().Title())
					)
					.UiState(
						x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_the_case_cause_number_does_not_have_DASHes__searching_with_punctuation_should_find_the_case()
			{
				const string causeNumber = "10991";
				const string causeNumberSearch = "10-991";
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.SetCauseNumber(causeNumber)
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.Menu()
					.SearchCases(causeNumberSearch)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Page().Title().EndsWith("Suit").ShouldBeTrue(x.Page().Title())
					)
					.UiState(
						x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_the_case_cause_number_has_COMMA_and_DASH__searching_with_punctuation_should_find_the_case()
			{
				const string causeNumber = "10,991-C";
				const string causeNumberSearch = "10,991-C";
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.SetCauseNumber(causeNumber)
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.Menu()
					.SearchCases(causeNumberSearch)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Page().Title().EndsWith("Suit").ShouldBeTrue(x.Page().Title())
					)
					.UiState(
						x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
					);
			}

			[Test][Retry(2)]
			public void Given_the_case_cause_number_has_COMMAs__searching_without_punctuation_should_find_the_case()
			{
				const string causeNumber = "10,991";
				const string causeNumberSearch = "10991";
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.SetCauseNumber(causeNumber)
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.Menu()
					.SearchCases(causeNumberSearch)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Page().Title().EndsWith("Suit").ShouldBeTrue(x.Page().Title())
					)
					.UiState(
						x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
					);
			}
			[Test][Retry(2)]
			public void Given_the_case_cause_number_has_DASHes__searching_without_punctuation_should_find_the_case()
			{
				const string causeNumber = "10-991";
				const string causeNumberSearch = "10991";
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.SetCauseNumber(causeNumber)
					.SetDateFiled("5/1/2013")
					.SetCounty("Anderson")
					.SetCourtNumber("3rd")
					.Save()
					.Menu()
					.Batches()
					.Menu()
					.SearchCases(causeNumberSearch)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Page().Title().EndsWith("Suit").ShouldBeTrue(x.Page().Title())
					)
					.UiState(
						x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
					);
			}
		}
	}
}