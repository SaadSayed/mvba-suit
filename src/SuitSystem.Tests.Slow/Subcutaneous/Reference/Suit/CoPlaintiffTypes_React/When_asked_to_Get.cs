using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffTypes_React
{
    [TestFixture]
    public class When_asked_to_Get : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesReactController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_success__should_populate_Name()
        {
            var model = new CoPlaintiffTypeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model);

            var getResult = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Get(createResult.Id);
            getResult.Name.ShouldBeEqualTo(model.Name);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Id()
        {
            var model = new CoPlaintiffTypeReactModel();
            Common.SetRequiredFields(model);

            var createResult = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Create(model);

            var getResult = SubcutaneousCoPlaintiffTypesReactControllerWrapper.Get(createResult.Id);
            getResult.Id.ShouldBeEqualTo(createResult.Id);
        }
    }
}