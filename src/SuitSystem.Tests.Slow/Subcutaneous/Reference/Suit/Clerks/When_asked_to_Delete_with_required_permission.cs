using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Suit.Clerks
{
    [TestFixture]
    public class When_asked_to_Delete_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Create(null));
        }

        [Test][Retry(2)]
        public void Given_existing__should_return_a_success_alert()
        {
            var model = new CreateClerk.Request();
            Common.SetRequiredFields(model);

            var saveResult = SubcutaneousClerksControllerWrapper.Create(model);

            var result = SubcutaneousClerksControllerWrapper.Delete(new[]{ saveResult.Id });
            result.IsSuccess().ShouldBeTrue(() => result.Text);
        }

        [Test][Retry(2)]
        public void Given_an_invalid_Id__should_return_an_error_alert()
        {
            SubcutaneousClerksControllerWrapper.Delete(new[]{"a4"}, expectSuccess:false, expectedStatusCode: 422);
        }

        [Test][Retry(2)]
        public void Given_an_id_for_an_existing_Clerk_and_permission__should_delete_the_clerk()
        {
            var clerk = TestObjects.AnyClerk;
            clerk.Inactive = false;
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.ClerksController>(c => c.Delete(null));
            var result = SubcutaneousClerksControllerWrapper.Delete(new[] { clerk.Id.ToString() });
            result.IsSuccess().ShouldBeTrue();
            IoCUtility.GetInstance<IMediator>().TryGetClerk(clerk.Id).ShouldBeNull();
        }
    }
}