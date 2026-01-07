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
	public class DebtorDBASearches
	{
		[TestFixture]
		public class When_asked_to_search_bankruptcies_using_Debtor_DBA_info : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_a_multi_word_participant_name__should_find_the_case()
			{
				const string name = "June Jones";
				PerformTest(name, name, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_multi_word_participant_name_with_percent_symbol__should_find_the_case()
			{
				const string name = "100% Beef";
				const string query = "Beef 100%";
				PerformTest(name, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_query_with_a_quoted_phrase__should_find_the_case()
			{
				const string name = "John Doe";
				const string query = "\"John Doe\"";
				PerformTest(name, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_single_word_participant_name__should_find_the_case()
			{
				const string name = "Gschwend";
				PerformTest(name, name, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_single_word_participant_name_with_single_quotes__should_find_the_case()
			{
				const string name = "she'd've";
				PerformTest(name, name, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_an_out_of_order_multi_word_participant_name__should_find_the_case()
			{
				const string name = "June B Jones";
				const string query = "B Jones June";
				PerformTest(name, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_participant_name_and_search_term_with_1_less_letter__should_find_the_case()
			{
				const string name = "Aztech Rentals";
				const string query = "Rental* Aztec*";
				PerformTest(name, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_participant_name_and_search_term_with_comma__should_find_the_case()
			{
				const string name = "Bobby Smith Jr.";
				const string query = "Smith, Bobby";
				PerformTest(name, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_participant_name_with_ampersand_and_search_term_with_ampersand__should_find_the_case()
			{
				const string name = "Bob & Son";
				PerformTest(name, name, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_participant_name_with_comma__should_find_the_case()
			{
				const string name = "Johny Smith, Jr.";
				const string query = "Smith Johny";
				PerformTest(name, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_participant_name_with_dotted_acronym_and_search_term__should_find_the_case()
			{
				const string name = "C.D.E. Research";
				const string query = "c.d.e.";
				PerformTest(name, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_multi_word_participant_name_with_uppercase_acronym_and_lowercase_search_term__should_find_the_case()
			{
				const string name = "ABC Research";
				const string query = "abc";
				PerformTest(name, query, "Bankruptcy Case");
			}

			private static BankruptcyCaseDetailsPageWrapper CreateCase(string name)
			{
				return Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.EditOtherBusinessNames()
					.UiState(
						x =>
						{
							x.WaitForSpinnerToHide();
							x.TextBoxWithId("dBAs").SetTo(name);
						})
					.Save()
					.ReturnToCase();
			}

			private static void PerformTest(string name, string query, string expectedPageTitleEnding)
			{
				var @case = CreateCase(name);
				TestCaseSearch(@case, query, expectedPageTitleEnding);
			}

			private static void TestCaseSearch(IPageWrapper @case, string query, string expectedPageTitleEnding)
			{
				@case
//					.Menu()
//					.Batches()
					.Menu()
					.SearchBankruptcies(query)
					.UiState(
						x =>
						{
							var title = x.Page().Title();
							var pageTitleEnding = expectedPageTitleEnding;
							title.EndsWith(pageTitleEnding).ShouldBeTrue(title);
						})
					.UiState(
						x => x.SpanWithId("caseNumber").IsVisible().ShouldBeTrue()
					);
			}
		}
	}
}