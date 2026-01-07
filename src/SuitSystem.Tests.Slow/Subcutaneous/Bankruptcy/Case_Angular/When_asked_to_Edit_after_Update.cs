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
    public class When_asked_to_Edit_after_Update : SubcutaneousIntegrationTestBase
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
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            editResponse.CaseNumber.ShouldBeEqualTo("12-34456");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState__should_populate_the_CourtState()
        {
            var editResult = CreateBankruptcy();

            var state = TestObjects.AnyBankruptcyCourt.State;
            Common.SetCourtState(editResult, state);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            Common.CourtStateShouldBe(editResponse, state);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict__should_populate_the_CourtDistrict()
        {
            var editResult = CreateBankruptcy();

            var district = TestObjects.AnyBankruptcyCourt.District;
            Common.SetCourtDistrict(editResult, district);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            Common.CourtDistrictShouldBe(editResponse, district);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision__should_populate_the_CourtDivision()
        {
            var editResult = CreateBankruptcy();

            var division = TestObjects.AnyBankruptcyCourt.Division;
            Common.SetCourtDivision(editResult, division);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            Common.CourtDivisionShouldBe(editResponse, division);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType__should_populate_the_ChapterType()
        {
            var editResult = CreateBankruptcy();

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            Common.SetChapter(editResult, chapterType);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            Common.ChapterTypeShouldBe(editResponse, chapterType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled__should_populate_the_DateFiled()
        {
            var editResult = CreateBankruptcy();

            var filedDate = DateTime.Today;
            Common.SetDateFiled(editResult, filedDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            editResponse.DateFiled.ShouldBeEqualTo(filedDate);
        }
        
        [Test][Retry(2)]
        public void Given_required_fields_and_Judge__should_populate_the_Judge()
        {
            var editResult = CreateBankruptcy();

            editResult.Judge = "Bob Jones";

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            editResponse.Judge.ShouldBeEqualTo(editResult.Judge);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Status__should_populate_the_Status()
        {
            var editResult = CreateBankruptcy();

            var bankruptcyStatusType = BankruptcyStatusType.Closed;
            Common.SetStatus(editResult, bankruptcyStatusType);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            Common.StatusShouldBe(editResponse, bankruptcyStatusType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Asset__should_populate_the_Asset()
        {
            var editResult = CreateBankruptcy();

            var assetType = AssetType.GetAll().First(x=>x != AssetType.GetDefault());
            Common.SetAssetType(editResult, assetType);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            Common.AssetTypeShouldBe(editResponse, assetType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterConversionDate__should_populate_the_ChapterConversionDate()
        {
            var editResult = CreateBankruptcy();

            var chapterConversionDate = DateTime.Today;
            Common.SetChapterConversionDate(editResult, chapterConversionDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            editResponse.ChapterConversionDate.ShouldBeEqualTo(chapterConversionDate);
        }
        
        [Test][Retry(2)]
        public void Given_required_fields_and_StatusDate__should_populate_the_StatusDate()
        {
            var editResult = CreateBankruptcy();

            var statusDate = DateTime.Today;
            Common.SetStatusDate(editResult, statusDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            editResponse.StatusDate.ShouldBeEqualTo(statusDate);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_SigningAttorney__should_populate_the_SigningAttorney()
        {
            var editResult = CreateBankruptcy();

            var signingAttorney = TestObjects.AnyAttorney;
            Common.SetSigningAttorney(editResult, signingAttorney);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            Common.SigningAttorneyShouldBe(editResponse, signingAttorney);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseAlert__should_populate_the_CaseAlert()
        {
            var editResult = CreateBankruptcy();

            const string caseAlert = "Woo";
            editResult.CaseAlert = caseAlert;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            editResponse.CaseAlert.ShouldBeEqualTo(caseAlert);
        }
        [Test][Retry(2)]
        public void Given_required_fields__should_populate_the_Id()
        {
            var editResult = CreateBankruptcy();

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult);
            var editResponse = SubcutaneousBankruptcyCaseControllerWrapper.Edit(editResult.Id);

            editResponse.Id.ShouldBeEqualTo(editResult.Id);
        }
        
    }
}