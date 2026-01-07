import { http, HttpResponse } from 'msw';
import { SYSTEM_SETTINGS } from '../constants/SYSTEM_SETTINGS';

export const getSystemSettings = http.get('/Lists/GetSystemSettings', () => {
    return HttpResponse.json(SYSTEM_SETTINGS);
});
