import { StringListModel } from '../../../TypeScript/ListsController.GetSettingSearchHelp.response';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getSettingSearchHelp = async (): Promise<StringListModel> => {
    try {
        const response = await getAPI(`Lists/GetSettingSearchHelp`);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
