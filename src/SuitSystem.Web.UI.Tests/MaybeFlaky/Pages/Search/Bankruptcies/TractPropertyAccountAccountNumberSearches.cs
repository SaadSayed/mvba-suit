using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Search.Bankruptcies
{
	[UsedImplicitly]
	public class TractPropertyAccountAccountNumberSearches
	{
		[TestFixture]
		public class When_asked_to_search_bankruptcies_with_Tract_PropertyAccount_info : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_a_known_account_number__should_find_the_case()
			{
				const string accountNumber = "ABC123";
				PerformTest(accountNumber, accountNumber, "Bankruptcy Case");
			}

			[Test][Retry(2)]
			public void Given_a_query_with_a_wildcard_and_an_account_number___should_find_the_case()
			{
				const string accountNumber = "BCD123";
				const string query = "*D123";
				PerformTest(accountNumber, query, "Bankruptcy Case");
			}
			[Test][Retry(2)]
			public void Given_a_query_with_an_account_number_and_a_wildcard___should_find_the_case()
			{
				const string accountNumber = "CDE123";
				const string query = "CDE1*";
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
					.Save()
					.AddNew_PropertyAccount()
					.PopulateRequiredFields()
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