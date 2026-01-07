import { http, HttpResponse } from 'msw';
import { JurisdictionLetterAPI } from '../../../../app/api/mailout/jurisdictionLetterDefaults/constants';
import { JurisdictionLetterDefaultModel } from '../../../../TypeScript/JurisdictionLetterDefaultModel';
import { ReactResponseModel } from "../../../../TypeScript/JurisdictionLetterDefaultsController.Get.response";
import { LETTER_DEFAULT_L001_3311 } from '../../constants/jurisdictionLetterDefaults/LETTER_DEFAULT_L001_331';

type Params = {
    id: string; // JurisidicitonId;
};
type Request = {};

export const getJurisdictionLetter = http.get<
    Params,
    Request,
    ReactResponseModel<JurisdictionLetterDefaultModel>
>(`${JurisdictionLetterAPI.Get}:id`, async ({ params }) => {
    const id = params.id;
    
    const letter = LETTER_DEFAULT_L001_3311;
    return HttpResponse.json(letter);
});
