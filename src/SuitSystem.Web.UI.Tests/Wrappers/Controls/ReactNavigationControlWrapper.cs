using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;
using FluentBrowserAutomation.Controls;

using MvbaCore;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Common.Xpertdoc.Extensions;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class ReactNavigationControlWrapper
    {
        private readonly INavigationControl _navigationControl;
        private readonly NavigationControlIconType _iconType;
        private bool _checkedIcon;

        public ReactNavigationControlWrapper(INavigationControl navigationControl, NavigationControlIconType iconType)
        {
            _navigationControl = navigationControl;
            _iconType = iconType;
        }

        private INavigationControl Control
        {
            get
            {
                CheckIcon();

                return _navigationControl;
            }
        }

        private void CheckIcon()
        {
            if (!_checkedIcon && _iconType.HasIcon)
            {
                _checkedIcon = true;
                _navigationControl.BrowserContext.WaitUntil(x => x.Browser.FindElements(By.XPath("//*[@role='img']")).Any()); // wait for any svg
                _navigationControl.Element.Exists.ShouldBeTrue(_navigationControl.HowFound+" does not exist but should.");
                _navigationControl.BrowserContext.WaitUntil(x => _navigationControl.Element.FindElements(By.XPath("child::*")).Any()); // wait for this button's svg
                var children = _navigationControl.Element.FindElements(By.XPath("./*[@role='img']"));

                var svg = children.First(x=>x.TagName=="svg");
                if (svg is null)
                {
                    Assert.Fail("navigation control " + _navigationControl.HowFound + " should have an icon (svg)");
                }

                // ReSharper disable once PossibleNullReferenceException
                var svgClasses = svg.GetAttribute("class").Split(' ');
                if (!svgClasses.Contains(_iconType.IconString))
                {
                    var potentialMatches = svgClasses.Where(x => x.StartsWith("fa-")).ToArray().CombineAsEnglishSentence();
                    Assert.Fail("Navigation control " + _navigationControl.HowFound + " should have class: " + _iconType.IconString + " - but has: " + potentialMatches);
                }
            }
        }

        public void Click(int secondsToWait=60)
        {
            Control.ClickAndWaitForReactPageRenderToComplete(secondsToWait);
        }

        public IReadOnlyBooleanState IsVisible()
        {
            return _navigationControl.IsVisible();
        }

        public IReadOnlyBooleanState Exists()
        {
            var readOnlyBooleanState = _navigationControl.Exists();
            if (readOnlyBooleanState.IsTrue)
            {
                CheckIcon();
            }
            return readOnlyBooleanState;
        }

        public void ShouldBeVisible()
        {
            _navigationControl.ShouldBeVisible();
            CheckIcon(); // if we get here it is visible
        }

        public void ShouldNotBeVisible()
        {
            _navigationControl.Exists().ShouldBeFalse(); // in React, the control doesn't even exist if it isn't visible
        }

        public IReadOnlyBooleanState IsEnabled()
        {
            var readOnlyBooleanState = _navigationControl.IsEnabled();
            if (readOnlyBooleanState.IsTrue)
            {
                CheckIcon();
            }
            return readOnlyBooleanState;
        }
    }

    public class NavigationControlIconType : NamedConstant<NavigationControlIconType>
    {
        public string IconString { get; }

        public bool HasIcon => !string.IsNullOrEmpty(IconString);
        public static NavigationControlIconType None = new NavigationControlIconType("none", null);

        public static NavigationControlIconType Alert = new NavigationControlIconType("alert", "fa-triangle-exclamation");
        public static NavigationControlIconType Back = new NavigationControlIconType("back", "fa-arrow-left");
        public static NavigationControlIconType Cancel = new NavigationControlIconType("cancel", "fa-ban");
        public static NavigationControlIconType CaseHistory = new NavigationControlIconType("case-history", "fa-clock-rotate-left");
        public static NavigationControlIconType Clear = new NavigationControlIconType("clear", null);
        public static NavigationControlIconType Close = new NavigationControlIconType("close", "fa-circle-xmark");
        public static NavigationControlIconType Comment = new NavigationControlIconType("new-comment", "fa-comment");
        public static NavigationControlIconType ConfirmDelete = new NavigationControlIconType("confirm-delete", "fa-trash");
        public static NavigationControlIconType Delete = new NavigationControlIconType("delete", "fa-trash");
        public static NavigationControlIconType Download = new NavigationControlIconType("download", "fa-download");
        public static NavigationControlIconType Edit = new NavigationControlIconType("edit", "fa-pen-to-square");
        public static NavigationControlIconType Files = new NavigationControlIconType("files", "fa-file-zipper");
        public static NavigationControlIconType FileUpload = new NavigationControlIconType("file-upload", "fa-file-arrow-up");
        public static NavigationControlIconType Generate = new NavigationControlIconType("generate", "fa-file-lines");
        public static NavigationControlIconType New = new NavigationControlIconType("new", "fa-plus");
        public static NavigationControlIconType Reset = new NavigationControlIconType("reset", "fa-arrows-rotate");
        public static NavigationControlIconType Save = new NavigationControlIconType("save", "fa-floppy-disk");
        public static NavigationControlIconType Select = new NavigationControlIconType("select", "fa-file-lines");
        public static NavigationControlIconType Unknown = new NavigationControlIconType("unknown", "(does it have one?)");

        private NavigationControlIconType(string key, string iconString)
        {
            IconString = iconString;
            Add(key, this);
        }
    }

}