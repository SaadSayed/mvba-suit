using System;
using System.Linq;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitDefendantNewPageWrapper : SuitCaseRelatedPageBase, ICanSetCountry, IHaveMailingAddress
	{
		public SuitDefendantNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
		}

		public SuitDefendantNewPageWrapper FillMinimalFields(string name = "Bob")
		{
			SetDefendantNameTo(name, "D", DateTime.Today.DayOfWeek.ToString());
			return this;
		}

		public SuitDefendantEditPageWrapper Save(string errorMessage = null, string resultantPage = "edit")
		{
			this.UiState(x => Controls.Save(x).Click(),
				x =>
				{
					if (errorMessage is null)
					{
						x.get_save_success_message_angular<Defendant>();
					}
					else
					{
						x.get_error_message_angular(errorMessage);
					}
				},
				x =>
				{
					if (resultantPage == "add")
					{
						x.is_on_New_page<Defendant>();
					}
					else
					{
						x.is_on_Edit_page<Defendant>();
					}
				});
			return new SuitDefendantEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitDefendantNewPageWrapper SetDefendantNameTo(string first, string middle, string last, string suffix = null)
		{
			var name = string.Join(" ", new[] { first ?? "", middle ?? "", last ?? "" }.Where(x => x.Length > 0).ToArray());
			if (!string.IsNullOrEmpty(suffix))
			{
				name += ", " + suffix;
			}
			this.UiState(
				x => x.WaitUntil(y =>
				{
					y.InputWithLabel("Name:").SetTo(name);
					if (y.InputWithLabel("Alias:").IsVisible().IsTrue)
					{
						y.InputWithLabel("Alias:").Focus();
					}
					return y.InputWithLabel("First:").HasTextValue(first);
				}, errorMessage:"wait for first name to have value '" + first + "'", secondsToWait:3),
				x => x.WaitForPendingRequests(),
				x => x.WaitForSpinnerToHide(60)
				);
			return this;
		}

        public class Controls
        {
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSave"));
            }
            public static AngularNavigationControlWrapper Case(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText(" Case"));
            }
            public static AngularNavigationControlWrapper Delete(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Delete"));
            }
            public static AngularNavigationControlWrapper AddAnswer(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("addAnswer"));
            }
            public static AngularNavigationControlWrapper New(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText(" New"));
            }
            public static AngularNavigationControlWrapper Reactivate(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Reactivate"));
            }
            public static AngularNavigationControlWrapper Deactivate(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Deactivate"));
            }
            public static AngularNavigationControlWrapper Next(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkNext"));
            }
            public static AngularNavigationControlWrapper Previous(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("lnkPrevious"));
            }
        }
	}
}