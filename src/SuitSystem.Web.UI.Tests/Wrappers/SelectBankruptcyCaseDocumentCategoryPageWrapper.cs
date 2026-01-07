using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SelectBankruptcyCaseDocumentCategoryPageWrapper : IPageWrapper
	{
		private readonly BankruptcyCaseDetailsPageWrapper _bankruptcyCaseDetailsPageWrapper;
		private readonly IBrowserContext _browserContext;

		public SelectBankruptcyCaseDocumentCategoryPageWrapper(IPageWrapper pageWrapper, BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper)
		{
			_bankruptcyCaseDetailsPageWrapper = bankruptcyCaseDetailsPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BankruptcyClaimsSelectDocumentsPageWrapper Claims()
		{
			PickDocumentCategory(DocumentCategory.BankruptcyClaims);
			this.UiState(x => x.WaitForSpinnerToHide());
			return new BankruptcyClaimsSelectDocumentsPageWrapper(this, _bankruptcyCaseDetailsPageWrapper);
		}
		public BankruptcyClientLettersSelectDocumentsPageWrapper ClientLetters()
		{
			PickDocumentCategory(DocumentCategory.BankruptcyClientLetters);
			this.UiState(x => x.WaitForSpinnerToHide());
			return new BankruptcyClientLettersSelectDocumentsPageWrapper(this, _bankruptcyCaseDetailsPageWrapper);
		}

		private void PickDocumentCategory(DocumentCategory documentCategory)
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.DropDownListWithId("documentCategory").Select(documentCategory.Description),
				x => x.WaitUntil(z => z.CheckBoxWithNameAndDataAttribute("documentTypes", "value", documentCategory.Documents.First(y => y.DisplayOnWeb).Key)
						.IsVisible().IsTrue, errorMessage: "wait for " + documentCategory.Description + " options to exist"));
		}
	}
}