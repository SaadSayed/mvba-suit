import { http, HttpResponse } from 'msw';
import { JURISDICTIONS_LIST } from '../constants/JURISDICTIONS_LIST';

export const getJurisdictions = http.get('/Lists/GetJurisdictions', () => {
    return HttpResponse.json(JURISDICTIONS_LIST);
});
