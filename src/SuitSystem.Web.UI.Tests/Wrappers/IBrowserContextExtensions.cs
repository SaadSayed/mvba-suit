using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using OpenQA.Selenium;

using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
    public static class IBrowserContextExtensions
    {
        /// <summary>
        /// wraps the built-in Click(). tells the browser to wait for pending angular requests after the click.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="timeOutMilliseconds">time to wait for pending requests in milliseconds</param>
        public static void ClickAndWaitForAngular(this ICanBeClicked element, int timeOutMilliseconds = 1250)
        {
            try
            {
                element.BrowserContext.WaitForPendingRequests(timeOutMilliseconds);
                element.ScrollToIt();
                BrowserTestBase.WriteToTestLog("-- Performing: click " + element.HowFound);
                element.Click();
                // new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(1));
                element.BrowserContext.WaitForPendingRequests(timeOutMilliseconds);
            }
            catch (FluentBrowserAutomation.TimeoutException)
            {
            }
        }

        /// <summary>
        /// wraps the built-in Click(). tells the browser to wait for pending angular requests after the click.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="secondsToWait">time to wait for pending requests in seconds</param>
        public static void ClickAndWaitForReactPageRenderToComplete(this ICanBeClicked element, int secondsToWait = 60)
        {
            element.Exists().ShouldBeTrue(element.HowFound + " must exist.");
            element.ScrollToIt(-1000);
            element.IsVisible().ShouldBeTrue(element.HowFound + " must be visible.");
            try
            {
                BrowserTestBase.WriteToTestLog("-- Performing: click " + element.HowFound);
                element.Click();
                element.BrowserContext.WaitForSpinnerToHide(secondsToWait);
            }
            catch (FluentBrowserAutomation.TimeoutException)
            {
            }
        }

        /// <summary>
        /// wraps the built-in Click(). tells the browser to wait for pending angular requests after the click.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="browserContext"></param>
        /// <param name="timeOut">time to wait for pending requests in milliseconds</param>
        public static void ClickAndWaitForAngular(this IWebElement element, IBrowserContext browserContext, int timeOut = 250)
        {
            try
            {
                BrowserTestBase.WriteToTestLog("-- Performing: click on web element.");
                element.Click();
                browserContext.WaitForPendingRequests(timeOut);
            }
            catch (FluentBrowserAutomation.TimeoutException)
            {
            }
        }

        /// <summary>
        /// wraps the built-in Click(). tells the browser to wait for pending angular requests after the click.
        /// </summary>
        /// <param name="element"></param>
        /// <param name="browserContext"></param>
        public static void ClickAndWaitForAngular(this RemoteWebElementWrapper element, IBrowserContext browserContext)
        {
            try
            {
                BrowserTestBase.WriteToTestLog("-- Performing: click on remote web element.");
                element.Click();
                browserContext.WaitForPendingRequests();
            }
            catch (FluentBrowserAutomation.TimeoutException)
            {
            }
        }

        public static void WaitForSpinnerToHide(this IBrowserContext browserContext, int secondsToWait = 15)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            BrowserTestBase.WriteToTestLog("-- Performing: wait for spinner");
            if (browserContext is null)
            {
                throw new ArgumentException("BrowserContext cannot be null");
            }

            while (stopWatch.Elapsed.TotalSeconds < secondsToWait)
            {
                try
                {
                    var spinner = browserContext.DivWithId("pageSpinnerModal");
                    if (!(spinner is null) && (spinner.Exists().IsFalse || spinner.IsVisible().IsFalse))
                    {
                        break;
                    }
                }
                catch (WebDriverException)
                {
                }
                catch (FluentBrowserAutomation.TimeoutException)
                {
                }
                catch (NullReferenceException)
                {
                }

                if (stopWatch.Elapsed.TotalSeconds > secondsToWait)
                {
                    break;
                }

                new ManualResetEvent(false).WaitOne(TimeSpan.FromMilliseconds(500));
            }
        }

        public static void RefreshPage(this IBrowserContext browserContext)
        {
            browserContext.WaitForPendingRequests(1000);
            browserContext.Browser.Navigate().Refresh();
            browserContext.WaitForPendingRequests(5000);
        }

        public static void SetDropDownListWithIdTo(this IBrowserContext browserContext, string dropDownListId, string value)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            while (stopwatch.Elapsed.TotalSeconds < 60)
            {
                try
                {
                    browserContext.WaitForPendingRequests(5000);
                    browserContext.WaitUntil(y => y.DropDownListWithId(dropDownListId).Options.Any(), 10, "waiting for ddl " + dropDownListId + " to populate");
                    var options = browserContext.DropDownListWithId(dropDownListId).Options.ToList().Select(x => (string)x.Text).ToList().CombineAsEnglishSentence();
                    browserContext.WaitUntil(x => x.DropDownListWithId(dropDownListId).HasOption(value), 10, "waiting for ddl " + dropDownListId + " to have option " + value + " have: " + options);
                    browserContext.DropDownListWithId(dropDownListId).SetTo(value);
                    return;
                }
                catch
                {
                    // catch timeout, missing ddl, etc
                }
            }

            // do it again to bubble any error
            browserContext.DropDownListWithId(dropDownListId).SetTo(value);
        }

        public static void SetDropDownListWithLabelTo(this IBrowserContext browserContext, string dropDownListLabel, string value)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            while (stopwatch.Elapsed.TotalSeconds < 60)
            {
                try
                {
                    browserContext.WaitForPendingRequests(5000);
                    browserContext.WaitUntil(y => y.DropDownListWithLabel(dropDownListLabel).Options.Any(), 10, "waiting for ddl " + dropDownListLabel + " to populate");
                    var options = browserContext.DropDownListWithLabel(dropDownListLabel).Options.ToList().Select(x => (string)x.Text).ToList().CombineAsEnglishSentence();
                    browserContext.WaitUntil(x => x.DropDownListWithLabel(dropDownListLabel).HasOption(value), 10, "waiting for ddl " + dropDownListLabel + " to have option " + value + " have: " + options);
                    browserContext.DropDownListWithLabel(dropDownListLabel).SetTo(value);
                    return;
                }
                catch
                {
                    // catch timeout, missing ddl, etc
                }
            }

            // do it again to bubble any error
            browserContext.DropDownListWithLabel(dropDownListLabel).SetTo(value);
        }
    }
}