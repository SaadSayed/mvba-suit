using FluentBrowserAutomation;

using FluentWebControls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public abstract class SuitCaseRelatedPageBase : IPageWrapper
	{
		public readonly SuitCaseDetailPageWrapper SuitCaseDetailPageWrapper;
		private readonly IBrowserContext _browserContext;

		protected SuitCaseRelatedPageBase(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
		{
			SuitCaseDetailPageWrapper = suitCaseDetailPageWrapper;
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		protected static string GetLinkId(LinkData linkData)
		{
			return $"lnk{((ILinkData)linkData).Id}"; //.Href.Replace('/', '_').TrimStart('_');
		}

		public SuitCaseDetailPageWrapper ReturnToCase()
		{
			this.UiState(x =>
			{
				if (x.NavigationControlWithText("Return to Case").Exists().IsTrue)
				{
					x.NavigationControlWithText("Return to Case").ClickAndWaitForAngular();
				}
				else if (x.NavigationControlWithText(" Case").Exists().IsTrue)
				{
					x.NavigationControlWithText(" Case").ClickAndWaitForAngular();
				}
				x.WaitForSpinnerToHide(60);
			});
			return SuitCaseDetailPageWrapper;
		}
		
		public SuitCaseDetailPageWrapper BackToCase()
		{
			return ReturnToCase();
		}
	}
}