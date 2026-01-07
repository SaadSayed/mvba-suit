using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using OpenQA.Selenium.Interactions;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class BankruptcyCaseDetailsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public BankruptcyCaseDetailsPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BankruptcyAttorneyNewPageWrapper AddAttorney()
		{
			this.UiState("click add attorney",
				x => x.LinkWithId("lnkAddbankruptcyAttorneys").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide());
			return new BankruptcyAttorneyNewPageWrapper(this, this);
		}

		public BankruptcyClaimantNewPageWrapper AddClaimant()
		{
			this.UiState("click add cliamant",
				x =>
				{
					x.LinkWithId("lnkAddpotentialClaimants").ClickAndWaitForAngular();
					x.WaitForSpinnerToHide();
				});
			return new BankruptcyClaimantNewPageWrapper(this, this);
		}

		public BankruptcyDebtorNewPageWrapper AddDebtor()
		{
			this.UiState("click add debtor", x =>
			{
				x.LinkWithId("lnkAdddebtors").ClickAndWaitForAngular();
				x.WaitForSpinnerToHide();
			});
			return new BankruptcyDebtorNewPageWrapper(this, this);
		}

		public MergeTractsPageWrapper MergeTracts()
		{
			this.UiState(x => Controls.MergeTracts(x).Click());
			this.UiState(x => x.WaitUntil(y=> y.CheckBoxesWithName("propertyAccountIds").Any()));
			return new MergeTractsPageWrapper(this);
		}

		public BankruptcyParticipantNewPageWrapper AddOtherParticipant()
		{
			this.UiState("click add participant", x =>
			{
				x.LinkWithId("lnkAddotherParticipants").ClickAndWaitForAngular();
				x.WaitForSpinnerToHide();
			});
			return new BankruptcyParticipantNewPageWrapper(this, this);
		}

		public BankruptcyParticipantNewPageWrapper AddTrustee()
		{
			this.UiState("click add trustee", x =>
			{
				x.LinkWithId("lnkAddtrustees").ClickAndWaitForAngular();
				x.WaitForSpinnerToHide();
			});
			return new BankruptcyParticipantNewPageWrapper(this, this);
		}

		public BankruptcyParticipantNewPageWrapper AddUSTrustee()
		{
			this.UiState("click add us trustee", x =>
			{
				x.LinkWithId("lnkAddusTrustees").ClickAndWaitForAngular();
				x.WaitForSpinnerToHide();
			});
			return new BankruptcyParticipantNewPageWrapper(this, this);
		}

		public BankruptcyCaseEditPageWrapper Edit()
		{
			this.UiState("click edit case",
				x => Controls.EditCase(x).Click(),
				x => x.WaitForSpinnerToHide());
			return new BankruptcyCaseEditPageWrapper(this);
		}

		public BankruptcyClaimantEditPageWrapper EditFirstClaimant()
		{
			this.UiState("edit first claimant",
				x => new Actions(x.Browser).MoveToElement(x.DivWithId("divpotentialClaimants").Element.RemoteWebElement).Perform(),
				x => x.ListWithId("lstclaimants").Rows().First().ClickAndWaitForAngular());
			return new BankruptcyClaimantEditPageWrapper(this, this);
		}

		public BankruptcyPotentialClaimantEditPageWrapper EditFirstPotentialClaimant()
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState("edit first potential claimant",
				x => new Actions(x.Browser).MoveToElement(x.DivWithId("divpotentialClaimants").Element.RemoteWebElement).Perform(),
				x => x.LinksWithClassName("bankruptcy-entity").First().ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new BankruptcyPotentialClaimantEditPageWrapper(this, this);
		}	

		public BankruptcyOtherBusinessNamesPageWrapper EditOtherBusinessNames()
		{
			this.UiState(x => x.NavigationControlWithId("lnkEditOtherBusinessNames").ClickAndWaitForAngular());
			return new BankruptcyOtherBusinessNamesPageWrapper(this, this);
		}

		public BankruptcyCaseHistoryPageWrapper NavigateToBankruptcyCaseHistory()
		{
			this.UiState("go to case history",
				x => x.LinkWithId("lnkHistory").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new BankruptcyCaseHistoryPageWrapper(this);
		}

		public BankruptcyTractNewPageWrapper NewTract()
		{
			// http://localhost:8060/NewBankruptcyTract/New/30764756
			this.UiState("click add tract",
				x => x.LinkWithId("lnkAddTract").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new BankruptcyTractNewPageWrapper(this, this);
		}

		public SelectBankruptcyCaseDocumentCategoryPageWrapper SelectDocuments()
		{
			this.UiState("click select documents",
				x => x.NavigationControlWithText("Select Documents").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SelectBankruptcyCaseDocumentCategoryPageWrapper(this, this);
		}

		public BankruptcyCaseDetailsPageWrapper ShowHidePotentialClaimants()
		{
			DivWrapper divWrapper = null;
			this.UiState("show/hide potential claimants",
				x => x.WaitUntil(y =>
					{
						divWrapper = x.DivWithId("potentialClaimants");
						return divWrapper.Exists().IsTrue;
					}, errorMessage:"wait for potentialClaimant element to exist"),
				x => divWrapper.ScrollToIt());
			return this;
        }

        public SortBankruptcyTractsPageWrapper SortTracts()
        {
            this.UiState(
                x => Controls.SortTracts(x).ClickAndWait(y => y.DivWithId("selectSortEntities").IsVisible().IsTrue)
            );
            return new SortBankruptcyTractsPageWrapper(this);
        }

        public static class Controls
        {
            public static AngularNavigationControlWrapper EditCase(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("edit_case"));
            }
            public static AngularNavigationControlWrapper MergeTracts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkMergeTracts"));
            }
            public static AngularNavigationControlWrapper SortTracts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkSortTracts"));
            }
        }
    }
}