using System.Collections.Generic;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;
using FluentBrowserAutomation.Controls;

using NUnit.Framework;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class AngularMultiSelectWrapper
	{
		private const string Suffix_AvailableOptions = "_availableOptions";
		public static readonly string Suffix_SelectedOptions = "_selectedOptions";
		private readonly IBrowserContext _browserContext;
		private readonly string _id;

		public AngularMultiSelectWrapper(IBrowserContext browserContext, string id)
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

		public static AngularMultiSelectWrapper FromLabel(IBrowserContext browserContext, string labelText)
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
					Assert.Fail("Label for multiselect " + labelText + " must have a 'for' attribute.");
				}
				var ddl = x.DropDownListWithId(ddlBaseId + Suffix_AvailableOptions);
				if (!ddl.Exists().IsTrue)
				{
					Assert.Fail("'for' attribute of multiselect with label " + labelText + " should be the base dropdownlist id e.g. 'foo' of 'foo" + Suffix_AvailableOptions + "'.");
				}
				return true;
			});
			return new AngularMultiSelectWrapper(browserContext, ddlBaseId);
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

		public AngularMultiSelectWrapper RemoveAll()
		{
			_browserContext.NavigationControlWithId(_id + "_remove_all").ClickAndWaitForAngular();
			return this;
		}

		public AngularMultiSelectWrapper Select(string text)
		{
			_browserContext.DropDownListWithId(_id + Suffix_AvailableOptions).Select(text);
			_browserContext.WaitUntil(y => y.DropDownListWithId(_id + Suffix_AvailableOptions).HasOption(text));
			_browserContext.ButtonWithId(_id + "_add").ClickAndWaitForAngular();
			return this;
		}

		public AngularMultiSelectWrapper SelectAll(string id)
		{
			_browserContext.ButtonWithId($"{id}_add_all").ClickAndWaitForAngular();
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

		public AngularMultiSelectWrapper Remove(string text)
		{
			_browserContext.DropDownListWithId(_id + Suffix_SelectedOptions).Select(text);
			_browserContext.WaitUntil(y => y.DropDownListWithId(_id + Suffix_SelectedOptions).HasOption(text));
			_browserContext.ButtonWithId(_id + "_remove").ClickAndWaitForAngular();
			return this;
		}
	}
}