import Debug from 'debug';
import { LetterTemplateModel } from '../../../../TypeScript/LetterTemplateModel';
import { ReactResponseModel } from '../../../../TypeScript/LetterTemplatesController.Get.response';
import { ILetterTemplate } from '../../../../pages/Mailouts/LetterTemplates/LetterTemplate/interfaces';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseModel } from '../../utils';
import { LetterTemplatesAPI } from './constants';
import { APIToILetterTemplate } from './transforms/APIToILetterTemplate';
const log = Debug('api:mailouts:getLetterTemplate');

export const getLetterTemplate = async (
    id: string,
): Promise<ILetterTemplate | undefined> => { // 
    log("id: ", id);
    try {
        const response = await getAPI(`${LetterTemplatesAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<LetterTemplateModel> = response.data;
        checkResponseModel(dataResponse);
        return APIToILetterTemplate(dataResponse.Item)
   
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
