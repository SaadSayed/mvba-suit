using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public sealed class AttorneyEditPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public AttorneyEditPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;
		public string SelectedAttorneyName { get; set; }

		public AttorneyListPageWrapper ReturnToAttorneyList()
		{
			this.UiState(x => Controls.BreadCrumb.AttorneyListLink(x).Click());
			return new AttorneyListPageWrapper(this);
		}

		public AttorneyEditPageWrapper Save()
		{
			this.UiState("save attorney",
				x => Controls.SaveButton(x).Click(),
				x => x.get_save_success_message_angular<Attorney>(),
				x => x.is_on_Edit_page<Attorney>());
			return new AttorneyEditPageWrapper(this);
		}

		public static class Controls
		{
			public static SpanWrapper Address(IBrowserContext x)
			{
				return x.SpanWithId("address");
			}

			public static SpanWrapper EmailAddress(IBrowserContext x)
			{
				return x.SpanWithId("email");
			}

			public static AngularNavigationControlWrapper SaveButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.ButtonWithText("Save"));
			}

			public static class BreadCrumb
			{
				public static AngularNavigationControlWrapper AttorneyListLink(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.LinkWithText("Attorney List"));
				}
			}
		}
	}
}