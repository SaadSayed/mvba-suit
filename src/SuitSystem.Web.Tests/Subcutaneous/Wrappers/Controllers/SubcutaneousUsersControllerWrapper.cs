using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
	public static class SubcutaneousUsersControllerWrapper
	{
		public static UserAngularModel New()
		{
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, UserAngularModel>(c => c.New());
            result.VerifySuccess();
            return result;
		}

        public static UserAngularModel Save(UserAngularModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			var request = model.MapToRequest<CreateUserAngular.Request>();

            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, AngularResponseModel<UserAngularModel>>(c => c.Save(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
		}

        public static UserAngularModel Edit(string id)
		{
			ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));

            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, UserAngularModel>(c => c.Edit(id));
            result.VerifySuccess();
            return result;
        }

        public static UserAngularModel Update(UserAngularModel model, string expectedMessage = null, bool expectSuccess = true)
		{
			ThreadExtensions.RemoveKey(nameof(MediatorExtensions.TryGetUserAndResolveAlias));

			var request = model.MapToRequest<UpdateUserAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, AngularResponseModel<UserAngularModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess);
            return result.Item;
		}

        public static Alert ClearEFileTexasUserCodeCache()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, Alert>(c => c.ClearEFileTexasUserCodeCache());
            result.VerifySuccess();
            return result;
        }

        public static Alert Clone(UserAngularModel model)
        {
            var request = model.MapToRequest<CloneUserAngular.Request>();
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, Alert>(c => c.Clone(request));
            result.VerifySuccess();
            return result;
        }

        public static PermissionModel ChangeUserImpersonatedPermission(ChangeUserImpersonatedPermissionAngular.Request request)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, PermissionModel>(c => c.ChangeUserImpersonatedPermission(request));
            result.VerifySuccess();
            return result;
        }

        public static PermissionModel ResetUserImpersonatedPermissions()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, PermissionModel>(c => c.ResetUserImpersonatedPermissions());
            result.VerifySuccess();
            return result;
        }

        public static PermissionModel RemoveAllUserImpersonatablePermissions()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, PermissionModel>(c => c.RemoveAllUserImpersonatablePermissions());
            result.VerifySuccess();
            return result;
        }

        public static ListModel<UserListItemAngularModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, ListModel<UserListItemAngularModel>>(c => c.List());
            result.VerifySuccess();
            return result;
        }

        public static ListModel<UserListItemAngularModel> ListAll()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersController, ListModel<UserListItemAngularModel>>(c => c.ListAll());
            result.VerifySuccess();
            return result;
        }

    }
}
