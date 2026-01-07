import { http, HttpResponse } from 'msw';
import { JurisdictionLetterAPI } from '../../../../app/api/mailout/jurisdictionLetterDefaults/constants';

import { Alert } from '../../../../TypeScript/JurisdictionLetterDefaultsController.Delete.response';

type Params = {
    id: string; // JurisidicitonId;
};
type Request = {};

export const deleteJurisdictionLetter = http.delete<Params, Request, Alert>(
    `${JurisdictionLetterAPI.Delete}/:id`,
    async ({ params }) => {
        const id = params.id;

        return HttpResponse.json({
            Text: 'Jurisdiction Letter Default was deleted.',
            Type: 'success'
        } as Alert);
    }
);
