using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class SortBankruptcyTractsPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public SortBankruptcyTractsPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public class Controls
        {
            public static AngularNavigationControlWrapper Sort(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Sort"));
            }
        }
    }
}