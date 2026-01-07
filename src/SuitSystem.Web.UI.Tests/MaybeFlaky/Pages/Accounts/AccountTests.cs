using System;
using System.Collections.Generic;
using System.Linq;

using FluentAssert;

using FluentBrowserAutomation;

using JetBrains.Annotations;

using MediatR;

using NUnit.Framework;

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

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Accounts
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
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 6);
				CalculationDate calculationDate = new DateTime(2017, 9, 19);
				mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(_enterprisePropertyAccount, calculationDate, mediator.GetSubjurisdictionCache())).Wait();

				var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
				using (var session = ravenDbRepository.OpenSessionForUpdate)
				{
					session.Store(_enterprisePropertyAccount);
					session.SaveChanges("add account for "+nameof(AccountTests));
				}
				WaitUntil.EnterprisePropertyAccountIsEditable(_enterprisePropertyAccount.JurisdictionKey, _enterprisePropertyAccount.AccountNumber);

				base.BeforeEachTest();
			}

			[Test][Retry(2)]
			public void Show_and_hide_deleted_comments()
			{
				Start
					.OnHomePage().Menu().Accounts().AccountSearch()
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
						x => x.WaitUntil(y => y.DivWithId("divAccountDetails").IsVisible().IsTrue, errorMessage:"waiting for account details to display")
					)
					.AddComment("06/23/2015", "Test Comment")
					.DeleteComment(0)
					.ShowDeletedComments()
					.UiState(
						x =>
						{
							var commentsTable = x.TableWithId("tblComments");
							commentsTable.Rows().First().ScrollToIt(50);
							var deletedComments = commentsTable.Footers().ToList();
							var tableRowWrapper = deletedComments.Skip(1).First();
							var lastCell = tableRowWrapper.CellValues().Last();
							lastCell.Contains("Deleted by").ShouldBeTrue();
						})
					.HideDeletedComments()
					;
			}

			[Test][Retry(2)]
			public void Edit_a_comment()
			{
				Start
					.OnHomePage().Menu().Accounts().AccountSearch()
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
						x => x.WaitUntil(y => y.DivWithId("divAccountDetails").IsVisible().IsTrue, errorMessage:"waiting for account details to display")
					)
					.AddComment("06/23/2015", "Test Comment")
					.EditComment(0, "06/25/2015", "Test Comment 2")
					.ShowDeletedComments()
					.UiState(
						x =>
						{
							var commentsTable = x.TableWithId("tblComments");
							commentsTable.Rows().First().ScrollToIt(50);
							var deletedComments = commentsTable.Footers().ToList();
							var tableRowWrapper = deletedComments.Skip(1).First();
							var lastCell = tableRowWrapper.CellValues().Last();
							lastCell.Contains("Deleted by").ShouldBeTrue();
						})
					.HideDeletedComments();
			}
		}
	}
}