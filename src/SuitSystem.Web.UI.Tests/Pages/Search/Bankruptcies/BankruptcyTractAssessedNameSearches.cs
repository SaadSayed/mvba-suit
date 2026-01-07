using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Search.Bankruptcies
{
	[UsedImplicitly]
	public class BankruptcyTractAssessedNameSearches
	{
		[TestFixture]
		public class When_asked_to_search_bankruptcies_with_Tract_AssessedName_info : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_a_multi_word_assessed_name__should_find_the_case()
			{
				const string assessedName = "June Jones";
				PerformTest(assessedName, assessedName, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_multi_word_assessed_name_with_percent_symbol__should_find_the_case()
			{
				const string assessedName = "100% Vegan";
				const string query = "Vegan 100%";
				PerformTest(assessedName, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_query_with_a_quoted_phrase__should_find_the_case()
			{
				const string assessedName = "John Doe";
				const string query = "\"John Doe\"";
				PerformTest(assessedName, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_single_word_assessed_name__should_find_the_case()
			{
				const string assessedName = "Gschwend";
				PerformTest(assessedName, assessedName, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_single_word_assessed_name_with_single_quotes__should_find_the_case()
			{
				const string assessedName = "she'd've";
				PerformTest(assessedName, assessedName, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_an_out_of_order_multi_word_assessed_name__should_find_the_case()
			{
				const string assessedName = "June B Jones";
				const string query = "B Jones June";
				PerformTest(assessedName, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_and_search_term_with_1_less_letter__should_find_the_case()
			{
				const string assessedName = "Aztech Rentals";
				const string query = "Rental* Aztec*";
				PerformTest(assessedName, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_and_search_term_with_comma__should_find_the_case()
			{
				const string assessedName = "Bobby Smith Jr.";
				const string query = "Smith, Bobby";
				PerformTest(assessedName, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_with_ampersand_and_search_term_with_ampersand__should_find_the_case()
			{
				const string assessedName = "Bob & Son";
				PerformTest(assessedName, assessedName, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_with_comma__should_find_the_case()
			{
				const string assessedName = "Johny Smith, Jr.";
				const string query = "Smith Johny";
				PerformTest(assessedName, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_with_dotted_acronym_and_undotted_search_term__should_find_the_case()
			{
				const string assessedName = "C.D.E. Research";
				const string query = "cde";
				PerformTest(assessedName, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_assessed_name_with_undotted_acronym_and_dotted_search_term__should_find_the_case()
			{
				const string assessedName = "ABC Research";
				const string query = "a.b.c.";
				PerformTest(assessedName, query, "Bankruptcy Case");
			}

			private static void PerformTest(string assessedName, string query, string expectedPageTitleEnding)
			{
				Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.NewTract()
					.FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Assessed Name:").SetTo(assessedName)
					)
					.Save()
					.Menu()
					.SearchBankruptcies(query)
					.UiState(
						x => x.Page().Title().EndsWith(expectedPageTitleEnding).ShouldBeTrue("page title: '"+x.Page().Title()+"' doesn't end with: '"+ expectedPageTitleEnding+"'")
					)
					.UiState(
						x => x.SpanWithId("caseNumber").IsVisible().ShouldBeTrue("case number not found")
					);
			}
		}
	}
}