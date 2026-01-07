using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public class LegalDocumentNewPageWrapper : IPageWrapper
    {
        private readonly IBrowserContext _browserContext;

        public LegalDocumentNewPageWrapper(IPageWrapper pageWrapper)
        {
            _browserContext = pageWrapper.BrowserContext;
        }

        IBrowserContext IPageWrapper.BrowserContext => _browserContext;

        public LegalDocumentEditPageWrapper Save()
        {
            new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<LegalDocument>();

            return new LegalDocumentEditPageWrapper(this);
        }
    }
}