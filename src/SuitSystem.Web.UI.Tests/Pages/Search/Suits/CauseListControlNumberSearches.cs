using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Search.Suits
{
	[UsedImplicitly]
	public class CauseListControlNumberSearches
	{
		[TestFixture]
		public class When_asked_to_search_cases_using_CauseList_ControlNumber_info : BrowserTestBase
		{
			[Test][Retry(2)]
			public void Given_a_known_cause_list_control_number__should_find_the_cause_list()
			{
				string causeListControlNumber = null;
				Start.OnHomePage()
					.Suits()
					.CreateNewCase()
					.FillMinimalFields()
					.Save()
					.ReturnToCaseDetail()
					.Edit()
					.UiState(
						x => x.InputWithLabel("County:").SetTo("Anderson")
					)
					.Save()
					.SelectDocuments()
					.CauseList()
					.Select(DocumentType.CauseList)
					.Continue()
					.Generate()
					.ReturnToCase()
					.Edit()
					.UiState(
						x => causeListControlNumber = x.LinkWithId("causeListControlNumber").Text
					)
//					.Menu()
//					.Batches()
					.Menu()
					.SearchCases(causeListControlNumber)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.Page().Title().EndsWith("Case").ShouldBeTrue(x.Page().Title())
//						x => x.Page().Title().EndsWith("Cause List").ShouldBeTrue(x.Page().Title())
					);
			}
		}
	}
}