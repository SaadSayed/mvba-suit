import { http, HttpResponse } from 'msw';
import { LetterTemplatesAPI } from '../../../../app/api/mailout/letters/constants';
import { Request } from '../../../../TypeScript/LetterTemplatesController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/LetterTemplatesController.Update.response';
import { LetterTemplateModel } from '../../../../TypeScript/LetterTemplateModel';
import { tranformRequestToResponse } from './transform';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { Alert } from '../../../../TypeScript/Alert';

type Params = {};

export const updateLetterTemplate = http.put<
    Params,
    Request,
    ReactResponseModel<LetterTemplateModel>
>(LetterTemplatesAPI.Update, async ({ request }) => {
    const req = await request.json();
    const Item = tranformRequestToResponse(req, req.Id);
    return HttpResponse.json({
        Item,
        Alert: {
            Text: 'Letter updated successfully.',
            Type: AlertType.Success
        } as Alert,
        AsyncNotifications: []
    });
});
