import { StringListModel } from '../../../TypeScript/ListsController.GetCurrentUserEffectivePermissions.response';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getCurrentUserEffectivePermissions =
    async (): Promise<StringListModel> => {
        try {
            const response = await getAPI(
                `Lists/GetCurrentUserEffectivePermissions`
            );
            return response.data;

            // eslint-disable-next-line
        } catch (error: any) {
            return error?.response;
        }
    };
