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
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Domain.Query;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Persistence;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.EnterpriseData;
using SuitSystem.Web.UI.Tests.UITestSetUp;
using SuitSystem.Web.UI.Tests.Wrappers;
using SuitSystem.Web.UI.Tests.Wrappers.Extensions;

using Hold = SuitSystem.Core.Domain.Hold;
using Jurisdiction = SuitSystem.Core.Domain.Jurisdiction;
using State = SuitSystem.Core.Common.Constants.State;

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.ViewAccounts
{
	[UsedImplicitly]
	public class AccountDetailsPageTests
	{
		[TestFixture]
		public class When_asked_to_edit_account_details : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private EnterprisePropertyAccount _enterprisePropertyAccount;

			protected override void BeforeEachTest()
			{
				_enterprisePropertyAccount = new EnterprisePropertyAccount
				{
					AccountNumber = "R22767",
					BTotalsBucket = BTotalsBucketType.Over65.Key,
					LastUpdatedByClient = new DateTime(2016, 1, 11),
					GeoNumber = "",
					History = new List<PropertyAccountHistory>
					{
						new PropertyAccountHistory
						{
							CreateDate = DateTime.Parse("2008-01-24T13:59:20.0000000"),
							DeletedDate = null,
							DeletingUser = null,
							Description = "1-24-2008 DL/VL",
							EventDate = DateTime.Parse("2008-01-24T00:00:00.0000000"),
							TypeCode = PropertyAccountHistoryType.Comment.Description,
							User = "phooper"
						},
						new PropertyAccountHistory
						{
							CreateDate = DateTime.Parse("2009-11-03T09:51:47.0000000"),
							DeletedDate = null,
							DeletingUser = null,
							Description = "11/3/2009 Auston Cherry called for McCurley Law Firm, judgment lienholder. Just checking on status. Talkington over 65. (214) 672-2129 plh",
							EventDate = DateTime.Parse("2009-11-03T00:00:00.0000000"),
							TypeCode = PropertyAccountHistoryType.Comment.Description,
							User = "phooper"
						},
						new PropertyAccountHistory
						{
							CreateDate = DateTime.Parse("2009-11-06T10:43:21.0000000"),
							DeletedDate = null,
							DeletingUser = null,
							Description = "SUIT FILED 10-21-09",
							EventDate = DateTime.Parse("2009-11-06T00:00:00.0000000"),
							TypeCode = PropertyAccountHistoryType.Comment.Description,
							User = "karen"
						},
						new PropertyAccountHistory
						{
							CreateDate = DateTime.Parse("2009-12-11T11:12:25.0000000"),
							DeletedDate = null,
							DeletingUser = null,
							Description = "12/11/2009 Ellen Talkington, lienholder checking to see if taxes paid. Call tax office. (214) 559-9102 plh",
							EventDate = DateTime.Parse("2009-12-11T00:00:00.0000000"),
							TypeCode = PropertyAccountHistoryType.Comment.Description,
							User = "phooper"
						},
						new PropertyAccountHistory
						{
							CreateDate = DateTime.Parse("2012-08-27T13:49:36.0000000"),
							DeletedDate = null,
							DeletingUser = null,
							Description = "Worksheet downloaded",
							EventDate = DateTime.Parse("2012-08-27T13:49:36.0000000"),
							TypeCode = PropertyAccountHistoryType.GeneralHistory.Description,
							User = "phooper"
						},
						new PropertyAccountHistory
						{
							CreateDate = DateTime.Parse("2016-01-25T15:33:40.0000000"),
							DeletedDate = null,
							DeletingUser = null,
							Description = "Worksheet downloaded",
							EventDate = DateTime.Parse("2016-01-25T15:33:40.0000000"),
							TypeCode = PropertyAccountHistoryType.GeneralHistory.Description,
							User = "wbinford"
						}
					},
					Holds = new List<PropertyAccountHold>
					{
						new PropertyAccountHold
						{
							AlteringUser = Core.Common.Messaging.Constants.DataloadUserLoginName,
							Date = DateTime.Parse("2010-02-23T00:00:00.0000000"),
							HoldKey = Hold.CreateKey("Over 65 Deferral")
						}
					},
					JurisdictionKey = "L018",
					LegalDescription = "THE HIGHLANDS LTS 27-31 ACRES 2.49",
					MvbaOwner = null,
					TaxRollOwner = new Owner
					{
						Name = "TALKINGTON, CLEMENT M",
						Address = new Address
						{
							AddressType = "Tax Office",
							CareOf = null,
							City = "Clifton",
							EffectiveDate = DateTime.Parse("2007-04-22T00:00:00.0000000"),
							ReturnDate = null,
							State = "TX",
							Street = "124 Private Road 1610b",
							ZipCode = "76634",
							ZipPlus = "4710"
						}
					},
					PropertyType = "Real",
					NonClientTaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							BaseTax = 3239.91m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2010-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 388.79m,
							CurrentInterestDue = 2365.13m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 899.07m,
							CurrentTotalDue = 6892.9m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 388.79m,
							NextInterestDue = 2397.53m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 903.93m,
							NextTotalDue = 6930.16m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_102",
							TaxYear = 2009,
						},
						new TaxRecord
						{
							BaseTax = 3239.91m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2011-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 388.79m,
							CurrentInterestDue = 1976.35m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 840.76m,
							CurrentTotalDue = 6445.81m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 388.79m,
							NextInterestDue = 2008.74m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 845.62m,
							NextTotalDue = 6483.06m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_102",
							TaxYear = 2010,
						},
						new TaxRecord
						{
							BaseTax = 3239.91m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2012-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 388.79m,
							CurrentInterestDue = 1587.56m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 782.44m,
							CurrentTotalDue = 5998.7m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 388.79m,
							NextInterestDue = 1619.96m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 787.3m,
							NextTotalDue = 6035.96m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_102",
							TaxYear = 2011,
						},
						new TaxRecord
						{
							BaseTax = 3239.91m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2013-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 388.79m,
							CurrentInterestDue = 1198.77m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 724.12m,
							CurrentTotalDue = 5551.59m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 388.79m,
							NextInterestDue = 1231.17m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 728.98m,
							NextTotalDue = 5588.85m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_102",
							TaxYear = 2012,
						},
						new TaxRecord
						{
							BaseTax = 3239.91m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2014-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 388.79m,
							CurrentInterestDue = 809.98m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 665.8m,
							CurrentTotalDue = 5104.48m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 388.79m,
							NextInterestDue = 842.38m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 670.66m,
							NextTotalDue = 5141.74m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_102",
							TaxYear = 2013,
						},
						new TaxRecord
						{
							BaseTax = 3239.91m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2015-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 388.79m,
							CurrentInterestDue = 421.19m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 607.48m,
							CurrentTotalDue = 4657.37m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 388.79m,
							NextInterestDue = 453.59m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 612.34m,
							NextTotalDue = 4694.63m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_102",
							TaxYear = 2014,
						}
					},
					TaxRecords = new List<TaxRecord>
					{
						new TaxRecord
						{
							BaseTax = 1720.58m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2010-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 206.47m,
							CurrentInterestDue = 1256.02m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 477.46m,
							CurrentTotalDue = 3660.53m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 206.47m,
							NextInterestDue = 1273.23m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 480.04m,
							NextTotalDue = 3680.32m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_000",
							TaxYear = 2009,
						},
						new TaxRecord
						{
							BaseTax = 1720.58m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2011-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 206.47m,
							CurrentInterestDue = 1049.55m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 446.49m,
							CurrentTotalDue = 3423.09m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 206.47m,
							NextInterestDue = 1066.76m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 449.07m,
							NextTotalDue = 3442.88m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_000",
							TaxYear = 2010,
						},
						new TaxRecord
						{
							BaseTax = 1720.58m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2012-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 206.47m,
							CurrentInterestDue = 843.08m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 554.03m,
							CurrentTotalDue = 3324.16m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 206.47m,
							NextInterestDue = 860.29m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 557.47m,
							NextTotalDue = 3344.81m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_000",
							TaxYear = 2011,
						},
						new TaxRecord
						{
							BaseTax = 1720.58m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2013-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 206.47m,
							CurrentInterestDue = 636.61m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 512.73m,
							CurrentTotalDue = 3076.39m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 206.47m,
							NextInterestDue = 653.82m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 516.17m,
							NextTotalDue = 3097.04m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_000",
							TaxYear = 2012,
						},
						new TaxRecord
						{
							BaseTax = 1720.58m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2014-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 206.47m,
							CurrentInterestDue = 430.15m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 471.44m,
							CurrentTotalDue = 2828.64m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 206.47m,
							NextInterestDue = 447.35m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 474.88m,
							NextTotalDue = 2849.28m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_000",
							TaxYear = 2013,
						},
						new TaxRecord
						{
							BaseTax = 1720.58m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2015-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 206.47m,
							CurrentInterestDue = 223.68m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 430.15m,
							CurrentTotalDue = 2580.88m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 206.47m,
							NextInterestDue = 240.88m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 433.59m,
							NextTotalDue = 2601.52m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_000",
							TaxYear = 2014,
						},
						new TaxRecord
						{
							BaseTax = 71.08m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2011-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 8.53m,
							CurrentInterestDue = 43.36m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 18.45m,
							CurrentTotalDue = 141.42m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 8.53m,
							NextInterestDue = 44.07m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 18.55m,
							NextTotalDue = 142.23m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_078",
							TaxYear = 2010,
						},
						new TaxRecord
						{
							BaseTax = 71.08m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2012-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 8.53m,
							CurrentInterestDue = 34.83m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 17.17m,
							CurrentTotalDue = 131.61m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 8.53m,
							NextInterestDue = 35.54m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 17.27m,
							NextTotalDue = 132.42m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_078",
							TaxYear = 2011,
						},
						new TaxRecord
						{
							BaseTax = 68.25m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2013-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 8.19m,
							CurrentInterestDue = 25.25m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 15.25m,
							CurrentTotalDue = 116.94m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 8.19m,
							NextInterestDue = 25.94m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 15.36m,
							NextTotalDue = 117.74m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_078",
							TaxYear = 2012,
						},
						new TaxRecord
						{
							BaseTax = 58.65m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2014-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 7.04m,
							CurrentInterestDue = 14.66m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 12.05m,
							CurrentTotalDue = 92.4m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 7.04m,
							NextInterestDue = 15.25m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 12.14m,
							NextTotalDue = 93.08m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_078",
							TaxYear = 2013,
						},
						new TaxRecord
						{
							BaseTax = 56.31m,
							CancelIndicator = CancelIndicatorType.No.Key,
							DelinquencyDate = DateTime.Parse("2015-02-01T00:00:00.0000000"),
							InterestSinkingTax = 0.0m,
							MaintenanceOperationsTax = 0.0m,
							CurrentDueDate = DateTime.Parse("2016-02-01T00:00:00.0000000"),
							CurrentPenaltyDue = 6.76m,
							CurrentInterestDue = 7.32m,
							CurrentFeeSource = "3307 Fee",
							CurrentFeeDue = 10.56m,
							CurrentTotalDue = 80.95m,
							NextDueDate = DateTime.Parse("2016-03-01T00:00:00.0000000"),
							NextPenaltyDue = 6.76m,
							NextInterestDue = 7.88m,
							NextFeeSource = "3307 Fee",
							NextFeeDue = 10.64m,
							NextTotalDue = 81.59m,
							PaidIndicator = "No",
							RollbackIndicator = "N",
							SubjurisdictionKey = "L018_078",
							TaxYear = 2014,
						}
					}
				};
				_enterprisePropertyAccount.SetSuitCauseNumber("",InformationSource.MVBA);
				_enterprisePropertyAccount.SetBankruptcyCaseNumber("",InformationSource.MVBA);
				_enterprisePropertyAccount.SetJudgmentDate(null,InformationSource.MVBA);
				_enterprisePropertyAccount.LegalInfo= null;
				_enterprisePropertyAccount.SetSitusAddress(new Address
				{
					AddressType = "Tax Office",
					CareOf = null,
					City = null,
					EffectiveDate = null,
					ReturnDate = null,
					State = null,
					Street = "124 PR 1610B",
					ZipCode = null,
					ZipPlus = null
				},InformationSource.TaxOffice);

				var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
				using (var session = ravenDbRepository.OpenSessionForUpdate)
				{
					session.Store(_enterprisePropertyAccount);
					session.SaveChanges("add account for "+nameof(AccountDetailsPageTests));
				}

				WaitUntil.EnterprisePropertyAccountIsEditable(_enterprisePropertyAccount.JurisdictionKey, _enterprisePropertyAccount.AccountNumber);

				var repository = IoCUtility.GetInstance<IRepository>();
				var brownCad = repository.TryGet(new GetObjectByKey<Jurisdiction>("L025AD"));
				if (brownCad is null)
				{
					Assert.Fail("Jurisdiction: Brown CAD not found in the repository.");
				}
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(brownCad, 10);
				var bosque = repository.TryGet(new GetObjectByKey<Jurisdiction>("L018"));
				if (bosque is null)
				{
					Assert.Fail("Jurisdiction: Bosque not found in the repository.");
				}
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(bosque, 11);
				base.BeforeEachTest();
			}

			[Test][Retry(2)]
			public void Given_an_account_with_non_represented_subjurisdiction__should_not_show_that_subjurisdiction_on_the_details_page()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => AccountsSearchPageWrapper.Controls.Jurisdiction(x).Select("Bosque County"),
						x => AccountsSearchPageWrapper.Controls.GeoNumber(x).SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => AccountsSearchPageWrapper.Controls.AccountDetailsLink(x, _enterprisePropertyAccount.EnterprisePropertyAccountId).Click(y => AccountsDetailsPageWrapper.Controls.AccountData.DivAccountDetails(y).IsVisible().IsTrue)
					)
					.UiState(
						x => x.SpanWithId("span_subjurisdiction_902_2009").Exists().ShouldBeFalse()
					);
			}
		}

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
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 12);
				CalculationDate calculationDate = new DateTime(2017, 9, 19);
				mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(_enterprisePropertyAccount, calculationDate, mediator.GetSubjurisdictionCache())).Wait();
				using (var session = ravenDbRepository.OpenSessionForUpdate)
				{
					session.Store(_enterprisePropertyAccount);
					session.SaveChanges("add account for "+nameof(When_asked_to_edit_tax_info));
				}

				WaitUntil.EnterprisePropertyAccountIsEditable(_enterprisePropertyAccount.JurisdictionKey, _enterprisePropertyAccount.AccountNumber);

				base.BeforeEachTest();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_change_account_data()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => AccountsSearchPageWrapper.Controls.Jurisdiction(x).Select("Brown CAD"),
						x => AccountsSearchPageWrapper.Controls.GeoNumber(x).SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => AccountsSearchPageWrapper.Controls.AccountDetailsLink(x, _enterprisePropertyAccount.EnterprisePropertyAccountId).Click(y => AccountsDetailsPageWrapper.Controls.AccountData.DivAccountDetails(x).IsVisible().IsTrue)
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.AccountData.Edit(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Name(x).SetTo("John Doe"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Address.Street(x).SetTo("700 Jeffrey Way"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Address.ZipCode(x).SetTo("78665").Blur(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.GeoNumber(x).SetTo(_enterprisePropertyAccount.AccountNumber),
						x => AccountsDetailsPageWrapper.Controls.AccountData.PropertyType(x).SetTo(_enterprisePropertyAccount.PropertyType),
						x => AccountsDetailsPageWrapper.Controls.AccountData.DivAccountDetails(x).ScrollToIt(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.SaveAccountData(x).Click(),
						x => x.get_success_message_angular("Account data was successfully saved"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.CloseAccountData(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Edit(x).Exists().ShouldBeTrue()
					);
			}
		}

		[TestFixture]
		public class When_asked_to_save_one_off_account : BaseBrowserTestWithCanChangeLookupDataPermission
		{
			private EnterprisePropertyAccount _enterprisePropertyAccount;
			private OneOffEnterprisePropertyAccount _oneOffEnterprisePropertyAccount;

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

				_oneOffEnterprisePropertyAccount = new OneOffEnterprisePropertyAccount
				{
					AccountNumber = "000020000980",
					BTotalsBucket = BTotalsBucketType.Default.Key,
					BTotalsBucketAdLitigation = false,
					BTotalsBucketBankruptcy = false,
					BTotalsBucketCause = false,
					BTotalsBucketExempt = false,
					BTotalsBucketHalfPay = false,
					BTotalsBucketHardship = false,
					BTotalsBucketHomesteadPayout = false,
					BTotalsBucketInsolvent = false,
					BTotalsBucketJudgment = false,
					BTotalsBucketOther = false,
					BTotalsBucketOver65 = false,
					BTotalsBucketPayoutAgreement = false,
					BTotalsBucketQuarterPay = false,
					BTotalsBucketReturn = false,
					BTotalsBucketTrustProperty = false,
					PrimaryDataLoad = new DataLoad
					{
						FileDate = new DateTime(2015, 12, 15),
						DataLoadFileName = "L025AD5D"
					},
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
				}, InformationSource.TaxOffice);


				var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
				var mediator = IoCUtility.GetInstance<IMediator>();
				var jurisdiction = mediator.GetJurisdiction(_enterprisePropertyAccount.JurisdictionKey);
                JurisdictionEditPageWrapper.EnsureJurisdictionHasDataload(jurisdiction, 13);
				CalculationDate calculationDate = new DateTime(2017, 9, 19);
				var subjurisdictionCache = mediator.GetSubjurisdictionCache();
				mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(_enterprisePropertyAccount, calculationDate, subjurisdictionCache)).Wait();
				mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(_oneOffEnterprisePropertyAccount, calculationDate, subjurisdictionCache)).Wait();
				using (var session = ravenDbRepository.OpenSessionForUpdate)
				{
					session.Store(_enterprisePropertyAccount);
					session.Store(_oneOffEnterprisePropertyAccount);
					session.SaveChanges("add account for "+nameof(When_asked_to_save_one_off_account));
				}

				WaitUntil.EnterprisePropertyAccountIsEditable(_enterprisePropertyAccount.JurisdictionKey, _enterprisePropertyAccount.AccountNumber);

				base.BeforeEachTest();
			}

			[Test][Retry(2)]
			public void Should_be_able_to_update_account_data()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => AccountsSearchPageWrapper.Controls.Jurisdiction(x).Select("Brown CAD"),
						x => AccountsSearchPageWrapper.Controls.GeoNumber(x).SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => AccountsSearchPageWrapper.Controls.AccountDetailsLink(x, _enterprisePropertyAccount.EnterprisePropertyAccountId).Click(y => AccountsDetailsPageWrapper.Controls.AccountData.DivAccountDetails(x).IsVisible().IsTrue)
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.AccountData.Edit(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Name(x).SetTo("John Doe"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Address.Street(x).SetTo("700 Jeffrey Way"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Address.ZipCode(x).SetTo("78665").Blur(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.GeoNumber(x).SetTo(_enterprisePropertyAccount.AccountNumber),
						x => AccountsDetailsPageWrapper.Controls.AccountData.PropertyType(x).SetTo(_enterprisePropertyAccount.PropertyType),
						x => AccountsDetailsPageWrapper.Controls.AccountData.DivAccountDetails(x).ScrollToIt(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.SaveAccountData(x).Click(),
						x => x.get_success_message_angular("Account data was successfully saved"),
						x => AccountsDetailsPageWrapper.Controls.AccountData.CloseAccountData(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.AccountData.Edit(x).Exists().ShouldBeTrue()
					);


				var oneOffEnterprisePropertyAccount =  IoCUtility.GetInstance<IMediator>().Send(new GetOneOffEnterprisePropertyAccount.Request(_oneOffEnterprisePropertyAccount.EnterprisePropertyAccountId)).Result;
				oneOffEnterprisePropertyAccount.OwnerName.ShouldBeEqualTo("John Doe");
                // ReSharper disable once PossibleNullReferenceException
                oneOffEnterprisePropertyAccount.OwnerAddress.Street.ShouldBeEqualTo("700 Jeffrey Way");
			}

			[Test][Retry(2)]
			public void Should_be_able_to_update_legal_status_data()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => AccountsSearchPageWrapper.Controls.Jurisdiction(x).Select("Brown CAD"),
						x => AccountsSearchPageWrapper.Controls.GeoNumber(x).SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => AccountsSearchPageWrapper.Controls.AccountDetailsLink(x, _enterprisePropertyAccount.EnterprisePropertyAccountId).Click(y => AccountsDetailsPageWrapper.Controls.AccountData.DivAccountDetails(x).IsVisible().IsTrue)
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.Edit(x).Click(),
						x => x.WaitForSpinnerToHide(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.AddHold(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.HoldType(x).SetTo("Other"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SaveHoldButton(x).Click(),
						x => x.get_success_message_angular("Hold was added"),
						x => x.WaitForPendingRequests(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.DivSitusAddress(x).ScrollToIt(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SuitCauseNumber(x).SetTo("C3456"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.JudgmentDate(x).SetTo("12/06/2017"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SaveLegalStatus(x).Click(),
						x => x.get_success_message_angular("Legal Status data was successfully saved"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.CloseLegalStatus(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.Edit(x).Exists().ShouldBeTrue()
					);


				var oneOffEnterprisePropertyAccount =  IoCUtility.GetInstance<IMediator>().Send(new GetOneOffEnterprisePropertyAccount.Request(_oneOffEnterprisePropertyAccount.EnterprisePropertyAccountId)).Result;
				oneOffEnterprisePropertyAccount.HoldKeys.Any(x => x == "Other").ShouldBeTrue();
				oneOffEnterprisePropertyAccount.GetSuitCauseNumber().ShouldBeEqualTo("C3456");
				oneOffEnterprisePropertyAccount.GetJudgmentDate().DisplayAs_9_23_1976().ShouldBeEqualTo("12/6/2017");
			}

			[Test][Retry(2)]
			public void Should_be_able_to_add_and_delete_holds()
			{
				Start
					.OnHomePage()
					.Menu()
					.Accounts()
					.AccountSearch()
					.UiState(
						x => AccountsSearchPageWrapper.Controls.Jurisdiction(x).Select("Brown CAD"),
						x => AccountsSearchPageWrapper.Controls.GeoNumber(x).SetTo(_enterprisePropertyAccount.GeoNumber),
						x => AccountsSearchPageWrapper.Controls.Search(x).Click(),
						x => AccountsSearchPageWrapper.Controls.AccountDetailsLink(x, _enterprisePropertyAccount.EnterprisePropertyAccountId).Click(y => AccountsDetailsPageWrapper.Controls.AccountData.DivAccountDetails(x).IsVisible().IsTrue)
					)
					.UiState(
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.Edit(x).Click(),
						x => x.WaitForSpinnerToHide(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.AddHold(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.HoldType(x).SetTo("Other"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.SaveHoldButton(x).Click(),
						x => x.get_success_message_angular("Hold was added"),
						x => x.WaitForPendingRequests(),
						x => x.ButtonWithId("hold_0").ClickAndWaitForAngular(),
						x => x.WaitUntil(y => y.DivWithId("deleteModal_hold_0").IsVisible().IsTrue),
						x =>
						{
							var confirmButtons = x.Buttons().Where(y => y.IsVisible().IsTrue).Where(y => y.Text == "Yes").ToList();
							confirmButtons.Single().ClickAndWaitForAngular();
						},
						x => x.get_success_message_angular("Hold was deleted"),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.CloseLegalStatus(x).Click(),
						x => AccountsDetailsPageWrapper.Controls.LegalStatusData.Edit(x).Exists().ShouldBeTrue()
					);


				var oneOffEnterprisePropertyAccount =  IoCUtility.GetInstance<IMediator>().Send(new GetOneOffEnterprisePropertyAccount.Request(_oneOffEnterprisePropertyAccount.EnterprisePropertyAccountId)).Result;
				oneOffEnterprisePropertyAccount.HoldKeys.Any(x => x == "Other").ShouldBeFalse();
			}
		}
	}
}