import { StringListModel } from '../../../TypeScript/ListsController.GetCurrentUserActualPermissions.response';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getCurrentUserActualPermissions = async (): Promise<StringListModel> => {
    try {
        const response = await getAPI(`Lists/GetCurrentUserActualPermissions`);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
