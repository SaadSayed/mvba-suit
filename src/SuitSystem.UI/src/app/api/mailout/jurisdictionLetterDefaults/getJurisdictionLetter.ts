import Debug from 'debug';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { JurisdictionLetterAPI } from './constants';
import { ReactResponseModel } from '../../../../TypeScript/JurisdictionDefaultsController.Get.response';
import { JurisdictionLetterDefaultModel } from '../../../../TypeScript/JurisdictionLetterDefaultModel';
import { IJurisdictionLetter } from '../../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/interfaces';
import { APItoJurisdictionLetterDefault } from './transforms/APItoJurisdictionLetterDefault';

const log = Debug('api:mailouts:getJurisdictionLetter');

// This is the setup information for the Jurisdiction Letter that comes from the Jurisdiction
export const getJurisdictionLetter = async (
    id: string // Jurisdiction Id
): Promise<IJurisdictionLetter> => {
    try {
        const response = await getAPI(
            `${JurisdictionLetterAPI.Get}${id}`
        );
        log(`get by id: ${id} `, response.data);
        const responseData: ReactResponseModel<JurisdictionLetterDefaultModel> =
            response.data;
        checkResponseModel<JurisdictionLetterDefaultModel>(responseData);

        return APItoJurisdictionLetterDefault(responseData.Item);
    } catch (error: any) {
        return error?.response;
    }
};
