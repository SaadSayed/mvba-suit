import { http, HttpResponse } from 'msw';
import { LetterTemplatesAPI } from '../../../../app/api/mailout/letters/constants';
import { LETTER_TEMPLATE_3307 } from '../../constants/letterTemplates/LETTER_TEMPLATE_3307';
import { LetterTemplateModel } from '../../../../TypeScript/LetterTemplateModel';
import { ReactResponseModel } from '../../../../TypeScript/LetterTemplatesController.Get.response';

type Params = {
    id: string;
}
type Request = {}

export const getLetterTemplate = http.get<
    Params,
    Request,
    ReactResponseModel<LetterTemplateModel>
>(
    `${LetterTemplatesAPI.Get}:id`,
   async ({ params}) => {
        const id =  params.id;
        const letter =  LETTER_TEMPLATE_3307;
        return HttpResponse.json(letter);
    }
);
