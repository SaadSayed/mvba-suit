
import { ListItem } from '../../../TypeScript/ListItem';
import { ListModel } from '../../../TypeScript/ListsController.GetMassMailFileFormats.response';
import { IListOption } from '../../interfaces/IListOption';
import { getAPI } from '../configuration/axiosMethodCalls';
import Debug from 'debug';
import { isValidList } from './util';
const log = Debug('api:lists:getPropertyTypes');

export const getMassMailFileFormatTypes = async (): Promise<IListOption[]> => {
    try {
        const response = await getAPI('Lists/GetMassMailFileFormats');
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
