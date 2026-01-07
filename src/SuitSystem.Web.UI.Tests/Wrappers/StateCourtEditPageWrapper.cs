using System;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using SuitSystem.Core.Web.Actions.Reference.Mediator;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class StateCourtEditPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public StateCourtEditPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        public string CaseCategoryCode { get; set; }
        public string CourtCode { get; set; }
        public string SuitCaseTypeCode { get; set; }
        public string TaxWarrantCaseTypeCode { get; set; }
        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public StateCourtCountListPageWrapper ReturnToCountyList()
        {
            this.UiState(x => x.Links().First(y => y.Text.StartsWith("Return to")).ClickAndWaitForAngular());
            return new StateCourtCountListPageWrapper(this);
        }

        public StateCourtEditPageWrapper ScrollToStateCourtListLink()
        {
            this.UiState(x => x.NavigationControlWithText("State Court List").ScrollToIt(-200));
            return new StateCourtEditPageWrapper(this);
        }
		
        public StateCourtListPageWrapper ReturnToStateCourtList()
        {
            this.UiState(x => x.NavigationControlWithText("State Court List").ClickAndWaitForAngular());
            return new StateCourtListPageWrapper(this);
        }

        public StateCourtEditPageWrapper SaveCaseConfiguration()
        {
            this.UiState(x => x.NavigationControlWithId("caseConfiguration_save").ClickAndWaitForAngular(),
                x => x.get_success_message_angular(SaveStateCourtEFilingPartyConfigurations.SaveStateCourtsMessage));
            return new StateCourtEditPageWrapper(this);
        }

        public StateCourtEditPageWrapper SaveCourtsConfiguration()
        {
            new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(5000));
            return SaveCaseConfiguration();
        }
    }
}