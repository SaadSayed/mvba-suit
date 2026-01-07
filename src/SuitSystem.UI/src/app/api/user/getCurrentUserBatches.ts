import { ListModel } from '../../../TypeScript/ListsController.GetCurrentUserBatches.response';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getCurrentUserBatches = async (): Promise<ListModel> => {
    try {
        const response = await getAPI(`Lists/GetCurrentUserBatches`);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
