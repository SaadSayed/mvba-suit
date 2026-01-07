using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffTypes_React
{
    [TestFixture]
    public class When_asked_to_Create_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_a_default_item__should_return_an_error_alert()
        {
            var model = new CoPlaintiffTypeReactModel();

            SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            var model = new CoPlaintiffTypeReactModel();
            Common.SetRequiredFields(model);

            // ReSharper disable once AssignNullToNotNullAttribute
            model.Name = null;

            SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_Name_longer_than_maximum__should_return_an_error_alert()
        {
            var model = new CoPlaintiffTypeReactModel();
            Common.SetRequiredFields(model);

            model.Name = new string('x', CoPlaintiffTypeMap.NameMaxLength + 1);

            SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model, expectSuccess: false);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_return_a_success_alert()
        {
            var model = new CoPlaintiffTypeReactModel();
            Common.SetRequiredFields(model);

            SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model); // implicit
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CoPlaintiffTypeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model);
            createResult.Id.ShouldNotBeNullOrEmpty();
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new CoPlaintiffTypeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model);
            createResult.Name.ShouldBeEqualTo(model.Name);
        }
    }
}