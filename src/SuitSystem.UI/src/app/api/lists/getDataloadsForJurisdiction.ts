import { ListItem } from '../../../TypeScript/ListItem';
import { ReactResponseListModel } from '../../../TypeScript/ListsController.GetDataloadsForJurisdiction.response';
import { IListOption } from '../../interfaces/IListOption';
import { getAPI } from '../configuration/axiosMethodCalls';
import { isValidListItems } from './util';
import { ListAPI } from './constants';

export const getDataloadsForJurisdiction = async (jurisdictionId: string): Promise<IListOption[]> => {
    try {
        const response = await getAPI(`${ListAPI.GetDataloadsForJurisdiction}/${jurisdictionId}`);
        const responseData: ReactResponseListModel<ListItem>  = response.data;
        const list: ListItem[] = responseData.Items;

        return isValidListItems(list)
            ? list.map((x) => ({ value: x.Identifier, label: x.DisplayText }))
            : [];

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
