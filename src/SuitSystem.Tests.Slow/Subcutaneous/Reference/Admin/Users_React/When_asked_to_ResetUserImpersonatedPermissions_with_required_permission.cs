using FluentAssert;

using NUnit.Framework;

using SuitSystem.Core.Common.InversionOfControl;
using SuitSystem.Core.Common.Persistence.Domain;
using SuitSystem.Core.Persistence.RavenDb;
using SuitSystem.Core.Service.CaseIndexWindowsService.Domain;
using SuitSystem.Core.Service.Mediator;
using SuitSystem.Web.Tests.Subcutaneous;
using SuitSystem.Web.Tests.Subcutaneous.Wrappers.Controllers;

namespace SuitSystem.Tests.Slow.Subcutaneous.Reference.Admin.Users_React
{
    [TestFixture]
    public class When_asked_to_ResetUserImpersonatedPermissions_with_required_permission : SubcutaneousIntegrationTestBase
    {
        protected override void Before_Each_Test()
        {
            base.Before_Each_Test();
            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var permission = ravenDbRepository.Get<RavenUserImpersonationPermission>(CurrentUser.LoginName);
            if (!(permission is null))
            {
                IoCUtility.GetInstance<IRavenDbSaveService>().Delete(permission);
            }
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.ResetUserImpersonatedPermissions());
        }
        
        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBankruptcies()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToChangeBankruptcies.ShouldBeEqualTo(currentPermission);

        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBankruptcies()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeBankruptcies);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanChangeBankruptcies.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBankruptcyLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcyLookupData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToChangeBankruptcyLookupData.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBankruptcyLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeBankruptcyLookupData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanChangeBankruptcyLookupData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBTotalsBuckets()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBTotalsBuckets);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToChangeBTotalsBuckets.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBTotalsBuckets()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanChangeBTotalsBuckets.ShouldBeFalse(); 
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeFilingStatus()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeFilingStatus);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToChangeFilingStatus.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeFilingStatus()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeFilingStatus);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanChangeFilingStatus.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeLookupData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToChangeLookupData.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeLookupData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanChangeLookupData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeOthersComments()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeOthersComments);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToChangeOthersComments.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeOthersComments()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeOthersComments);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanChangeOthersComments.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToDeactivateCase()
        {
            const string permissionName = nameof(PermissionReactModel.ToDeactivateCase);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToDeactivateCase.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanDeactivateCase()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanDeactivateCase);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanDeactivateCase.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToDeleteUploadedFiles()
        {
            const string permissionName = nameof(PermissionReactModel.ToDeleteUploadedFiles);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToDeleteUploadedFiles.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanDeleteUploadedFiles()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanDeleteUploadedFiles);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanDeleteUploadedFiles.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToEditAccountTaxes()
        {
            const string permissionName = nameof(PermissionReactModel.ToEditAccountTaxes);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToEditAccountTaxes.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanEditAccountTaxes()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanEditAccountTaxes);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanEditAccountTaxes.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToImportHolds()
        {
            const string permissionName = nameof(PermissionReactModel.ToImportHolds);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToImportHolds.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanImportHolds()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanImportHolds);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanImportHolds.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToManageDataloads()
        {
            const string permissionName = nameof(PermissionReactModel.ToManageDataloads);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToManageDataloads.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanManageDataloads()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanManageDataloads);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanManageDataloads.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToRequestMassMail()
        {
            const string permissionName = nameof(PermissionReactModel.ToRequestMassMail);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToRequestMassMail.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanRequestMassMail()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanRequestMassMail);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanRequestMassMail.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSaveTeaData()
        {
            const string permissionName = nameof(PermissionReactModel.ToSaveTeaData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToSaveTeaData.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSaveTeaData()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanSaveTeaData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanSaveTeaData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSeeOthersEFilingsInTheMasterList()
        {
            const string permissionName = nameof(PermissionReactModel.ToSeeOthersEFilingsInTheMasterList);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToSeeOthersEFilingsInTheMasterList.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSeeOthersEFilingsInTheMasterList()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanSeeOthersEFilingsInTheMasterList);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanSeeOthersEFilingsInTheMasterList.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSendLastAction()
        {
            const string permissionName = nameof(PermissionReactModel.ToSendLastAction);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToSendLastAction.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSendLastAction()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanSendLastAction);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanSendLastAction.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToEFile()
        {
            var getUserResult = SubcutaneousUsersReactControllerWrapper.Get(CurrentUser.Id.ToString());
            // ReSharper disable once AssignNullToNotNullAttribute
            getUserResult.EFileTexasEmail = null;

            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Update(null));
            SubcutaneousUsersReactControllerWrapper.Update(getUserResult);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Update(null));

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToEFile.ShouldBeFalse();

            getUserResult.EFileTexasEmail = "a@mvbalaw.com";
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Update(null));
            SubcutaneousUsersReactControllerWrapper.Update(getUserResult);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Update(null));

            resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToEFile.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanEFile()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanEFile);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanEFile.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToUploadStampedDocuments()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.ToUploadStampedDocuments.ShouldBeFalse(); 
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanUploadStampedDocuments()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanUploadStampedDocuments.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImpersonatePermissions()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.CanImpersonatePermissions.ShouldBeTrue(); // depends on isAdmin
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanImpersonatePermissions()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.CanImpersonatePermissions.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAdmin()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.IsAdmin.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_IsAdmin()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.IsAdmin.ShouldBeFalse();

            WithAdminPermission(true);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Update(null));

            resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.IsAdmin.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_LoginName()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.LoginName.ShouldBeEqualTo(CurrentUser.LoginName);
        }


        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_Id()
        {
            var resetResult = SubcutaneousUsersReactControllerWrapper.ResetUserImpersonatedPermissions();
            resetResult.Actual.Id.ShouldBeEqualTo(CurrentUser.LoginName.ToFullyQualifiedRavenDbId<RavenUserImpersonationPermission>());
        }
    }
}