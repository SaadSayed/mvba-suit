using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Core.Web.Actions.Suit;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;

namespace SuitSystem.Web.UI.Tests.Pages.Reference.Suit.CommonCoPlaintiffPageTests
{
    [TestFixture]
    public class CaseCommonCoPlaintiffTests : BaseBrowserTestWithCanChangeLookupDataPermission
    {
        [Test][Retry(2)]
        public void Given_the_Case_has_a_judgment_date__should_not_be_able_to_add_a_CoPlaintiff()
        {
            const string wacoCommonCoPlaintiff = "Waco common co-plaintiff";
            const string county = "Anderson";
            MenuWrapper.CreateCommonCoPlaintiff(wacoCommonCoPlaintiff, county);

            Start.OnHomePage()
                .Suits().CreateNewCase().FillMinimalFieldsWithCounty("Anderson")
                .Save()
                .ReturnToCaseDetail()
                .NewTract()
                .UiState(
                    x => x.Set("Account Number:").SetTo("280155000037001")
                )
                .Save()
                .AddNew_PropertyAccount()
                .UiState(
                    x => x.Set("Account Number:").SetTo("280155000037001"),
                    x => x.Set("Jurisdiction:").SetTo(county+ " County"),
                    x => x.Set("Property Type:").SetTo("Real"))
                .Save()
                .ReturnToCase()
                .Edit()
                .UiState(
                    x => x.Set("Cause Number:").SetTo("ABC123"),
                    x => x.Set("Court Number:").SelectAnyOptionExcept("Select"),
                    x => x.Set("Date Filed:").SetTo("6/1/2013"),
                    x => x.Set("Judgment Type:").SetTo("Judgment"),
                    x => x.Set("Judgment Date:").SetTo("6/26/2013")
                )
                .Save()
                .NewCoPlaintiff()
                .UiState(
                    x => x.Set("Co-Plaintiff:").SetTo(wacoCommonCoPlaintiff)
                )
                .Save()
                .get_error_message(CreateSuitCasePartyAngular.MessageNewCoPlaintiffsCannotBeAddedBecauseTheCaseHasAJudgmentDate);
        }
    }
}