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
	public class BankruptcyTractAccountNumberSearches
	{
		[TestFixture]
		public class When_asked_to_search_bankruptcies_with_Tract_AccountNumber_info : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_a_known_account_number__should_find_the_case()
			{
				const string accountNumber = "ABC123";
				PerformTest(accountNumber, accountNumber, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_query_with_an_account_number_and_a_wildcard___should_find_the_case()
			{
				const string accountNumber = "CDE345";
				const string query = "CDE3*";
				PerformTest(accountNumber, query, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_query_with_a_partial_account_number___should_find_the_case()
			{
				const string accountNumber = "DEF456";
				const string query = "456";
				PerformTest(accountNumber, query, "Bankruptcy Case");
			}

			private static void PerformTest(string accountNumber, string query, string expectedPageTitleEnding)
			{
				Start.OnTheNewBankruptcyPage()
					.FillPacerData()
					.SaveWithPacerData()
					.ReturnToBankruptcyCaseDetails()
					.NewTract()
					.FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Account Number:").SetTo(accountNumber)
					)
					.Save()
					.Menu()
					.SearchBankruptcies(query)
					.UiState(
						x => x.Page().Title().EndsWith(expectedPageTitleEnding).ShouldBeTrue(x.Page().Title())
					)
					.UiState(
						x => x.SpanWithId("caseNumber").IsVisible().ShouldBeTrue()
					);
			}
		}
	}
}