import { ListItem } from '../../../TypeScript/ListItem';
import { ListModel } from '../../../TypeScript/ListsController.GetScheduleDisplayTypes.response';
import { IListOption } from '../../interfaces/IListOption';
import { getAPI } from '../configuration/axiosMethodCalls';
import Debug from 'debug';
import { isValidList } from './util';
import { ListAPI } from './constants';
const log = Debug('api:lists:getScheduleDisplayTypes');

export const getScheduleDisplayTypes = async (): Promise<IListOption[]> => {
    try {
        const response = await getAPI(ListAPI.GetScheduleDisplayTypes);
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
