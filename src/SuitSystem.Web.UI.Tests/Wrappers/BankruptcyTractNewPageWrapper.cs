using System;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyTractNewPageWrapper : BankruptcyCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;

		public BankruptcyTractNewPageWrapper(BankruptcyCaseDetailsPageWrapper editCasePageWrapper, IPageWrapper pageWrapper)
			: base(editCasePageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public EnterprisePropertySearchModalWrapper AddFromEnterpriseSearch()
		{
			this.UiState(x => x.NavigationControlWithId("btnSearchPropertyAccounts").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsTrue, errorMessage: "wait for search dialog to be visible"));
			return new EnterprisePropertySearchModalWrapper(this);
		}

		public BankruptcyTractNewPageWrapper FillMinimalFields()
		{

			this.UiState(
				x => x.WaitForSpinnerToHide(),
					x => x.InputWithLabel("Account Number:").SetTo(Guid.NewGuid().ToString()),
					x => x.TextBoxWithLabel("Legal Description:").SetTo("Legal Description"),
					x => x.DropDownListWithLabel("Property Type:").SetTo("Real")
				);
			return this;
		}

		public BankruptcyTractEditPageWrapper Save()
        {
            var countBankruptcyTractsBefore = CountBankruptcyTracts();
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<BankruptcyTract>();
			this.UiState(x => x.WaitForSpinnerToHide());
            this.UiState(x => x.WaitUntil(y => CountBankruptcyTracts() > countBankruptcyTractsBefore));
			return new BankruptcyTractEditPageWrapper(CaseDetailsPageWrapper, this);
		}

        private static int CountBankruptcyTracts()
        {
            new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1));
            using (var session = IoCUtility.GetInstance<IRavenDbRepository>().OpenSessionForQuery)
            {
                var query = session.Query<BankruptcyCaseTractSearchIndex.BankruptcyCaseTractSearchFields, BankruptcyCaseTractSearchIndex>();
                var r1 = session.GetAllFrom(query).ToList();
                return r1.Count;
            }
        }

        public BankruptcyTractNewPageWrapper CreateFromBatch()
		{
			this.UiState(
                x=> x.WaitUntil(y=> y.DropDownListWithLabel("Create a Bankruptcy Tract from Batch:").Exists().IsTrue),
				x => x.DropDownListWithLabel("Create a Bankruptcy Tract from Batch:").SelectAnyOptionExcept("Select"),
				x => x.WaitForSpinnerToHide()
				);
			return this;
		}
	}
}