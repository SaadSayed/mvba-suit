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
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffsController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var input = new CommonCoPlaintiffModel();
            SubcutaneousCoPlaintiffsControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            input.Name = "";

            SubcutaneousCoPlaintiffsControllerWrapper.Create(input, expectSuccess: false);
        }
        [Test][Retry(2)]
        public void Given_item_with_required_fields_and_Name_only_contains_spaces__should_return_an_error_alert()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            input.Name = " ";

            SubcutaneousCoPlaintiffsControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            input.Name = new string('x', CommonCoPlaintiffMap.NameMaxLength + 1);

            SubcutaneousCoPlaintiffsControllerWrapper.Create(input, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            SubcutaneousCoPlaintiffsControllerWrapper.Create(input); // implicit
        }

        [Test][Retry(2)]
        public void Given_Address__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.Address.FormatUsingCommaSeparator().ShouldBeEqualTo(input.Address.FormatUsingCommaSeparator());
            createResult.CanDownloadLabel.ShouldBeTrue();
        }

        [Test][Retry(2)]
        public void Given_ContactPersonName__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.ContactPersonName = "Bob";

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.ContactPersonName.ShouldBeEqualTo(input.ContactPersonName);
        }

        [Test][Retry(2)]
        public void Given_ContactPersonTitle__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.ContactPersonTitle = "Dr.";

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.ContactPersonTitle.ShouldBeEqualTo(input.ContactPersonTitle);
        }

        [Test][Retry(2)]
        public void Given_CoPlaintiffType__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.CoPlaintiffType.ShouldNotBeNull();
            createResult.CoPlaintiffType.Identifier.ShouldNotBeNullOrEmpty();
            createResult.CoPlaintiffType.Identifier.ShouldBeEqualTo(input.CoPlaintiffType.Identifier);
            createResult.CoPlaintiffType.DisplayText.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_SelectedCounties__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.CountyIds.ShouldNotBeNull();
            createResult.CountyIds.ShouldContainAll(input.CountyIds);
        }

        [Test][Retry(2)]
        public void Given_IncludeInJudgment__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.IncludeInJudgment = true;

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.IncludeInJudgment.ShouldBeEqualTo(input.IncludeInJudgment);
        }

        [Test][Retry(2)]
        public void Given_IncludeInLetters__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.IncludeInLetters = true;

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.IncludeInLetters.ShouldBeEqualTo(input.IncludeInLetters);
        }

        [Test][Retry(2)]
        public void Given_IncludeInPetition__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.IncludeInPetition = true;

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.IncludeInPetition.ShouldBeEqualTo(input.IncludeInPetition);
        }

        [Test][Retry(2)]
        public void Given_JudgmentLanguage__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.JudgmentLanguage = "pay now";

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.JudgmentLanguage.ShouldBeEqualTo(input.JudgmentLanguage);
        }

        [Test][Retry(2)]
        public void Given_PetitionLanguage__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);
            input.PetitionLanguage = "pay now";

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.PetitionLanguage.ShouldBeEqualTo(input.PetitionLanguage);
        }

        [Test][Retry(2)]
        public void Given_SelectedScheduleDisplayType__should_populate_the_field_on_the_response()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.ScheduleDisplay.Key.ShouldBeEqualTo(input.ScheduleDisplay.Key);
            createResult.ScheduleDisplay.Description.ShouldBeEqualTo(input.ScheduleDisplay.Description);
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_AmountTypes()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.AmountTypes.ShouldNotBeNull();
        }
        
        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var input = new CommonCoPlaintiffModel();
            Common.SetRequiredFields(input);

            var createResult = SubcutaneousCoPlaintiffsControllerWrapper.Create(input);
            createResult.Name.ShouldBeEqualTo(input.Name);
        }
    }
}