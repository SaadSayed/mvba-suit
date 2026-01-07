import { PermissionModel } from '../../../TypeScript/UsersController.ResetUserImpersonatedPermissions.response';
import { postAPI } from '../configuration/axiosMethodCalls';

/**
 * Update a Litigation Case
 * @param id string: This is the case id (Control Number)
 * @param data IHaveLitigationCaseSaveUpdateFields
 * @returns litigation update post response object.
 */
export const resetUserImpersonatedPermissions = async (
): Promise<PermissionModel> => {
    try {
        const response = await postAPI("Users/ResetUserImpersonatedPermissions", {})
        return response.data;

    // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
