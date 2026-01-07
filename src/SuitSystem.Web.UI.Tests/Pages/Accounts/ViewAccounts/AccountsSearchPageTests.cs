using System;
using System.Collections.Generic;

using FluentBrowserAutomation;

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

namespace SuitSystem.Web.UI.Tests.Pages.Accounts.ViewAccounts
{
    [TestFixture]
    public class AccountsSearchPageTests : BaseBrowserTestWithCanChangeLookupDataPermission
    {
        private EnterprisePropertyAccount _enterprisePropertyAccount;

        protected override void BeforeEachTest()
        {
            base.BeforeEachTest();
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
            _enterprisePropertyAccount.SetSuitCauseNumber("", InformationSource.MVBA);
            _enterprisePropertyAccount.SetBankruptcyCaseNumber("", InformationSource.MVBA);
            _enterprisePropertyAccount.LegalInfo = null;
            _enterprisePropertyAccount.SetSitusAddress(new Address
                {
                    City = "",
                    State = "",
                    Street = "",
                    ZipCode = "",
                    ZipPlus = ""
                },
                InformationSource.TaxOffice);

            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var mediator = IoCUtility.GetInstance<IMediator>();
            CalculationDate calculationDate = new DateTime(2017, 9, 19);
            mediator.Send(new UpdateTaxRecordCurrentTotalDues.Request(_enterprisePropertyAccount, calculationDate, mediator.GetSubjurisdictionCache())).Wait();
            using (var session = ravenDbRepository.OpenSessionForUpdate)
            {
                session.Store(_enterprisePropertyAccount);
                session.SaveChanges("add account for " + nameof(AccountsSearchPageTests));
            }

            WaitUntil.EnterprisePropertyAccountIsEditable(_enterprisePropertyAccount.JurisdictionKey, _enterprisePropertyAccount.AccountNumber);

        }

        [Test][Retry(2)]
        public void Search_by_Account_Number_with_wildcard__should_find_the_account()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction("Brown CAD")
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.AccountNumber(x).SetTo("*2000098*") // as in: 000020000980
                )
                .Search()
                .UiState(
                    x => x.WaitUntil(y => AccountsSearchPageWrapper.Controls.AccountDetailsLink(y, _enterprisePropertyAccount.EnterprisePropertyAccountId).Exists().IsTrue)
                );
        }

        [Test][Retry(2)]
        public void Search_by_Account_Number_without_wildcard__should_find_the_account()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction("Brown CAD")
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.AccountNumber(x).SetTo("000020000980")
                )
                .Search()
                .UiState(
                    x => x.WaitUntil(y => AccountsSearchPageWrapper.Controls.AccountDetailsLink(y, _enterprisePropertyAccount.EnterprisePropertyAccountId).Exists().IsTrue)
                );
        }

        [Test][Retry(2)]
        public void Search_by_Geo_Number_with_wildcard__should_find_the_account()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction("Brown CAD")
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.GeoNumber(x).SetTo("*734071*") // as in: K88673407100RI
                )
                .Search()
                .UiState(
                    x => x.WaitUntil(y => AccountsSearchPageWrapper.Controls.AccountDetailsLink(y, _enterprisePropertyAccount.EnterprisePropertyAccountId).Exists().IsTrue)
                );
        }

        [Test][Retry(2)]
        public void Search_by_Geo_Number_without_wildcard__should_find_the_account()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction("Brown CAD")
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.GeoNumber(x).SetTo("K88673407100RI")
                )
                .Search()
                .UiState(
                    x => x.WaitUntil(y => AccountsSearchPageWrapper.Controls.AccountDetailsLink(y, _enterprisePropertyAccount.EnterprisePropertyAccountId).Exists().IsTrue)
                );
        }

        [Test][Retry(2)]
        public void Search_by_Name_with_wildcard__should_find_the_account()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction("Brown CAD")
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.Name(x).SetTo("*ACI*") // as in: P*ACI*FIC
                )
                .Search()
                .UiState(
                    x => x.WaitUntil(y => AccountsSearchPageWrapper.Controls.AccountDetailsLink(y, _enterprisePropertyAccount.EnterprisePropertyAccountId).Exists().IsTrue)
                );
        }

        [Test][Retry(2)]
        public void Search_by_Name_without_wildcard__should_find_the_account()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction("Brown CAD")
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.Name(x).SetTo("pacific")
                )
                .Search()
                .UiState(
                    x => x.WaitUntil(y => AccountsSearchPageWrapper.Controls.AccountDetailsLink(y, _enterprisePropertyAccount.EnterprisePropertyAccountId).Exists().IsTrue)
                );
        }

        [Test][Retry(2)]
        public void Search_by_partial_Account_Number_without_wildcard__should_find_the_account()
        {
            Start
                .OnHomePage()
                .Menu()
                .Accounts()
                .AccountSearch()
                .SelectJurisdiction("Brown CAD")
                .UiState(
                    x => AccountsSearchPageWrapper.Controls.AccountNumber(x).SetTo("20000980")
                )
                .Search()
                .UiState(
                    x => x.WaitUntil(y => AccountsSearchPageWrapper.Controls.AccountDetailsLink(y, _enterprisePropertyAccount.EnterprisePropertyAccountId).Exists().IsTrue)
                );
        }
    }
}