import { http, HttpResponse } from 'msw';
import { COURT_NUMBER_LIST } from '../constants/COURT_NUMBER_LIST';

export const getCourtsByCounty = http.post('WorkingSets/GetCourtsForCountyByKey', () => {
    return HttpResponse.json(COURT_NUMBER_LIST);
});
