using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using MvbaCore.Services;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Account.Mediator;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class SubstantialListPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public SubstantialListPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public SubstantialListPageWrapper ByOwner()
		{
			this.UiState(
				x => x.RadioOptionWithId("byOwner").SelectIt()
			);
			return this;
		}

		public SubstantialListPageWrapper CheckFirst()
		{
			IEnumerable<CheckBoxWrapper> checkBoxesWithName = null;
			
			this.UiState(
				x => x.WaitUntil(y=>
				{
					checkBoxesWithName = y.CheckBoxesWithName("accounts").ToList();
					return checkBoxesWithName.Any(z => z.IsVisible().IsTrue);
				}),
				x => x.WaitUntil(y =>
				{
					var first = checkBoxesWithName.FirstOrDefault();
					first.ScrollToIt();
					return first.IsVisible().IsTrue;
				}),
				x =>
				{
					var first = checkBoxesWithName.First();
					first.CheckIt();
				} );
			return this;
		}
		public SubstantialListPageWrapper SelectAll()
		{
			this.UiState(
				x => x.CheckBoxWithId("selectAllOwnerAccounts").CheckIt()
			);
			return this;
		}

		public SuitCaseEditPageWrapper CreateCaseFromChecked_expect_success(SuitType suit)
		{
			this.UiState(
				x => Controls.CreateCaseFromSelection(x).Click(),
				x => x.ButtonWithId("btnCreateCase").ClickAndWaitForAngular()
			);
			return new SuitCaseEditPageWrapper(this);
		}

		public SubstantialListPageWrapper Download_Selected_DelinquentTaxStatement()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadSelectedDelinquentTaxStatement, expectedPartialFileName:"DelinquentTaxStatement").Click(120));
			return this;
		}

		public SubstantialListPageWrapper Download_toExcel()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToExcel, expectedPartialFileName:"Account Export").Click());
			return this;
		}

		public SubstantialListPageWrapper Download_all_accounts_toWord()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToWord_All_Accounts, expectedPartialFileName:"SubstantialAccountList", optionalActionAfterClick:y => Controls.NumberOfPropertyAccountsPopup.Download(y).Click()).Click());
			return this;
		}

		public SubstantialListPageWrapper Download_all_owner_accounts_toWord()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToWord_All_Owners, expectedPartialFileName:"SubstantialOwnerList", optionalActionAfterClick:y => Controls.NumberOfPropertyOwnersPopup.Download(y).Click()).Click());
			return this;
		}

		public SubstantialListPageWrapper Download_selected_accounts_toWord()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToWord_Selected_Accounts, expectedPartialFileName:"SubstantialAccountList").Click());
			return this;
		}
		public SubstantialListPageWrapper Download_selected_owner_accounts_toWord()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadToWord_Selected_Owners, expectedPartialFileName:"SubstantialOwnerList").Click());
			return this;
		}

		public SubstantialListPageWrapper Download_Worksheet()
		{
			this.UiState(x => new AngularDownloadWrapper(x, Controls.DownloadWorksheet, expectedPartialFileName:"Worksheet").Click(3));
			return this;
		}

		public SubstantialListPageWrapper Exclude_half_pays()
		{
			this.UiState(
				x => x.CheckBoxWithId("Half Pays").CheckIt()
			);
			return this;
		}

		public SubstantialListPageWrapper Exclude_Over_65_Deferral()
		{
			this.UiState(x => Controls.Over65Deferral(x).Click());
			this.UiState(x => Controls.Over65Deferral(x).Text.ShouldBeEqualTo("X"));
			return this;
		}

		public SubstantialListPageWrapper Exclude_quarter_pays()
		{
			this.UiState(
				x => x.CheckBoxWithId("Quarter Pays").CheckIt()
			);
			return this;
		}

		public SubstantialListPageWrapper Filter(int? expectedNumberOfResults = null)
		{
			const string text = "Filter";
			this.UiState("click: " + text,
				x => x.NavigationControlWithId("btnFilter").ClickAndWaitForAngular()
			);

			if (!(expectedNumberOfResults is null))
			{
				this.UiState("verify filter returned " + expectedNumberOfResults + " results",
					x => x.WaitUntil(y => y.SpanWithId("searchResultsMessage").Text() == "Search returned " + expectedNumberOfResults + " results")
				);
			}
			else
			{
				this.UiState("wait for filter results",
					x => x.WaitUntil(y => y.SpanWithId("searchResultsMessage").Text().Contains("Search returned").IsTrue)
				);
			}

			return this;
		}

		public SubstantialListPageWrapper Filter_half_pays()
		{
			this.UiState(
				x => x.DropDownListWithId("filterByHold").SetTo(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.HalfPaysKey)
			);
			return this;
		}

		public SubstantialListPageWrapper Filter_quarter_pays()
		{
			this.UiState(
				x => x.DropDownListWithId("filterByHold").SetTo(TryGetSubstantialListQueryModelFromSubstantialListRequestModelOrAlert.QuarterPaysKey)
			);
			return this;
		}

		public SubstantialListPageWrapper Search(int? expectedNumberOfResults = null)
		{
			const string text = "Search";
			this.UiState("click: " + text,
				x => x.NavigationControlWithId("btnSearch").ClickAndWaitForAngular(),
				x => x.WaitUntil(y => y.SpanWithId("searchResultsMessage").Text().Contains("Search returned").IsTrue, 30)
			);
			if (!(expectedNumberOfResults is null))
			{
				this.UiState("verify search returned " + expectedNumberOfResults + " results",
					x => x.SpanWithId("searchResultsMessage").Text().ShouldBeEqualTo("Search returned " + expectedNumberOfResults + " results")
				);
			}

			return this;
		}

		public SubstantialListPageWrapper SelectJurisdiction(string jurisdictionName)
		{
			this.UiState(
				x => x.DropDownListWithLabel("Jurisdiction:").Select(jurisdictionName),
				x => x.WaitUntil(y => y.ButtonWithId("btnSearch").IsVisible().IsTrue)
			);
			return this;
		}

		public SubstantialListPageWrapper SelectSubjurisdictions(params string[] subjurisdictionNames)
		{
			this.UiState(
				x => x.CheckBoxWithLabel("Select Subjurisdictions:").CheckIt(),
				x => x.WaitUntil(y => y.MultiSelectWithId("subjurisdiction").Options().Any())
			);
			foreach (var subjurisdictionName in subjurisdictionNames)
			{
				var name = subjurisdictionName;
				this.UiState(
					x => x.MultiSelectWithId("subjurisdiction").Select(name)
				);
			}

			return this;
		}

		public SubstantialListPageWrapper SetCantHaveTaxesBefore(int year)
		{
			this.UiState("set 'Can't have taxes before' to: " + year,
				x => x.TextBoxWithLabel("Can't have taxes before:").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetCantHaveTaxesAfter(int year)
		{
			this.UiState("set 'Can't have taxes after' to: " + year,
				x => x.TextBoxWithLabel("Can't have taxes after:").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetMostRecentTaxesMustBeAfter(int year)
		{
			this.UiState("set 'Most recent taxes must be after' to: " + year,
				x => x.TextBoxWithLabel("Most recent taxes must be after:").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetRealPropertyTypeCantHaveTaxesBefore(int year)
		{
			this.UiState("set 'Real property type can't have taxes before' to: " + year,
				x => x.TextBoxWithId("realPropertyTypeCannotOweAnyTaxesBefore").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetRealPropertyTypeMostRecentTaxesMustBeAfter(int year)
		{
			this.UiState("set 'Real property type most recent taxes must be after' to: " + year,
				x => x.TextBoxWithId("realPropertyTypeMostRecentTaxesMustBeAfter").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetPersonalPropertyTypeCantHaveTaxesBefore(int year)
		{
			this.UiState("set 'Personal property type can't have taxes before' to: " + year,
				x => x.TextBoxWithId("personalPropertyTypeCannotOweAnyTaxesBefore").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetPersonalPropertyTypeMostRecentTaxesMustBeAfter(int year)
		{
			this.UiState("set 'Personal property type most recent taxes must be after' to: " + year,
				x => x.TextBoxWithId("personalPropertyTypeMostRecentTaxesMustBeAfter").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetOilPropertyTypeCantHaveTaxesBefore(int year)
		{
			this.UiState("set 'Oil property type can't have taxes before' to: " + year,
				x => x.TextBoxWithId("oilPropertyTypeCannotOweAnyTaxesBefore").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetOilPropertyTypeMostRecentTaxesMustBeAfter(int year)
		{
			this.UiState("set 'Oil property type most recent taxes must be after' to: " + year,
				x => x.TextBoxWithId("oilPropertyTypeMostRecentTaxesMustBeAfter").SetTo(year.ToString())
			);
			return this;
		}
		public SubstantialListPageWrapper SetOtherPropertyTypeCantHaveTaxesBefore(int year)
		{
			this.UiState("set 'Other property type can't have taxes before' to: " + year,
				x => x.TextBoxWithId("otherPropertyTypeCannotOweAnyTaxesBefore").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetOtherPropertyTypeMostRecentTaxesMustBeAfter(int year)
		{
			this.UiState("set 'Other property type most recent taxes must be after' to: " + year,
				x => x.TextBoxWithId("otherPropertyTypeMostRecentTaxesMustBeAfter").SetTo(year.ToString())
			);
			return this;
		}
		public SubstantialListPageWrapper SetUnknownPropertyTypeCantHaveTaxesBefore(int year)
		{
			this.UiState("set 'Unknown property type can't have taxes before' to: " + year,
				x => x.TextBoxWithId("unknownPropertyTypeCannotOweAnyTaxesBefore").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetUnknownPropertyTypeMostRecentTaxesMustBeAfter(int year)
		{
			this.UiState("set 'Unknown property type most recent taxes must be after' to: " + year,
				x => x.TextBoxWithId("unknownPropertyTypeMostRecentTaxesMustBeAfter").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetMobileHomePropertyTypeCantHaveTaxesBefore(int year)
		{
			this.UiState("set 'MobileHome property type can't have taxes before' to: " + year,
				x => x.TextBoxWithId("mobileHomePropertyTypeCannotOweAnyTaxesBefore").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetMobileHomePropertyTypeMostRecentTaxesMustBeAfter(int year)
		{
			this.UiState("set 'MobileHome property type most recent taxes must be after' to: " + year,
				x => x.TextBoxWithId("mobileHomePropertyTypeMostRecentTaxesMustBeAfter").SetTo(year.ToString())
			);
			return this;
		}

		private SubstantialListPageWrapper SetMustHaveTaxYear(int year)
		{
			var currentYear = IoCUtility.GetInstance<ISystemService>().CurrentDateTime.Year;
			(currentYear - year).ShouldBeLessThanOrEqualTo(2, "Must have tax year cannot be more than 2 years behind the current year");
			this.UiState("set 'Must have tax year' to: " + year,
				x => x.DropDownListWithLabel("Must have tax year:").SetTo(year.ToString())
			);
			return this;
		}

		public SubstantialListPageWrapper SetMustHaveTaxYear_to_CurrentYear()
		{
			var currentYear = IoCUtility.GetInstance<ISystemService>().CurrentDateTime.GetCurrentTaxYear();
			SetMustHaveTaxYear(currentYear);
			return this;
		}

		public SubstantialListPageWrapper SetMustHaveTaxYear_to_PreviousYear()
		{
			var currentYear = IoCUtility.GetInstance<ISystemService>().CurrentDateTime.Year - 1;
			SetMustHaveTaxYear(currentYear - 1);
			return this;
		}

		public SubstantialListPageWrapper Show_download_menu()
		{
			this.UiState(x => Controls.DownloadButton(x).Click());
			this.UiState(x => x.WaitUntil(y => Controls.DownloadToExcel(y).IsVisible().IsTrue));
			return this;
		}

		public static class Controls
		{
            public static DropDownListAndLabelWrapper Jurisdictions(IBrowserContext x)
            {
                return new DropDownListAndLabelWrapper(x, "Jurisdiction:");
            }
            public static AngularNavigationControlWrapper Search(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnSearch"));
            }
			public static AngularNavigationControlWrapper DownloadButton(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnDownload"));
			}

			public static AngularNavigationControlWrapper DownloadSelectedDelinquentTaxStatement(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadSelectedDelinquentTaxStatement"));
			}

			public static AngularNavigationControlWrapper DownloadToExcel(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadSelectedAccountExport"));
			}

			public static AngularNavigationControlWrapper DownloadToWord_All_Accounts(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadPropertyAccountDocument"));
			}
			public static AngularNavigationControlWrapper DownloadToWord_All_Owners(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadPropertyOwnerDocument"));
			}

			public static AngularNavigationControlWrapper DownloadToWord_Selected_Accounts(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadSelectedPropertyAccountDocument"));
			}
			public static AngularNavigationControlWrapper DownloadToWord_Selected_Owners(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadSelectedPropertyOwnerAccountsDocument"));
			}

			public static AngularNavigationControlWrapper DownloadWorksheet(IBrowserContext x)
			{
				return new AngularNavigationControlWrapper(x.NavigationControlWithId("downloadWorksheets"));
			}

			public static class NumberOfPropertyAccountsPopup
			{
				public static AngularNavigationControlWrapper Download(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSetPropertyAccountCount"));
				}
			}
			public static class NumberOfPropertyOwnersPopup
			{
				public static AngularNavigationControlWrapper Download(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.NavigationControlWithId("btnSetPropertyOwnerCount"));
				}
			}

            public static CheckBoxWrapper SelectAllAccounts(IBrowserContext x)
            {
                return x.CheckBoxWithId("selectAllAccounts");
            }
            public static CheckBoxWrapper SelectAllOwnerAccounts(IBrowserContext x)
            {
                return x.CheckBoxWithId("selectAllOwnerAccounts");
            }
            public static CheckBoxWrapper AttorneyFees(IBrowserContext x)
            {
                return x.CheckBoxWithId("attorneyFees");
            }
            public static CheckBoxWrapper NonDelinquent(IBrowserContext x)
            {
                return x.CheckBoxWithId("nonDelinquent");
            }
            public static AngularNavigationControlWrapper AddToMyBatch(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithText("Add to My Batch"));
            }
            public static AngularNavigationControlWrapper Oil(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("Oil"));
            }
            public static AngularNavigationControlWrapper Over65Deferral(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("Over65Deferral"));
            }
            public static AngularNavigationControlWrapper CreateCaseFromSelection(IBrowserContext x)
            {
                return new AngularNavigationControlWrapper(x.ButtonWithId("btnCreateCaseSelection"));
            }
		}
	}
}