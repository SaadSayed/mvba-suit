using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class MenuAccountsWrapper : IPageWrapper
	{
		public MenuAccountsWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }


		public DataloadListPageWrapper Dataloads()
		{
			this.UiState("go to dataload list page", x => Controls.Dataloads(x).Click());
			return new DataloadListPageWrapper(this);
		}

		public AccountsSearchPageWrapper AccountSearch()
		{
			this.UiState("go to search accounts search page", x => Controls.SearchAccounts(x).Click());
			return new AccountsSearchPageWrapper(this);
		}
		public MenuAccountsWrapper CreateBatch(string batchName, string description = null)
		{
			this.UiState("launch create batch modal", 
                x => Controls.CreateBatch(x).Click());
            new AccountsMenuCreateBatchModalWrapper(this).CreateBatch(batchName, description);
            return this;
        }

		public SubstantialListPageWrapper SubstantialList()
		{
			this.UiState("go to substantial list page", x => Controls.SubstantialList(x).Click());
			this.UiState(
				x => x.WaitUntil(y => SubstantialListPageWrapper.Controls.Jurisdictions(y).Rendered),
				x => SubstantialListPageWrapper.Controls.Search(x).ShouldNotBeVisible()
			);
			return new SubstantialListPageWrapper(this);
		}

        public BatchListPageWrapper Batches()
        {
            this.UiState("go to Batches",
                x => Controls.Batches(x).Click(),
                x => x.is_on_page_with_title("Batches"));
            return new BatchListPageWrapper(this);
        }

        // ----------------------------------- Alphabetical
        public static class Controls
        {
            public static AngularNavigationControlWrapper Batches(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkBatches"));
            }
            public static AngularNavigationControlWrapper CreateBatch(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddNewBatch"));
            }
            public static AngularNavigationControlWrapper Dataloads(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkDataloads"));
            }
            public static AngularNavigationControlWrapper SearchAccounts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkSearchAccounts"));
            }
            public static AngularNavigationControlWrapper SubstantialList(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkSubstantialList"));
            }
        }
    }
}