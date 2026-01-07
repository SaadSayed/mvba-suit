using System;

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
    public class When_asked_for_Details_after_Save : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }
        
        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber__should_populate_the_CaseNumber()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            const string caseNumber = "1234456";
            model.CaseNumber = caseNumber;

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(id);

            detailsResponse.CaseNumber.ShouldBeEqualTo("12-34456");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType__should_populate_the_ChapterType()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            Common.SetChapter(model, chapterType);

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(id);

            Common.ChapterTypeShouldBe(detailsResponse, chapterType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState__should_populate_the_Court()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;
            var state = bankruptcyCourt.State;
            Common.SetCourtState(model, state);

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(id);

            Common.CourtShouldBe(detailsResponse, bankruptcyCourt);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled__should_populate_the_DateFiled()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var filedDate = DateTime.Today;
            Common.SetDateFiled(model, filedDate);

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(id);

            detailsResponse.DateFiled.ShouldBeEqualTo(filedDate);
        }


        [Test][Retry(2)]
        public void Given_required_fields_and_Judge__should_populate_the_Judge()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            model.Judge = "Bob Jones";

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(id);

            detailsResponse.Judge.ShouldBeEqualTo(model.Judge);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_populate_the_Status()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(id);

            Common.StatusShouldBe(detailsResponse, BankruptcyStatusType.GetDefault());
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_populate_the_AssetType()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(id);

            Common.AssetTypeShouldBe(detailsResponse, AssetType.GetDefault());
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_populate_the_Id()
        {
            var model = new BankruptcyCaseEditAngularModel();
            Common.PopulateRequiredFields(model);

            var id = SubcutaneousBankruptcyCaseControllerWrapper.Save(model).Id;
            var detailsResponse = SubcutaneousBankruptcyCaseControllerWrapper.Details(id);

            detailsResponse.Id.ShouldBeEqualTo(id);
        }

        [Test][Retry(2)]
        public void Given_invalid_Id__should_return_error_alert()
        {
            SubcutaneousBankruptcyCaseControllerWrapper.Details("1000000", "Unable to find Bankruptcy Case with id '1000000'.", false, 404);
        }
    }
}