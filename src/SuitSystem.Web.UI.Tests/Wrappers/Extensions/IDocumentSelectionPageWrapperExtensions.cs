using SuitSystem.Core.Domain.NamedConstants;

namespace SuitSystem.Web.UI.Tests.Wrappers.Extensions
{
    public static class IDocumentSelectionPageWrapperExtensions
    {
        public static T Select<T>(this T wrapper, DocumentType documentType) where T : IDocumentSelectionPageWrapper
        {
            wrapper.BrowserContext.CheckBoxWithNameAndDataAttribute("documentTypes", "value", documentType.Key).CheckIt();

            return wrapper;
        }
    }
}