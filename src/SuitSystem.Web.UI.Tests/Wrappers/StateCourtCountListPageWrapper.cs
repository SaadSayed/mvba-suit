using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class StateCourtCountListPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public StateCourtCountListPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public StateCourtListPageWrapper Delete()
        {
            this.UiState(x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
                x => new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes(),
                x => x.get_delete_success_message_angular<StateCourt>(),
                x => x.is_on_List_page("State Court List"));
            return new StateCourtListPageWrapper(this);
        }

        public StateCourtEditPageWrapper EditCountyWithName(string countyName)
        {
            this.UiState(x => x.WaitForPendingRequests(1000));
            this.UiState(x => x.WaitUntil(y => y.MultiSelectWithLabel("Counties:").AvailableDropDownList.HasOption("Aransas")));
            var linkExists = false;
            this.UiState(x => linkExists = x.LinkWithText(countyName).Exists().IsTrue);
            var countyInOptions = false;
            this.UiState(x => countyInOptions = x.MultiSelectWithLabel("Counties:").AvailableDropDownList.HasOption(countyName));
            if (!linkExists && countyInOptions)
            {
                this.UiState(
                    x => x.MultiSelectWithLabel("Counties:").Select(countyName),
                    x=>x.ButtonWithText("Save").ClickAndWaitForAngular(),
                    x => x.Browser.Navigate().Refresh()
                );
            }
            this.UiState(x => x.LinkWithText(countyName).ClickAndWaitForAngular());
            return new StateCourtEditPageWrapper(this);
        }

        public StateCourtListPageWrapper ReturnToStateCourtList()
        {
            this.UiState(x =>
            {
                x.NavigationControlWithText("State Court List").ScrollToIt(-200);
                x.NavigationControlWithText("State Court List").ClickAndWaitForAngular();
            });
            return new StateCourtListPageWrapper(this);
        }

        public StateCourtCountListPageWrapper SetCourtNumber(string courtNumber)
        {
            this.UiState(
                x => x.InputWithLabel("Court Number:").SetTo(courtNumber)
            );
            return this;
        }
    }
}