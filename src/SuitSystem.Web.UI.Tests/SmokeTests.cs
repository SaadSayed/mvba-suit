using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests
{
	[TestFixture]
	public class SmokeTests : BrowserTestBase
	{
		[Test][Retry(2)]
		public void Populate_a_Suit()
		{
			Start
				.OnHomePage().Menu().WorkingSets().CreateNewWorkingSet().Save()
				.CreateNewCase_click_Create_Case().FillMinimalFields().Save()
				.ReturnToCaseDetail()
				.AddToActiveWorkingSet()
				.NewPlaintiff().AsNonMvbaClient().Save().ReturnToCase()
				.NewPlaintiff().AsMvbaClient().Save().ReturnToCase()
				.NewIntervenor().AsNonMvbaClient().Save().ReturnToCase()
                .NewIntervenor().AsMvbaClient("Anderson: Westwood Independent School District").Save().ReturnToCase()
				.NewDefendant().FillMinimalFields().Save().BackToCase()
				.AddAnswer().Populate().Save().BackToCase()
				.NewTract().FillMinimalFields().Save()
				.AddNew_PropertyAccount().FillMinimalFields().Save().ReturnToCase()
				.NewCaseFee().Save().ReturnToCase()
				.EditARandomDefendant().Save().BackToCase()
				.EditARandomTract().Save()
				.EditARandomPropertyAccount().Save().ReturnToCase()
				.UiState(x => x.RefreshPage())
				.EditARandomPlaintiff().Save().ReturnToCase()
				.EditARandomIntervenor().Save().ReturnToCase();
		}
	}
}