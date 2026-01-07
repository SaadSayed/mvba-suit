using FluentBrowserAutomation;

using NUnit.Framework;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.ViewAccounts
{
    [TestFixture]
    public class AccountSearch_download_tests : BrowserTestBase
    {
        const string CountyName = "Bosque County";

        protected override void BeforeFirstTest()
        {
            base.BeforeFirstTest();
            PreserveRavenDb = true;
            EnterprisePropertyAccountData.Populate("BosqueDataload.data");
        }

        [Test][Retry(2)]
        public void Given_accounts_are_NOT_selected__Should_be_able_to_download_all_to_Excel()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .Show_download_menu()
                .Download_all_accounts_toExcel()
                ;
        }

        [Test][Retry(2)]
        public void Given_accounts_are_NOT_selected__Should_be_able_to_download_all_to_Word()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .Show_download_menu()
                .Download_all_accounts_toWord()
                ;
        }

        [Test][Retry(2)]
        public void Given_accounts_are_NOT_selected__Should_NOT_be_able_to_download__delinquent_tax_statement()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .Show_download_menu()
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.DownloadDelinquentTaxStatement(x).IsVisible().ShouldBeFalse()
                )
                ;
        }

        [Test][Retry(2)]
        public void Given_accounts_are_NOT_selected__Should_NOT_be_able_to_download__worksheet()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .Show_download_menu()
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.DownloadWorksheet(x).IsVisible().ShouldBeFalse()
                )
                ;
        }

        [Test][Retry(2)]
        public void Given_accounts_are_NOT_selected__Should_NOT_be_able_to_download_selected_accounts_toExcel()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .Show_download_menu()
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.DownloadToExcel_Selected(x).IsVisible().ShouldBeFalse()
                )
                ;
        }

        [Test][Retry(2)]
        public void Given_accounts_are_NOT_selected__Should_NOT_be_able_to_download_selected_accounts_toWord()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .Show_download_menu()
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.DownloadToWord_Selected(x).IsVisible().ShouldBeFalse()
                )
                ;
        }

        [Test][Retry(2)]
        public void Given_all_accounts_are_selected__Should_be_able_to_download__delinquent_tax_statement()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectAll()
                .Show_download_menu()
                .Download_DelinquentTaxStatement()
                ;
        }

        [Test][Retry(2)]
        public void Given_all_accounts_are_selected__Should_be_able_to_download_selected_to_Excel()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectAll()
                .Show_download_menu()
                .Download_selected_accounts_toExcel()
                ;
        }

        [Test][Retry(2)]
        public void Given_all_accounts_are_selected__Should_be_able_to_download_selected_to_Word()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectAll()
                .Show_download_menu()
                .Download_selected_accounts_toWord()
                ;
        }

        [Test][Retry(2)]
        public void Given_all_accounts_are_selected__Should_NOT_be_able_to_download_all_to_Excel()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectAll()
                .Show_download_menu()
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.DownloadToExcel_All(x).IsVisible().ShouldBeFalse()
                )
                ;
        }

        [Test][Retry(2)]
        public void Given_all_accounts_are_selected__Should_NOT_be_able_to_download_all_to_Word()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectAll()
                .Show_download_menu()
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.DownloadToWord_All(x).IsVisible().ShouldBeFalse()
                )
                ;
        }

        [Test][Retry(2)]
        public void Given_one_account_is_selected__Should_be_able_to_download__delinquent_tax_statement()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectFirst()
                .Show_download_menu()
                .Download_DelinquentTaxStatement()
                ;
        }

        [Test][Retry(2)]
        public void Given_one_account_is_selected__Should_be_able_to_download__worksheet()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectFirst()
                .Show_download_menu()
                .Download_Worksheet()
                ;
        }

        [Test][Retry(2)]
        public void Given_one_account_is_selected__Should_be_able_to_download_selected_to_Excel()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectFirst()
                .Show_download_menu()
                .Download_selected_accounts_toExcel()
                ;
        }

        [Test][Retry(2)]
        public void Given_one_account_is_selected__Should_be_able_to_download_selected_to_Word()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectFirst()
                .Show_download_menu()
                .Download_selected_accounts_toWord()
                ;
        }

        [Test][Retry(2)]
        public void Given_one_account_is_selected__Should_NOT_be_able_to_download_all_to_Excel()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectFirst()
                .Show_download_menu()
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.DownloadToExcel_All(x).IsVisible().ShouldBeFalse()
                )
                ;
        }

        [Test][Retry(2)]
        public void Given_one_account_is_selected__Should_NOT_be_able_to_download_all_to_Word()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction(CountyName)
                .Search()
                .SelectFirst()
                .Show_download_menu()
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.DownloadToWord_All(x).IsVisible().ShouldBeFalse()
                )
                ;
        }

        protected override void AfterLastTest()
        {
            // The download bar at the bottom of Chrome can affect the scrolling to find a control in other tests.
            BrowserContext.CloseBrowser();
            base.AfterLastTest();
        }
    }
}