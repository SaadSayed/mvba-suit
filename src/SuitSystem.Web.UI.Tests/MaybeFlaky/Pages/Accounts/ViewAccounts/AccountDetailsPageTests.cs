using System;
using System.Collections.Generic;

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

namespace SuitSystem.Web.UI.Tests.MaybeFlaky.Pages.Accounts.ViewAccounts
{
	[UsedImplicitly]
	public class AccountDetailsPageTests
	{
		[TestFixture]
		public class When_asked_to_edit_tax_info : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private EnterprisePropertyAccount _enterprisePropertyAccount;

			protected override void BeforeEachTest()
			{
				var delinquencyDate = DateTimeExtensions.GetDelinquencyDate(2014).AddDays(1);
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
							DelinquencyDate = delinquencyDate,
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
				}, InformationSource.TaxOffice);


				var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var jurisdiction = mediator.GetJurisdiction(_enterprisePropertyAccount.JurisdictionKey);
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 5);
				CalculationDate calculationDate = new DateTime(2017, 9, 19);
				mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(_enterprisePropertyAccount, calculationDate, mediator.GetSubjurisdictionCache())).Wait();
				using (var session = ravenDbRepository.OpenSessionForUpdate)
				{
					session.Store(_enterprisePropertyAccount);
					session.SaveChanges("add account for "+nameof(AccountDetailsPageTests));
				}

				WaitUntil.EnterprisePropertyAccountIsEditable(_enterprisePropertyAccount.JurisdictionKey, _enterprisePropertyAccount.AccountNumber);

				base.BeforeEachTest();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_add_and_remove_a_tax_data_row()
			{
				WithPermissionToEditAccountTaxes();

				// flaky
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => AccountsSearchPageWrapper.Controls.Jurisdiction(x).Select("Brown CAD"),
						x => AccountsSearchPageWrapper.Controls.GeoNumber(x).SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => AccountsSearchPageWrapper.Controls.AccountDetailsLink(x, _enterprisePropertyAccount.EnterprisePropertyAccountId).Click(y => AccountsDetailsPageWrapper.Controls.AccountData.DivAccountDetails(y).IsVisible().IsTrue)
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.TaxData.Edit(x).Click(),
						x => x.WaitForSpinnerToHide(),
						x => AccountsDetailsPageWrapper.Controls.TaxData.AddTaxes.Year(x).MoveMouseToIt(),
						x => AccountsDetailsPageWrapper.Controls.TaxData.AddTaxes.Year(x).SetTo("2015"),
						x => AccountsDetailsPageWrapper.Controls.TaxData.AddTaxes.AddButton(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.TaxData.TaxDataRows.BaseTax(x, 0).SetTo("1000"),
						x => AccountsDetailsPageWrapper.Controls.TaxData.SaveButton(x).Click(),
						x => x.get_success_message_angular("Taxes were successfully added"),
						x => AccountsDetailsPageWrapper.Controls.TaxData.TaxDataRows.DeleteRow(x, 0).ClickAndConfirm()
					);
			}
		}
	}
}