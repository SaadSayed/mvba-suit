using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class CoPlaintiffTypeNewPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public CoPlaintiffTypeNewPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public CoPlaintiffTypeEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<CoPlaintiffType>();

            return new CoPlaintiffTypeEditPageWrapper(this);
        }
    }
}