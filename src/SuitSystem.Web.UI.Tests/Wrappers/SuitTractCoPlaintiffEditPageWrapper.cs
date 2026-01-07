using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitTractCoPlaintiffEditPageWrapper : SuitCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;
		public SuitTractCoPlaintiffEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public SuitTractCoPlaintiffEditPageWrapper AddCoPlaintiffAmountsForYear(string year)
		{
			this.UiState(x => x.TextBoxWithId("addYear").SetTo(year),
				x => Controls.AddAmount(x).Click());
			return this;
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

        public class Controls
        {
            public static AngularNavigationControlWrapper EditAmounts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("edit_amounts"));
            }
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Save"));
            }
            public static AngularNavigationControlWrapper AddAmount(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("add_newAmount"));
            }
        }
	}
}