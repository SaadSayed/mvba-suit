using FluentBrowserAutomation;

using JetBrains.Annotations;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class StateCourtNewPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public StateCourtNewPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        [NotNull]
        public StateCourtCountListPageWrapper Save(string expectedError = null)
        {
            this.UiState("Click save button",
                x =>
                {
                    x.WaitUntil(y => Controls.Save(y).IsVisible().IsTrue);
                    Controls.Save(x).ClickAndWait(y => Controls.StateCourtList(x).IsVisible().IsTrue);
                }
            );
            if (expectedError is null)
            {
                this.UiState("check success message",
                    x => x.get_save_success_message_angular<StateCourt>(),
                    x => x.is_on_Edit_page<StateCourt>());
                return new StateCourtCountListPageWrapper(this);
            }

            this.UiState("check failure message",
                x => x.get_error_message_angular(expectedError)
            );

            // ReSharper disable once AssignNullToNotNullAttribute
            return null; // intentional, will throw if used
        }

        public StateCourtNewPageWrapper SetCourtNumber(string courtNumber)
        {
            this.UiState(
                x => x.WaitForSpinnerToHide(),
                x => x.InputWithLabel("Court Number:").SetTo(courtNumber),
                x => x.WaitUntil(y => y.InputWithLabel("Court Number:").HasTextValue(courtNumber))
            );
            return this;
        }

        public StateCourtNewPageWrapper SetCourtType(CourtType courtType)
        {
            this.UiState(
                x => x.DropDownListWithLabel("Type:").Select(courtType.Description)
            );
            return this;
        }

        public StateCourtNewPageWrapper SelectCounties(params string[] counties)
        {
            foreach (var county in counties)
            {
                var county1 = county;
                this.UiState(
                    x => Controls.Counties(x).Select(county1)
                );
            }
            return this;
        }


        public class Controls
        {
            public static AngularMultiSelectWrapper Counties(IBrowserContext x)
            {
                return x.MultiSelectWithLabel("Counties:");
            }

            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSave"));
            }
            public static AngularNavigationControlWrapper StateCourtList(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("State Court List"));
            }
        }
    }
}