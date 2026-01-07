using System.Linq;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SaleWorkingSetPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public SaleWorkingSetPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public AddRemoveTractsFromSaleModalWrapper AddTracts()
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => Controls.AddTracts(x).Click());
			return new AddRemoveTractsFromSaleModalWrapper(this);
		}

		public SaleWorkingSetPageWrapper Delete()
		{
			this.UiState(x => Controls.Delete(x).Click(),
				x => new YesNoModalWrapper(this, "deleteModal").ClickYes(),
				x => x.get_delete_success_message_angular<Sale>()
			);
			return this;
		}

		public SaleTractEditPageWrapper EditFirstTract()
		{
			AngularNavigationControlWrapper navigationControlWithClassName = null;
			this.UiState(x =>
				{
					x.WaitUntil(y =>
						{
							navigationControlWithClassName = Controls.EditTract(x);
							return !(navigationControlWithClassName is null);
						},
						errorMessage:"wait for editTract element to be displayed");
				},
				x =>
				{
                    navigationControlWithClassName.Click();
				});
			return new SaleTractEditPageWrapper(this);
		}

		public SaleHistoryPageWrapper NavigateToSaleHistory()
		{
			this.UiState(x => Controls.History(x).Click());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SaleHistoryPageWrapper(this);
		}

		public AddRemoveTractsFromSaleModalWrapper ReactivateTracts()
		{
			this.UiState(x => Controls.ReactivateTracts(x).Click());
			return new AddRemoveTractsFromSaleModalWrapper(this);
		}

		public AddRemoveTractsFromSaleModalWrapper RemoveTracts()
		{
			this.UiState(x => Controls.RemoveTracts(x).Click());
			return new AddRemoveTractsFromSaleModalWrapper(this);
		}

		public SaleWorkingSetPageWrapper Save()
		{
			this.UiState(x => Controls.Save(x).Click());
			return this;
		}

		public SaleWorkingSetPageWrapper ReturnToSale()
		{
			this.UiState(x => Controls.ReturnToSale(x).Click());
			this.UiState(x => x.WaitForPendingRequests());
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public SelectSaleDocumentCategoryPageWrapper SelectDocuments()
		{
			this.UiState(x => Controls.SelectDocuments(x).Click());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SelectSaleDocumentCategoryPageWrapper(this, this);
		}

		public SaleCaseListWorkingSetPageWrapper SortCases()
		{
			this.UiState(x => Controls.SortCases(x).Click());
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.WaitUntil(y => y.DivWithId("selectSortEntities").IsVisible().IsTrue));
			this.UiState(x => x.NavigationControlWithText("Sort").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SaleCaseListWorkingSetPageWrapper(this);
		}

        public static class Controls
        {
            public static AngularNavigationControlWrapper SortCases(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkSortCases"));
            }
            public static AngularNavigationControlWrapper SelectDocuments(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Select Documents"));
            }
            public static AngularNavigationControlWrapper ReturnToSale(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("returnToSale"));
            }
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Save"));
            }
            public static AngularNavigationControlWrapper AddTracts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Add Tracts"));
            }
            public static AngularNavigationControlWrapper RemoveTracts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Remove Tracts"));
            }
            public static AngularNavigationControlWrapper ReactivateTracts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("Reactivate Tracts"));
            }
            public static AngularNavigationControlWrapper History(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkHistory"));
            }
            public static AngularNavigationControlWrapper Delete(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Delete"));
            }
            public static AngularNavigationControlWrapper NoTractsToAdd(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("No Tracts to add"));
            }
            public static AngularNavigationControlWrapper NoTractsToRemove(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithText("No Tracts to remove"));
            }

            [CanBeNull]
            public static AngularNavigationControlWrapper EditTract(IBrowserContext x)
            {
                var firstOrDefault = x.NavigationControlsWithClassName("editTract").FirstOrDefault();
                if (firstOrDefault is null)
                {
                    return null;
                }
                return new AngularNavigationControlWrapper(firstOrDefault);
            }

        }
	}
}