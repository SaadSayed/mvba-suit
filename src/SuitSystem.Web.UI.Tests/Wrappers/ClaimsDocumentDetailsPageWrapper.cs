using System.Collections.Generic;
using System.Linq;

using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class ClaimsDocumentDetailsPageWrapper : IPageWrapper
	{
		private readonly BankruptcyCaseDetailsPageWrapper _bankruptcyCaseDetailsPageWrapper;
		private readonly IBrowserContext _browserContext;

		public ClaimsDocumentDetailsPageWrapper(IPageWrapper pageWrapper, BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper)
		{
			_bankruptcyCaseDetailsPageWrapper = bankruptcyCaseDetailsPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BankruptcyDocumentGenerationResultsPageWrapper Generate(string expectedResult = "Success")
		{
			new GenerateDocumentProcessWrapper(this).Generate2(expectedResult);
			return new BankruptcyDocumentGenerationResultsPageWrapper(this, _bankruptcyCaseDetailsPageWrapper);
		}

		public ClaimsDocumentDetailsPageWrapper SelectClaimants()
		{
			this.UiState(x => x.CheckBoxesWithName("claimants").First().ClickAndWaitForAngular());
			return this;
		}

		public ClaimsDocumentDetailsPageWrapper SelectPotentialClaimants()
		{
			this.UiState(x => x.CheckBoxesWithName("potentialClaimants").ForEach(y => y.ClickAndWaitForAngular()));
			return this;
		}

		public ClaimsDocumentDetailsPageWrapper SelectSigningAttorney()
		{
			this.UiState(x => x.DropDownListWithLabel("Signing Attorney:").SelectAnyOptionExcept("Select"));
			return this;
		}
	}
}