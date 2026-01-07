using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_for_Details_after_Update : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        private static BankruptcyCaseEditAngularModel CreateBankruptcy()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var editResult = SubcutaneousBankruptcyCaseControllerWrapper.Edit(id);
            return editResult;
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber__should_populate_the_CaseNumber()
        {
            var editResult = CreateBankruptcy();

            const string caseNumber = "1234456";
            editResult.CaseNumber = caseNumber;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            detailsResponse.CaseNumber.ShouldBeEqualTo("12-34456");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState__should_populate_the_Court()
        {
            var editResult = CreateBankruptcy();

            var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;
            var state = bankruptcyCourt.State;
            Common.SetCourtState(editResult, state);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            Common.CourtShouldBe(detailsResponse, bankruptcyCourt);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType__should_populate_the_ChapterType()
        {
            var editResult = CreateBankruptcy();

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            Common.SetChapter(editResult, chapterType);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            Common.ChapterTypeShouldBe(detailsResponse, chapterType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled__should_populate_the_DateFiled()
        {
            var editResult = CreateBankruptcy();

            var filedDate = DateTime.Today;
            Common.SetDateFiled(editResult, filedDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            detailsResponse.DateFiled.ShouldBeEqualTo(filedDate);
        }
        
        [Test][Retry(2)]
        public void Given_required_fields_and_Judge__should_populate_the_Judge()
        {
            var editResult = CreateBankruptcy();

            editResult.Judge = "Bob Jones";

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            detailsResponse.Judge.ShouldBeEqualTo(editResult.Judge);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Status__should_populate_the_Status()
        {
            var editResult = CreateBankruptcy();

            var bankruptcyStatusType = BankruptcyStatusType.Closed;
            Common.SetStatus(editResult, bankruptcyStatusType);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            Common.StatusShouldBe(detailsResponse, bankruptcyStatusType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Asset__should_populate_the_Asset()
        {
            var editResult = CreateBankruptcy();

            var assetType = AssetType.GetAll().First(x=>x != AssetType.GetDefault());
            Common.SetAssetType(editResult, assetType);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            Common.AssetTypeShouldBe(detailsResponse, assetType);
        }
        
        [Test][Retry(2)]
        public void Given_required_fields_and_StatusDate__should_populate_the_StatusDate()
        {
            var editResult = CreateBankruptcy();

            var statusDate = DateTime.Today;
            Common.SetStatusDate(editResult, statusDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            detailsResponse.StatusDate.ShouldBeEqualTo(statusDate);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_SigningAttorney__should_populate_the_SigningAttorney()
        {
            var editResult = CreateBankruptcy();

            var signingAttorney = TestObjects.AnyAttorney;
            Common.SetSigningAttorney(editResult, signingAttorney);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            Common.SigningAttorneyShouldBe(detailsResponse, signingAttorney);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseAlert__should_populate_the_CaseAlert()
        {
            var editResult = CreateBankruptcy();

            const string caseAlert = "Woo";
            editResult.CaseAlert = caseAlert;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            detailsResponse.CaseAlert.ShouldBeEqualTo(caseAlert);
        }
        [Test][Retry(2)]
        public void Given_required_fields__should_populate_the_Id()
        {
            var editResult = CreateBankruptcy();

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(editResult.Id);

            detailsResponse.Id.ShouldBeEqualTo(editResult.Id);
        }
        
    }
}