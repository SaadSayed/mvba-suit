using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class MenuCaseWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public MenuCaseWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		
        public AdvancedSearchPageWrapper AdvancedSearch()
        {
            this.UiState("go to advanced search page", x => Controls.AdvancedCaseSearch(x).Click());
            return new AdvancedSearchPageWrapper(this);
        }

        
        public AddNewCaseModalWrapper AddNewSuitCase()
        {

            this.UiState("Create a new Suit Case",
                x => Controls.CreateCase(x).Click()
            );
            return new AddNewCaseModalWrapper(this);
        }

        public WorkingSetNewPageWrapper AddNewWorkingSet()
        {
            this.UiState("Create a new Working Set",
                x => Controls.CreateWorkingSet(x).Click(),
                x => x.WaitForSpinnerToHide());
            return new WorkingSetNewPageWrapper(this);
        }

        public WorkingSetListWrapper MyWorkingSets()
        {
            this.UiState("go to Working Sets", x =>
            {
                Controls.MyWorkingSets(x).Click();
                x.WaitForSpinnerToHide();
            });

            return new WorkingSetListWrapper(this);
        }

        // --------------------------------------- alphabetical
        public static class Controls
        {
            public static AngularNavigationControlWrapper AdvancedCaseSearch(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkSearchAdvanced"));
            }
            public static AngularNavigationControlWrapper CreateCase(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkMenuAddCase"));
            }
            public static AngularNavigationControlWrapper CreateWorkingSet(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Create Working Set"));
            }
            public static AngularNavigationControlWrapper MyWorkingSets(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("My Working Sets"));
            }
        }
    }
}