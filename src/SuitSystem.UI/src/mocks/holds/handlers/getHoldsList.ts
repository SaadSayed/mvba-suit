import { http, HttpResponse } from 'msw';

import { HOLDS_LIST } from '../constants/HOLDS_LIST';

export const getHoldsList = http.get(
    '/Holds/List',
    () => {
        return HttpResponse.json(HOLDS_LIST);
    }
);
