using FluentBrowserAutomation;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class SaleSearchPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public SaleSearchPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;
    }
}