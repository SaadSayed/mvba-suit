using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitIntervenorEditPageWrapper : SuitCaseRelatedPageBase
	{
		public SuitIntervenorEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
		}

		public SuitIntervenorEditPageWrapper Save()
		{
			this.UiState(x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
				x => x.get_save_success_message_angular<Party>(),
				x => x.is_on_Edit_Intervenor_page());
			return this;
		}
	}
}