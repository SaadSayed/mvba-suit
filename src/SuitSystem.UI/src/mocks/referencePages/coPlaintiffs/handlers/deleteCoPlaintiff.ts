import { http, HttpResponse } from 'msw';
import { Request } from '../../../../TypeScript/CoPlaintiffsController.Delete.request';
import { Alert } from '../../../../TypeScript/CoPlaintiffsController.Delete.response';
import { AlertType } from '../../../../app/interfaces/AlertType';
import { CoPlaintiffsAPI } from '../../../../app/api/referencePages/coPlaintiffs/constants';

type AddCommentParams = {};

export const deleteCoPlaintff = http.delete<AddCommentParams, Request, Alert>(
   CoPlaintiffsAPI.Delete,
    async () => {
        return HttpResponse.json({
            Text: 'CoPlaintiff(s) Deleted',
            Type: AlertType.Success
        } as Alert);
    }
);
