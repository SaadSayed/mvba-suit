import { http, HttpResponse } from 'msw';
import { USER_ACTUAL_PERMISSIONS } from '../constants/USER_ACTUAL_PERMISSIONS';
import { StringListModel } from '../../../TypeScript/ListsController.GetCurrentUserActualPermissions.response';

type Params = {};
type Request = {};

export const actualPermissions = http.get<Params, Request, StringListModel>(
    '/Lists/GetCurrentUserActualPermissions',
    async () => {
        return HttpResponse.json(USER_ACTUAL_PERMISSIONS);
    }
);
