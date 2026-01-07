import { http, HttpResponse } from 'msw';
import { JURISDICTION_INFO_LIST } from '../constants/JURISDICTION_INFO_LIST';

export const getJurisdictionList = http.get('/JurisdictionsReact/List', () => {
    return HttpResponse.json(JURISDICTION_INFO_LIST);
});
