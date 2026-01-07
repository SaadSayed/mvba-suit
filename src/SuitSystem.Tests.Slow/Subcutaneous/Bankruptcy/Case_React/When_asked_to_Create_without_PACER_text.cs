using System;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Actions.Bankruptcy.Mediator;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_Create_without_PACER_text : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_except_DateFiled__should_get_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            // ReSharper disable once AssignNullToNotNullAttribute
            model.DateFiled = null;
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Date Filed is required.", false, expectedStatusCode: 422);
    
            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_except_CaseNumber__should_get_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            model.CaseNumber = "";
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Case Number is required.", false, expectedStatusCode: 422);
    
            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_except_ChapterType__should_get_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.ChapterType = new KeyAndDescriptionReactModel(null, "");
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Chapter is required.", false, expectedStatusCode: 422);
    
            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_except_CourtState__should_get_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            // ReSharper disable once AssignNullToNotNullAttribute
            model.CourtState = new KeyAndDescriptionReactModel(null, "");
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Unable to find a matching court.", false, expectedStatusCode: 422);
    
            // should not store the object either
            Repository.GetAll<BankruptcyCase>().Count.ShouldBeEqualTo(0);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber__should_create_the_Case()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            const string caseNumber = "1234456";
            model.CaseNumber = caseNumber;
    
            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit
    
            saveResult.CaseNumber.ShouldBeEqualTo("12-34456");
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber_that_is_too_long__should_return_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            model.CaseNumber = "1".PadRight(BankruptcyCaseMap.CaseNumberMaxLength + 1, '2');
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Case Number cannot be longer than " + BankruptcyCaseMap.CaseNumberMaxLength + " characters.", false, expectedStatusCode: 422);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState__should_create_the_Case()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;
            var state = bankruptcyCourt.State;
            model.CourtState = new KeyAndDescriptionReactModel(state);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit
    
            saveResult.CourtState.Key.ShouldNotBeNull(state.Key);
            saveResult.CourtState.Description.ShouldNotBeNull(state.Description);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState_with_invalid_key__should_return_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var state = TestObjects.AnyBankruptcyCourt.State;
            model.CourtState = new KeyAndDescriptionReactModel(state.Key + " foo", state.Key + " foo");
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "*foo' is not valid for Court State, options are*", false, expectedStatusCode: 422);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict__should_create_the_Case()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var district = TestObjects.AnyBankruptcyCourt.District;
            // ReSharper disable once AssignNullToNotNullAttribute
            model.CourtDistrict = district;
    
            var createResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            createResult.CourtDistrict.ShouldBeEqualTo(model.CourtDistrict);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict_with_invalid_key__should_return_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var district = TestObjects.AnyBankruptcyCourt.District;
            model.CourtDistrict = district + " foo";
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision__should_create_the_Case()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var division = TestObjects.AnyBankruptcyCourt.Division;
            // ReSharper disable once AssignNullToNotNullAttribute
            model.CourtDivision = division;
    
            var createResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            createResult.CourtDivision.ShouldBeEqualTo(model.CourtDivision);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision_with_invalid_key__should_return_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var division = TestObjects.AnyBankruptcyCourt.Division;
            model.CourtDivision = division + " foo";
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType__should_create_the_Case()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            model.ChapterType = new KeyAndDescriptionReactModel(chapterType);
    
            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit
    
            saveResult.ChapterType.Key.ShouldBeEqualTo(chapterType.Key);
            saveResult.ChapterType.Description.ShouldBeEqualTo(chapterType.Description);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType_with_invalid_key__should_return_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            model.ChapterType = new KeyAndDescriptionReactModel(chapterType.Key + " foo", chapterType.Key + " foo");
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "*foo' is not valid for Chapter, options are*", false, expectedStatusCode: 422);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled__should_create_the_Case()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var filedDate = DateTime.Today;
            model.DateFiled = filedDate.ToIso8601String();
    
            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit
    
            saveResult.DateFiled.ShouldBeEqualTo(filedDate.ToIso8601String());
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_before_system_min_year__should_return_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var filedDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            model.DateFiled = filedDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Date filed cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false, expectedStatusCode: 422);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_after_system_max_year__should_return_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var filedDate = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            model.DateFiled = filedDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Date filed cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false, expectedStatusCode: 422);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_Judge__should_create_the_Case()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            model.Judge = "Bob Jones";
    
            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model); // implicit
    
            saveResult.Judge.ShouldBeEqualTo(model.Judge);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields_and_Judge_that_is_too_long__should_return_error_alert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            model.Judge = "B".PadRight(BankruptcyCaseMap.JudgeMaxLength + 1, 'o');
    
            SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model, "Judge cannot be longer than "+ BankruptcyCaseMap.JudgeMaxLength + " characters.", false, expectedStatusCode: 422);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields__should_set_StatusKey_to_the_default_value()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
    
            saveResult.Status.Key.ShouldBeEqualTo(BankruptcyStatusType.GetDefault().Key);
            saveResult.Status.Description.ShouldBeEqualTo(BankruptcyStatusType.GetDefault().Description);
        }
    
        [Test][Retry(2)]
        public void Given_required_fields__should_set_SigningAttorney_to_the_default_value()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);
    
            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);
            var bankruptcySigningAttorney = IoCUtility.GetInstance<IMediator>().Send(new TryGetBankruptcySigningAttorney.Request()).Result;
            var expected = new KeyAndDescriptionReactModel(bankruptcySigningAttorney);
            saveResult.SigningAttorney.Key.ShouldBeEqualTo(expected.Key);
            saveResult.SigningAttorney.Description.ShouldBeEqualTo(expected.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_set_ChapterConversionDate()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.ChapterConversionDate.ShouldBeEqualTo("");
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_set_Id()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_set_StatusDate()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.StatusDate.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_set_CaseAlert()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.CaseAlert.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_required_fields__should_set_AssetTypeKey()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.AssetType.Key.ShouldBeEqualTo(AssetType.GetDefault().Key);
            saveResult.AssetType.Description.ShouldBeEqualTo(AssetType.GetDefault().Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_SuitsLastChecked()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.SuitsLastChecked.Message.ShouldBeEqualTo("Suits have never been checked");
            saveResult.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TaxesLastChecked()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.TaxesLastChecked.Message.ShouldBeEqualTo("Taxes have never been checked");
            saveResult.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalAmountClaimed()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var saveResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model);

            saveResult.TotalAmountClaimed.TotalAmountClaimed.ShouldBeEqualTo("");
            saveResult.TotalAmountClaimed.HasEstimatedTaxes.ShouldBeFalse();
        }
    }
}