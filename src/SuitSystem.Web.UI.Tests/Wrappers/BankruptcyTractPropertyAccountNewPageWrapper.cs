using System;
using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Core.Domain;
using SuitSystem.Tests.Core.Extensions;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class BankruptcyTractPropertyAccountNewPageWrapper : BankruptcyCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;

		public BankruptcyTractPropertyAccountNewPageWrapper(BankruptcyCaseDetailsPageWrapper caseDetailsPageWrapper, IPageWrapper pageWrapper)
			: base(caseDetailsPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public EnterprisePropertySearchModalWrapper AddFromEnterpriseSearch()
		{
			this.UiState(
				x => Controls.SearchPropertyAccounts(x).Click(),
				x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsTrue, errorMessage: "wait for search dialog to be visible"));
			return new EnterprisePropertySearchModalWrapper(this);
		}

		public BankruptcyTractPropertyAccountNewPageWrapper PopulateRequiredFields()
		{
			set_account_number_to_random_value();
			select_a_random_property_type();
			set_the_jurisdiction_to_a_random_value();
			return this;
		}

		public BankruptcyTractPropertyAccountNewPageWrapper FillMinimalFields()
		{
			set_account_number_to_random_value();
			select_a_random_property_type();
			set_the_jurisdiction_to_a_random_value();
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public BankruptcyPropertyAccountEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<BankruptcyPropertyAccount>();
			return new BankruptcyPropertyAccountEditPageWrapper(CaseDetailsPageWrapper, this);
		}

		private void select_a_random_property_type()
		{
			this.UiState("Select a random Property Type", 
				x => Controls.PropertyType(x).SelectAnyOptionExcept("Select"));
		}

		public BankruptcyTractPropertyAccountNewPageWrapper set_account_number_to_random_value()
		{
			this.UiState("Set Account Number to a random value",
				x => Controls.AccountNumber(x).SetTo(Guid.NewGuid().ToString()));
			return this;
		}

		public BankruptcyTractPropertyAccountNewPageWrapper set_the_jurisdiction_to_a_random_value()
		{
			// there are two Jurisdiction: on the page, so use Id 
			this.UiState("Select a random Jurisdiction",
				x =>
				{
					var jurisdictionDdl = Controls.Jurisdiction(x);
					var options = jurisdictionDdl.Options.ToArray();
					var optionToSelect = (string)options.Where(y=>y.Text != "Select").Shuffle().First().Text;
					jurisdictionDdl.Select(optionToSelect);
				});
			return this;
		}

        public static class Controls
        {
            public static IAmGenericInputThatCanBeChanged AccountNumber(IBrowserContext x)
            {
                return x.InputWithLabel("Account Number: ");
            }
            public static DropDownListAndLabelWrapper PropertyType(IBrowserContext x)
            {
                return new DropDownListAndLabelWrapper(x, "Property Type: ");
            }
            public static DropDownListWrapper Jurisdiction(IBrowserContext x)
            {
                return x.DropDownListWithId("jurisdiction");
            }
            public static AngularNavigationControlWrapper SearchPropertyAccounts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSearchPropertyAccounts"));
            }
        }
	}
}