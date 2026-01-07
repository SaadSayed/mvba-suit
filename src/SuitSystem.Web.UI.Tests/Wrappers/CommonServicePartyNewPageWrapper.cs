using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CommonServicePartyNewPageWrapper : ICanSetCountry
    {
        private readonly IBrowserContext _browserContext;

        public CommonServicePartyNewPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public CommonServicePartyEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<CommonServiceParty>();

            return new CommonServicePartyEditPageWrapper(this);
        }
    }
}