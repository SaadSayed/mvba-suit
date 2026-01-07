import { StringListModel as ActualUserPermissions } from '../../../TypeScript/ListsController.GetCurrentUserActualPermissions.response';
import { StringListModel as EffectiveUserPermissions } from '../../../TypeScript/ListsController.GetCurrentUserEffectivePermissions.response';
import {
    IUserPermission,
    PermissionTypes,
    EffectivePermissionTypes,
    UserPermissionType
} from './interfaces';

import { DEFAULT_PERMISSIONS } from './defaults';

export function setActualPermissions(
    permissions: ActualUserPermissions
): IUserPermission {
    if (!permissions.Values) return DEFAULT_PERMISSIONS;
    return {
        canChangeBankruptcies: permissions.Values.includes(
            PermissionTypes.CanChangeBankruptcies
        ),
        canChangeFilingStatus: permissions.Values.includes(
            PermissionTypes.CanChangeFilingStatus
        ),
        canChangeLookupData: permissions.Values.includes(
            PermissionTypes.CanChangeLookupData
        ),
        canChangeBankruptcyLookupData: permissions.Values.includes(
            PermissionTypes.CanChangeBankruptcyLookupData
        ),
        canDeactivateCase: permissions.Values.includes(
            PermissionTypes.CanDeactivateCase
        ),
        canChangeOthersComments: permissions.Values.includes(
            PermissionTypes.CanChangeOthersComments
        ),
        canDeleteUploadedFiles: permissions.Values.includes(
            PermissionTypes.CanDeleteUploadedFiles
        ),
        canSaveTeaData: permissions.Values.includes(
            PermissionTypes.CanSaveTeaData
        ),
        canSeeOthersEFilingsInTheMasterList: permissions.Values.includes(
            PermissionTypes.CanSeeOthersEFilingsInTheMasterList
        ),
        canUploadStampedDocuments: permissions.Values.includes(
            PermissionTypes.CanUploadStampedDocuments
        ),
        canChangeBTotalsBuckets: permissions.Values.includes(
            PermissionTypes.CanChangeBTotalsBuckets
        ),
        isAdmin: permissions.Values.includes(PermissionTypes.IsAdmin),
        canRequestMassMail: permissions.Values.includes(
            PermissionTypes.CanRequestMassMail
        ),
        canManageDataloads: permissions.Values.includes(
            PermissionTypes.CanManageDataloads
        ),
        canImportHolds: permissions.Values.includes(
            PermissionTypes.CanImportHolds
        ),
        canEditAccountTaxes: permissions.Values.includes(
            PermissionTypes.CanEditAccountTaxes
        ),
        canSendLastAction: permissions.Values.includes(
            PermissionTypes.CanSendLastAction
        ),
        canImpersonatePermissions: permissions.Values.includes(
            PermissionTypes.CanImpersonatePermissions
        ),
        canEFile: permissions.Values.includes(PermissionTypes.CanEFile)
    };
}

export function setEffectivePermissions(
    permissions: EffectiveUserPermissions
): IUserPermission {
    if (!permissions.Values) return DEFAULT_PERMISSIONS;
    return {
        canChangeBankruptcies: permissions.Values.includes(
            EffectivePermissionTypes.ToChangeBankruptcies
        ),
        canChangeFilingStatus: permissions.Values.includes(
            EffectivePermissionTypes.ToChangeFilingStatus
        ),
        canChangeLookupData: permissions.Values.includes(
            EffectivePermissionTypes.ToChangeLookupData
        ),
        canChangeBankruptcyLookupData: permissions.Values.includes(
            EffectivePermissionTypes.ToChangeBankruptcyLookupData
        ),
        canDeactivateCase: permissions.Values.includes(
            EffectivePermissionTypes.ToDeactivateCase
        ),
        canChangeOthersComments: permissions.Values.includes(
            EffectivePermissionTypes.ToChangeOthersComments
        ),
        canDeleteUploadedFiles: permissions.Values.includes(
            EffectivePermissionTypes.ToDeleteUploadedFiles
        ),
        canSaveTeaData: permissions.Values.includes(
            EffectivePermissionTypes.ToSaveTeaData
        ),
        canSeeOthersEFilingsInTheMasterList: permissions.Values.includes(
            EffectivePermissionTypes.ToSeeOthersEFilingsInTheMasterList
        ),
        canUploadStampedDocuments: permissions.Values.includes(
            EffectivePermissionTypes.ToUploadStampedDocuments
        ),
        canChangeBTotalsBuckets: permissions.Values.includes(
            EffectivePermissionTypes.ToChangeBTotalsBuckets
        ),
        isAdmin: permissions.Values.includes(EffectivePermissionTypes.IsAdmin),
        canRequestMassMail: permissions.Values.includes(
            EffectivePermissionTypes.ToRequestMassMail
        ),
        canManageDataloads: permissions.Values.includes(
            EffectivePermissionTypes.ToManageDataloads
        ),
        canImportHolds: permissions.Values.includes(
            EffectivePermissionTypes.ToImportHolds
        ),
        canEditAccountTaxes: permissions.Values.includes(
            EffectivePermissionTypes.ToEditAccountTaxes
        ),
        canSendLastAction: permissions.Values.includes(
            EffectivePermissionTypes.ToSendLastAction
        ),
        canImpersonatePermissions: permissions.Values.includes(
            EffectivePermissionTypes.CanImpersonatePermissions
        ),
        canEFile: permissions.Values.includes(EffectivePermissionTypes.ToEFile)
    };
}

export function isUserPermissionType(type: string): type is UserPermissionType {
    return [
        'canChangeBankruptcies',
        'canChangeFilingStatus',
        'canChangeLookupData',
        'canChangeBankruptcyLookupData',
        'canDeactivateCase',
        'canChangeOthersComments',
        'canDeleteUploadedFiles',
        'canSaveTeaData',
        'canSeeOthersEFilingsInTheMasterList',
        'canUploadStampedDocuments',
        'canChangeBTotalsBuckets',
        'isAdmin',
        'canRequestMassMail',
        'canManageDataloads',
        'canImportHolds',
        'canEditAccountTaxes',
        'canSendLastAction',
        'canImpersonatePermissions',
        'canEFile'
    ].includes(type);
}
