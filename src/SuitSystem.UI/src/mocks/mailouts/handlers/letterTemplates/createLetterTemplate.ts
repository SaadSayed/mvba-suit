import { http, HttpResponse } from 'msw';
import { LetterTemplatesAPI } from '../../../../app/api/mailout/letters/constants';
import { Request } from '../../../../TypeScript/LetterTemplatesController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/LetterTemplatesController.Create.response';
import { LetterTemplateModel } from '../../../../TypeScript/LetterTemplateModel';
import { tranformRequestToResponse } from './transform';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';

type Params = {};

export const createLetterTemplate = http.post<
    Params,
    Request,
    ReactResponseModel<LetterTemplateModel>
>(LetterTemplatesAPI.Create, async ({ request }) => {
    const req = await request.json();
    const Item = tranformRequestToResponse(req);
    return HttpResponse.json({
        Item,
        Alert: {
            Text: 'Letter created auccessfully.',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
