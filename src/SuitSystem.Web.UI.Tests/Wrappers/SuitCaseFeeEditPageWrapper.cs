using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitCaseFeeEditPageWrapper : SuitCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;

		public SuitCaseFeeEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public SuitCaseDetailPageWrapper Delete()
		{
			this.UiState(
				x => x.ButtonWithText("Delete").ClickAndWaitForAngular(),
				x => new YesNoModalWrapper(this, "deleteModal_btnDelete").ClickYes()
			);
			return new SuitCaseDetailPageWrapper(this);
		}

		public SuitCaseFeeNewPageWrapper AddNewCaseFee()
		{
			this.UiState(x => x.LinkWithId("lnkAddNew").ClickAndWaitForAngular());
			return new SuitCaseFeeNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}
		
		public SuitCaseDetailPageWrapper ReturnToCaseDetail()
		{
			this.UiState(x => x.NavigationControlWithId("btnReturnToCase").ClickAndWaitForAngular());
			this.UiState(x => x.WaitForSpinnerToHide());
			return new SuitCaseDetailPageWrapper(this);
		}

		public SuitCaseFeeEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<CaseFee>();

			return this;
		}
	}
}