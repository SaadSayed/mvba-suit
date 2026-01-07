import { http, HttpResponse } from 'msw';
import { Request } from '../../../../TypeScript/ClerksController.Delete.request';
import { Alert } from '../../../../TypeScript/ClerksController.Delete.response';
import Debug from 'debug';
import { AlertType } from '../../../../app/interfaces/AlertType';
import Clerks from '../../../../pages/reference/Clerks';
import { ClerksAPI } from '../../../../app/api/referencePages/clerks/constants';

const log = Debug('mocks:clerks');

type AddCommentParams = {};

export const deleteClerk = http.delete<AddCommentParams, Request, Alert>(
    ClerksAPI.Delete,
    async () => {
        return HttpResponse.json({
            Text: 'Clerk Deleted',
            Type: AlertType.Success
        } as Alert);
    }
);
