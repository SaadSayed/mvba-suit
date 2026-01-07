using System;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Web.UI.Tests.UITestSetUp;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class WorkingSetFromWorkingSetListNewModalWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public WorkingSetFromWorkingSetListNewModalWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
			SetName(Guid.NewGuid().ToString());
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SuitCaseNewPageWrapper CreateNewCase_click_Create_Case()
		{
			return Start.WithANewSuit_click_Create_Case();
		}

		public SuitCaseNewPageWrapper CreateNewCase_click_Add()
		{
			return Start.WithANewSuit_click_Create_Case();
		}

		public WorkingSetFromWorkingSetListNewModalWrapper Save()
		{
			this.UiState(x => x.ButtonWithText("Add").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => !(y.get_success_message_angular("Working Set was successfully saved.") is null), errorMessage:"wait for working set to save", secondsToWait:30)
				);
			return this;
		}

		public WorkingSetListWrapper Save_Sale_click_button_with_id_addWorkingSet()
		{
			this.UiState(x => x.NavigationControlWithId("addWorkingSet").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => !(y.get_success_message_angular("Sale was successfully saved.") is null), errorMessage:"wait for sale to save", secondsToWait:30));
			return new WorkingSetListWrapper(this);
		}

		public WorkingSetListWrapper Save_Sale_click_button_with_text_Add()
		{
			this.UiState(x => x.NavigationControlWithText("Add").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => !(y.get_success_message_angular("Sale was successfully saved.") is null), errorMessage:"wait for sale to save", secondsToWait:30));
			return new WorkingSetListWrapper(this);
		}

		public WorkingSetFromWorkingSetListNewModalWrapper Save_Setting()
		{
			this.UiState(x => x.NavigationControlWithId("addWorkingSet").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => !(y.get_success_message_angular("Setting was successfully saved.") is null), errorMessage:"wait for setting to save", secondsToWait:30));
			return this;
		}

		public WorkingSetFromWorkingSetListNewModalWrapper SetCourtNumber(string courtNumber)
		{
			this.UiState(
				x => x.WaitUntil(y =>
				{
					try
					{
						return y.DropDownListWithLabel("Court Number:").HasOption(courtNumber);
					}
					catch (NullReferenceException)
					{
						return false;
					}
				}),
				x => x.DropDownListWithLabel("Court Number:").SetTo(courtNumber)
				);
			return this;
		}

		public WorkingSetFromWorkingSetListNewModalWrapper SetCourtType(CourtType courtType)
		{
			this.UiState(
				x => x.DropDownListWithLabel("Court Type:").SetTo(courtType.Description)
				);
			return this;
		}

		public WorkingSetFromWorkingSetListNewModalWrapper SetName(string name)
		{
			this.UiState(x => x.InputWithId("workingSetName").SetTo(name));
			return this;
		}

		public WorkingSetFromWorkingSetListNewModalWrapper SetType(WorkingSetType workingSetType)
		{
			this.UiState(x => x.InputWithId("workingSetType").SetTo(workingSetType.Key));
			return this;
		}
	}
}