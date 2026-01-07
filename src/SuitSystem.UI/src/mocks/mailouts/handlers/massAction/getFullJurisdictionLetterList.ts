import { http, HttpResponse } from 'msw';
import { MassActionAPI } from '../../../../app/api/mailout/massAction/constants';
import { JurisdictionLetterDefaultListItem } from '../../../../TypeScript/JurisdictionLetterDefaultListItem';
import { ReactResponseListModel } from '../../../../TypeScript/JurisdictionLetterDefaultsController.List.response';
import { LIST } from '../../constants/massAction/LIST';

type Params = {};
type Request = {};

export const getFullJurisdictionLetterList = http.get<
    Params,
    Request,
    ReactResponseListModel<JurisdictionLetterDefaultListItem>
>(MassActionAPI.LetterList, async () => {
    return HttpResponse.json(LIST);
});
