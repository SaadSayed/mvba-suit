import { http, HttpResponse } from 'msw';

import { LIST } from '../constants/LIST';
import { ReactResponseListModel } from '../../../../TypeScript/CommonBankruptcyAttorneysController.List.response';
import { CommonBankruptcyAttorneyListItemModel } from '../../../../TypeScript/CommonBankruptcyAttorneyListItemModel';
import { CommonBankruptcyAttorneyAPI } from '../../../../app/api/referencePages/CommonBankruptcyAttorneys/constants';

type Params = {} 
type Request = {}

export const getAttorneyList = http.get<
    Params,
    Request,
    ReactResponseListModel<CommonBankruptcyAttorneyListItemModel>
>(
    CommonBankruptcyAttorneyAPI.List,
    () => {
        return HttpResponse.json(LIST);
    }
);
