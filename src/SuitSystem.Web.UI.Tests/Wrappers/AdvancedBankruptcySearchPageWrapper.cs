using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class AdvancedBankruptcySearchPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public AdvancedBankruptcySearchPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public AdvancedBankruptcySearchPageWrapper SelectStatus(BankruptcyStatusType statusType)
		{
			this.UiState(x => x.MultiSelectWithId("statusType").Select(statusType.Description));
			return this;
		}

		public AdvancedBankruptcySearchPageWrapper SelectAssetType(AssetType assetType)
		{
			this.UiState(x => x.CheckBoxWithId(assetType.Key).ClickAndWaitForAngular());
			return this;
		}

		public AdvancedBankruptcySearchPageWrapper SelectDocumentType(DocumentType documentType)
		{
			this.UiState(x => x.MultiSelectWithId("activityType").Select(documentType.Description));
			return this;
		}

		public AdvancedBankruptcySearchPageWrapper ExcludeAccounts()
		{
			this.UiState(x => x.CheckBoxWithId("excludeAccounts").ClickAndWaitForAngular());
			return this;
		}

		public AdvancedBankruptcySearchPageWrapper Search()
		{
			this.UiState(
				x => x.WaitForPendingRequests(),
                x=> x.WaitUntil(y=> Controls.SearchBankruptcies(y).IsEnabled().IsTrue)
            );
            this.UiState(
                x => Controls.SearchBankruptcies(x).ClickAndWait(y => y.SpanWithId("searchResultsMessage").IsVisible().IsTrue)
            );
			return this;
		}

		public AdvancedBankruptcySearchPageWrapper SelectClaimants(params string[] jurisdictions)
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			foreach (var jurisdictionName in jurisdictions)
			{
				var name = jurisdictionName;
				this.UiState(
					x => x.MultiSelectWithLabel("Claimants:").Select(name)
				);
			}
			return this;
		}

		public AdvancedBankruptcySearchPageWrapper SelectPotentialClaimant()
		{
			this.UiState(
				x => x.RadioOptionWithId("claimantType_potentialclaimant").SelectIt()
			);
			return this;
		}

		public AdvancedBankruptcySearchPageWrapper SelectClaimant()
		{
			this.UiState(
				x => x.RadioOptionWithId("claimantType_claimant").SelectIt()
			);
			return this;
		}

		public AdvancedBankruptcySearchPageWrapper SelectBothClaimants()
		{
			this.UiState(
				x => x.RadioOptionWithId("claimantType_both").SelectIt()
			);
			return this;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper SearchBankruptcies(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSearchBankruptcies"));
            }
        }
	}
}