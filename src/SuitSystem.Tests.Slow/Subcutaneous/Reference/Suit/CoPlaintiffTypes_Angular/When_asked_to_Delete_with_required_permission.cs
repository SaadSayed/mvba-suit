using FluentAssert;

using NUnit.Framework;

using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.CoPlaintiffTypes_Angular
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.CoPlaintiffTypesController>(c => c.New());
            var model = SubcutaneousCoPlaintiffTypesControllerWrapper.New();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousCoPlaintiffTypesControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            var result = SubcutaneousCoPlaintiffTypesControllerWrapper.Delete(model.Id);
            result.IsSuccess().ShouldBeTrue(() => result.Text);
        }
    }
}