using System;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitPlaintiffNewPageWrapper : SuitCaseRelatedPageBase
	{
		public SuitPlaintiffNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
		}

		public SuitPlaintiffNewPageWrapper AsMvbaClient()
		{
			select_Mvba_client();
			return this;
		}

		public SuitPlaintiffNewPageWrapper AsNonMvbaClient()
		{
			select_non_Mvba_client();
			this.UiState(x => x.InputWithLabel("Name: ").SetTo("Bob P " + DateTime.Today.DayOfWeek));
			return this;
		}

		public SuitPlaintiffEditPageWrapper Save()
		{
			this.UiState(x => x.ButtonWithText("Save").ClickAndWaitForAngular(),
				x => x.is_on_Edit_Suit_Plaintiff_page(),
				x => x.get_success_message_angular("Plaintiff was successfully saved"));
			return new SuitPlaintiffEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		private void select_Mvba_client()
		{
			this.UiState(x => x.InputWithLabel("Client: ").SelectAnyOptionExcept(ClientType.NonMvbaClient.Description));
		}

		private void select_non_Mvba_client()
		{
			this.UiState(x => x.InputWithLabel("Client: ").SetTo(ClientType.NonMvbaClient.Description));
		}

		public AttorneyLookupModalWrapper SearchImpact()
		{
			this.UiState(
				x => x.NavigationControlWithId("lnkSearchAttorneys").ClickAndWaitForAngular(),
				x => x.DivWithId("attorneySearchModal").ShouldBeVisible(),
				x => x.WaitUntil(y => y.RadioOptionWithId("attorney_0").Exists().IsTrue, errorMessage: "wait for search results"));
			return new AttorneyLookupModalWrapper(SuitCaseDetailPageWrapper, this);
		}
	}
}