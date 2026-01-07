import { http, HttpResponse } from 'msw';

import { LIST } from '../constants/LIST';
import { ReactResponseListModel } from '../../../../TypeScript/CommonBankruptcyTrusteesController.List.response';
import { CommonBankruptcyTrusteeListItemModel } from '../../../../TypeScript/CommonBankruptcyTrusteeListItemModel';
import { CommonBankruptcyTrusteesAPI } from '../../../../app/api/referencePages/CommonBankruptcyTrustees/constants';

type Params = {} 
type Request = {}

export const getTrusteeList = http.get<
    Params,
    Request,
    ReactResponseListModel<CommonBankruptcyTrusteeListItemModel>
>(
    CommonBankruptcyTrusteesAPI.List,
    () => {
        return HttpResponse.json(LIST);
    }
);
