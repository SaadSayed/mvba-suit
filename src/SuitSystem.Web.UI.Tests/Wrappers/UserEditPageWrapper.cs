using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class UserEditPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public UserEditPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public UserEditPageWrapper ChangeEFileTexasEmail(string email)
		{
			this.UiState("change user eFiling email",
				x => Controls.EfilingEmail(x).SetTo(email));
			return new UserEditPageWrapper(this);
		}

		public UserEditPageWrapper ChangeEFileTexasPassword(string password)
		{
			this.UiState("change user eFiling password",
				x => Controls.ShowPassword(x).CheckIt(),
				x => Controls.EfilingPassword(x).SetTo(""),
				x => Controls.EfilingPassword(x).SetTo(password),
				x => Controls.ShowPassword(x).UncheckIt()
			);
			return new UserEditPageWrapper(this);
		}

		public HomePageWrapper ReturnToHomePage()
		{
			this.UiState(x => x.LinksWithClassName("navbar-brand").First().ClickAndWaitForAngular());
			return new HomePageWrapper(_browserContext);
		}

		public UserListPageWrapper ReturnToUsersList()
		{
			this.UiState(x => Controls.UserListLink(x).Click());
			return new UserListPageWrapper(this);
		}

		public UserEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<User>();
			return new UserEditPageWrapper(this);
		}

		public static class Controls
		{
			[Pure]
			public static CheckBoxWrapper CanRequestMassMail(IBrowserContext x)
			{
				return x.CheckBoxWithLabel("Can Request Mass Mail:");
			}

			[Pure]
			public static TextBoxAndLabelWrapper EfilingEmail(IBrowserContext x)
			{
				return new TextBoxAndLabelWrapper(x, "eFiling Email:");
			}

			[Pure]
			public static IAmGenericInputThatCanBeChanged EfilingPassword(IBrowserContext x)
			{
				return x.InputWithLabel("eFiling Password:");
			}

			[Pure]
			public static IAmGenericInputThatCanBeChanged ShowPassword(IBrowserContext x)
			{
				return x.CheckBoxWithId("showHidePassword");
			}

			[Pure]
			public static AngularNavigationControlWrapper UserListLink(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.LinkWithText("User List"));
			}
		}
	}
}