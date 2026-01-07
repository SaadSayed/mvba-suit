import { http, HttpResponse } from 'msw';

import { SUIT_TYPES } from '../constants/SUIT_TYPES';

export const getSuitTypes = http.get(
    '/Lists/GetSuitTypes',
    () => {
        return HttpResponse.json(SUIT_TYPES);
    }
);
