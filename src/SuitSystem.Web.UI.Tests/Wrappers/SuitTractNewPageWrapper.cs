using System;
using System.Collections.Generic;
using System.Linq;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using SuitSystem.Core.Domain;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;
using SuitSystem.Web.UI.Tests.Wrappers.Modals;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SuitTractNewPageWrapper : SuitCaseRelatedPageBase
	{
		private readonly IBrowserContext _browserContext;

		public SuitTractNewPageWrapper(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper, IPageWrapper pageWrapper)
			: base(suitCaseDetailPageWrapper, pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		public EnterprisePropertySearchModalWrapper AddFromEnterpriseSearch()
		{
			this.UiState(
				x => Controls.SearchPropertyAccounts(x).Click(),
				x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsTrue, errorMessage: "Wait for search dialog to be visible"),
				x => x.WaitForSpinnerToHide());
			return new EnterprisePropertySearchModalWrapper(this);
		}

		public EnterprisePropertySearchModalWrapper AddFromEnterpriseSearch2()
		{
			this.UiState(x => Controls.SearchPropertyAccounts(x).Click(),
				x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsTrue, errorMessage:"wait for search dialog to be visible"));
			return new EnterprisePropertySearchModalWrapper(this);
		}

		public SuitCaseDetailPageWrapper CreateFromEnterpriseSearch(string countyName = "Bosque County", string ownerName = "Jones", string accountNumber = null)
		{
			AddFromEnterpriseSearch()
				.UiState(
					x => Controls.SearchJurisdiction(x).SetTo(countyName),
					x => Controls.SearchName(x).SetTo(ownerName),
					x =>
					{
						if (!(accountNumber is null))
						{
							Controls.SearchAccountNumber(x).SetTo(accountNumber);
						}
					}
				)
			.SearchWithMultipleSelect()
				.UiState(
					x => Controls.AccountCheckBoxes(x).Take(2).ForEach(y=>y.CheckIt()),
					x => Controls.AddAccounts(x).Click(),
					x => x.get_success_message_angular("Tracts were successfully saved")
				);
			return new SuitCaseDetailPageWrapper(this);
		}

		public SuitTractNewPageWrapper FillMinimalFields()
		{
			this.UiState(x => Controls.AccountNumber(x).SetTo(Guid.NewGuid().ToString()));
			this.UiState(x => Controls.LegalDescription(x).SetTo("Legal Description"));
			this.UiState(x => Controls.DeedReference(x).SetTo("Deed Reference"));
			this.UiState(x => x.WaitForSpinnerToHide());
			return this;
		}

		public SuitTractEditPageWrapper Save()
		{
			new ClickSaveWrapper(_browserContext).SaveByLabelGetSuccessMessageAngular<Tract>();
			this.UiState(x => x.WaitForSpinnerToHide());

            return new SuitTractEditPageWrapper(SuitCaseDetailPageWrapper, this);
		}

		public SuitTractNewPageWrapper CreateFromBatch()
		{
			this.UiState(
				x => Controls.CreateTractFromBatch(x).SelectAnyOptionExcept("Select"),
				x => x.WaitForSpinnerToHide()
				);
			return this;
		}

        public static class Controls
        {
            public static AngularNavigationControlWrapper SearchPropertyAccounts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSearchPropertyAccounts"));
            }
            public static AngularNavigationControlWrapper AddNew(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.LinkWithId("lnkAddTract"));
            }
            public static AngularNavigationControlWrapper AddAccounts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnAddAccounts"));
            }
            public static IAmGenericInputThatCanBeChanged SearchJurisdiction(IBrowserContext x)
            {
                return x.InputWithId("searchJurisdiction");
            }
            public static IAmGenericInputThatCanBeChanged SearchName(IBrowserContext x)
            {
                return x.InputWithId("searchName");
            }
            public static IAmGenericInputThatCanBeChanged SearchAccountNumber(IBrowserContext x)
            {
                return x.InputWithId("searchAccountNumber");
            }
            public static IEnumerable<CheckBoxWrapper> AccountCheckBoxes(IBrowserContext x)
            {
                return x.CheckBoxesWithName("accounts");
            }
            public static IAmGenericInputThatCanBeChanged AccountNumber(IBrowserContext x)
            {
                return x.InputWithLabel("Account Number:");
            }
            public static IAmGenericInputThatCanBeChanged LegalDescription(IBrowserContext x)
            {
                return x.InputWithLabel("Legal Description:");
            }
            public static IAmGenericInputThatCanBeChanged DeedReference(IBrowserContext x)
            {
                return x.InputWithLabel("Deed Reference:");
            }
            public static IAmGenericInputThatCanBeChanged CreateTractFromBatch(IBrowserContext x)
            {
                return x.DropDownListWithLabel("Create a Tract from Batch:");
            }
        }
	}
}