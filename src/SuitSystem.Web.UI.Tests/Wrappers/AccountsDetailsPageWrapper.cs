using FluentBrowserAutomation;
using FluentBrowserAutomation.Controls;

using JetBrains.Annotations;

using OpenQA.Selenium;

using SuitSystem.Web.UI.Tests.Wrappers.Controls;

namespace SuitSystem.Web.UI.Tests.Wrappers
{
	public class AccountsDetailsPageWrapper : IPageWrapper
	{
		private readonly IBrowserContext _browserContext;

		public AccountsDetailsPageWrapper(IPageWrapper pageWrapper)
		{
			_browserContext = pageWrapper.BrowserContext;
		}

		IBrowserContext IPageWrapper.BrowserContext => _browserContext;

		public static class Controls
		{
			public static class LegalStatusData
			{
				public static AngularNavigationControlWrapper CloseLegalStatus(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("close_legalStatus"));
				}

				public static AngularNavigationControlWrapper Edit(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("edit_legalStatus"));
				}

				public static AngularNavigationControlWrapper SaveLegalStatus(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("save_legalStatus"));
				}

				public static IAmGenericInputThatCanBeChanged SuitCauseNumber(IBrowserContext x)
				{
					return x.TextBoxWithId("suitCauseNumber");
				}

				public static DivWrapper DivSitusAddress(IBrowserContext x)
				{
					return x.DivWithId("divSitusAddress");
				}

				[UsedImplicitly]
				public static class SitusAddress
				{
					public static IAmGenericInputThatCanBeChanged Street(IBrowserContext x)
					{
						return AddressWrapper.Controls.Generic.Street(x);
					}

					public static IAmGenericInputThatCanBeChanged ZipCode(IBrowserContext x)
					{
						return AddressWrapper.Controls.Generic.ZipCode(x);
					}
				}

				public static IAmGenericInputThatCanBeChanged JudgmentDate(IBrowserContext x)
				{
					return x.TextBoxWithId("judgmentDate");
				}
				public static IAmGenericInputThatCanBeChanged BankruptcyNum(IBrowserContext x)
				{
					return x.InputWithLabel("Bankruptcy Num:");
				}

				public static AngularNavigationControlWrapper AddHold(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnAddHold"));
				}

				public static IAmGenericInputThatCanBeChanged HoldType(IBrowserContext x)
				{
					x.WaitUntil(y => y.DivWithId("addHold").IsVisible().IsTrue);
					return x.DropDownListWithId("holdType");
				}

				public static AngularNavigationControlWrapper SaveHoldButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnSaveHold"));
				}
			}

			public static class AccountData
			{
				public static AngularNavigationControlWrapper CloseAccountData(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("close_accountData"));
				}

				public static DivWrapper DivAccountDetails(IBrowserContext x)
				{
					return x.DivWithId("divAccountDetails");
				}

				public static AngularNavigationControlWrapper Edit(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.NavigationControlWithId("edit_accountData"));
				}

				public static IAmGenericInputThatCanBeChanged GeoNumber(IBrowserContext x)
				{
					return x.InputWithLabel("Geo Number:");
				}

				public static IAmGenericInputThatCanBeChanged Name(IBrowserContext x)
				{
					return x.InputWithLabel("Name:");
				}

				public static IAmGenericInputThatCanBeChanged PropertyType(IBrowserContext x)
				{
					return x.InputWithLabel("Property Type:");
				}

				public static AngularNavigationControlWrapper SaveAccountData(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("save_accountData"));
				}
				public static AngularNavigationControlWrapper AddMailReturn(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithText("Add Mail Return"));
				}
				public static AngularNavigationControlWrapper SaveMailReturn(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("btnSaveReturn"));
				}

				public static class Address
				{
					public static IAmGenericInputThatCanBeChanged Street(IBrowserContext x)
					{
						return AddressWrapper.Controls.Generic.Street(x);
					}

					public static IAmGenericInputThatCanBeChanged ZipCode(IBrowserContext x)
					{
						return AddressWrapper.Controls.Generic.ZipCode(x);
					}
				}
			}

			public static class TaxData
			{
				public static DivWrapper AreYouSureDeleteRow(IBrowserContext x, int rowId)
				{
					return x.DivWithId("deleteModal_delete_tax_" + rowId);
				}

				public static AngularNavigationControlWrapper Edit(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("edit_taxData"));
				}

				public static AngularNavigationControlWrapper SaveButton(IBrowserContext x)
				{
					return new AngularNavigationControlWrapper(x.ButtonWithId("save_newTax"));
				}

				public static class AddTaxes
				{
					public static AngularNavigationControlWrapper AddButton(IBrowserContext x)
					{
						return new AngularNavigationControlWrapper(x.LinkWithId("add_newTax"));
					}

					public static IAmGenericInputThatCanBeChanged Year(IBrowserContext x)
					{
						return x.InputWithId("addTaxYear");
					}
				}

				public static class AreYouSureDelete
				{
					public static IWebElement ConfirmButton(IBrowserContext x)
					{
						return x.DivWithId("deleteModal_delete_tax_0").Element.FindElement(By.Id("deleteModal_delete_tax_0_btnConfirm"));
					}
				}

				public static class TaxDataRows
				{
					public static IAmGenericInputThatCanBeChanged BaseTax(IBrowserContext x, int rowId)
					{
						return x.InputWithId("baseTax_" + rowId);
					}

					public static ButtonThatCausesAreYouSurePopup DeleteRow(IBrowserContext x, int rowId)
					{
						return new ButtonThatCausesAreYouSurePopup(x.ButtonWithId("delete_tax_" + rowId));
					}
				}
			}
		}
	}
}