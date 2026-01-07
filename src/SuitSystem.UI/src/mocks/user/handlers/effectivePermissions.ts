import { http, HttpResponse } from 'msw';
import { USER_EFFECTIVE_PERMISSIONS } from '../constants/USER_EFFECTIVE_PERMISSIONS';
import { StringListModel } from '../../../TypeScript/ListsController.GetCurrentUserEffectivePermissions.response';

type Params = {};
type Request = {};

export const effectivePermissions = http.get<Params, Request, StringListModel>(
    '/Lists/GetCurrentUserEffectivePermissions',
    async () => {
        return HttpResponse.json(USER_EFFECTIVE_PERMISSIONS);
    }
);
