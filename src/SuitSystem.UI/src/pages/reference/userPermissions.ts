import { IUserPermission } from "../../app/stores/userStore/interfaces";

export function userHasReferencePageEditPermission(permissions: IUserPermission) {
    return permissions.canChangeLookupData || permissions.isAdmin;
}