using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class AddIntervenorTaxesModalWrapper : SuitCaseRelatedPageBase
	{
		private readonly SuitTractEditPageWrapper _suitTractEditPageWrapper;

		public AddIntervenorTaxesModalWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, SuitTractEditPageWrapper suitTractEditPageWrapper)
			: base(suitCaseDetailPageWrapper, suitTractEditPageWrapper)
		{
			_suitTractEditPageWrapper = suitTractEditPageWrapper;
		}

		public AddIntervenorTaxesModalWrapper Fill(string partyName, string taxYears, string totalDue)
		{
			this.UiState(
				x => x.DropDownListWithLabel("Party:").Select(partyName),
				x => x.TextBoxWithLabel("Tax Years:").SetTo(taxYears),
				x => x.TextBoxWithLabel("Total Due:").SetTo(totalDue)
			);
			return this;
		}

		public SuitTractEditPageWrapper Save()
		{
			this.UiState(
				x => Controls.AddIntervenorTaxes(x).Click(),
				x => x.get_success_message_angular("Intervenor taxes successfully saved.")
			);
			return _suitTractEditPageWrapper;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper AddIntervenorTaxes(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnAddIntervenorTaxes"));
            }
        }
	}
}