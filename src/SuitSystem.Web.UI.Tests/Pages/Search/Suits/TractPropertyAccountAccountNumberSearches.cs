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
	public class TractPropertyAccountAccountNumberSearches
	{
		[TestFixture]
		public class When_asked_to_search_cases_using_Tract_property_account_info : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_known_account_number__should_find_the_case()
			{
				const string accountNumber = "ABC123";
				PerformTest(accountNumber, accountNumber, "Case");
			}

			[Test][Retry(2)]
			public void Given_a_query_with_a_partial_account_number___should_find_the_case()
			{
				const string accountNumber = "DEF456";
				const string query = "456";
				PerformTest(accountNumber, query, "Case");
			}

			private static void PerformTest(string accountNumber, string query, string expectedPageTitleEnding)
			{
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.NewTract()
					.FillMinimalFields()
					.Save()
					.AddNew_PropertyAccount()
					.FillMinimalFields()
					.UiState(
						x => x.InputWithLabel("Account Number:").SetTo(accountNumber)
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