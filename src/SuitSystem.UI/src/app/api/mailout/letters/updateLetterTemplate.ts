import Debug from 'debug';
import { LetterTemplateModel } from '../../../../TypeScript/LetterTemplateModel';
import { Request } from '../../../../TypeScript/LetterTemplatesController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/LetterTemplatesController.Update.response';
import { ILetterTemplate, ILetterTemplateData } from '../../../../pages/Mailouts/LetterTemplates/LetterTemplate/interfaces';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { LetterTemplatesAPI } from './constants';
import { APIToILetterTemplate } from './transforms/APIToILetterTemplate';
import { transformUpdateRequest } from './transforms/transformRequest';
const log = Debug('api:mailouts:updateLetterTemplate');

export const updateLetterTemplate = async (
    id: string,
   data: ILetterTemplateData
): Promise<ILetterTemplate> => { 
    log("data: ", data);
    const request: Request = transformUpdateRequest(data, id);
    try {
        const response = await putAPI(LetterTemplatesAPI.Update, request);
        const dataResponse: ReactResponseModel<LetterTemplateModel> = response.data;
        checkResponseModel<LetterTemplateModel>(dataResponse);
        return APIToILetterTemplate(dataResponse.Item)

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
