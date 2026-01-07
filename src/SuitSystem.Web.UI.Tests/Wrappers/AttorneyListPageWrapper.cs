using System;
using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public sealed class AttorneyListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public AttorneyListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public AttorneyEditPageWrapper EditAttorney(Attorney attorney)
		{
			this.UiState(x => x.TextBoxWithId("searchByAttorneyName").SetTo(attorney.Name));
			this.UiState(x => x.WaitForPendingRequests());
			this.UiState(x => x.WaitUntil(y =>
			{
				var listWithId = y.ListWithId("lstAttorneys");
				if (listWithId is null)
				{
					Console.WriteLine("Attorney list was null");
					x.RefreshPage();
					return false;
				}
				var listItemWrappers = listWithId.Rows();
				if (listItemWrappers is null)
				{
					Console.WriteLine("rows was null");
					x.RefreshPage();
					return false;
				}
				return listItemWrappers.Any();
			}, errorMessage:"wait for attorney list to populate"));
			this.UiState(x => x.ListWithId("lstAttorneys").RowWithId(BrowserTestBase.GetListItemId(attorney.Id)).ClickAndWaitForAngular());
			this.UiState(
				x => x.WaitUntil(y => Controls.AttorneyList(y).IsVisible().IsTrue)
			);
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.WaitForPendingRequests());
			return new AttorneyEditPageWrapper(this);
		}


        public class Controls
        {
            public static AngularNavigationControlWrapper AttorneyList(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Attorney List"));
            }
        }
	}
}