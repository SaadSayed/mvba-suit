using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using OpenQA.Selenium.Interactions;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitDefendantEditPageWrapper : SuitCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;
		public SuitDefendantEditPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

        public SuitDefendantEditPageWrapper(AnswerNewPageWrapper suitCaseDetailPageWrapper)
            : base(new SuitCaseDetailPageWrapper(suitCaseDetailPageWrapper), suitCaseDetailPageWrapper)
        {
            _browserContext = suitCaseDetailPageWrapper.BrowserContext;
        }
        public SuitDefendantEditPageWrapper(AnswerEditPageWrapper suitCaseDetailPageWrapper)
            : base(new SuitCaseDetailPageWrapper(suitCaseDetailPageWrapper), suitCaseDetailPageWrapper)
        {
            _browserContext = suitCaseDetailPageWrapper.BrowserContext;
        }

        public AnswerNewPageWrapper AddAnswer()
		{
			this.UiState(
				x => x.NavigationControlWithText(" Answer").ClickAndWaitForAngular(),
				x => x.is_on_page_with_title("New Answer")
				);
			return new AnswerNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public AnswerEditPageWrapper EditARandomAnswer(string answer)
		{
			this.UiState(x =>
				{
					x.WaitUntil(y => y.LinkWithText(answer).Exists().IsTrue);
					var link = x.LinkWithText(answer);
					link.ScrollToIt();
					link.ClickAndWaitForAngular();
			},
				x => x.is_on_Edit_page<Answer>()
				);
			return new AnswerEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public CitationEditPageWrapper EditFirstCitation()
		{
			this.UiState(
				x =>
				{
					x.WaitForSpinnerToHide();
					new Actions(x.Browser).MoveToElement(x.ListWithId("lstTracts").Element.RemoteWebElement).Perform();
					x.WaitUntil(y => y.LinkWithId("citation_0").Exists().IsTrue);
					var link = x.LinkWithId("citation_0");
					link.ScrollToIt();
					link.ClickAndWaitForAngular();
				},
				x => x.is_on_Edit_page<Citation>()
				);
			return new CitationEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitDefendantEditPageWrapper Previous()
		{
			this.UiState(x => x.NavigationControlWithId("lnkPrevious").ClickAndWaitForAngular());
			return this;
		}

		public SuitDefendantEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessage2Angular<Defendant>();
			return this;
		}

		public SuitDefendantNewPageWrapper NewDefendant()
		{
			this.UiState(
				x => x.NavigationControlWithText(" New").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide(),
				x => x.is_on_page_with_title("New Defendant")
			);
			return new SuitDefendantNewPageWrapper(SuitCaseDetailPageWrapper, this);
		}

        public static class Controls
        {
            public static DropDownListWrapper DefendantType(IBrowserContext x)
            {
                return x.DropDownListWithId("defendantType");
            }
        }
	}
}