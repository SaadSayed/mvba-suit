using System.Collections.Generic;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;
using FluentBrowserAutomation.Controls;

using NUnit.Framework;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
    public class ReactMultiSelectWrapper
    {
        private const string Suffix_AvailableOptions = "-available";
        private const string Suffix_SelectedOptions = "-selected";
        private const string ButtonSuffixRemoveAll = "-move-all-left";
        private const string ButtonSuffixAdd = "-move-right";
        private const string ButtonSuffixAddAll = "-move-all-right";
        private const string ButtonSuffixRemove = "-move-left";

        private readonly IBrowserContext _browserContext;
        private readonly string _id;

        public ReactMultiSelectWrapper(IBrowserContext browserContext, string id=null)
        {
            _browserContext = browserContext;
            _id = id;
        }

        public DropDownListWrapper SelectedDropDownList => _browserContext.DropDownListWithId(_id + Suffix_SelectedOptions);

        public DropDownListWrapper AvailableDropDownList => _browserContext.DropDownListWithId(_id + Suffix_AvailableOptions);

        public static AngularMultiSelectWrapper FromId(IBrowserContext browserContext, string id)
        {
            browserContext.WaitUntil(x => x.DropDownListWithId(id + Suffix_AvailableOptions).Exists().IsTrue);
            return new AngularMultiSelectWrapper(browserContext, id);
        }

        public static ReactMultiSelectWrapper FromLabel(IBrowserContext browserContext, string labelText)
        {
            string ddlBaseId = null;
            browserContext.WaitUntil(x =>
            {
                var label = x.LabelWithText(labelText);
                if (!label.Exists().IsTrue)
                {
                    return false;
                }
                ddlBaseId = label.For;
                if (string.IsNullOrEmpty(ddlBaseId))
                {
                    Assert.Fail("Label for React multiselect " + labelText + " must have a 'for' attribute.");
                }
                var ddl = x.DropDownListWithId(ddlBaseId + Suffix_AvailableOptions);
                if (!ddl.Exists().IsTrue)
                {
                    Assert.Fail("'for' attribute of React multiselect with label " + labelText + " should be the base pf the available dropdownlist id e.g. 'foo' of 'foo" + Suffix_AvailableOptions + "'.");
                }
                ddl = x.DropDownListWithId(ddlBaseId + Suffix_SelectedOptions);
                if (!ddl.Exists().IsTrue)
                {
                    Assert.Fail("'for' attribute of React multiselect with label " + labelText + " should be the base of the selected dropdownlist id e.g. 'foo' of 'foo" + Suffix_AvailableOptions + "'.");
                }

                var btn = x.NavigationControlWithId(ddlBaseId + ButtonSuffixRemoveAll);
                if (!btn.Exists().IsTrue)
                {
                    Assert.Fail("'for' attribute of React multiselect with label " + labelText + " should be the base of the remove-all button id e.g. 'foo' of 'foo" + ButtonSuffixRemoveAll + "'.");
                }
                btn = x.NavigationControlWithId(ddlBaseId + ButtonSuffixRemove);
                if (!btn.Exists().IsTrue)
                {
                    Assert.Fail("'for' attribute of React multiselect with label " + labelText + " should be the base of the remove button id e.g. 'foo' of 'foo" + ButtonSuffixRemove + "'.");
                }
                btn = x.NavigationControlWithId(ddlBaseId + ButtonSuffixAdd);
                if (!btn.Exists().IsTrue)
                {
                    Assert.Fail("'for' attribute of React multiselect with label " + labelText + " should be the base of the add button id e.g. 'foo' of 'foo" + ButtonSuffixAdd + "'.");
                }
                btn = x.NavigationControlWithId(ddlBaseId + ButtonSuffixAddAll);
                if (!btn.Exists().IsTrue)
                {
                    Assert.Fail("'for' attribute of React multiselect with label " + labelText + " should be the base of the add-all button id e.g. 'foo' of 'foo" + ButtonSuffixAddAll + "'.");
                }
                return true;
            });
            return new ReactMultiSelectWrapper(browserContext, id:ddlBaseId);
        }

        public bool HasOption(string text)
        {
            return _browserContext.DropDownListWithId(_id + Suffix_AvailableOptions).HasOption(text);
        }

        public IReadOnlyBooleanState IsVisible()
        {
            return _browserContext.DropDownListWithId(_id + Suffix_AvailableOptions).IsVisible();
        }

        public IEnumerable<OptionWrapper> Options()
        {
            return _browserContext.DropDownListWithId(_id + Suffix_AvailableOptions).Options;
        }

        public ReactMultiSelectWrapper RemoveAll()
        {
            _browserContext.NavigationControlWithId(_id + ButtonSuffixRemoveAll).ClickAndWaitForAngular();
            return this;
        }

        public ReactMultiSelectWrapper Select(string text)
        {
            _browserContext.DropDownListWithId(_id + Suffix_AvailableOptions).Select(text);
            _browserContext.WaitUntil(y => y.DropDownListWithId(_id + Suffix_AvailableOptions).HasOption(text));
            _browserContext.ButtonWithId(_id + ButtonSuffixAdd).ClickAndWaitForAngular();
            return this;
        }

        public ReactMultiSelectWrapper SelectAll(string id)
        {
            _browserContext.ButtonWithId($"{id}"+ButtonSuffixAddAll).ClickAndWaitForAngular();
            return this;
        }

        public void ShouldBeVisible()
        {
            _browserContext.DropDownListWithId(_id + Suffix_AvailableOptions).IsVisible().ShouldBeTrue();
        }

        public void ShouldNotBeVisible()
        {
            _browserContext.DropDownListWithId(_id + Suffix_AvailableOptions).IsVisible().ShouldBeFalse();
        }

        public ReactMultiSelectWrapper Remove(string text)
        {
            _browserContext.DropDownListWithId(_id + Suffix_SelectedOptions).Select(text);
            _browserContext.WaitUntil(y => y.DropDownListWithId(_id + Suffix_SelectedOptions).HasOption(text));
            _browserContext.ButtonWithId(_id + ButtonSuffixRemove).ClickAndWaitForAngular();
            return this;
        }

    }
}