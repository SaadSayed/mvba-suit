using FluentBrowserAutomation;

using OpenQA.Selenium;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public static class TextBoxWrapperExtensions
    {
        public static IWebElement Parent(this IHaveBasicInfo elementWrapper)
        {
            var parent = elementWrapper.Element.FindElement(By.XPath(".."));
            return parent;
        }
    }
}