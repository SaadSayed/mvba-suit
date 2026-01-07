import { http, HttpResponse } from 'msw';
import { Alert } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Delete.response';
import { Request } from '../../../../TypeScript/CommonBankruptcyTrusteesController.Delete.request';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { CommonBankruptcyTrusteesAPI } from '../../../../app/api/referencePages/CommonBankruptcyTrustees/constants';

type Parms = {};

export const deleteTrustee = http.post<Parms, Request, Alert>(
    CommonBankruptcyTrusteesAPI.Delete,
    async ({ params, request }) => {
        return HttpResponse.json({
            Text: 'Attorney Deleted',
            Type: AlertType.Success
        } as Alert);
    }
);
