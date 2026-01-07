import Debug from 'debug';
import { LetterTemplateModel } from '../../../../TypeScript/LetterTemplateModel';
import { Request } from "../../../../TypeScript/LetterTemplatesController.Create.request";
import { ReactResponseModel } from '../../../../TypeScript/LetterTemplatesController.Create.response';
import { ILetterTemplate, ILetterTemplateData } from '../../../../pages/Mailouts/LetterTemplates/LetterTemplate/interfaces';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { APIToILetterTemplate } from './transforms/APIToILetterTemplate';
import { transformRequest } from './transforms/transformRequest';
import { LetterTemplatesAPI } from './constants';
const log = Debug('api:mailouts:createLetterTemplate');

/**
 * get Letter Template by Id 
 */
export const createLetterTemplate = async (
   data: ILetterTemplateData
): Promise<ILetterTemplate> => {  
    log("data: ", data);
    const request: Request = transformRequest(data);
 
    try {
        const response = await postAPI(LetterTemplatesAPI.Create, request);
        const dataResponse: ReactResponseModel<LetterTemplateModel> = response.data;
        checkResponseModel<LetterTemplateModel>(dataResponse);
        return APIToILetterTemplate(dataResponse.Item)

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
