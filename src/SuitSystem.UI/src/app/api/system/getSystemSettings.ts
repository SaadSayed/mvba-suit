import { SystemSettings } from '../../../TypeScript/ListsController.GetSystemSettings.response';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getSystemSettings = async (): Promise<SystemSettings> => {
    try {
        const response = await getAPI(`Lists/GetSystemSettings`);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
