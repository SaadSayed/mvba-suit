using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class WorkingSetListWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public WorkingSetListWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
			this.UiState(x => x.is_on_page_with_title("My Working Sets"));
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SuitCaseNewPageWrapper CreateNewCase_click_Create_Case()
		{
			return Start.WithANewSuit_click_Create_Case();
		}

		public SuitCaseNewPageWrapper CreateNewCase_click_Add()
		{
			return Start.WithANewSuit_click_Create_Case();
		}

		public WorkingSetFromWorkingSetListNewModalWrapper CreateNewWorkingSet()
		{
			this.UiState(x => x.NavigationControlWithId("btnAddWorkingSet").ClickAndWaitForAngular());
			this.UiState(x => x.WaitUntil(y => y.DivWithId("addWorkingSetModal").IsVisible().IsTrue));
			return new WorkingSetFromWorkingSetListNewModalWrapper(this);
		}

		public SaleWorkingSetPageWrapper EditAsSale(string saleId)
		{
			var workingSet = IoCUtility.GetInstance<IRepository>().GetAll<WorkingSet>().First();
			this.UiState(x => x.LinksWithClassName("workingSets").First(y => y.Text.Contains(workingSet.Name)).ClickAndWaitForAngular());
			return new SaleWorkingSetPageWrapper(this);
		}

		public WorkingSetNormalTypePageWrapper EditFirstAsNormalWorkingSet()
		{
			var workingSet = IoCUtility.GetInstance<IRepository>().GetAll<WorkingSet>().First();
			this.UiState(x => x.LinksWithClassName("workingSets").First(y => y.Text.Contains(workingSet.Name)).ClickAndWaitForAngular());
			return new WorkingSetNormalTypePageWrapper(this);
		}

		public SaleWorkingSetPageWrapper EditFirstAsSale()
		{
			var workingSet = IoCUtility.GetInstance<IRepository>().GetAll<WorkingSet>().First();
			this.UiState(x => x.LinksWithClassName("workingSets").First(y => y.Text.Contains(workingSet.Name)).ClickAndWaitForAngular());
			return new SaleWorkingSetPageWrapper(this);
		}

		public SettingWorkingSetWrapper EditFirstAsSetting()
		{
			var workingSet = IoCUtility.GetInstance<IRepository>().GetAll<WorkingSet>().First();
			this.UiState(x => x.LinksWithClassName("workingSets").First(y => y.Text.Contains(workingSet.Name)).ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.WaitForPendingRequests());
			this.UiState(x => new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1)));
			return new SettingWorkingSetWrapper(this);
		}

		public IList<string> WorkingSetIds()
		{
			List<string> knownSaleIds = null;
			this.UiState(x =>
				knownSaleIds = x.ListWithId("workingSets")
					.Rows()
					.Select(y => y.Id)
					.Select(y => y.Split('_').Last())
					.ToList()
				);
			return knownSaleIds;
		}
	}
}