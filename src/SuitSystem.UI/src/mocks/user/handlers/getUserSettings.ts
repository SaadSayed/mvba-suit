import { http, HttpResponse } from 'msw';
import { USER_SETTINGS } from '../constants/USER_SETTINGS';
import { ReactResponseModel } from '../../../TypeScript/ListsController.GetCurrentUserSettings.response';
import { UserSettings } from '../../../TypeScript/UserSettings';

type Params = {};
type Request = {};

export const getUserSettings = http.get<Params, Request,ReactResponseModel<UserSettings>>(
    '/Lists/GetCurrentUserSettings',
    async () => {
        return HttpResponse.json(USER_SETTINGS);
    }
);
