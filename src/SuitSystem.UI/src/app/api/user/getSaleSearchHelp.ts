import { StringListModel } from '../../../TypeScript/ListsController.GetSaleSearchHelp.response';
import { getAPI } from '../configuration/axiosMethodCalls';

export const getSaleSearchhelp = async (): Promise<StringListModel> => {
    try {
        const response = await getAPI(`Lists/GetSaleSearchHelp`);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
