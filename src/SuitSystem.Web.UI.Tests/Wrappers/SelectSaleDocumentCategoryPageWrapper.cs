using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SelectSaleDocumentCategoryPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly SaleWorkingSetPageWrapper _saleWorkingSetPageWrapper;

		public SelectSaleDocumentCategoryPageWrapper(IPageWrapper pageWrapper, SaleWorkingSetPageWrapper saleWorkingSetPageWrapper)
		{
			_saleWorkingSetPageWrapper = saleWorkingSetPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		private void PickDocumentCategory(DocumentCategory documentCategory)
		{
			this.UiState(x => x.WaitForSpinnerToHide());
			this.UiState(x => x.DropDownListWithId("documentCategory").Select(documentCategory.Description),
				x => x.WaitUntil(z => z.CheckBoxWithNameAndDataAttribute("documentTypes", "value", documentCategory.Documents.First(y => y.DisplayOnWeb).Key)
						.IsVisible().IsTrue, errorMessage: "wait for " + documentCategory.Description + " options to exist"));
		}

		public SaleSelectDocumentsPageWrapper Sale()
		{
			PickDocumentCategory(DocumentCategory.Sales);
			return new SaleSelectDocumentsPageWrapper(this, _saleWorkingSetPageWrapper);
		}
	}
}