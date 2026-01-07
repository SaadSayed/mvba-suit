using FluentAssert;

using MediatR;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_Angular
{
    [TestFixture]
    public class When_asked_to_ChangeUserImpersonatedPermission_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersController>(c => c.ChangeUserImpersonatedPermission(null));
        }

        [Test][Retry(2)]
        public void Given_a_permission_name_starting_with__To__is_sent__should_update_the_correct_permission()
        {
            var permissions = IoCUtility.GetInstance<IMediator>().CurrentUserPermissions();

            var model = new ChangeUserImpersonatedPermissionAngular.Request
            {
                PermissionName = nameof(PermissionModel.ToChangeBankruptcies)
            };
            var result = SubcutaneousUsersControllerWrapper.ChangeUserImpersonatedPermission(model);
            result.ToChangeBankruptcies.ShouldNotBeEqualTo(permissions.ToChangeBankruptcies);
        }

        [Test][Retry(2)]
        public void Given_a_permission_name_starting_with__Can__is_sent__should_update_the_correct_permission()
        {
            var permissions = IoCUtility.GetInstance<IMediator>().CurrentUserPermissions();

            var model = new ChangeUserImpersonatedPermissionAngular.Request
            {
                PermissionName = nameof(RavenUserImpersonationPermission.CanChangeBankruptcies)
            };
            var result = SubcutaneousUsersControllerWrapper.ChangeUserImpersonatedPermission(model);
            result.ToChangeBankruptcies.ShouldNotBeEqualTo(permissions.ToChangeBankruptcies);
        }
    }
}