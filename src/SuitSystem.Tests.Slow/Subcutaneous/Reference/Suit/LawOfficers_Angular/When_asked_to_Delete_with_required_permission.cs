using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.LawOfficers_Angular
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.LawOfficersController>(c => c.Save(null));
        }

        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            var model = new LawOfficerAngularModel();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousLawOfficersControllerWrapper.Save(model);
            model.Id = saveResult.Id;

            var result = SubcutaneousLawOfficersControllerWrapper.Delete(model.Id);
            result.IsSuccess().ShouldBeTrue(() => result.Text);
        }

        // [Test][Retry(2)]
        // public void Given_an_invalid_Id__should_return_a_400_error()
        // {
        //     Assert.Throws<BadRequestException>(() => SubcutaneousLawOfficersControllerWrapper.Delete("a4"));
        // }
    }
}