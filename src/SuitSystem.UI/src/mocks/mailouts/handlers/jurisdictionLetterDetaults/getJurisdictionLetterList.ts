import { http, HttpResponse } from 'msw';
import { JurisdictionLetterAPI } from '../../../../app/api/mailout/jurisdictionLetterDefaults/constants';
import { ReactResponseListModel } from '../../../../TypeScript/JurisdictionLetterDefaultsController.GetForJurisdiction.response';
import { JurisdictionLetterDefaultListItem } from '../../../../TypeScript/JurisdictionLetterDefaultListItem';
import { LIST } from '../../constants/jurisdictionLetterDefaults/LIST';
type Params = {
    id: string; // JurisidicitonId;
};
type Request = {};

export const getJurisdictionLetterList = http.get<
    Params,
    Request,
    ReactResponseListModel<JurisdictionLetterDefaultListItem>
>(`${JurisdictionLetterAPI.List}:id`, async ({ params }) => {
    const id = params.id;

    return HttpResponse.json(LIST);
});
