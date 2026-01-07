import Debug from 'debug';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseListModel } from '../../utils';
import { ReactResponseListModel } from '../../../../TypeScript/JurisdictionLetterDefaultsController.List.response';
import { JurisdictionLetterDefaultListItem } from '../../../../TypeScript/JurisdictionLetterDefaultListItem';
import { IJurisdictionLetterListItem } from '../../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/interfaces';
import { MassActionAPI } from './constants';

const log = Debug('api:mailouts:getFullJurisdictionLetterList');

export const getFullJurisdictionLetterList = async (): Promise<IJurisdictionLetterListItem[]> => {
    try {
        const response = await getAPI(
            MassActionAPI.LetterList
        );
        log(`response `, response.data);
        const responseData: ReactResponseListModel<JurisdictionLetterDefaultListItem> =
            response.data;
        checkResponseListModel<JurisdictionLetterDefaultListItem>(responseData);

        const list = responseData.Items.map((x) => ({
            id: x.Id,
            letterTemplateId: x.LetterTemplateId,
            letterTemplateName: x.LetterTemplateName,
            jurisdictionDefaultId: x.JurisdictionDefaultId,
            jurisdictionDefaultName: '', // This is not in the API response  
        }));
        log("list: ", list);
        return list;
    } catch (error: any) {
        return error?.response;
    }
};
