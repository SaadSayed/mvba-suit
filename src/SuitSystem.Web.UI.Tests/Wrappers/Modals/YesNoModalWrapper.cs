using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using OpenQA.Selenium;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class YesNoModalWrapper : SuitCaseRelatedPageBase
	{
        public string ModalId { get; }

        public YesNoModalWrapper(IPageWrapper pageWrapper, string modalId)
			: base(null, pageWrapper)
        {
            ModalId = modalId;
        }
        public void ClickClose()
        {
            ModalId.ShouldNotBeNull("you must provide modalId in the constructor");
            ModalId.ShouldNotBeEmpty("you must provide modalId in the constructor");
            this.UiState(x => x.WaitUntil(y => Controls.Modal(y, ModalId).IsVisible().IsTrue));
            this.UiState(x => Controls.CloseButton(x, ModalId).ClickAndWaitForAngular(x));
        }
        public void ClickNo()
        {
            ModalId.ShouldNotBeNull("you must provide modalId in the constructor");
            ModalId.ShouldNotBeEmpty("you must provide modalId in the constructor");
            this.UiState(x => x.WaitUntil(y => Controls.Modal(y, ModalId).IsVisible().IsTrue));
            this.UiState(x => Controls.NoButton(x, ModalId).ClickAndWaitForAngular(x));
        }

        public void ClickYes()
        {
            ModalId.ShouldNotBeNull("you must provide modalId in the constructor");
            ModalId.ShouldNotBeEmpty("you must provide modalId in the constructor");
            this.UiState(x => x.WaitUntil(y => Controls.Modal(y, ModalId).IsVisible().IsTrue));
            this.UiState(x => Controls.YesButton(x, ModalId).ClickAndWaitForAngular(x));
        }
        public void ClickOk()
        {
            ModalId.ShouldNotBeNull("you must provide modalId in the constructor");
            ModalId.ShouldNotBeEmpty("you must provide modalId in the constructor");
            this.UiState(x => x.WaitUntil(y => Controls.Modal(y, ModalId).IsVisible().IsTrue));
            this.UiState(x => Controls.OkButton(x, ModalId).ClickAndWaitForAngular(x));
        }
        
        public static class Controls
        {
            public static DivWrapper Modal(IBrowserContext x, string modalId)
            {
                return x.DivWithId(modalId);
            }

            public static IWebElement YesButton(IBrowserContext x, string modalId)
            {
                return Modal(x, modalId).Element.FindElement(By.ClassName("btn-yes"));
            }
            public static IWebElement NoButton(IBrowserContext x, string modalId)
            {
                return Modal(x, modalId).Element.FindElement(By.ClassName("btn-no"));
            }
            public static IWebElement OkButton(IBrowserContext x, string modalId)
            {
                return Modal(x, modalId).Element.FindElement(By.ClassName("btn-ok"));
            }
            public static IWebElement CloseButton(IBrowserContext x, string modalId)
            {
                return Modal(x, modalId).Element.FindElement(By.ClassName("btn-close"));
            }
        }
	}
}