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
	public class CaseNumberSearches
	{
		[TestFixture]
		public class When_asked_to_search_bankruptcies_using_CaseNumber_info : BaseBrowserTestWithCanChangeBankruptciesPermission
		{
			[Test][Retry(2)]
			public void Given_a_known_case_number__should_find_the_case()
			{
				const string caseNumber = "13-31231";
				Start.OnTheNewBankruptcyPage(caseNumber)
					.FillMinimalFields()
					.SaveWithoutPacerData()
					.ReturnToBankruptcyCaseDetails()
					.Menu()
					.SearchBankruptcies(caseNumber)
					.UiState(
						x => x.WaitForSpinnerToHide(),
						x => x.WaitForPendingRequests(),
						x => x.WaitUntil(y => y.NavigationControlWithText("Select Documents").IsVisible().IsTrue, errorMessage:"wait for case page to render"),
						x => x.Page().Title().EndsWith("Bankruptcy Case").ShouldBeTrue(x.Page().Title())
					)
					.UiState(
						x => x.SpanWithId("caseNumber").IsVisible().ShouldBeTrue()
					)
					;
			}
		}
	}
}