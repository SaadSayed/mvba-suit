using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class MenuReferenceWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public MenuReferenceWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public FirmsListPageWrapper Firms()
        {
            this.UiState($"go to {nameof(Firms)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.Firms(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                });
            return new FirmsListPageWrapper(this);
        }

        public FirmAttorneysListPageWrapper FirmAttorneys()
        {
            this.UiState($"go to {nameof(FirmAttorneys)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.FirmAttorneys(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                });
            return new FirmAttorneysListPageWrapper(this);
        }

        public CommonDefendantListPageWrapper CommonDefendants()
        {
            this.UiState($"go to {nameof(CommonDefendants)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.CommonDefendants(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                    x.WaitUntil(y => CommonDefendantListPageWrapper.Controls.New(y).Exists().IsTrue);
                });
            return new CommonDefendantListPageWrapper(this);
        }

        public CommonServicePartyListPageWrapper CommonServiceParties()
        {
            this.UiState($"go to {nameof(CommonServiceParties)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.CommonServiceParties(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                });
            return new CommonServicePartyListPageWrapper(this);
        }

        public CountyListPageWrapper Counties()
        {
            this.UiState($"go to {nameof(Counties)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.Counties(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                });
            return new CountyListPageWrapper(this);
        }

        public USAttorneyListPageWrapper USAttorneys()
        {
            this.UiState($"go to {nameof(USAttorneys)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.USAttorneys(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                });
            return new USAttorneyListPageWrapper(this);
        }

        public LegalDocumentListPageWrapper LegalDocuments()
        {
            this.UiState($"go to {nameof(LegalDocuments)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.LegalDocuments(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                });
            return new LegalDocumentListPageWrapper(this);
        }

        public StateCourtListPageWrapper StateCourts()
        {
            this.UiState($"go to {nameof(StateCourts)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.StateCourts(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                });
            return new StateCourtListPageWrapper(this);
        }

        public UserListPageWrapper Users()
        {
            this.UiState($"go to {nameof(Users)} reference page",
                x =>
                {
                    x.is_on_Reference_page();
                    Controls.Users(x).Click();
                    x.WaitForSpinnerToHide();
                    x.WaitForPendingRequests();
                });
            return new UserListPageWrapper(this);
        }

        public JurisdictionListPageWrapper Jurisdiction()
        {
            this.UiState(
                x => Controls.Jurisdictions(x).Click()
            );
            return new JurisdictionListPageWrapper(this);
        }

        public AttorneyListPageWrapper Attorneys()
        {
            this.UiState("go to Attorneys reference page", x => { Controls.Attorneys(x).Click(); });
            return new AttorneyListPageWrapper(this);
        }

        public static class Controls
        {
            public static AngularNavigationControlWrapper Attorneys(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAdminAttorneyList"));
            }

            public static AngularNavigationControlWrapper Courts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Courts"));
            }

            public static AngularNavigationControlWrapper Jurisdictions(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Jurisdictions"));
            }
            
            public static AngularNavigationControlWrapper Users(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAdminUserList"));
            }

            public static AngularNavigationControlWrapper StateCourts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("State Courts"));
            }
            
            public static AngularNavigationControlWrapper LegalDocuments(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkLegalDocumentList"));
            }

            public static AngularNavigationControlWrapper USAttorneys(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("U.S. Attorneys"));
            }

            public static AngularNavigationControlWrapper Counties(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Counties"));
            }

            public static ReactNavigationControlWrapper Firms(IBrowserContext x)
            {
                return new ReactNavigationControlWrapper(x.LinkWithText("Firms"), NavigationControlIconType.None);
            }

            public static ReactNavigationControlWrapper FirmAttorneys(IBrowserContext x)
            {
                return new ReactNavigationControlWrapper(x.LinkWithText("Firm Attorneys"), NavigationControlIconType.None);
            }

            public static AngularNavigationControlWrapper CommonDefendants(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Common Defendants"));
            }

            public static AngularNavigationControlWrapper CommonServiceParties(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Common Service Parties"));
            }
            public static AngularNavigationControlWrapper Reference(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Reference"));
            }
        }
    }
}