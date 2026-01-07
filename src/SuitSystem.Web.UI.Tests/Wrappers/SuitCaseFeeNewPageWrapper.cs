using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitCaseFeeNewPageWrapper : SuitCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;
		public SuitCaseFeeNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
			SetTypeTo(SuitCaseFeeType.CourtCosts);
		}

		public SuitCaseFeeEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<CaseFee>();

			return new SuitCaseFeeEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitCaseFeeNewPageWrapper SetTypeTo(SuitCaseFeeType caseFeeType)
		{
			this.UiState(x => x.InputWithLabel("Case Fee Type: ").SetTo(caseFeeType.Description));
			return this;
		}
	}
}