import { IJurisdictionLetter } from '../../../../pages/Mailouts/JurisdictionDefaults/LetterSettings/interfaces';
import { JurisdictionLetterDefaultModel } from '../../../../TypeScript/JurisdictionLetterDefaultModel';
import { Request } from '../../../../TypeScript/JurisdictionLetterDefaultsController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/JurisdictionLetterDefaultsController.Create.response';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { JurisdictionLetterAPI } from './constants';
import { APItoJurisdictionLetterDefault } from './transforms/APItoJurisdictionLetterDefault';

export const createJurisdictionLetter = async (
    jurisdictionId: string,
    letterTemplateId: string,
): Promise<IJurisdictionLetter> => {  
    const request: Request = {
        JurisdictionDefaultId: jurisdictionId,
        LetterTemplateId: letterTemplateId,
    };

    try {
        const response = await postAPI(JurisdictionLetterAPI.Create, request);
        const dataResponse: ReactResponseModel<JurisdictionLetterDefaultModel> = response.data;
        checkResponseModel(dataResponse);
        return APItoJurisdictionLetterDefault(dataResponse.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
