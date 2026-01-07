using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class GenerateDocumentProcessWrapper : IPageWrapper
	{
		public GenerateDocumentProcessWrapper(IPageWrapper pageWrapper)
		{
			BrowserContext = pageWrapper.BrowserContext;
		}

		public IBrowserContext BrowserContext { get; }

		public void Generate2(string expectedResult)
		{
			this.UiState("generate document, expect " + expectedResult,
				x => x.NavigationControlWithId("btnGenerate").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide(),
				x => x.TableWithId("documentGenerationResults")
					.Rows().First()
					.CellWithIndex(2).Text().ShouldBeEqualTo(expectedResult)
				);
		}

		public void Generate(string expectedResult, string title = "")
		{
			this.UiState("generate document, expect " + expectedResult,
				x => x.NavigationControlWithId("btnGenerate").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.TableWithId("documentGenerationResults").IsVisible().IsTrue, errorMessage: "waiting for document generation results to appear", secondsToWait: 30),
				x => x.is_on_page_with_title(title),
				x => x.TableWithId("documentGenerationResults")
					.Rows().First()
					.CellWithIndex(2).Text().ShouldBeEqualTo(expectedResult)
			);
		}
	}
}