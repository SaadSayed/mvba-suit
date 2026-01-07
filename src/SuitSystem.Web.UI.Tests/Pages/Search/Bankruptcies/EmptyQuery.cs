using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Search.Bankruptcies
{
	[UsedImplicitly]
	public class EmptyQuery
	{
        [TestFixture]
        [Ignore("manual")]
        public class When_bankruptcy_search_is_attempted_empty : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_an_empty_search_field__Should_return__No_Cases_matched__message()
			{
				Start
					.OnTheSearchBankruptciesPage()
					.Search()
					.UiState(x => x.Should_have_Info_message(SearchSuitCases.MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain));
			}
		}
	}
}