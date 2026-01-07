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
    public class When_asked_to_RemoveAllUserImpersonatablePermissions_with_required_permission : SubcutaneousIntegrationTestBase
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
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.RemoveAllUserImpersonatablePermissions());
        }
        
        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBankruptcies()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToChangeBankruptcies.ShouldBeFalse();

        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBankruptcies()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeBankruptcies);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanChangeBankruptcies.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBankruptcyLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcyLookupData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToChangeBankruptcyLookupData.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBankruptcyLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeBankruptcyLookupData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanChangeBankruptcyLookupData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBTotalsBuckets()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBTotalsBuckets);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToChangeBTotalsBuckets.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBTotalsBuckets()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanChangeBTotalsBuckets.ShouldBeFalse(); 
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeFilingStatus()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeFilingStatus);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToChangeFilingStatus.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeFilingStatus()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeFilingStatus);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanChangeFilingStatus.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeLookupData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToChangeLookupData.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeLookupData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanChangeLookupData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeOthersComments()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeOthersComments);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToChangeOthersComments.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeOthersComments()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanChangeOthersComments);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanChangeOthersComments.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToDeactivateCase()
        {
            const string permissionName = nameof(PermissionReactModel.ToDeactivateCase);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToDeactivateCase.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanDeactivateCase()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanDeactivateCase);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanDeactivateCase.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToDeleteUploadedFiles()
        {
            const string permissionName = nameof(PermissionReactModel.ToDeleteUploadedFiles);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToDeleteUploadedFiles.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanDeleteUploadedFiles()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanDeleteUploadedFiles);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanDeleteUploadedFiles.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToEditAccountTaxes()
        {
            const string permissionName = nameof(PermissionReactModel.ToEditAccountTaxes);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToEditAccountTaxes.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanEditAccountTaxes()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanEditAccountTaxes);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanEditAccountTaxes.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToImportHolds()
        {
            const string permissionName = nameof(PermissionReactModel.ToImportHolds);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToImportHolds.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanImportHolds()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanImportHolds);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanImportHolds.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToManageDataloads()
        {
            const string permissionName = nameof(PermissionReactModel.ToManageDataloads);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToManageDataloads.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanManageDataloads()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanManageDataloads);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanManageDataloads.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToRequestMassMail()
        {
            const string permissionName = nameof(PermissionReactModel.ToRequestMassMail);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToRequestMassMail.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanRequestMassMail()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanRequestMassMail);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanRequestMassMail.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSaveTeaData()
        {
            const string permissionName = nameof(PermissionReactModel.ToSaveTeaData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToSaveTeaData.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSaveTeaData()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanSaveTeaData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanSaveTeaData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSeeOthersEFilingsInTheMasterList()
        {
            const string permissionName = nameof(PermissionReactModel.ToSeeOthersEFilingsInTheMasterList);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToSeeOthersEFilingsInTheMasterList.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSeeOthersEFilingsInTheMasterList()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanSeeOthersEFilingsInTheMasterList);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanSeeOthersEFilingsInTheMasterList.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSendLastAction()
        {
            const string permissionName = nameof(PermissionReactModel.ToSendLastAction);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToSendLastAction.ShouldBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSendLastAction()
        {
            const string permissionName = nameof(PermissionReactModel.Actual.CanSendLastAction);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(permissionName);

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanSendLastAction.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToEFile()
        {
            var getUserResult = SubcutaneousUsersReactControllerWrapper.Get(CurrentUser.Id.ToString());
            getUserResult.EFileTexasEmail = "a@mvbalaw.com";
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Update(null));
            SubcutaneousUsersReactControllerWrapper.Update(getUserResult);
            SubcutaneousControllerTools.DenyCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Update(null));

            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToEFile.ShouldBeFalse(); // stored ravendb permission overriding the email requirement
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanEFile()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanEFile.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToUploadStampedDocuments()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.ToUploadStampedDocuments.ShouldBeFalse(); 
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanUploadStampedDocuments()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanUploadStampedDocuments.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImpersonatePermissions()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.CanImpersonatePermissions.ShouldBeTrue(); // depends on isAdmin
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanImpersonatePermissions()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.CanImpersonatePermissions.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAdmin()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.IsAdmin.ShouldBeFalse();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_IsAdmin()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.IsAdmin.ShouldBeFalse();

            WithAdminPermission(true);
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.Update(null));

            removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.IsAdmin.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_LoginName()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.LoginName.ShouldBeEqualTo(CurrentUser.LoginName);
        }


        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_Id()
        {
            var removeResult = SubcutaneousUsersReactControllerWrapper.RemoveAllUserImpersonatablePermissions();
            removeResult.Actual.Id.ShouldBeEqualTo(CurrentUser.LoginName.ToFullyQualifiedRavenDbId<RavenUserImpersonationPermission>());
        }
    }
}