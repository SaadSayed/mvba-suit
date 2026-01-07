import { http, HttpResponse } from 'msw';
import { Request } from '../../../../TypeScript/NewspapersController.Delete.request';
import { Alert } from '../../../../TypeScript/NewspapersController.Delete.response';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { NewspapersAPI } from '../../../../app/api/referencePages/newspapers/constants';

type AddCommentParams = {};

export const deleteNewspaper = http.delete<AddCommentParams, Request, Alert>(
    NewspapersAPI.Delete,
    async () => {
        return HttpResponse.json({
            Text: 'Newspaper Deleted',
            Type: AlertType.Success
        } as Alert);
    }
);
