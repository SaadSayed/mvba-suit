import Debug from 'debug';
import { ReactResponseListModel } from '../../../../TypeScript/LetterTemplatesController.GetMailoutLetterTemplateList.response';
import { MailoutLetterTemplateListItem } from '../../../../TypeScript/MailoutLetterTemplateListItem';
import { ILetterTemplateListItem } from '../../../../pages/Mailouts/LetterTemplates/List/interfaces';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { checkResponseListModel, checkResponseModel } from '../../utils';
import { LetterTemplatesAPI } from './constants';
import { APIToLetterTemplateListItem } from './transforms/APIToILetterTemplate';
import { userPermissionStorage } from '../../../stores/storage/storage';
const log = Debug('api:mailouts:getLetterTemplateList');

export const getLetterTemplateList = async (): Promise<
    ILetterTemplateListItem[]
> => {
    log('getLetterTemplateList')
    try {
        const response = await getAPI(LetterTemplatesAPI.List);
        const responseData: ReactResponseListModel<MailoutLetterTemplateListItem> =
            response.data;
        const dataResponse: ReactResponseListModel<MailoutLetterTemplateListItem> = response.data;
        checkResponseListModel<MailoutLetterTemplateListItem>(dataResponse);
        const Items: MailoutLetterTemplateListItem[] = responseData.Items;
        const list = Items.map(
            APIToLetterTemplateListItem
        );
        return list;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
