using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffTypes_Angular
{
    [TestFixture]
    public class When_asked_to_Edit_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesController>(c => c.New());
        }

        [Test][Retry(2)]
        public void Given_item_with_required_fields__should_populate_the_model()
        {
            var model = SubcutaneousCoPlaintiffTypesControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCoPlaintiffTypesControllerWrapper.Save(model);

            var saved = SubcutaneousCoPlaintiffTypesControllerWrapper.Edit(saveResult.Id);
            saved.Name.ShouldNotBeNull();
            saved.Name.ShouldBeEqualTo(model.Name);
        }
    }
}