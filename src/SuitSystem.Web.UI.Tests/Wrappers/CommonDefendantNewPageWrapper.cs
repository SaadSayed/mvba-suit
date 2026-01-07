using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CommonDefendantNewPageWrapper : ICanSetCountry, IHaveMailingAddress
    {
        private readonly IBrowserContext _browserContext;

        public CommonDefendantNewPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public CommonDefendantEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<CommonDefendant>();

            return new CommonDefendantEditPageWrapper(this);
        }
    }
}