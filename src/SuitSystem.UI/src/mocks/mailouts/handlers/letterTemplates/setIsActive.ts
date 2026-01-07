import { http, HttpResponse } from 'msw';
import { LetterTemplatesAPI } from '../../../../app/api/mailout/letters/constants';
import { Request } from '../../../../TypeScript/LetterTemplatesController.SetIsActive.request';
import { Alert } from '../../../../TypeScript/LetterTemplatesController.SetIsActive.response';
import { AlertType } from '../../../../app/interfaces/AlertType';

type Params = {};

export const setIsActive = http.put<
    Params,
    Request,
    Alert
>(LetterTemplatesAPI.SetIsActive, async ({  }) => {
    return HttpResponse.json({
            Text: 'Letter Updated',
            Type: AlertType.Success
        } as Alert
    );
});
