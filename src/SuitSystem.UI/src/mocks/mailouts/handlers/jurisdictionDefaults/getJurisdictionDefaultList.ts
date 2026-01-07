import { http, HttpResponse } from 'msw';

import { JurisdictionDefaultAPI } from '../../../../app/api/mailout/jurisdictionDefaults/constants';
import { JURISDICTION_DEFAULTS_LIST } from '../../constants/jurisdictionDefaults/JURISDICTION_DEFAULTS_LIST';
import { ReactResponseListModel } from '../../../../TypeScript/JurisdictionLetterDefaultsController.List.response';
import { JurisdictionDefaultListItem } from '../../../../TypeScript/JurisdictionDefaultListItem';

type Params = {};
type Request = {};

export const getJurisdictionDefaultList = http.get<
    Params,
    Request,
    ReactResponseListModel<JurisdictionDefaultListItem>
>(
    JurisdictionDefaultAPI.List,
    async () => {
        return HttpResponse.json(JURISDICTION_DEFAULTS_LIST);
    }
);
