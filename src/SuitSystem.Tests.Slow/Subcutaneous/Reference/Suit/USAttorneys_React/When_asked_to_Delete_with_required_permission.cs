using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.USAttorneys_React
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.USAttorneysReactController>(c => c.Create(null));
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.USAttorneysReactController>(c => c.Delete(null));
        }

        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            var model = new USAttorneyReactModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousUSAttorneysReactControllerWrapper.Create(model);

            var result = SubcutaneousUSAttorneysReactControllerWrapper.Delete(new[]{ saveResult.Id});
            result.IsSuccess().ShouldBeTrue(() => result.Text);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousUSAttorneysReactControllerWrapper.Delete(new[]{"a4"}, expectSuccess:false, expectedStatusCode: 422);
        }
    }
}