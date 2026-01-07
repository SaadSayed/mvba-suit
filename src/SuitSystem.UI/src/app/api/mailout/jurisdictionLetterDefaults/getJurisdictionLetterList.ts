import Debug from 'debug';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseListModel } from '../../utils';
import { JurisdictionLetterAPI } from './constants';
import { ReactResponseListModel } from '../../../../TypeScript/JurisdictionLetterDefaultsController.GetForJurisdiction.response';
import { JurisdictionLetterDefaultListItem } from '../../../../TypeScript/JurisdictionLetterDefaultListItem';
import { IJurisdictionLetterListItem } from '../../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/interfaces';

const log = Debug('api:mailouts:getJurisdictionLetterList');

// This is the setup information for the Jurisdiction Letter that comes from the Jurisdiction\\
export const getJurisdictionLetterList = async (
    id: string // Jurisdiction Id
): Promise<IJurisdictionLetterListItem[]> => {
    try {
        const response = await getAPI(
            `${JurisdictionLetterAPI.List}${id}`
        );
        log(`get by id: ${id} `, response.data);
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
