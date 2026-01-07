using System;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Accessors;
using FluentBrowserAutomation.Controls;

using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Controls
{
	public class MultiSelectDropDownListAndLabelWrapper
	{
		private readonly IBrowserContext _browserContext;
		private readonly string _label;
		private string _id;

		public MultiSelectDropDownListAndLabelWrapper(IBrowserContext browserContext, string label = null, string id = null)
		{
			if (label is null && id is null)
			{
				throw new ArgumentException("Must provide at least 'id' or 'label' to " + GetType().Name);
			}
			_label = label;
			_browserContext = browserContext;
			_id = id;
		}

		public string Id => _id ?? (_id = Label().For);

		public DropDownListWrapper AvailableDropDownList => _browserContext.DropDownListWithId(Id + "_availableOptions");

		public DropDownListWrapper SelectedDropDownList => _browserContext.DropDownListWithId(Id + "_selectedOptions");

		public IReadOnlyBooleanState IsVisible()
		{
			return List().IsVisible();
		}

		public LabelWrapper Label()
		{
			if (_label is null)
			{
				throw new Exception("Can't get Label without label text.");
			}
			return _browserContext.LabelWithText(_label);
		}

		public MultiSelectDropDownListAndLabelWrapper RemoveAll()
		{
			List().RemoveAll();
			return this;
		}

		public void SetTo(string valueOrText)
		{
			List().Select(valueOrText);
		}

		public void ShouldNotBeVisible()
		{
			List().ShouldNotBeVisible();
		}

		private AngularMultiSelectWrapper List()
		{
			return _browserContext.MultiSelectWithId(Id);
		}

		public void Remove(string valueOrText)
		{
			List().Remove(valueOrText);
		}
	}
}