import Debug from 'debug';
import { ListModel } from '../../../TypeScript/ListsController.GetSuitTypes.response';
import { getAPI } from '../configuration/axiosMethodCalls';
const log = Debug('app:api:users:GetSaleSearchHelp');

export const getSuitTypes = async (): Promise<ListModel> => {
    try {
        const response = await getAPI(`Lists/GetSuitTypes`);
        log('response: ', response);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
