using System;
using System.Linq;
using System.Threading;

using FluentBrowserAutomation;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers.Modals
{
	public class EnterprisePropertySearchModalWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public EnterprisePropertySearchModalWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public BatchEditPageWrapper AddPropertyAccountToBatch(string jurisdiction, string expectedMessage, string name = null, string accountNumber = null, int count = 1)
        {
            this.UiState("wait for jurisdiction in modal",
                x => x.WaitUntil(y => y.DropDownListWithId("searchJurisdiction").IsVisible().IsTrue
            ));
            this.UiState("set jurisdiction",
				x => x.DropDownListWithId("searchJurisdiction").SetTo(jurisdiction)
				);
			this.UiState("set name, etc.",
				x =>
				{
					if (!string.IsNullOrEmpty(name))
					{
						x.InputWithId("searchName").SetTo(name);
					}
				},
				x =>
				{
					if (!string.IsNullOrEmpty(accountNumber))
					{
						x.InputWithId("searchAccountNumber").SetTo(accountNumber);
					}
				},
				x => Controls.Search(x).Click(TimeSpan.FromSeconds(60).Milliseconds),
                x=> x.WaitForPendingRequests(),
				x => x.WaitUntil(y => y.InputWithId("selectAllAccounts").Exists().IsTrue, () => "wait for searchAllAccounts to exist"),
				x => x.WaitUntil(y => y.InputWithId("selectAllAccounts").IsVisible().IsTrue, () => "wait for searchAllAccounts to be visible"),
				x => x.WaitUntil(y=>
				{
					var checkBoxesWithName = y.CheckBoxesWithName("accounts").ToList();
					return checkBoxesWithName.Any(z => z.Exists().IsTrue);
				}, () => "wait for check boxes to exist"),
				x => x.WaitUntil(y=>
				{
					var checkBoxesWithName = y.CheckBoxesWithName("accounts").ToList();
					return checkBoxesWithName.Any(z => z.IsVisible().IsTrue);
				}, () => "wait for check boxes to be visible"),
				x =>
				{
					var checkBoxWrappers = x.CheckBoxesWithName("accounts").Take(count).ToList();
					var last = checkBoxWrappers.Last();
					last.ScrollToIt();
					checkBoxWrappers.ForEach(y => y.CheckIt());
				},
				x => x.NavigationControlsWithClassName("addAccounts").FirstOrDefault().ClickAndWaitForAngular(),
				x => x.WaitUntil(y=> y.NavigationControlWithText("Search").IsVisible().IsTrue),
				x => x.WaitUntil(y => y.CheckBoxesWithName("property_accounts").Any())
			);

			return new BatchEditPageWrapper(this);
		}

		public BankruptcyTractPropertyAccountNewPageWrapper AddReturnsToNewBankruptcyPropertyAccount(BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper)
		{
			this.UiState(
				x => Controls.AddAccounts(x).Click()
				);
			return new BankruptcyTractPropertyAccountNewPageWrapper(bankruptcyCaseDetailsPageWrapper, this);
		}

		public SuitTractPropertyAccountNewPageWrapper AddReturnsToNewPropertyAccount(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			this.UiState(
				x => x.WaitUntil(y => Controls.AddAccounts(y).IsVisible().IsTrue),
				x => Controls.AddAccounts(x).Click()
				);
			return new SuitTractPropertyAccountNewPageWrapper(suitCaseDetailPageWrapper, this);
		}

		public BatchEditPageWrapper CancelReturnsToBatch()
		{
			this.UiState(x => x.NavigationControlsWithClassName("cancelAddAccounts").First().ClickAndWaitForAngular());
            new ManualResetEvent(false).WaitOne(TimeSpan.FromSeconds(5)); // takes about 5 seconds for the button to become accessible again
            return new BatchEditPageWrapper(this);
		}

		public BatchEditPageWrapper AddAndReturnToBatch()
		{
			this.UiState(x => x.NavigationControlWithText("Add").ClickAndWaitForAngular());
			return new BatchEditPageWrapper(this);
		}

		public SuitTractNewPageWrapper AddAndReturnToNewTractPage(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			this.UiState(x => Controls.AddAccounts(x).Click(),
				x => x.WaitUntil(y => y.DivWithId("searchPropertyAccounts").IsVisible().IsFalse));
			return new SuitTractNewPageWrapper(suitCaseDetailPageWrapper, this);
		}

		public BankruptcyTractNewPageWrapper CancelReturnsToNewBankruptcyTract(BankruptcyCaseDetailsPageWrapper bankruptcyCaseDetailsPageWrapper)
		{
			this.UiState(x => x.NavigationControlsWithClassName("cancelAddAccounts").First().ClickAndWaitForAngular());
			return new BankruptcyTractNewPageWrapper(bankruptcyCaseDetailsPageWrapper, this);
		}

		public SuitTractNewPageWrapper CancelReturnsToNewTract(SuitCaseDetailPageWrapper suitCaseDetailPageWrapper)
		{
			this.UiState(x => Controls.Cancel(x).Click());
			return new SuitTractNewPageWrapper(suitCaseDetailPageWrapper, this);
		}

		public EnterprisePropertySearchModalWrapper SearchWithMultipleSelect()
        {
            this.UiState(x => x.WaitUntil(y => Controls.Search(y).IsVisible().IsTrue));
			this.UiState(
				x => Controls.Search(x).Click(),
				x => x.WaitForSpinnerToHide(60),
				x => x.WaitUntil(y => y.TableWithId("lstEnterprisePropertyAccounts").IsVisible().IsTrue, 360, "wait for search result table to show"),
				x => x.WaitUntil(y => y.InputWithId("selectAllAccounts").IsVisible().IsTrue, errorMessage: "wait for search result item to show", secondsToWait: 30)
				);
			return this;
		}

		public EnterprisePropertySearchModalWrapper SearchWithSingleSelect()
		{
			this.UiState(
				x => Controls.Search(x).Click(),
				x => x.WaitUntil(y => y.TableWithId("lstEnterprisePropertyAccounts").IsVisible().IsTrue, 360, "wait for search result table to show"),
				x => x.WaitUntil(y => y.RadioOptionsWithName("accounts").Any(), errorMessage: "wait for search result item to show", secondsToWait:30)
				);
			return this;
		}

		public EnterprisePropertySearchModalWrapper WithCounty(string countyName)
		{
			this.UiState("select county: "+countyName,
					x => x.InputWithId("searchJurisdiction").SetTo(countyName)
				);
			return this;
		}

        public EnterprisePropertySearchModalWrapper WithName(string ownerName)
        {
            this.UiState("enter owner name: " + ownerName,
                x => x.InputWithLabel("Name:").SetTo(ownerName)
            );
            return this;
        }

        public class Controls
        {
            public static AngularNavigationControlWrapper Search(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSearchAccounts"));
            }
            public static AngularNavigationControlWrapper SearchPropertyAccounts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSearchPropertyAccounts"));
            }
            public static AngularNavigationControlWrapper AddAccounts(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnAddAccounts"));
            }
            public static AngularNavigationControlWrapper UpdateTaxes(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Update Taxes"));
            }
            public static AngularNavigationControlWrapper Save(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Save"));
            }
            public static AngularNavigationControlWrapper Cancel(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.NavigationControlWithText("Cancel"));
            }
        }
    }
}