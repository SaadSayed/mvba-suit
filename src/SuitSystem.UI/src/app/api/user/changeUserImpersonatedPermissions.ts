import { Request } from '../../../TypeScript/UsersController.ChangeUserImpersonatedPermission.request';
import { PermissionModel } from '../../../TypeScript/UsersController.ChangeUserImpersonatedPermission.response';
import { postAPI } from '../configuration/axiosMethodCalls';

export const changeUserImpersonatedPermissions = async (
    data: Request
): Promise<PermissionModel> => {
    try {
        const response = await postAPI(
            'Users/ChangeUserImpersonatedPermission',
            data
        );
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
