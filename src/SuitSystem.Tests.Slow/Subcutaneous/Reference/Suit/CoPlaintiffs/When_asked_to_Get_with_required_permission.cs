using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffs
{
    [TestFixture]
    public class When_asked_to_Get_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private CommonCoPlaintiffModel _saveResult;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Create(null));
            var model = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(model);

            _saveResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(model);
            _saveResult.Name.ShouldNotBeNull();
            _saveResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var saved = SubcutaneousCoPlaintiffsControllerWrapper.Get(_saveResult.Id);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(_saveResult.Name);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousCoPlaintiffsControllerWrapper.Get("a4", expectSuccess:false, expectedStatusCode: 404);
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(createResult.Address.FormatUsingCommaSeparator());
            getResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_ContactPersonName__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.ContactPersonName = "Bob";

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.ContactPersonName.ShouldBeEqualTo(createResult.ContactPersonName);
        }

        [Test][Retry(2)]
        public void Given_ContactPersonTitle__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.ContactPersonTitle = "Dr.";

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.ContactPersonTitle.ShouldBeEqualTo(createResult.ContactPersonTitle);
        }

        [Test][Retry(2)]
        public void Given_SelectedCoPlaintiffTypeId__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.CoPlaintiffType.ShouldNotBeNull();
            getResult.CoPlaintiffType.Identifier.ShouldNotBeNullOrEmpty();
            getResult.CoPlaintiffType.Identifier.ShouldBeEqualTo(input.CoPlaintiffType.Identifier);
            getResult.CoPlaintiffType.DisplayText.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_SelectedCounties__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.CountyIds.ShouldNotBeNull();
            getResult.CountyIds.ShouldContainAll(createResult.CountyIds);
        }

        [Test][Retry(2)]
        public void Given_IncludeInJudgment__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.IncludeInJudgment = true;

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.IncludeInJudgment.ShouldBeEqualTo(createResult.IncludeInJudgment);
        }

        [Test][Retry(2)]
        public void Given_IncludeInLetters__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.IncludeInLetters = true;

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.IncludeInLetters.ShouldBeEqualTo(createResult.IncludeInLetters);
        }

        [Test][Retry(2)]
        public void Given_IncludeInPetition__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.IncludeInPetition = true;

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.IncludeInPetition.ShouldBeEqualTo(createResult.IncludeInPetition);
        }

        [Test][Retry(2)]
        public void Given_JudgmentLanguage__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.JudgmentLanguage = "pay now";

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.JudgmentLanguage.ShouldBeEqualTo(createResult.JudgmentLanguage);
        }

        [Test][Retry(2)]
        public void Given_PetitionLanguage__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.PetitionLanguage = "pay now";

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.PetitionLanguage.ShouldBeEqualTo(createResult.PetitionLanguage);
        }

        [Test][Retry(2)]
        public void Given_SelectedScheduleDisplayType__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.ScheduleDisplay.Key.ShouldBeEqualTo(createResult.ScheduleDisplay.Key);
            getResult.ScheduleDisplay.Description.ShouldBeEqualTo(createResult.ScheduleDisplay.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AmountTypes()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.AmountTypes.ShouldNotBeNull();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            var getResult = SubcutaneousCoPlaintiffsControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(createResult.Name);
        }
    }
}