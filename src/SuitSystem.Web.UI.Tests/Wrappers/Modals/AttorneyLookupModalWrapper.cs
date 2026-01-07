using System.Linq;

using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class AttorneyLookupModalWrapper : SuitCaseRelatedPageBase
	{
		public AttorneyLookupModalWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
		}

		public AnswerEditPageWrapper Add_and_return_to_Edit_Answer_page()
		{
			ClickAdd();
			return new AnswerEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitPlaintiffEditPageWrapper Add_and_return_to_Edit_Plaintiff_page()
		{
			this.UiState(x => x.Buttons().Where(y=>y.Text == "Add").First(y => y.IsVisible().IsTrue).ClickAndWaitForAngular());
			this.UiState(x => x.WaitUntil(y => !y.DivWithId("attorneySearchModal").IsVisible().IsTrue, errorMessage: "wait for attorney search form to appear"));
			return new SuitPlaintiffEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public AnswerNewPageWrapper Add_and_return_to_New_Answer_page()
		{
			ClickAdd();
			return new AnswerNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitPlaintiffEditPageWrapper Cancel_and_return_to_Edit_Plaintiff_page()
		{
			ClickCancel();
			return new SuitPlaintiffEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		private void ClickAdd()
		{
			this.UiState(x => x.Buttons().First(y => y.Text == "Add").ClickAndWaitForAngular());
			WaitForFormToHide();
		}

		private void ClickCancel()
		{
			this.UiState(x => x.NavigationControlWithText("Cancel").ClickAndWaitForAngular());
			WaitForFormToHide();
		}

		private void WaitForFormToHide()
		{
			this.UiState(x => x.WaitUntil(y => !y.DivWithId("attorneySearchModal").IsVisible().IsTrue, errorMessage: "wait for attorney search form to appear"));
		}
	}
}