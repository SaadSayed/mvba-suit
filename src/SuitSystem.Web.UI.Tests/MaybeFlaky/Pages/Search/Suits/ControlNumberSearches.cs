using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Search.Suits
{
	[UsedImplicitly]
	public class ControlNumberSearches
	{
		[TestFixture]
		public class When_asked_to_search_cases_using_ControlNumber_info : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_known_control_number__should_find_the_case()
			{
				string controlNumber = null;
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.UiState(
						x => controlNumber = x.InputWithLabel("Control Number:").Text()
					)
					.ReturnToHomePage()
					.Menu()
					.SearchCases(controlNumber)
					.UiState(
						x => x.Page().Title().EndsWith("Case").ShouldBeTrue("Page title is: '"+x.Page().Title()+"' but should end with: 'Case'")
					)
					.UiState(
						x => x.SpanWithId("controlNumber").IsVisible().ShouldBeTrue()
					);
			}
		}
	}
}