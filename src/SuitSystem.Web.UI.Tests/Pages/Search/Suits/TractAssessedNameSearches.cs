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
	public class TractAssessedNameSearches
	{
		[TestFixture]
		public class When_asked_to_search_cases_using_Tract_assessed_name_info : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_multi_word_assessed_name__should_find_the_case()
			{
				const string assessedName = "June Jones";
				PerformTest(assessedName, assessedName, "Case");
			}

			[Test][Retry(2)]
			public void Given_a_multi_word_assessed_name_with_percent_symbol__should_find_the_case()
			{
				const string assessedName = "100% Beef";
				const string query = "Beef 100%";
				PerformTest(assessedName, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_a_query_with_a_quoted_phrase__should_find_the_case()
			{
				const string assessedName = "John Doe";
				const string query = "\"John Doe\"";
				PerformTest(assessedName, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_a_single_word_assessed_name__should_find_the_case()
			{
				const string assessedName = "Gschwend";
				PerformTest(assessedName, assessedName, "Case");
			}

			[Test][Retry(2)]
			public void Given_a_single_word_assessed_name_with_single_quotes__should_find_the_case()
			{
				const string assessedName = "she'd've";
				PerformTest(assessedName, assessedName, "Case");
			}

			[Test][Retry(2)]
			public void Given_an_out_of_order_multi_word_assessed_name__should_find_the_case()
			{
				const string assessedName = "June B Jones";
				const string query = "B Jones June";
				PerformTest(assessedName, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_and_search_term_with_comma__should_find_the_case()
			{
				const string assessedName = "Bobby Smith Jr.";
				const string query = "Smith, Bobby";
				PerformTest(assessedName, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_with_ampersand_and_search_term_with_ampersand__should_find_the_case()
			{
				const string assessedName = "Bob & Son";
				PerformTest(assessedName, assessedName, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_with_comma__should_find_the_case()
			{
				const string assessedName = "Johny Smith, Jr.";
				const string query = "Smith Johny";
				PerformTest(assessedName, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_with_dotted_acronym_and_undotted_search_term__should_find_the_case()
			{
				const string assessedName = "C.D.E. Research";
				const string query = "cde";
				PerformTest(assessedName, query, "Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_with_undotted_acronym_and_dotted_search_term__should_find_the_case()
			{
				const string assessedName = "ABC Research";
				const string query = "a.b.c.";
				PerformTest(assessedName, query, "Case");
			}

			private static void PerformTest(string assessedName, string query, string expectedPageTitleEnding)
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewTract()
					.FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Assessed Name:").SetTo(assessedName)
					)
					.Save()
					.Menu()
					.SearchCases(query)
					.UiState(
						x => x.Page().Title().EndsWith(expectedPageTitleEnding).ShouldBeTrue(x.Page().Title())
					)
					.UiState(
						x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
					);
			}
		}
	}
}