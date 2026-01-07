using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffs
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private CommonCoPlaintiffModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Create(null));
            var model = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousCoPlaintiffsControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            var model = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(model);
            model.Id = "x";
            SubcutaneousCoPlaintiffsControllerWrapper.Update(model, expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            _saved.Name = "";
            SubcutaneousCoPlaintiffsControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            Common.SetRequiredFields(_saved);
            _saved.Name = Common.GetRandomName();
            var updated = SubcutaneousCoPlaintiffsControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(_saved.Name);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);
            _saved.Name = new string('x', CommonCoPlaintiffMap.NameMaxLength + 1);

            SubcutaneousCoPlaintiffsControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_only_contains_spaces__should_return_an_error_alert()
        {
            Common.SetRequiredFields(_saved);
            _saved.Name = " ";

            SubcutaneousCoPlaintiffsControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.Address.CareOf = "Mary";
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(createResult.Address.FormatUsingCommaSeparator());
            updateResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_ContactPersonName__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.ContactPersonName = "Bob";
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.ContactPersonName.ShouldBeEqualTo(createResult.ContactPersonName);
        }

        [Test][Retry(2)]
        public void Given_ContactPersonTitle__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.ContactPersonTitle = "Dr.";
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.ContactPersonTitle.ShouldBeEqualTo(createResult.ContactPersonTitle);
        }

        [Test][Retry(2)]
        public void Given_SelectedCoPlaintiffType__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.CoPlaintiffType.ShouldNotBeNull();
            updateResult.CoPlaintiffType.Identifier.ShouldNotBeNullOrEmpty();
            updateResult.CoPlaintiffType.Identifier.ShouldBeEqualTo(input.CoPlaintiffType.Identifier);
            updateResult.CoPlaintiffType.DisplayText.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_SelectedCounties__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.CountyIds.ShouldNotBeNull();
            updateResult.CountyIds.ShouldContainAll(createResult.CountyIds);
        }

        [Test][Retry(2)]
        public void Given_IncludeInJudgment__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.IncludeInJudgment = true;
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.IncludeInJudgment.ShouldBeEqualTo(createResult.IncludeInJudgment);
        }

        [Test][Retry(2)]
        public void Given_IncludeInLetters__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.IncludeInLetters = true;
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.IncludeInLetters.ShouldBeEqualTo(createResult.IncludeInLetters);
        }

        [Test][Retry(2)]
        public void Given_IncludeInPetition__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.IncludeInPetition = true;
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.IncludeInPetition.ShouldBeEqualTo(createResult.IncludeInPetition);
        }

        [Test][Retry(2)]
        public void Given_JudgmentLanguage__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.JudgmentLanguage = "pay now";
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.JudgmentLanguage.ShouldBeEqualTo(createResult.JudgmentLanguage);
        }

        [Test][Retry(2)]
        public void Given_PetitionLanguage__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.PetitionLanguage = "pay now";
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.PetitionLanguage.ShouldBeEqualTo(createResult.PetitionLanguage);
        }

        [Test][Retry(2)]
        public void Given_SelectedScheduleDisplayType__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.ScheduleDisplay.Key.ShouldBeEqualTo(createResult.ScheduleDisplay.Key);
            updateResult.ScheduleDisplay.Description.ShouldBeEqualTo(createResult.ScheduleDisplay.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AmountTypes()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.AmountTypes.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.Id.ShouldBeEqualTo(createResult.Id);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var updateResult = SubcutaneousCoPlaintiffsControllerWrapper.Update(createResult);
            updateResult.Name.ShouldBeEqualTo(createResult.Name);
        }
    }
}