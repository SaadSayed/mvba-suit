import { http, HttpResponse } from 'msw';

import { USER_WORKING_SETS } from '../constants/USER_WORKING_SETS';

export const getUserWorkingSets = http.get(
    '/Lists/GetCurrentUserWorkingSets',
    async () => {
        return HttpResponse.json(USER_WORKING_SETS);
    }
);
