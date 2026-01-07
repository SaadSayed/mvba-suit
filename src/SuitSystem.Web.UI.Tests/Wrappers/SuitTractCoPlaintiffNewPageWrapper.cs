using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitTractCoPlaintiffNewPageWrapper : SuitCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;
		public SuitTractCoPlaintiffNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public SuitTractCoPlaintiffEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<TractCoPlaintiff>();

			return new SuitTractCoPlaintiffEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitTractCoPlaintiffEditPageWrapper SaveWithErrorMessage(string message)
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetErrorMessageAngular(message);

			this.UiState(x => x.is_on_Edit_page<TractCoPlaintiff>());
			return new SuitTractCoPlaintiffEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}
	}
}