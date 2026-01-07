
using System.Collections.Generic;
using System.Linq;

using SuitSystem.Core;
using SuitSystem.Core.Extensions;
using SuitSystem.Core.Web.Actions.Reference;
using SuitSystem.Core.Web.Extensions;
using SuitSystem.Core.Web.Models.JSON;
using SuitSystem.Web.Controllers;

namespace SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers
{
    public static class SubcutaneousUsersReactControllerWrapper
    {

        public static UserReactModel Get(string id, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseModel<UserReactModel>>(c => c.Get(id));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<UserReactModel> ListActive()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseListModel<UserReactModel>>(c => c.ListActive());
            result.VerifySuccess();
            return result.Items;
        }

        public static Alert ClearEFileTexasUserCodeCache()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, Alert>(c => c.ClearEFileTexasUserCodeCache());
            result.VerifySuccess();
            return result;
        }

        public static UserReactModel Update(UserReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<UpdateUserReact.Request>();
            request.CourtesyTitleKey = model.CourtesyTitle.Key;
            request.DataloadNotificationJurisdictionKeys = model.DataloadNotificationJurisdictions.Select(x => x.Key).ToList();
            request.GenderKey = model.Gender.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.OfficeKey = model.Office?.Key;
            request.SignatureName = model.SignatureName.EmptyToNull();
            request.SummaryReportJurisdictionKeys = model.SummaryReportJurisdictions.Select(x => x.Key).ToList();
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseModel<UserReactModel>>(c => c.Update(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static UserReactModel Clone(UserReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CloneUserReact.Request>();
            request.CourtesyTitleKey = model.CourtesyTitle.Key;
            request.DataloadNotificationJurisdictionKeys = model.DataloadNotificationJurisdictions.Select(x => x.Key).ToList();
            request.GenderKey = model.Gender.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.OfficeKey = model.Office?.Key;
            request.SignatureName = model.SignatureName.EmptyToNull();
            request.SummaryReportJurisdictionKeys = model.SummaryReportJurisdictions.Select(x => x.Key).ToList();

            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseModel<UserReactModel>>(c => c.Clone(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static IList<UserReactModel> List()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseListModel<UserReactModel>>(c => c.List());
            result.VerifySuccess();
            return result.Items;
        }

        public static UserReactModel Create(UserReactModel model, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = model.MapToRequest<CreateUserReact.Request>();
            request.CourtesyTitleKey = model.CourtesyTitle.Key;
            request.DataloadNotificationJurisdictionKeys = model.DataloadNotificationJurisdictions.Select(x => x.Key).ToList();
            request.GenderKey = model.Gender.Key;
            // ReSharper disable once ConstantConditionalAccessQualifier
            request.OfficeKey = model.Office?.Key;
            request.SignatureName = model.SignatureName.EmptyToNull();
            request.SummaryReportJurisdictionKeys = model.SummaryReportJurisdictions.Select(x => x.Key).ToList();
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseModel<UserReactModel>>(c => c.Create(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static SuitSystem.Core.Service.Mediator.PermissionReactModel ChangeUserImpersonatedPermission(string permissionName, string expectedMessage = null, bool expectSuccess = true, int expectedStatusCode = 200)
        {
            var request = new ChangeUserImpersonatedPermissionReact.Request
            {
                PermissionName = permissionName
            };
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseModel<SuitSystem.Core.Service.Mediator.PermissionReactModel>>(c => c.ChangeUserImpersonatedPermission(request));
            result.VerifySuccess(expectedMessage, expectSuccess, expectedStatusCode);
            return result.Item;
        }

        public static SuitSystem.Core.Service.Mediator.PermissionReactModel ResetUserImpersonatedPermissions()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseModel<SuitSystem.Core.Service.Mediator.PermissionReactModel>>(c => c.ResetUserImpersonatedPermissions());
            result.VerifySuccess();
            return result.Item;
        }

        public static SuitSystem.Core.Service.Mediator.PermissionReactModel RemoveAllUserImpersonatablePermissions()
        {
            var result = SubcutaneousControllerTools.CallJsonAction<UsersReactController, ReactResponseModel<SuitSystem.Core.Service.Mediator.PermissionReactModel>>(c => c.RemoveAllUserImpersonatablePermissions());
            result.VerifySuccess();
            return result.Item;
        }

    }
}
