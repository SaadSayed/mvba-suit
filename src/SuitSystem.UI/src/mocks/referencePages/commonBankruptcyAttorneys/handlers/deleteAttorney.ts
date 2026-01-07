import { http, HttpResponse } from 'msw';

import { Alert } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Delete.response';
import { Request } from '../../../../TypeScript/CommonBankruptcyAttorneysController.Delete.request';

import { CommonBankruptcyAttorneyAPI } from '../../../../app/api/referencePages/CommonBankruptcyAttorneys/constants';
import { AlertType } from '../../../../app/interfaces/AlertType';

type Parms = {};

export const deleteAttorney = http.post<Parms, Request, Alert>(
    CommonBankruptcyAttorneyAPI.Delete,
    async ({ params, request }) => {
        return HttpResponse.json({
            Text: 'Attorney Deleted',
            Type: AlertType.Success
        } as Alert);
    }
);
