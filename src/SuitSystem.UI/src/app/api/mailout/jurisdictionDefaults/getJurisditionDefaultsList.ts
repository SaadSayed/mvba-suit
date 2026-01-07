import Debug from 'debug';
import { JurisdictionDefaultListItem } from '../../../../TypeScript/JurisdictionDefaultListItem';
import { IJurisdictionDefaultListItem } from '../../../../pages/Mailouts/JurisdictionDefaults/interfaces';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseListModel } from '../../utils';
import { JurisdictionDefaultAPI } from './constants';
import { APIToJurisdictionDefaultsList } from './transforms';
import { ReactResponseListModel } from '../../../../TypeScript/JurisdictionDefaultsController.List.response';
const log = Debug('api:mailouts:getJurisdictionDefaultsList');

export const getJurisdictionDefaultsList = async (): Promise<IJurisdictionDefaultListItem[]> => {
    try {
        const response = await getAPI(JurisdictionDefaultAPI.List);
        const responseData: ReactResponseListModel<JurisdictionDefaultListItem> = response.data
        log("List response: ", responseData);
        checkResponseListModel(responseData);
        const Items: JurisdictionDefaultListItem[] = responseData.Items;
        const list = [];
        // Remove inactive items
        for (let i = 0; i < Items.length; i++) {
            if (Items[i].Inactive === false) {
                list.push(APIToJurisdictionDefaultsList(Items[i]));
            }  
        }
        return list

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
