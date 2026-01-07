import { http, HttpResponse } from 'msw';
import { LetterTemplatesAPI } from '../../../../app/api/mailout/letters/constants';
import { Request } from '../../../../TypeScript/LetterTemplatesController.NormalizeDisplayOrderNumbers.request';
import { Alert } from '../../../../TypeScript/LetterTemplatesController.NormalizeDisplayOrderNumbers.response';
import { AlertType } from '../../../../app/interfaces/AlertType';

type Params = {};

export const setSortOrder = http.put<
    Params,
    Request,
    Alert
>(LetterTemplatesAPI.SetSortOrder, async ({  }) => {
    return HttpResponse.json({
            Text: 'Sort order updated',
            Type: AlertType.Success
        } as Alert
    );
});
