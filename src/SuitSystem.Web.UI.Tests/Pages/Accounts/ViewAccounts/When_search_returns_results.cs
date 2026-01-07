using NUnit.Framework;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.ViewAccounts
{
    [TestFixture]
    public class When_search_returns_results : BrowserTestBase
    {
        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        [Test][Retry(2)]
        public void Given_an_account_is_checked__Should_be_able_to_create_a_case_from_that_account()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction("Bosque County")
                .Search()
                .CheckFirst()
                .CreateCaseFromChecked_expect_success(SuitType.Suit)
                ;
        }
    }
}