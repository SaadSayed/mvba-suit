import { http, HttpResponse } from 'msw';
import { Request } from '../../../../TypeScript/BankruptcyCourtsController.Delete.request';
import { Alert } from '../../../../TypeScript/BankruptcyCourtsController.Delete.response';
import { BankruptcyCourtsAPI } from '../../../../app/api/referencePages/BankruptcyCourts/constants';
import { AlertType } from '../../../../app/interfaces/AlertType';

type AddCommentParams = {};

export const deleteCourt = http.delete<AddCommentParams, Request, Alert>(
    BankruptcyCourtsAPI.Delete,
    async () => {
        return HttpResponse.json({
            Text: 'Court Deleted',
            Type: AlertType.Success
        } as Alert);
    }
);
