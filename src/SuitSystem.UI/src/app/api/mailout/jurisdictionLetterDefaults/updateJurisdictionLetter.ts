import Debug from 'debug';
import { JurisdictionLetterDefaultModel } from '../../../../TypeScript/JurisdictionLetterDefaultModel';
import { Request } from "../../../../TypeScript/JurisdictionLetterDefaultsController.Update.request";
import { ReactResponseModel } from "../../../../TypeScript/JurisdictionLetterDefaultsController.Update.response";
import { IJurisdictionLetterFormData } from '../../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/Form/interfaces';
import { IJurisdictionLetter } from '../../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/interfaces';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { JurisdictionLetterAPI } from './constants';
import { APItoJurisdictionLetterDefault } from './transforms/APItoJurisdictionLetterDefault';
import { formToAPIUpdateRequest } from './transforms/formToAPIRequest';
const log = Debug('api:mailouts:updateJurisdictionLetter');

export const updateJurisdictionLetter = async (
    letterId: string,
   data: IJurisdictionLetterFormData
): Promise<IJurisdictionLetter> => {  
    const request: Request = formToAPIUpdateRequest(letterId, data);
    log("data: ", data);

    try {
        const response = await putAPI(JurisdictionLetterAPI.Update, request);
        const dataResponse: ReactResponseModel<JurisdictionLetterDefaultModel> = response.data;
        checkResponseModel(dataResponse);
        return APItoJurisdictionLetterDefault(dataResponse.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
