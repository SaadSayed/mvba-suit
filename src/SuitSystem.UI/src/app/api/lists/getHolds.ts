import { ListItem } from '../../../TypeScript/ListItem';
import { ListModel } from '../../../TypeScript/ListsController.GetHolds.response';
import { IListOption } from '../../interfaces/IListOption';
import { getAPI } from '../configuration/axiosMethodCalls';
import { ListAPI } from './constants';
import { isValidList } from './util';

export const getHolds = async (): Promise<IListOption[]> => {
    try {
        const response = await getAPI(ListAPI.GetHolds);
        const responseData: ListModel = response.data;
        const list: ListItem[] = responseData.Values;
        return isValidList(responseData)
            ? list.map((x) => ({ value: x.Identifier, label: x.DisplayText }))
            : [];

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
