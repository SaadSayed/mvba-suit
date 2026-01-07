import { ListModel } from '../../../TypeScript/ListsController.GetCurrentUserWorkingSets.response';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getCurrentUserWorkingSets = async (): Promise<ListModel> => {
    try {
        const response = await getAPI(
            `Lists/GetCurrentUserWorkingSets`
        );
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
