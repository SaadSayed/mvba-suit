using System;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.Constants;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Tests.Core.PacerData;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_Create_with_PACER_text : SubcutaneousIntegrationTestBase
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
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.DateFiled = null;

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Date Filed is required.", false, expectedStatusCode: 422);

            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_CaseNumber__should_get_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.CaseNumber = null;

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Case Number is required.", false, expectedStatusCode: 422);

            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_ChapterType__should_get_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.ChapterType = new KeyAndDescriptionReactModel(null, "");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Chapter is required.", false, expectedStatusCode: 422);

            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_CourtState__should_get_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.CourtState = new KeyAndDescriptionReactModel(null, "");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Unable to find a matching court.", false, expectedStatusCode: 422);

            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            const string caseNumber = "1234456";
            model.CaseNumber = caseNumber;

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit

            saveResult.CaseNumber.ShouldBeEqualTo("12-34456");
        }
        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_CaseNumber_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit

            saveResult.CaseNumber.ShouldBeEqualTo("10-20524");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber_that_is_too_long__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            model.CaseNumber = "1".PadRight(BankruptcyCaseMap.CaseNumberMaxLength + 1, '2');

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Case Number cannot be longer than " + BankruptcyCaseMap.CaseNumberMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;
            var state = bankruptcyCourt.State;
            model.CourtState = new KeyAndDescriptionReactModel(state);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit

            saveResult.CourtState.Key.ShouldBeEqualTo(model.CourtState.Key);
            saveResult.CourtState.Key.ShouldBeEqualTo(model.CourtState.Key);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState_with_invalid_key__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var state = TestObjects.AnyBankruptcyCourt.State;
            model.CourtState = new KeyAndDescriptionReactModel(state.Key + " foo", state.Key + " foo");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "*foo' is not valid for Court State, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var district = TestObjects.AnyBankruptcyCourt.District;
            // ReSharper disable once AssignNullToNotNullAttribute
            model.CourtDistrict = district;

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_District_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var createResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            createResult.CourtDistrict.ShouldBeEqualTo(model.CourtDistrict);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict_with_invalid_key__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var district = TestObjects.AnyBankruptcyCourt.District;
            model.CourtDistrict = district+ " foo";

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var division = TestObjects.AnyBankruptcyCourt.Division;
            // ReSharper disable once AssignNullToNotNullAttribute
            model.CourtDivision = division;

            var createResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            createResult.CourtDivision.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision__should_create_the_Case_using_Division_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision_with_invalid_key__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var division = TestObjects.AnyBankruptcyCourt.Division;
            model.CourtDivision = division + " foo";

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            model.ChapterType = new KeyAndDescriptionReactModel(chapterType);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.ChapterType.Key.ShouldBeEqualTo(model.ChapterType.Key);
            saveResult.ChapterType.Description.ShouldBeEqualTo(model.ChapterType.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_ChapterType_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.ChapterType.Key.ShouldBeEqualTo(ChapterType.Chapter7.Key);
            saveResult.ChapterType.Description.ShouldBeEqualTo(ChapterType.Chapter7.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType_with_invalid_key__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            model.ChapterType = new KeyAndDescriptionReactModel(chapterType.Key + " foo", chapterType.Key + " foo");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "*foo' is not valid for Chapter, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var filedDate = DateTime.Today;
            model.DateFiled = filedDate.ToIso8601String();

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.DateFiled.ShouldBeEqualTo(model.DateFiled);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_DateFiled_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit

            saveResult.DateFiled.ShouldBeEqualTo(new DateTime(2010, 8, 2).ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_before_system_min_year__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var filedDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            model.DateFiled = filedDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Date filed cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_after_system_max_year__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var filedDate = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            model.DateFiled = filedDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Date filed cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Judge__should_create_the_Case()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            model.Judge = "Bob Jones";

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.Judge.ShouldBeEqualTo(model.Judge);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_Judge_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit

            saveResult.Judge.ShouldBeEqualTo("Robert L. Jones");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Judge_that_is_too_long__should_return_error_alert()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            model.Judge = "B".PadRight(BankruptcyCaseMap.JudgeMaxLength + 1, 'o');

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Judge cannot be longer than "+ BankruptcyCaseMap.JudgeMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_Status_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            saveResult.Status.Key.ShouldBeEqualTo(BankruptcyStatusType.Pending.Key);
            saveResult.Status.Description.ShouldBeEqualTo(BankruptcyStatusType.Pending.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_StatusDate_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            saveResult.StatusDate.ShouldBeEqualTo(new DateTime(2010, 8, 2).ToIso8601String());
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_create_the_Case_using_AssetType_from_the_PACER_text()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            saveResult.AssetType.Key.ShouldBeEqualTo(AssetType.Asset.Key);
            saveResult.AssetType.Description.ShouldBeEqualTo(AssetType.Asset.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SuitsLastChecked()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.SuitsLastChecked.Message.ShouldBeEqualTo("Suits have never been checked");
            saveResult.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxesLastChecked()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.TaxesLastChecked.Message.ShouldBeEqualTo("Taxes have never been checked");
            saveResult.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalAmountClaimed()
        {
            var pacerText = Common.ReadPacerDataFile(PacerDataFileNames.BonnieWhite);
            var model = SubcutaneousBankruptcyCaseReactControllerWrapper.PopulateBankruptcyCaseModel(pacerText);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.TotalAmountClaimed.TotalAmountClaimed.ShouldBeEqualTo("");
            saveResult.TotalAmountClaimed.HasEstimatedTaxes.ShouldBeFalse();
        }
    }
}