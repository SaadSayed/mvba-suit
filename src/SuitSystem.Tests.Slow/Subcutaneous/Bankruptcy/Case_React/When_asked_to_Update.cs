using System;
using System.Linq;

using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core;
using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Xpertdoc.Extensions;
using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Models;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_React
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
    {
        protected override void After_Each_Test()
        {
            base.After_Each_Test();
            Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.DeleteAll(Web.Tests.Subcutaneous.Wrappers.Subcutaneous.Repository.GetAll<BankruptcyCase>());
        }

        private static BankruptcyCaseReactModel CreateBankruptcy()
        {
            var model = new BankruptcyCaseReactModel();
            Common.PopulateRequiredFields(model);

            var id = SubcutaneousBankruptcyCaseReactControllerWrapper.Create(model).Id;
            var getResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Get(id);
            return getResult;
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_DateFiled__should_get_error_alert()
        {
            var getResult = CreateBankruptcy();

            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.DateFiled = null;

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Date Filed is required.", false);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_CaseNumber__should_get_error_alert()
        {
            var getResult = CreateBankruptcy();

            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.CaseNumber = null;

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Case Number is required.", false);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_ChapterType__should_get_error_alert()
        {
            var getResult = CreateBankruptcy();

            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.ChapterType = new KeyAndDescriptionReactModel(null, "");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Chapter is required.", false);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_CourtState__should_get_error_alert()
        {
            var getResult = CreateBankruptcy();

            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.CourtState = new KeyAndDescriptionReactModel(null, "");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Unable to find a matching court.", false);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            const string caseNumber = "1234456";
            getResult.CaseNumber = caseNumber;

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.CaseNumber.ShouldBeEqualTo("12-34456");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber_that_is_too_long__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            getResult.CaseNumber = "1".PadRight(BankruptcyCaseMap.CaseNumberMaxLength+1, '2');

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Case Number cannot be longer than "+ BankruptcyCaseMap.CaseNumberMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;
            var state = bankruptcyCourt.State;
            getResult.CourtState = new KeyAndDescriptionReactModel(state);

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.CourtState.Key.ShouldBeEqualTo(bankruptcyCourt.State.Key);
            updateResult.CourtState.Description.ShouldBeEqualTo(bankruptcyCourt.State.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState_with_invalid_key__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var state = TestObjects.AnyBankruptcyCourt.State;
            getResult.CourtState = new KeyAndDescriptionReactModel(state.Key + " foo", state.Key + " foo");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "*foo' is not valid for Court State, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var district = TestObjects.AnyBankruptcyCourt.District;
            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.CourtDistrict = district;

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);
            updateResult.CourtDistrict.ShouldBeEqualTo(getResult.CourtDistrict);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict_with_invalid_key__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var district = TestObjects.AnyBankruptcyCourt.District;
            getResult.CourtDistrict = district+" foo";

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var division = TestObjects.AnyBankruptcyCourt.Division;
            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.CourtDivision = division;

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);
            updateResult.CourtDivision.ShouldBeEqualTo(getResult.CourtDivision);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision_with_invalid_key__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var division = TestObjects.AnyBankruptcyCourt.Division;
            getResult.CourtDivision = division + " foo";

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var chapterType = Accounts.WorkOrders.Common.GetRandomFrom(SubcutaneousListsControllerWrapper.GetBankruptcyChapterTypes());
            getResult.ChapterType = new KeyAndDescriptionReactModel(chapterType);

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.ChapterType.Key.ShouldBeEqualTo(getResult.ChapterType.Key);
            updateResult.ChapterType.Description.ShouldBeEqualTo(getResult.ChapterType.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType_with_invalid_key__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            getResult.ChapterType = new KeyAndDescriptionReactModel(chapterType.Key +" foo", chapterType.Key + " foo");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "*foo' is not valid for Chapter, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var filedDate = DateTime.Today;
            getResult.DateFiled = filedDate.ToIso8601String();

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.DateFiled.ShouldBeEqualTo(getResult.DateFiled);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_before_system_min_year__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var filedDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            getResult.DateFiled = filedDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Date filed cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_after_system_max_year__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var filedDate = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            getResult.DateFiled = filedDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Date filed cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Judge__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            getResult.Judge = "Bob Jones";

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.Judge.ShouldBeEqualTo(getResult.Judge);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Judge_that_is_too_long__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            getResult.Judge = "B".PadRight(BankruptcyCaseMap.JudgeMaxLength + 1, 'o');

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Judge cannot be longer than "+ BankruptcyCaseMap.JudgeMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Status__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var bankruptcyStatusType = Accounts.WorkOrders.Common.GetRandomFrom(SubcutaneousListsControllerWrapper.GetBankruptcyStatusTypes());
            getResult.Status = new KeyAndDescriptionReactModel(bankruptcyStatusType);

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.Status.Key.ShouldBeEqualTo(getResult.Status.Key);
            updateResult.Status.Description.ShouldBeEqualTo(getResult.Status.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Status_with_invalid_key__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var bankruptcyStatusType = BankruptcyStatusType.Closed;
            getResult.Status = new KeyAndDescriptionReactModel(bankruptcyStatusType.Key + " foo", bankruptcyStatusType.Key + " foo");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "'closed foo' is not valid for Status, options are*", false);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Asset__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var assetType = AssetType.GetAll().First(x=>x != AssetType.GetDefault());
            getResult.AssetType = new KeyAndDescriptionReactModel(assetType);

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.AssetType.Key.ShouldBeEqualTo(getResult.AssetType.Key);
            updateResult.AssetType.Description.ShouldBeEqualTo(getResult.AssetType.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Asset_with_invalid_key__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var assetType = AssetType.GetAll().First(x=>x != AssetType.GetDefault());
            getResult.AssetType = new KeyAndDescriptionReactModel(assetType.Key + " yet", assetType.Key + " yet");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Asset_without_key__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.AssetType = new KeyAndDescriptionReactModel("","");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterConversionDate__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var chapterConversionDate = DateTime.Today;
            getResult.ChapterConversionDate = chapterConversionDate.ToIso8601String();

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);
            updateResult.ChapterConversionDate.ShouldBeEqualTo(getResult.ChapterConversionDate);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterConversionDate_has_year_before_system_min_year__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var chapterConversionDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            getResult.ChapterConversionDate = chapterConversionDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Chapter conversion date cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterConversionDate_has_year_after_system_max_year__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var chapterConversionDate = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            getResult.ChapterConversionDate = chapterConversionDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Chapter conversion date cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_StatusDate__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var statusDate = DateTime.Today;
            getResult.StatusDate = statusDate.ToIso8601String();

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.StatusDate.ShouldBeEqualTo(getResult.StatusDate);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_StatusDate_has_year_before_system_min_year__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var statusDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            getResult.StatusDate = statusDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Status date cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_StatusDate_has_year_after_system_max_year__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var statusDate = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            getResult.StatusDate = statusDate.ToIso8601String();

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Status date cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_SigningAttorney__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            var signingAttorney = TestObjects.AnyAttorney;
            getResult.SigningAttorney = new KeyAndDescriptionReactModel(signingAttorney);

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.SigningAttorney.Key.ShouldBeEqualTo(getResult.SigningAttorney.Key);
            updateResult.SigningAttorney.Description.ShouldBeEqualTo(getResult.SigningAttorney.Description);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_SigningAttorney_with_invalid_key__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            getResult.SigningAttorney = new KeyAndDescriptionReactModel("L99","");

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Unable to find Attorney with id '*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseAlert__should_update_the_Case()
        {
            var getResult = CreateBankruptcy();

            const string caseAlert = "Woo";
            getResult.CaseAlert = caseAlert;

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult); // implicit

            updateResult.CaseAlert.ShouldBeEqualTo(caseAlert);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseAlert_that_is_too_long__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            var caseAlert = "W".PadRight(BankruptcyCaseMap.CaseAlertMaxLength + 1, 'x');
            getResult.CaseAlert = caseAlert;

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Case Alert cannot be longer than "+ BankruptcyCaseMap.CaseAlertMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_non_int_Id__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            getResult.Id = "foo";

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Expected integer Bankruptcy Case Id but received 'foo'.", false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_negative_int_Id__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            getResult.Id = "-" + getResult.Id;

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Unable to find Bankruptcy Case with id*", false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_invalid_int_Id__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            getResult.Id += "0";

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Unable to find Bankruptcy Case with id '"+getResult.Id+"'.", false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_null_Id__should_return_error_alert()
        {
            var getResult = CreateBankruptcy();

            // ReSharper disable once AssignNullToNotNullAttribute
            getResult.Id = null;

            SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult, "Id is required.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_valid_Id__should_populate_Id()
        {
            var getResult = CreateBankruptcy();

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);
            updateResult.Id.ShouldBeEqualTo(getResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success_and_suits_have_never_been_checked__should_populate_SuitsLastChecked()
        {
            var getResult = CreateBankruptcy();
            
            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);

            updateResult.SuitsLastChecked.Message.ShouldBeEqualTo("Suits have never been checked");
            updateResult.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_suits_have_been_checked_in_the_last_30_days__should_populate_SuitsLastChecked()
        {
            var getResult = CreateBankruptcy();
            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(getResult.Id);
            bankruptcyCase.SuitsLastChecked = DateTime.Now.AddDays(-29);

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);

            updateResult.SuitsLastChecked.Message.ShouldBeEqualTo($"Suits last checked: {bankruptcyCase.SuitsLastChecked.DisplayAs_09_23_1976()}");
            updateResult.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.SuccessAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_suits_were_last_checked_more_than_30_days_ago__should_populate_SuitsLastChecked()
        {
            var getResult = CreateBankruptcy();
            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(getResult.Id);
            bankruptcyCase.SuitsLastChecked = DateTime.Now.AddDays(-30);

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);

            updateResult.SuitsLastChecked.Message.ShouldBeEqualTo($"Suits last checked: {bankruptcyCase.SuitsLastChecked.DisplayAs_09_23_1976()}");
            updateResult.SuitsLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_taxes_have_never_been_checked__should_populate_TaxesLastChecked()
        {
            var getResult = CreateBankruptcy();

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);

            updateResult.TaxesLastChecked.Message.ShouldBeEqualTo("Taxes have never been checked");
            updateResult.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_taxes_have_been_checked_in_the_last_90_days__should_populate_TaxesLastChecked()
        {
            var getResult = CreateBankruptcy();
            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(getResult.Id);
            bankruptcyCase.TaxesLastChecked = DateTime.Now.AddDays(-89);

            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);

            updateResult.TaxesLastChecked.Message.ShouldBeEqualTo($"Taxes last checked: {bankruptcyCase.TaxesLastChecked.DisplayAs_09_23_1976()}");
            updateResult.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.SuccessAlertType);
        }

        [Test][Retry(2)]
        public void Given_success_and_taxes_were_last_checked_more_than_90_days_ago__should_populate_TaxesLastChecked()
        {
            var getResult = CreateBankruptcy();
            var bankruptcyCase = IoCUtility.GetInstance<IMediator>().GetBankruptcyCase(getResult.Id);
            bankruptcyCase.TaxesLastChecked = DateTime.Now.AddDays(-90);
            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);

            updateResult.TaxesLastChecked.Message.ShouldBeEqualTo($"Taxes last checked: {bankruptcyCase.TaxesLastChecked.DisplayAs_09_23_1976()}");
            updateResult.TaxesLastChecked.MessageType.ShouldBeEqualTo(Alert.ErrorAlertType);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_TotalAmountClaimed()
        {
            var getResult = CreateBankruptcy();
            var updateResult = SubcutaneousBankruptcyCaseReactControllerWrapper.Update(getResult);

            updateResult.TotalAmountClaimed.TotalAmountClaimed.ShouldBeEqualTo("");
            updateResult.TotalAmountClaimed.HasEstimatedTaxes.ShouldBeFalse();
        }
    }
}