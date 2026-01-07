using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_Get_ : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        private BankruptcyCase CreateCase()
        {
            var bankruptcyCase = new BankruptcyCase
            {
                DateFiled = new DateTime(2012, 2, 1),
                CaseNumber = new Random().Next(1000000, 9999999).ToString()
            };

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            bankruptcyCase.ChapterType = chapterType;

            bankruptcyCase.Court = TestObjects.AnyBankruptcyCourt;
            bankruptcyCase.CreatedBy = TestObjects.AnyUser;
            bankruptcyCase.SigningAttorney = TestObjects.AnyBankruptcySigningAttorney;
            bankruptcyCase.Status = BankruptcyStatusType.Pending;
            bankruptcyCase.AssetType = AssetType.Asset;

            var notification = Web.Tests.Subcutaneous.Wrappers.Subcutaneous.SaveService.Save(bankruptcyCase);
            notification.IsSuccess().ShouldBeTrue(notification.Text);
            return bankruptcyCase;
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_CaseNumber()
        {
            var bankruptcyCase = CreateCase();

            bankruptcyCase.CaseNumber = "12-34456";

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());
            getResult.CaseNumber.ShouldBeEqualTo("12-34456");
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_CourtStateKey()
        {
            var bankruptcyCase = CreateCase();

            var state = State.Texas;
            bankruptcyCase.Court.State = state;

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.CourtState.Key.ShouldBeEqualTo(state.Key);
            getResult.CourtState.Description.ShouldBeEqualTo(state.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_CourtDistrictKey()
        {
            var bankruptcyCase = CreateCase();

            var district = TestObjects.AnyBankruptcyCourt.District;
            bankruptcyCase.Court.District = district;

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.CourtDistrict.ShouldBeEqualTo(district);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_CourtDivisionKey()
        {
            var bankruptcyCase = CreateCase();

            var division = TestObjects.AnyBankruptcyCourt.Division;
            bankruptcyCase.Court.Division = division;

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.CourtDivision.ShouldBeEqualTo(division);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_ChapterTypeKey()
        {
            var bankruptcyCase = CreateCase();

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            bankruptcyCase.ChapterType = chapterType;

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.ChapterType.Key.ShouldBeEqualTo(chapterType.Key);
            getResult.ChapterType.Description.ShouldBeEqualTo(chapterType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_the_DateFiled()
        {
            var bankruptcyCase = CreateCase();

            var filedDate = DateTime.Today;
            bankruptcyCase.DateFiled = filedDate;

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.DateFiled.ShouldBeEqualTo(filedDate.ToIso8601String());
        }


        [Test][Retry(2)]
        public void Given_success__should_populate_Judge()
        {
            var bankruptcyCase = CreateCase();

            bankruptcyCase.Judge = "Bob Jones";

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.Judge.ShouldBeEqualTo(bankruptcyCase.Judge);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Status()
        {
            var bankruptcyCase = CreateCase();

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.Status.Key.ShouldBeEqualTo(bankruptcyCase.Status.Key);
            getResult.Status.Description.ShouldBeEqualTo(bankruptcyCase.Status.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_StatusDate()
        {
            var bankruptcyCase = CreateCase();
            bankruptcyCase.StatusDate = DateTime.Now;

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.StatusDate.ShouldBeEqualTo(bankruptcyCase.StatusDate.ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_ChapterConversionDate()
        {
            var bankruptcyCase = CreateCase();
            bankruptcyCase.ChapterConversionDate = DateTime.Now;

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.ChapterConversionDate.ShouldBeEqualTo(bankruptcyCase.ChapterConversionDate.ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AssetType()
        {
            var bankruptcyCase = CreateCase();

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.AssetType.Key.ShouldBeEqualTo(bankruptcyCase.AssetType.Key);
            getResult.AssetType.Description.ShouldBeEqualTo(bankruptcyCase.AssetType.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var bankruptcyCase = CreateCase();

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.Id.ShouldBeEqualTo(bankruptcyCase.Id.ToString());
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SigningAttorney()
        {
            var bankruptcyCase = CreateCase();

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());
            var expected = new KeyAndDescriptionReactModel(bankruptcyCase.SigningAttorney);
            getResult.SigningAttorney.Key.ShouldBeEqualTo(expected.Key);
            getResult.SigningAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_CaseAlert()
        {
            var bankruptcyCase = CreateCase();
            bankruptcyCase.CaseAlert = "foo";

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.CaseAlert.ShouldBeEqualTo(bankruptcyCase.CaseAlert);
        }

        [Test][Retry(2)]
        public void Given_invalid_Id__should_return_error_alert()
        {
            SubcutaneousBankruptcyCaseReactControllerWrapper.Get("1000000", "Unable to find Bankruptcy Case with id '1000000'.", false, 404);
        }

        [Test][Retry(2)]
        public void Given_success_and_suits_have_never_been_checked__should_populate_SuitsLastChecked()
        {
            var bankruptcyCase = CreateCase();

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.SuitsLastChecked.Message.ShouldBeEqualTo("Suits have never been checked");
            getResult.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_suits_have_been_checked_in_the_last_30_days__should_populate_SuitsLastChecked()
        {
            var bankruptcyCase = CreateCase();
            bankruptcyCase.SuitsLastChecked = DateTime.Now.AddDays(-29);

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.SuitsLastChecked.Message.ShouldBeEqualTo($"Suits last checked: {bankruptcyCase.SuitsLastChecked.DisplayAs_09_23_1976()}");
            getResult.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.SuccessAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_suits_were_last_checked_more_than_30_days_ago__should_populate_SuitsLastChecked()
        {
            var bankruptcyCase = CreateCase();
            bankruptcyCase.SuitsLastChecked = DateTime.Now.AddDays(-30);

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.SuitsLastChecked.Message.ShouldBeEqualTo($"Suits last checked: {bankruptcyCase.SuitsLastChecked.DisplayAs_09_23_1976()}");
            getResult.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_taxes_have_never_been_checked__should_populate_TaxesLastChecked()
        {
            var bankruptcyCase = CreateCase();

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.TaxesLastChecked.Message.ShouldBeEqualTo("Taxes have never been checked");
            getResult.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_taxes_have_been_checked_in_the_last_90_days__should_populate_TaxesLastChecked()
        {
            var bankruptcyCase = CreateCase();
            bankruptcyCase.TaxesLastChecked = DateTime.Now.AddDays(-89);

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.TaxesLastChecked.Message.ShouldBeEqualTo($"Taxes last checked: {bankruptcyCase.TaxesLastChecked.DisplayAs_09_23_1976()}");
            getResult.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.SuccessAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_taxes_were_last_checked_more_than_90_days_ago__should_populate_TaxesLastChecked()
        {
            var bankruptcyCase = CreateCase();
            bankruptcyCase.TaxesLastChecked = DateTime.Now.AddDays(-90);

            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.TaxesLastChecked.Message.ShouldBeEqualTo($"Taxes last checked: {bankruptcyCase.TaxesLastChecked.DisplayAs_09_23_1976()}");
            getResult.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalAmountClaimed()
        {
            var bankruptcyCase = CreateCase();
            var claimant1 = new Claimant
            {
                Id = 3,
                Jurisdiction = TestObjects.AnyJurisdiction,
                Inactive = false,
                IsFullClaimant = true
            };
            var bankruptcyClaim = new BankruptcyClaim
            {
                BankruptcyPropertyAccount = new BankruptcyPropertyAccount
                {
                    AccountNumber = Guid.NewGuid().ToString()
                },
                BankruptcyCaseEvent = new BankruptcyCaseEvent
                {
                    CreateDate = DateTime.Now,
                    Document = DocumentType.ProofOfClaim,
                },
                TotalDue = 121.5m,
                Claimant = claimant1
            };
            claimant1.AddBankruptcyClaim(bankruptcyClaim);

            var claimant2 = new Claimant
            {
                Id = 6,
                Jurisdiction = TestObjects.AnyJurisdiction,
                Inactive = false,
                IsFullClaimant = true
            };
            bankruptcyClaim = new BankruptcyClaim
            {
                BankruptcyPropertyAccount = new BankruptcyPropertyAccount
                {
                    AccountNumber = Guid.NewGuid().ToString()
                },
                BankruptcyCaseEvent = new BankruptcyCaseEvent
                {
                    CreateDate = DateTime.Now,
                    Document = DocumentType.AdminExpenseClaim,
                },
                TotalDue = 37.2m,
                Claimant = claimant2,
                EstimatedYears = "2021"
            };
            claimant2.AddBankruptcyClaim(bankruptcyClaim);

            bankruptcyCase.Claimants.Add(claimant1);
            bankruptcyCase.Claimants.Add(claimant2);
            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(bankruptcyCase.Id.ToString());

            getResult.TotalAmountClaimed.TotalAmountClaimed.ShouldBeEqualTo("158.7");
            getResult.TotalAmountClaimed.HasEstimatedTaxes.ShouldBeTrue();
        }
    }
}