import { http, HttpResponse } from 'msw';
import { JurisdictionLetterAPI } from '../../../../app/api/mailout/jurisdictionLetterDefaults/constants';
import { JurisdictionLetterDefaultModel } from '../../../../TypeScript/JurisdictionLetterDefaultModel';
import { Request } from '../../../../TypeScript/JurisdictionLetterDefaultsController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/JurisdictionLetterDefaultsController.Create.response';
import { LETTER_DEFAULT_L001_3311 } from '../../constants/jurisdictionLetterDefaults/LETTER_DEFAULT_L001_331';

type Params = {};

export const createJurisdictionLetter = http.post<
    Params,
    Request,
    ReactResponseModel<JurisdictionLetterDefaultModel>
>(JurisdictionLetterAPI.Create, async ({ request }) => {
    const req = await request.json();
    return HttpResponse.json(LETTER_DEFAULT_L001_3311);
});
