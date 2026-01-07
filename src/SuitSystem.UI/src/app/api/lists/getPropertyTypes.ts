import { Alert } from '../../../TypeScript/Alert';
import { ListItem } from '../../../TypeScript/ListItem';
import { ListModel } from '../../../TypeScript/ListsController.GetPropertyTypes.response';
import { IListOption } from '../../interfaces/IListOption';
import { alertToast } from '../configuration/alertToast';
import { getAPI } from '../configuration/axiosMethodCalls';
import Debug from 'debug';
import { isValidList } from './util';
import { ListAPI } from './constants';
const log = Debug('api:lists:getPropertyTypes');

export const getPropertyTypes = async (): Promise<IListOption[]> => {
    try {
        const response = await getAPI(ListAPI.GetPropertyTypes);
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
