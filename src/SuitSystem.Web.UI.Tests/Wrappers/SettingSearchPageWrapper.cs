using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class SettingSearchPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public SettingSearchPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;
    }
}