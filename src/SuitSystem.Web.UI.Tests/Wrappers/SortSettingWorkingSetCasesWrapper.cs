using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class SortSettingWorkingSetCasesWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public SortSettingWorkingSetCasesWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public class Controls
        {
            public static AngularNavigationControlWrapper Sort(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Sort"));
            }
            public static DivWrapper SelectSortEntitiesDiv(IBrowserContext x)
            {
                return x.DivWithId("selectSortEntities");
            }
        }
    }
}