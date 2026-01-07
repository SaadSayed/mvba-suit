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
    public class When_asked_to_ChangeUserImpersonatedPermission_with_required_permission : SubcutaneousIntegrationTestBase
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
            SubcutaneousControllerTools.GrantCurrentUserPermissionToCall<Web.Controllers.UsersReactController>(c => c.ChangeUserImpersonatedPermission(null));
        }
        
        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBankruptcies()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToChangeBankruptcies.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBankruptcies()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies);
            var currentUserActualPermissions = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions();
            var actualPermissionBefore = currentUserActualPermissions.Contains(nameof(PermissionReactModel.Actual.CanChangeBankruptcies));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanChangeBankruptcies.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBankruptcyLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcyLookupData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToChangeBankruptcyLookupData.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBankruptcyLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcyLookupData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanChangeBankruptcyLookupData));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanChangeBankruptcyLookupData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeBTotalsBuckets()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBTotalsBuckets);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToChangeBTotalsBuckets.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeBTotalsBuckets()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeFilingStatus); // doesn't matter

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.Actual.CanChangeBTotalsBuckets.ShouldBeFalse();

            WithAdminPermission(true);
            updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.Actual.CanChangeBTotalsBuckets.ShouldBeTrue(); // depends on isAdmin
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeFilingStatus()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeFilingStatus);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToChangeFilingStatus.ShouldNotBeEqualTo(currentPermission); 
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeFilingStatus()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeFilingStatus);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanChangeFilingStatus));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            
            updateResult.Actual.CanChangeFilingStatus.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeLookupData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToChangeLookupData.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeLookupData()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeLookupData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanChangeLookupData));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanChangeLookupData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToChangeOthersComments()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeOthersComments);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToChangeOthersComments.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanChangeOthersComments()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeOthersComments);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanChangeOthersComments));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanChangeOthersComments.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToDeactivateCase()
        {
            const string permissionName = nameof(PermissionReactModel.ToDeactivateCase);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToDeactivateCase.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanDeactivateCase()
        {
            const string permissionName = nameof(PermissionReactModel.ToDeactivateCase);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanDeactivateCase));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanDeactivateCase.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToDeleteUploadedFiles()
        {
            const string permissionName = nameof(PermissionReactModel.ToDeleteUploadedFiles);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToDeleteUploadedFiles.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanDeleteUploadedFiles()
        {
            const string permissionName = nameof(PermissionReactModel.ToDeleteUploadedFiles);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanDeleteUploadedFiles));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanDeleteUploadedFiles.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToEditAccountTaxes()
        {
            const string permissionName = nameof(PermissionReactModel.ToEditAccountTaxes);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToEditAccountTaxes.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanEditAccountTaxes()
        {
            const string permissionName = nameof(PermissionReactModel.ToEditAccountTaxes);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanEditAccountTaxes));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanEditAccountTaxes.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToImportHolds()
        {
            const string permissionName = nameof(PermissionReactModel.ToImportHolds);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToImportHolds.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanImportHolds()
        {
            const string permissionName = nameof(PermissionReactModel.ToImportHolds);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanImportHolds));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanImportHolds.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToManageDataloads()
        {
            const string permissionName = nameof(PermissionReactModel.ToManageDataloads);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToManageDataloads.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanManageDataloads()
        {
            const string permissionName = nameof(PermissionReactModel.ToManageDataloads);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanManageDataloads));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanManageDataloads.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToRequestMassMail()
        {
            const string permissionName = nameof(PermissionReactModel.ToRequestMassMail);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToRequestMassMail.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanRequestMassMail()
        {
            const string permissionName = nameof(PermissionReactModel.ToRequestMassMail);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanRequestMassMail));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanRequestMassMail.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSaveTeaData()
        {
            const string permissionName = nameof(PermissionReactModel.ToSaveTeaData);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToSaveTeaData.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSaveTeaData()
        {
            const string permissionName = nameof(PermissionReactModel.ToSaveTeaData);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanSaveTeaData));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanSaveTeaData.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSeeOthersEFilingsInTheMasterList()
        {
            const string permissionName = nameof(PermissionReactModel.ToSeeOthersEFilingsInTheMasterList);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToSeeOthersEFilingsInTheMasterList.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSeeOthersEFilingsInTheMasterList()
        {
            const string permissionName = nameof(PermissionReactModel.ToSeeOthersEFilingsInTheMasterList);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanSeeOthersEFilingsInTheMasterList));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanSeeOthersEFilingsInTheMasterList.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToSendLastAction()
        {
            const string permissionName = nameof(PermissionReactModel.ToSendLastAction);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToSendLastAction.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanSendLastAction()
        {
            const string permissionName = nameof(PermissionReactModel.ToSendLastAction);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanSendLastAction));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanSendLastAction.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToEFile()
        {
            const string permissionName = nameof(PermissionReactModel.ToEFile);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToEFile.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanEFile()
        {
            const string permissionName = nameof(PermissionReactModel.ToEFile);
            var actualPermissionBefore = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions().Contains(nameof(PermissionReactModel.Actual.CanEFile));

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.Actual.CanEFile.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_ToUploadStampedDocuments()
        {
            const string permissionName = nameof(PermissionReactModel.ToUploadStampedDocuments);
            var effectivePermissions = SubcutaneousListsControllerWrapper.GetCurrentUserEffectivePermissions();
            var currentPermission = effectivePermissions.Contains(permissionName);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.ToUploadStampedDocuments.ShouldNotBeEqualTo(currentPermission);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanUploadStampedDocuments()
        {
            const string permissionName = nameof(PermissionReactModel.ToUploadStampedDocuments);
            var currentUserActualPermissions = SubcutaneousListsControllerWrapper.GetCurrentUserActualPermissions();
            var actualPermissionBefore = currentUserActualPermissions.Contains(nameof(PermissionReactModel.Actual.CanUploadStampedDocuments));


            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.CanUploadStampedDocuments.ShouldBeEqualTo(actualPermissionBefore);
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_CanImpersonatePermissions()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies); // doesn't matter

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.CanImpersonatePermissions.ShouldBeTrue(); // depends on IsAdmin
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_CanImpersonatePermissions()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies); // doesn't matter

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.Actual.CanImpersonatePermissions.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_IsAdmin()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies); // doesn't matter

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.IsAdmin.ShouldBeFalse();

            var ravenDbRepository = IoCUtility.GetInstance<IRavenDbRepository>();
            var permission = ravenDbRepository.Get<RavenUserImpersonationPermission>(CurrentUser.LoginName);
            if (!(permission is null))
            {
                IoCUtility.GetInstance<IRavenDbSaveService>().Delete(permission);
            }
            WithAdminPermission(true);
            updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.IsAdmin.ShouldBeTrue();

        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_IsAdmin()
        {
            const string permissionName = nameof(PermissionReactModel.ToChangeBankruptcies); // doesn't matter

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.Actual.IsAdmin.ShouldBeFalse();

            WithAdminPermission(true);
            updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);
            updateResult.Actual.IsAdmin.ShouldBeTrue();
        }

        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_LoginName()
        {
            const string permissionName = nameof(PermissionReactModel.ToSendLastAction);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.LoginName.ShouldBeEqualTo(CurrentUser.LoginName);
        }


        [Test]
        [Retry(2)]
        public void Given_success__should_populate_Actual_Id()
        {
            const string permissionName = nameof(PermissionReactModel.ToSendLastAction);

            var updateResult = SubcutaneousUsersReactControllerWrapper.ChangeUserImpersonatedPermission(permissionName);

            updateResult.Actual.Id.ShouldBeEqualTo(CurrentUser.LoginName.ToFullyQualifiedRavenDbId<RavenUserImpersonationPermission>());
        }
    }
}