using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Newspapers
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.NewspapersController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            var model = new NewspaperModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousNewspapersControllerWrapper.Create(model);
            model.Id = saveResult.Id;

            var result = SubcutaneousNewspapersControllerWrapper.Delete(new[]{model.Id});
            result.IsSuccess().ShouldBeTrue(() => result.Text);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousNewspapersControllerWrapper.Delete(new[]{"a4"}, expectSuccess:false, expectedStatusCode: 422);
        }
    }
}