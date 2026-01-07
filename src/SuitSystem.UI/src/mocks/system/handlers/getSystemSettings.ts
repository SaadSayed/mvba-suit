import { http, HttpResponse } from 'msw';

export const getSystemSettings = http.get(
    '/Lists/GetSystemSettings',
    async () => {
        return HttpResponse.json({
            IsTestServer: false,
            EFilingIsEnabled: true,
            Alert: {
                Text: '',
                Type: 'success'
            }
        });
    }
);
