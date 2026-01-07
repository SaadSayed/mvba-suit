import { IUserPermission } from "../../../../app/stores/userStore/interfaces";
/**
 * Permission utility functions
 * A user can only access certian links in the 'ReferenceMenu.tsx' if they have the correct permissions
 * These utility functiosn serve as a temporary fix for this section of the menu only.
 * TODO: Create a React global permissions model.
 */

/**
 * referenceMenuPermissions
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function referenceMenuPermissions(
    userPermission: IUserPermission
): boolean {
    return (
        userPermission.canChangeLookupData ||
        userPermission.canManageDataloads ||
        userPermission.canRequestMassMail ||
        userPermission.canChangeBankruptcies ||
        userPermission.isAdmin
    );
}

/**
 * mailOutsPermissions
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function mailoutsPermissions(userPermission: IUserPermission): boolean {
    return (
        userPermission.canRequestMassMail || userPermission.canChangeLookupData
    );
}

/**
 * bankruptcyPermissions
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function bankruptcyPermissions(
    userPermission: IUserPermission
): boolean {
    return (
        userPermission.canChangeBankruptcies ||
        userPermission.canChangeLookupData ||
        userPermission.isAdmin
    );
}

/**
 * bankruptcyChangeDataPermissions
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function bankruptcyChangeDataPermissions(
    userPermission: IUserPermission
): boolean {
    return userPermission.canChangeLookupData  || userPermission.canChangeBankruptcyLookupData|| userPermission.isAdmin;
}

/**
 * adminPermissions NOT AN ADMIN CHECK!
 * NOTE: These are permissions for the admin section.
 * NOTE: This is not a permission check to see if a user is an admin.
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function adminPermissions(userPermission: IUserPermission): boolean {
    return (
        userPermission.canManageDataloads ||
        userPermission.canChangeLookupData ||
        userPermission.isAdmin
    );
}

/**
 * adminAttorneyPermissions must also have adminPermissions
 * NOTE: These are permissions for the admin section.
 * NOTE: This is not a permission check to see if a user is an admin.
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function adminAttorneyPermissions(
    userPermission: IUserPermission
): boolean {
    return userPermission.canChangeLookupData || userPermission.isAdmin;
}

/**
 * adminDashboardPermissions must also have adminPermissions
 * NOTE: These are permissions for the admin section.
 * NOTE: This is not a permission check to see if a user is an admin.
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function adminDashboardPermissions(
    userPermission: IUserPermission
): boolean {
    return userPermission.isAdmin;
}

/**
 * adminEFilingSettingsPermissions must also have adminPermissions
 * NOTE: These are permissions for the admin section.
 * NOTE: This is not a permission check to see if a user is an admin.
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function adminEFilingSettingsPermissions(
    userPermission: IUserPermission
): boolean {
    return (
        userPermission.isAdmin ||
        userPermission.canChangeLookupData ||
        userPermission.canChangeFilingStatus
    );
}

/**
 * adminEntitiesPermissions must also have adminPermissions
 * NOTE: These are permissions for the admin section.
 * NOTE: This is not a permission check to see if a user is an admin.
 * @param userPermissiosn IUserPermission
 * @returns boolean
 * Use import useUserPermission from '../../../hooks/useUserPermission';
 */
export function adminEntitiesPermissions(
    userPermission: IUserPermission
): boolean {
    return userPermission.isAdmin || userPermission.canChangeLookupData;
}
