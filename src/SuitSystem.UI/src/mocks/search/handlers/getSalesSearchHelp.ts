import { http, HttpResponse } from 'msw';

import { SALES_SEARCH } from '../constants/SALES_SEARCH';

export const getSalesSearchHelp = http.get(
    '/Lists/GetSaleSearchHelp',
    () => {
        return HttpResponse.json(SALES_SEARCH);
    }
);
