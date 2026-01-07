import { http, HttpResponse } from 'msw';
import { FOOTER } from '../constants/FOOTER';


export const errorReport = http.post(
    '/ErrorReporting/Report',
    async () => {
        return HttpResponse.json({
            Type: 'success',
            Text: 'Error reported successfully'
        });
    }
);
