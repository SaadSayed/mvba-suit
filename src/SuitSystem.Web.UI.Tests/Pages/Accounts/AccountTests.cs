using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

using OpenQA.Selenium;

using SuitSystem.Core.Common;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Dataload;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Messaging;
using SuitSystem.Core.Common.Messaging.SuitSystem.Messages;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

using State = SuitSystem.Core.Common.Constants.State;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts
{
	[UsedImplicitly]
	public class AccountTests
	{
		[TestFixture]
		public class AccountsSearchPageTests : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private EnterprisePropertyAccount _enterprisePropertyAccount;

			protected override void BeforeEachTest()
			{
				_enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					AccountNumber = "000020000980",
					BTotalsBucket = BTotalsBucketType.Default.Key,
					LastUpdatedByClient = new DateTime(2015, 12, 15),
					GeoNumber = "K88673407100RI",
					History = new List<PropertyAccountHistory>(),
					Holds = new List<PropertyAccountHold>(),
					JurisdictionKey = "L025AD", // Brown CAD
					LegalDescription = "K8867INCE7 D OPERATIONS 954750RI0.12500000588 ACRES HENRY GRAHAM SECTION 65 1",
					MvbaOwner = null,
					TaxRollOwner = new Owner
					{
						Name = "% UNION PACIFIC OIL & GAS CO",
						Address = new Address
						{
							AddressType = AddressType.TaxOffice.Key,
							CareOf = null,
							City = "Fort Worth",
							EffectiveDate = null,
							ReturnDate = null,
							State = State.Texas.Key,
							Street = "PO Box 7",
							ZipCode = "76101",
							ZipPlus = "0007"
						}
					},
					PropertyType = PropertyAccountType.Oil.Key,
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							BaseTax = 10.79m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(2014),
							InterestSinkingTax = 1.02m,
							MaintenanceOperationsTax = 9.77m,
							PaidIndicator = PaidIndicatorType.No.Key,
							RollbackIndicator = RollbackIndicatorType.No.Key,
							SubjurisdictionKey = "L025AD_000",
							TaxYear = 2014
						},
						new TaxRecord
						{
							BaseTax = 26.36m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(2014),
							InterestSinkingTax = 3.66m,
							MaintenanceOperationsTax = 22.7m,
							PaidIndicator = PaidIndicatorType.No.Key,
							RollbackIndicator = RollbackIndicatorType.No.Key,
							SubjurisdictionKey = "L025AD_101",
							TaxYear = 2014
						},
						new TaxRecord
						{
							BaseTax = 1.75m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTimeExtensions.GetDelinquencyDate(2014),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 1.75m,
							PaidIndicator = PaidIndicatorType.No.Key,
							RollbackIndicator = RollbackIndicatorType.No.Key,
							SubjurisdictionKey = "L025AD_102",
							TaxYear = 2014
						}
					}
				};
				_enterprisePropertyAccount.SetSuitCauseNumber("",InformationSource.MVBA);
				_enterprisePropertyAccount.SetBankruptcyCaseNumber("",InformationSource.MVBA);
				_enterprisePropertyAccount.LegalInfo = null;
				_enterprisePropertyAccount.SetSitusAddress(new Address
				{
					AddressType = AddressType.TaxOffice.Key,
					City = "",
					State = "",
					Street = "",
					ZipCode = "",
					ZipPlus = ""
				},InformationSource.TaxOffice);

				var mediator = IoCUtility.GetInstance<IMediator>();
				var jurisdiction = mediator.GetJurisdiction(_enterprisePropertyAccount.JurisdictionKey);
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 8);
				CalculationDate calculationDate = new DateTime(2017, 9, 19);
				mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(_enterprisePropertyAccount, calculationDate, mediator.GetSubjurisdictionCache())).Wait();

				var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
				using (var session = ravenDbRepository.OpenSessionForUpdate)
				{
					session.Store(_enterprisePropertyAccount);
					session.SaveChanges("add account for "+nameof(AccountsSearchPageTests));
				}
				WaitUntil.EnterprisePropertyAccountIsEditable(_enterprisePropertyAccount.JurisdictionKey, _enterprisePropertyAccount.AccountNumber);

				base.BeforeEachTest();
			}


			[Test][Retry(2)]
			public void AccountDataSmokeTest()
			{
				if (EnvironmentExtensions.IsBuildServer())
				{
					return;  // flaky test, don't run it on the build server
				}
				var returnDate = "";
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => x.DropDownListWithLabel("Jurisdiction:").Select("Brown CAD"),
						x => x.TextBoxWithLabel("Geo Number:").SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => x.LinkWithId("viewAccount_" + _enterprisePropertyAccount.EnterprisePropertyAccountId).ClickAndWaitForAngular(),
						x =>
						{
							var lastTab = x.Browser.WindowHandles.Last();
							x.Browser.Close();
							x.Browser.SwitchTo().Window(lastTab);
						},
						x => x.WaitUntil(y => y.DivWithId("divAccountDetails").IsVisible().IsTrue, errorMessage: "waiting for account details to display")
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.AccountData.Edit(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Name(x).SetTo("John Doe"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Address.Street(x).SetTo("700 Jeffrey Way"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Address.ZipCode(x).SetTo("78665").Blur(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.AddMailReturn(x).Click(),
						x => x.WaitUntil(y => y.DivWithId("addReturn").IsVisible().IsTrue),
						x => returnDate = x.InputWithId("returnDate").Text(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.SaveMailReturn(x).Click(),
						x => x.WaitUntil(y => y.DivWithId("addReturn").IsVisible().IsFalse),
						x => x.get_success_message_angular("Account address was successfully marked as returned"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.AddMailReturn(x).IsVisible().ShouldBeFalse(),
						x => x.DivWithId("txtReturnDate").Element.Text.ShouldBeEqualTo(returnDate+" Remove Return"),
						x => x.InputWithLabel("Geo Number:").SetTo(_enterprisePropertyAccount.AccountNumber),
						x => x.InputWithLabel("Property Type:").SetTo(_enterprisePropertyAccount.PropertyType),
						x => x.DivWithId("divAccountDetails").ScrollToIt(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.SaveAccountData(x).Click(),
						x => x.get_success_message_angular("Account data was successfully saved"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.CloseAccountData(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Edit(x).Exists().ShouldBeTrue()
					);
			}


			[Test][Retry(2)]
			public void DeleteHoldByRemovingHoldDateTest()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => x.DropDownListWithLabel("Jurisdiction:").Select("Brown CAD"),
						x => x.TextBoxWithLabel("Geo Number:").SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => x.LinkWithId("viewAccount_" + _enterprisePropertyAccount.EnterprisePropertyAccountId).ClickAndWaitForAngular(),
						x =>
						{
							var lastTab = x.Browser.WindowHandles.Last();
							x.Browser.Close();
							x.Browser.SwitchTo().Window(lastTab);
						},
						x => x.WaitUntil(y => y.DivWithId("divAccountDetails").IsVisible().IsTrue, errorMessage: "waiting for account details to display")
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.Edit(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SuitCauseNumber(x).SetTo("C1234"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.JudgmentDate(x).SetTo("06/23/2015"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.BankruptcyNum(x).SetTo("B1234"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SaveLegalStatus(x).Click(),
						x => x.get_success_message_angular("Legal status was successfully saved"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.AddHold(x).Click(),
						x => x.CheckBoxWithId("applyToAllAccountsForThisOwner").CheckIt(),
						x => x.DropDownListWithLabel("Hold Type:").SetTo("Other"),
						x => x.WaitUntil(y=>y.DropDownListWithLabel("Hold Type:").GetSelectedText().Equals("Other")),
						x => x.ButtonWithId("btnSaveHold").ClickAndWaitForAngular(),
//						x => x.ButtonWithId("btnCloseHold").ClickAndWaitForAngular(),
						x => x.get_success_message_angular("Hold was added"),
						x => x.TableWithId("tblHolds").Exists().ShouldBeTrue(),
						x =>
						{
							x.WaitUntil(y => y.TableWithId("tblHolds").Rows().Any(), 30);
							var row = x.TableWithId("tblHolds").Rows().First();
							if (!(row is null))
							{
								row.CellWithIndex(0).Text().ShouldBeEqualTo("Other");
								row.CellWithIndex(1).Element.FindElement(By.ClassName("form-control")).Clear();
							}
							x.DivWithId("legalStatusInfo").ScrollToIt();
                            AccountsDetailsPageWrapper.Controls.LegalStatusData.SaveLegalStatus(x).Click();
                        }
					);
			}

			[Test][Retry(2)]
			public void Delete_hold_by_clicking_delete_icon()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => x.SetDropDownListWithLabelTo("Jurisdiction:", "Brown CAD"),
						x => x.TextBoxWithLabel("Geo Number:").SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => x.LinkWithId("viewAccount_" + _enterprisePropertyAccount.EnterprisePropertyAccountId).ClickAndWaitForAngular(),
						x =>
						{
							var lastTab = x.Browser.WindowHandles.Last();
							x.Browser.Close();
							x.Browser.SwitchTo().Window(lastTab);
						},
						x => x.WaitUntil(y => y.DivWithId("divAccountDetails").IsVisible().IsTrue, errorMessage: "waiting for account details to display")
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.Edit(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SuitCauseNumber(x).SetTo("C1234"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.JudgmentDate(x).SetTo("06/23/2015"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.BankruptcyNum(x).SetTo("B1234"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SaveLegalStatus(x).Click(),
						x => x.get_success_message_angular("Legal status was successfully saved"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.AddHold(x).Click(),
						x => x.CheckBoxWithId("applyToAllAccountsForThisOwner").CheckIt(),
						x => x.DropDownListWithLabel("Hold Type:").SetTo("Other"),
						x => x.WaitUntil(y=>y.DropDownListWithLabel("Hold Type:").GetSelectedText().Equals("Other")),
//						x => x.InputWithLabel("Hold Date:").SetTo("06/24/2015"),
						x => x.ButtonWithId("btnSaveHold").ClickAndWaitForAngular(),
						x => x.get_success_message_angular("Hold was added"),
						x => x.TableWithId("tblHolds").Exists().ShouldBeTrue(),
						x =>
						{
							x.WaitUntil(y => y.TableWithId("tblHolds").Rows().Any(), 30);
							var row = x.TableWithId("tblHolds").Rows().First();
                            row?.CellWithIndex(0).Text().ShouldBeEqualTo("Other");
                            x.NavigationControlWithId("hold_0").ClickAndWaitForAngular();
							x.WaitUntil(y => y.Buttons().Where(z => z.IsVisible().IsTrue).Any(z => z.Text == "Yes"));
							var confirmButtons = x.Buttons().Where(y => y.IsVisible().IsTrue).Where(y => y.Text == "Yes").ToList();
							confirmButtons.Single().ClickAndWaitForAngular();
						},
						x =>
						{
							x.DivWithId("legalStatusInfo").ScrollToIt();
                            AccountsDetailsPageWrapper.Controls.LegalStatusData.SaveLegalStatus(x).Click();
						}
					);
			}

			[Test][Retry(2)]
			public void LegalStatusSmokeTest()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => x.SetDropDownListWithLabelTo("Jurisdiction:", "Brown CAD"),
						x => x.TextBoxWithLabel("Geo Number:").SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => x.LinkWithId("viewAccount_" + _enterprisePropertyAccount.EnterprisePropertyAccountId).ClickAndWaitForAngular(),
						x =>
						{
							var lastTab = x.Browser.WindowHandles.Last();
							x.Browser.Close();
							x.Browser.SwitchTo().Window(lastTab);
						},
						x => x.WaitUntil(y => y.DivWithId("divAccountDetails").IsVisible().IsTrue, errorMessage: "waiting for account details to display")
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.Edit(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SuitCauseNumber(x).SetTo("C1234"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.JudgmentDate(x).SetTo("06/23/2015"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.BankruptcyNum(x).SetTo("B1234"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SaveLegalStatus(x).Click(),
						x => x.get_success_message_angular("Legal status was successfully saved"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.AddHold(x).Click(),
//						x => x.InputWithLabel("Hold Date:").SetTo("06/24/2015"),
						x => x.CheckBoxWithId("applyToAllAccountsForThisOwner").CheckIt(),
						x => x.DropDownListWithLabel("Hold Type:").SetTo("Other"),
						x => x.WaitUntil(y=>y.DropDownListWithLabel("Hold Type:").GetSelectedText().Equals("Other")),
						x => x.ButtonWithId("btnSaveHold").ClickAndWaitForAngular(),
						x => x.get_success_message_angular("Hold was added"),
						x => x.TableWithId("tblHolds").Exists().ShouldBeTrue(),
						x =>
						{
							x.WaitUntil(y => y.TableWithId("tblHolds").Rows().Any(), 30);
							var row = x.TableWithId("tblHolds").Rows().First();
                            row?.CellWithIndex(0).Text().ShouldBeEqualTo("Other");
                            x.ButtonWithId("hold_0").ClickAndWaitForAngular();
							x.WaitUntil(y => y.Buttons().Where(z => z.IsVisible().IsTrue).Any(z => z.Text == "Yes"));
							var confirmButtons = x.Buttons().Where(y => y.IsVisible().IsTrue).Where(y => y.Text == "Yes").ToList();
							confirmButtons.Single().ClickAndWaitForAngular();
						},
						x => x.DivWithId("legalStatusInfo").ScrollToIt(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.CloseLegalStatus(x).Click(),
						x => x.WaitUntil(y => y.ButtonWithId("edit_legalStatus").Exists().IsTrue),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.Edit(x).IsVisible().ShouldBeTrue()
					);
			}
		}
	}
}