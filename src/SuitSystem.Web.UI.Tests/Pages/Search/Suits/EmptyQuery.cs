using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Search.Suits
{
	[UsedImplicitly]
	public class EmptyQuery
	{
		[TestFixture]
		public class When_search_is_attempted_with_empty_query : BrowserTestBase
		{
            [Test][Retry(2)]
            [Ignore("manual")]
            public void Given_an_empty_search_field__Should_return__No_Cases_matched__message()
			{
				Start
					.OnHomePage().Menu().SearchCases()
					.UiState(x => x.Should_have_Info_message(SearchSuitCases.MessageNoCasesMatchedTheSearchCriteriaPleaseReviewYourSearchCriteriaAndTryAgain));
			}
		}
	}
}