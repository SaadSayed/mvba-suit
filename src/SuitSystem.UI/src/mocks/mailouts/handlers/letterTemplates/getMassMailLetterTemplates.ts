import { http, HttpResponse } from 'msw';
import { LetterTemplatesAPI } from '../../../../app/api/mailout/letters/constants';
import { LIST } from '../../constants/letterTemplates/LIST';
import { ReactResponseListModel } from '../../../../TypeScript/LetterTemplatesController.GetMailoutLetterTemplateList.response';
import { MailoutLetterTemplateListItem } from '../../../../TypeScript/MailoutLetterTemplateListItem';
type Params = {};
type Request = {};

export const getMassMailLetterTemplates = http.get<
    Params,
    Request,
    ReactResponseListModel<MailoutLetterTemplateListItem>
>(LetterTemplatesAPI.List, () => {
    return HttpResponse.json(LIST);
});
