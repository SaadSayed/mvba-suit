import { http, HttpResponse } from 'msw';
import { LIST } from '../constants/LIST';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyCourtsController.List.response';
import { BankruptcyCourtListItemModel } from '../../../../TypeScript/BankruptcyCourtListItemModel';
import { BankruptcyCourtsAPI } from '../../../../app/api/referencePages/BankruptcyCourts/constants';

type Params = {};
type Request = {};
export const getCourtList = http.get<
    Params,
    Request,
    ReactResponseListModel<BankruptcyCourtListItemModel>
>(
    BankruptcyCourtsAPI.List,
    async () => {
        return HttpResponse.json(LIST);
    }
);
