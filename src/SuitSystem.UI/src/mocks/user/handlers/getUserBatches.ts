import { http, HttpResponse } from 'msw';

import { USER_BATCHES } from '../constants/USER_BATCHES';

export const getUserBatches = http.get(
    '/Lists/GetCurrentUserBatches',
    async () => {
        return HttpResponse.json(USER_BATCHES);
    }
);
