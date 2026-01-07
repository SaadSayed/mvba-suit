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
	public class DefendantStylingSearches
	{
		[TestFixture]
		public class When_asked_to_search_cases_using_Defendant_info : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_multi_word_defendant_styling__should_find_the_case()
			{
				const string styling = "June Jones";
				PerformTest(styling, styling, "Case", true);
			}

			[Test][Retry(2)]
			public void Given_a_multi_word_defendant_styling_with_percent_symbol__should_find_the_case()
			{
				const string styling = "100% Beef";
				const string query = "Beef 100%";
				PerformTest(styling, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_a_multi_word_query_where_1_word_is_in_the_defendant_styling_and_the_rest_are_in_a_defendant_name__should_not_find_the_case()
			{
				const string styling = "Grep Research";
				const string query = "Factory Research Outlet";

				var @case = CreateCase(styling)
					.NewDefendant()
					.FillMinimalFields()
					.UiState(
						x => x.DropDownListWithLabel("Defendant Type:").SetTo("Corporation"),
						x => x.Set("Name:").SetTo("Factory Outlet").Blur()
					)
					.Save()
					.BackToCase();

				TestCaseSearch(@case, query, "Case", false);
			}

			[Test][Retry(2)]
			public void Given_a_query_with_a_quoted_phrase__should_find_the_case()
			{
				const string styling = "John Doe";
				const string query = "\"John Doe\"";
				PerformTest(styling, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_a_single_word_defendant_styling__should_find_the_case()
			{
				const string styling = "Gschwend";
				PerformTest(styling, styling, "Case");
			}

			[Test][Retry(2)]
			public void Given_a_single_word_defendant_styling_with_single_quotes__should_find_the_case()
			{
				const string styling = "she'd've";
				PerformTest(styling, styling, "Case");
			}

			[Test][Retry(2)]
			public void Given_an_out_of_order_multi_word_defendant_styling__should_find_the_case()
			{
				const string styling = "June B Jones";
				const string query = "B Jones June";
				PerformTest(styling, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_defendant_styling_and_search_term_with_comma__should_find_the_case()
			{
				const string styling = "Bobby Smith Jr.";
				const string query = "Smith, Bobby";
				PerformTest(styling, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_defendant_styling_with_ampersand_and_search_term_with_ampersand__should_find_the_case()
			{
				const string styling = "Bob & Son";
				PerformTest(styling, styling, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_defendant_styling_with_comma__should_find_the_case()
			{
				const string styling = "Johny Smith, Jr.";
				const string query = "Smith Johny";
				PerformTest(styling, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_defendant_styling_with_dotted_acronym_and_search_term__should_find_the_case()
			{
				const string styling = "C.D.E. Research";
				const string query = "c.d.e.";
				PerformTest(styling, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_defendant_styling_with_uppercase_acronym_and_lowercase_search_term__should_find_the_case()
			{
				const string styling = "ABC Research";
				const string query = "abc";
				PerformTest(styling, query, "Case");
			}

			private static SuitCaseDetailPageWrapper CreateCase(string styling)
			{
				return Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.UiState(
						x => x.Set("Defendant Styling:").SetTo(styling)
					)
					.Save().ReturnToCaseDetail();
			}

			private static void PerformTest(string styling, string query, string expectedPageTitleEnding, bool shouldFindIt = true)
			{
				var @case = CreateCase(styling);
				TestCaseSearch(@case, query, expectedPageTitleEnding, shouldFindIt);
			}

			private static void TestCaseSearch(IPageWrapper @case, string query, string expectedPageTitleEnding, bool shouldFindIt=true)
			{
				var page = @case
					.Menu()
					.SearchCases(query);

				if (shouldFindIt)
				{
					page.UiState(
							x => x.Page().Title().EndsWith(expectedPageTitleEnding).ShouldBeTrue(x.Page().Title())
						)
						.UiState(
							x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
						);
				}
				else
				{
					page.UiState(x => x.Should_have_Error_message("No Cases matched the search criteria. Please review your search criteria and try again..."));
				}
			}
		}
	}
}