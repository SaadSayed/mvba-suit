import { http, HttpResponse } from 'msw';

import { SETTING_SEARCH } from '../constants/SETTING_SEARCH';

export const getSettingSearchHelp = http.get(
    '/Lists/GetSettingSearchHelp',
    () => {
        return HttpResponse.json(SETTING_SEARCH);
    }
);
