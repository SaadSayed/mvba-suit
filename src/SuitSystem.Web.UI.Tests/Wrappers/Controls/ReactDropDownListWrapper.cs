using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using OpenQA.Selenium;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class ReactDropDownListWrapper : IAmInputThatCanBeChanged
    {
        private readonly IBrowserContext _browserContext;
        private readonly string _label;
        private readonly string _id;

        public ReactDropDownListWrapper(IBrowserContext browserContext, string label=null, string id=null)
        {
            _label = label;
            _id = id;
            _browserContext = browserContext;
        }

        public bool ShouldBeEqualTo(string expected)
        {
            return Input().HasTextValue(expected);
        }
        public bool IsReady => Input().Element.Enabled;
        public IBrowserContext BrowserContext => _browserContext;
        public RemoteWebElementWrapper Element => Input().Element;
        public string HowFound => Input().HowFound;
        public string Id => _id ?? Input().Id;
        public string Name => Input().Name;

        public void SetTo(string text)
        {
            var list = Input();
            _browserContext.WaitUntil(x =>
            {
                try
                {
                    x.WaitUntil(y => IsReady);
                    list.SetTo(text);
                    list.Blur();

                    x.WaitUntil(y => IsReady);
                    var selectedOption = SelectedOption();
                    BrowserContext.Trace("After SetTo, selected option = '"+selectedOption+"'");
                    return selectedOption == text;
                }
                catch(ElementNotInteractableException)
                {
                    return false;
                }
                catch(AssertionException exception)
                {
                    if (exception.Message.Contains("element not interactable"))
                    {
                        return false;
                    }
                    throw;
                }
            });
        }

        public void Clear()
        {
            var input = Input();
            var container = input.Parent().FindElement(By.XPath("../../.."));
            var controlDiv = container.FindElement(By.XPath("div[1]/div[2]/div[1]"));
            // var controlClass = controlDiv.GetAttribute("class");
            controlDiv.Click();
        }
        private TextBoxWrapper Input()
        {
            if (!(_id is null))
            {
                return _browserContext.InputWithId(_id).AsTextBox();
            }
            return _browserContext.InputWithLabel(_label).AsTextBox();
        }

        public void SelectedOptionShouldBeEqualTo(string expected)
        {
            var text = SelectedOption();
            // The text '' in Input with id 'CourtesyTitle' as referenced in For attribute of Label with text 'Courtesy Title:' should be 'Mr.'
            text.ShouldBeEqualTo(expected, "The text '"+text+"' in DropDownList "+ HowFound+" should be '"+expected+"'");
        }

        private string SelectedOption()
        {
            var textBoxWrapper = Input();
            var parent = textBoxWrapper.Parent(); // div
            var previousSiblingDiv = parent.FindElement(By.XPath("preceding-sibling::div[1]"));
            var text = previousSiblingDiv.Text;
            return text;
        }
    }
}