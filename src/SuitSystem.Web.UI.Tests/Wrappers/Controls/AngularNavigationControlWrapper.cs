using System;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;
using FluentBrowserAutomation.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class AngularNavigationControlWrapper
    {
        private readonly INavigationControl _navigationControl;

        public AngularNavigationControlWrapper(INavigationControl navigationControl)
        {
            _navigationControl = navigationControl;
        }

        public string Text => _navigationControl.Text;

        public void Click(int timeOutMilliseconds=1250)
        {
            _navigationControl.ClickAndWaitForAngular(timeOutMilliseconds);
            // _navigationControl.BrowserContext.WaitForSpinnerToHide(TimeSpan.FromMilliseconds(timeOutMilliseconds).Seconds);
        }

        public void ClickAndWait(Func<IBrowserContext, bool> func, TimeSpan? timeout=null)
        {
            if (timeout is null)
            {
                timeout = TimeSpan.FromMilliseconds(1250);
            }
            _navigationControl.ClickAndWaitForAngular(timeout.Value.Milliseconds);
            // _navigationControl.BrowserContext.WaitForSpinnerToHide(TimeSpan.FromMilliseconds(timeOutMilliseconds).Seconds);
            _navigationControl.BrowserContext.WaitUntil(func, secondsToWait: timeout.Value.Seconds);
        }

        public IReadOnlyBooleanState IsVisible()
        {
            if (_navigationControl.Exists().IsTrue)
            {
                _navigationControl.ScrollToIt();
            }

            return _navigationControl.IsVisible();
        }

        public IReadOnlyBooleanState Exists()
        {
            return _navigationControl.Exists();
        }

        public void ShouldBeVisible()
        {
            _navigationControl.ScrollToIt();
            _navigationControl.ShouldBeVisible();
        }
        public void ShouldNotBeVisible()
        {
            _navigationControl.ShouldNotBeVisible();
        }

        public IReadOnlyBooleanState IsEnabled()
        {
            if (_navigationControl.Exists().IsTrue)
            {
                _navigationControl.ScrollToIt();
            }
            return _navigationControl.IsEnabled();
        }

        public void ShouldBeDisabled()
        {
            _navigationControl.Element.GetAttribute("disabled").Contains("true").ShouldBeTrue();
        }
    }
}