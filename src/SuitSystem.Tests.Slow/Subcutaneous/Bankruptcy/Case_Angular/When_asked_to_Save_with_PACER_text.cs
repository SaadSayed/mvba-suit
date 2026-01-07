using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Tests.Core.PacerData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_Save_with_PACER_text : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            TestObjects.GetOrCreateBankruptcyCourt(State.Texas, "Northern", null, "Amarillo"); // PacerDataFileNames.BonnieWhite
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_DateFiled__should_get_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            model.DateFiled = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Date Filed is required.", false, expectedStatusCode: 422);

            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_CaseNumber__should_get_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            model.CaseNumber = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Case Number is required.", false, expectedStatusCode: 422);

            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_ChapterType__should_get_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            model.ChapterType = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Chapter is required.", false, expectedStatusCode: 422);

            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_CourtState__should_get_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            model.CourtState = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Unable to find a matching court.", false, expectedStatusCode: 422);

            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            const string caseNumber = "1234456";
            model.CaseNumber = caseNumber;

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            saveResult.CaseNumber.ShouldBeEqualTo("12-34456");
        }
        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_CaseNumber_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            saveResult.CaseNumber.ShouldBeEqualTo("10-20524");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber_that_is_too_long__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            model.CaseNumber = "1".PadRight(BankruptcyCaseMap.CaseNumberMaxLength + 1, '2');

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Case Number cannot be longer than " + BankruptcyCaseMap.CaseNumberMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;
            var state = bankruptcyCourt.State;
            Common.SetCourtState(model, state);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            Common.CourtShouldBe(saveResult, bankruptcyCourt);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState_with_invalid_key__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var state = TestObjects.AnyBankruptcyCourt.State;
            Common.SetCourtState(model, state, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "*foo' is not valid for Court State, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var district = TestObjects.AnyBankruptcyCourt.District;
            Common.SetCourtDistrict(model, district);

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_District_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict_with_invalid_key__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var district = TestObjects.AnyBankruptcyCourt.District;
            Common.SetCourtDistrict(model, district, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var division = TestObjects.AnyBankruptcyCourt.Division;
            Common.SetCourtDivision(model, division);

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision__should_create_the_Case_using_Division_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision_with_invalid_key__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var division = TestObjects.AnyBankruptcyCourt.Division;
            Common.SetCourtDivision(model, division, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            Common.SetChapter(model, chapterType);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            Common.ChapterTypeShouldBe(saveResult, chapterType);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_ChapterType_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            Common.ChapterTypeShouldBe(saveResult, ChapterType.Chapter7);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType_with_invalid_key__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            Common.SetChapter(model, chapterType, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "*foo' is not valid for Chapter, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var filedDate = DateTime.Today;
            Common.SetDateFiled(model, filedDate);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            Common.DateFiledShouldBe(saveResult, filedDate);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_DateFiled_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            Common.DateFiledShouldBe(saveResult, new DateTime(2010, 8, 2));
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_before_system_min_year__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var filedDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            Common.SetDateFiled(model, filedDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Date filed cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_after_system_max_year__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var filedDate = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            Common.SetDateFiled(model, filedDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Date filed cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Judge__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            model.Judge = "Bob Jones";

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            saveResult.Judge.ShouldBeEqualTo(model.Judge);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_Judge_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model); // implicit

            saveResult.Judge.ShouldBeEqualTo("Robert L. Jones");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Judge_that_is_too_long__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            model.Judge = "B".PadRight(BankruptcyCaseMap.JudgeMaxLength + 1, 'o');

            SubcutaneousBankruptcyCaseControllerWrapper.Save(model, "Judge cannot be longer than "+ BankruptcyCaseMap.JudgeMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_Status_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model);

            Common.StatusShouldBe(saveResult, BankruptcyStatusType.Pending);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_StatusDate_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model);

            Common.StatusDateShouldBe(saveResult, new DateTime(2010, 8, 2));
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_AssetType_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseControllerWrapper.PopulateBankruptcyCase(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseControllerWrapper.Save(model);

            Common.AssetTypeShouldBe(saveResult, AssetType.NoAsset);
        }
    }
}