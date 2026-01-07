using System;
using System.Linq;

using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain;
using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Domain.NamedConstants;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Bankruptcy.Case_Angular
{
    [TestFixture]
    public class When_asked_to_Update : SubcutaneousIntegrationTestBase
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
        public void Given_required_fields_except_DateFiled__should_get_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.DateFiled = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Date Filed is required.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_CaseNumber__should_get_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.CaseNumber = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Case Number is required.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_ChapterType__should_get_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.ChapterType = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Chapter is required.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_except_CourtState__should_get_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.CourtState = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            const string caseNumber = "1234456";
            editResult.CaseNumber = caseNumber;

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            updateResult.CaseNumber.ShouldBeEqualTo("12-34456");
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseNumber_that_is_too_long__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.CaseNumber = "1".PadRight(BankruptcyCaseMap.CaseNumberMaxLength+1, '2');

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Case Number cannot be longer than "+ BankruptcyCaseMap.CaseNumberMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var bankruptcyCourt = TestObjects.AnyBankruptcyCourt;
            var state = bankruptcyCourt.State;
            Common.SetCourtState(editResult, state);

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            Common.CourtShouldBe(updateResult, bankruptcyCourt);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtState_with_invalid_key__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var state = TestObjects.AnyBankruptcyCourt.State;
            Common.SetCourtState(editResult, state, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "*foo' is not valid for Court State, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var district = TestObjects.AnyBankruptcyCourt.District;
            Common.SetCourtDistrict(editResult, district);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDistrict_with_invalid_key__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var district = TestObjects.AnyBankruptcyCourt.District;
            Common.SetCourtDistrict(editResult, district, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var division = TestObjects.AnyBankruptcyCourt.Division;
            Common.SetCourtDivision(editResult, division);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CourtDivision_with_invalid_key__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var division = TestObjects.AnyBankruptcyCourt.Division;
            Common.SetCourtDivision(editResult, division, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Unable to find a matching court.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            Common.SetChapter(editResult, chapterType);

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            Common.ChapterTypeShouldBe(updateResult, chapterType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterType_with_invalid_key__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var chapterType = Accounts.WorkOrders.Common.GetRandomEnum<ChapterType>();
            Common.SetChapter(editResult, chapterType, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "*foo' is not valid for Chapter, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var filedDate = DateTime.Today;
            Common.SetDateFiled(editResult, filedDate);

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            Common.DateFiledShouldBe(updateResult, filedDate);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_before_system_min_year__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var date = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            Common.SetDateFiled(editResult, date);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Date filed cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_DateFiled_has_year_after_system_max_year__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var date = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            Common.SetDateFiled(editResult, date);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Date filed cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Judge__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            editResult.Judge = "Bob Jones";

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            updateResult.Judge.ShouldBeEqualTo(editResult.Judge);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Judge_that_is_too_long__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.Judge = "B".PadRight(BankruptcyCaseMap.JudgeMaxLength + 1, 'o');

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Judge cannot be longer than "+ BankruptcyCaseMap.JudgeMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Status__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var bankruptcyStatusType = BankruptcyStatusType.Closed;
            Common.SetStatus(editResult, bankruptcyStatusType);

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            Common.StatusShouldBe(updateResult, bankruptcyStatusType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Status_with_invalid_key__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var bankruptcyStatusType = BankruptcyStatusType.Closed;
            Common.SetStatus(editResult, bankruptcyStatusType, " foo");

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "'closed foo' is not valid for Status, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Asset__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var assetType = AssetType.GetAll().First(x=>x != AssetType.GetDefault());
            Common.SetAssetType(editResult, assetType);

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            Common.AssetTypeShouldBe(updateResult, assetType);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_Asset_with_invalid_key__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var assetType = AssetType.GetAll().First(x=>x != AssetType.GetDefault());
            Common.SetAssetType(editResult, assetType, " yet");

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "'No asset yet' is not valid for Asset, options are*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterConversionDate__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var chapterConversionDate = DateTime.Today;
            Common.SetChapterConversionDate(editResult, chapterConversionDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterConversionDate_has_year_before_system_min_year__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var chapterConversionDate = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            Common.SetChapterConversionDate(editResult, chapterConversionDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Chapter conversion date cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_ChapterConversionDate_has_year_after_system_max_year__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var chapterConversionDate = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            Common.SetChapterConversionDate(editResult, chapterConversionDate);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Chapter conversion date cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_StatusDate__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var statusDate = DateTime.Today;
            Common.SetStatusDate(editResult, statusDate);

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            Common.StatusDateShouldBe(updateResult, statusDate);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_StatusDate_has_year_before_system_min_year__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var date = new DateTime(SuitSystem.Core.Constants.Years.MinDateYear - 1, 12, 31);
            Common.SetStatusDate(editResult, date);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Status date cannot be earlier than "+ SuitSystem.Core.Constants.Years.MinDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_StatusDate_has_year_after_system_max_year__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var date = new DateTime(SuitSystem.Core.Constants.Years.MaxDateYear + 1, 1, 1);
            Common.SetStatusDate(editResult, date);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Status date cannot be later than "+ SuitSystem.Core.Constants.Years.MaxDateYear, false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_SigningAttorney__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            var signingAttorney = TestObjects.AnyAttorney;
            Common.SetSigningAttorney(editResult, signingAttorney);

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            Common.SigningAttorneyShouldBe(updateResult, signingAttorney);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_SigningAttorney_with_invalid_int_id__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var signingAttorney = TestObjects.AnyAttorney;
            Common.SetSigningAttorney(editResult, signingAttorney, 99);

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Unable to find Attorney with id '*", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseAlert__should_update_the_Case()
        {
            var editResult = CreateBankruptcy();

            const string caseAlert = "Woo";
            editResult.CaseAlert = caseAlert;

            var updateResult = SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult); // implicit

            updateResult.CaseAlert.ShouldBeEqualTo(caseAlert);
        }

        [Test][Retry(2)]
        public void Given_required_fields_and_CaseAlert_that_is_too_long__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            var caseAlert = "W".PadRight(BankruptcyCaseMap.CaseAlertMaxLength + 1, 'x');
            editResult.CaseAlert = caseAlert;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Case Alert cannot be longer than "+ BankruptcyCaseMap.CaseAlertMaxLength + " characters.", false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_non_int_Id__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.Id = "foo";

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Expected integer Bankruptcy Case Id but received 'foo'.", false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_negative_int_Id__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.Id = "-" + editResult.Id;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Unable to find Bankruptcy Case with id*", false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_invalid_int_Id__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.Id += "0";

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Unable to find Bankruptcy Case with id '"+editResult.Id+"'.", false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_null_Id__should_return_error_alert()
        {
            var editResult = CreateBankruptcy();

            editResult.Id = null;

            SubcutaneousBankruptcyCaseControllerWrapper.Update(editResult, "Id is required.", false, expectedStatusCode: 422);
        }
    }
}