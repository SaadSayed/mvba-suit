using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Domain.Mappings;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffTypes_React
{
    [TestFixture]
    public class When_asked_to_Update_with_required_permission : SubcutaneousIntegrationTestBase
    {
        private CoPlaintiffTypeReactModel _saved;

        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesReactController>(c => c.Create(null));
            var model = new CoPlaintiffTypeReactModel();
            Common.SetRequiredFields(model);

            _saved = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model);
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields_except_Name__should_return_an_error_alert()
        {
            // ReSharper disable once AssignNullToNotNullAttribute
            _saved.Name = null;

            SubcutaneousCoPlaintiffTypesReactControllerWrapper.Update(_saved, expectSuccess:false);
        }


        [Test][Retry(2)]
        public void Given_Name_is_changed__should_return_a_success_alert()
        {
            _saved.Name = Common.GetRandomName();

            var updated = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Update(_saved);
            updated.Name.ShouldBeEqualTo(_saved.Name);
        }

        [Test][Retry(2)]
        public void Given_Name_is_changed_and_is_longer_than_maximum__should_return_an_error_alert()
        {
            _saved.Name = new string('x', CoPlaintiffTypeMap.NameMaxLength + 1);

            SubcutaneousCoPlaintiffTypesReactControllerWrapper.Update(_saved, expectSuccess:false);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var updateResult = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Update(_saved);
            updateResult.Id.ShouldBeEqualTo(_saved.Id);
        }
    }
}