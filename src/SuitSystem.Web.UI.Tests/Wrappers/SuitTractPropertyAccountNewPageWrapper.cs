using System;

using FluentBrowserAutomation;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitTractPropertyAccountNewPageWrapper : SuitCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;

		public SuitTractPropertyAccountNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public EnterprisePropertySearchModalWrapper AddFromEnterpriseSearch()
		{
			this.UiState(
                x=>x.WaitUntil(y=>y.ButtonWithId("btnSearchPropertyAccounts").Exists().IsTrue, TimeSpan.FromSeconds(15).Seconds, "wait for search button to exist"),
                x=>x.WaitUntil(y=>y.ButtonWithId("btnSearchPropertyAccounts").IsVisible().IsTrue, TimeSpan.FromSeconds(15).Seconds, "wait for search button to be visible"),
                x=>x.WaitUntil(y=>y.ButtonWithId("btnSearchPropertyAccounts").IsEnabled().IsTrue, TimeSpan.FromSeconds(15).Seconds, "wait for search button to be enabled"),
				x => x.ButtonWithId("btnSearchPropertyAccounts").ClickAndWaitForAngular(),
				x => x.WaitForSpinnerToHide(),
				x => x.WaitForPendingRequests(TimeSpan.FromSeconds(1).Milliseconds),
				x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").Exists().IsTrue, 360, "wait for search div to exist"),
				x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsTrue, 360, "wait for search div to be visible")
			);

			return new EnterprisePropertySearchModalWrapper(this);
		}

		public SuitTractPropertyAccountNewPageWrapper FillMinimalFields()
		{
			set_account_number_to_random_value();
			select_a_random_property_type();
			set_the_jurisdiction_to_a_random_value();
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public SuitTractPropertyAccountEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<TractPropertyAccount>();
			return new SuitTractPropertyAccountEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitTractPropertyAccountEditPageWrapper SaveWithErrorMessage(string message)
		{
			this.UiState("saving property account",
				x =>
				{
					x.WaitUntil(y => y.NavigationControlWithText("Save").IsVisible().IsTrue);
					x.WaitUntil(y =>
					{
						try
						{
							y.NavigationControlWithText("Save").ClickAndWaitForAngular();
							y.get_error_message_angular(message);
							return true;
						}
						catch (Exception)
						{
							return false;
						}
					});
				});

			this.UiState(x => x.is_on_Edit_Tract_Property_Account_page());
			return new SuitTractPropertyAccountEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		private void select_a_random_property_type()
		{
			this.UiState(x => x.InputWithLabel("Property Type: ").SelectAnyOptionExcept("Select"));
		}

		public SuitTractPropertyAccountNewPageWrapper set_account_number_to_random_value()
		{
			this.UiState(x => x.InputWithLabel("Account Number: ").SetTo(Guid.NewGuid().ToString()));
			return this;
		}

		public SuitTractPropertyAccountNewPageWrapper set_the_jurisdiction_to_a_random_value()
		{
			this.UiState(x => x.InputWithLabel("Jurisdiction: ").SelectAnyOptionExcept("Select", "Anderson Co. Test Jur"));
			return this;
		}
	}
}