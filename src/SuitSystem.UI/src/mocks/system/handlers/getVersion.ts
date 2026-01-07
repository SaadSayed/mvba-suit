import { http, HttpResponse } from 'msw';
import { FOOTER } from '../constants/FOOTER';

export const getVersion = http.get(
    '/MenuReact/ShowFooter',
    async () => {
        return HttpResponse.json(FOOTER);
    }
);
