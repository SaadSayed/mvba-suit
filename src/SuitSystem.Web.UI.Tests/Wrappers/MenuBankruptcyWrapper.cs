using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class MenuBankruptcyWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public MenuBankruptcyWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;
        
        public AdvancedBankruptcySearchPageWrapper AdvancedBankruptcySearch()
        {
            this.UiState("go to advanced search page", 
                x => Controls.SearchBankruptcies(x).Click(),
                x=> x.WaitForPendingRequests(),
                x=> x.WaitUntil(y=> y.TextBoxWithId("filingDateTo").Exists().IsTrue)
            );
            return new AdvancedBankruptcySearchPageWrapper(this);
        }

        public BankruptcyCaseNewPageWrapper AddNewBankruptcyCase()
        {
            BrowserTestBase.ExecuteRawSql("update attorney set IsDefaultBankruptcyAttorney=0; update attorney set IsDefaultBankruptcyAttorney=1 where id = 5005");

            this.UiState("Create a new Bankruptcy Case",
                x => x.WaitForSpinnerToHide(),
                x => Controls.CreateBankruptcy(x).Click(),
                x => x.WaitForSpinnerToHide());

            return new BankruptcyCaseNewPageWrapper(this);
        }

        public static class Controls
        {
            public static AngularNavigationControlWrapper CreateBankruptcy(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddBankruptcy"));
            }
            public static AngularNavigationControlWrapper SearchBankruptcies(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAdvancedSearchBankruptcies"));
            }
        }
    }
}