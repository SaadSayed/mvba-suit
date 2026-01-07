import { http, HttpResponse } from 'msw';
import { TRACT_LIST } from '../constants/TRACT_LIST';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyTractsReactController.List.response';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { BankruptcyTractAPI } from '../../../../app/api/bankruptcy/tract/constants';

type Params = {
    id: string;
};
type Request = {};
export const getTractList = http.get<
    Params,
    Request,
    ReactResponseListModel<BankruptcyTractReactModel>
    >(`${BankruptcyTractAPI.List}:id`, async ({ params }) => {
        return HttpResponse.json(TRACT_LIST);
    }
);
