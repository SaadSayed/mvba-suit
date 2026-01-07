import { http, HttpResponse } from 'msw';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyAttorneysReactController.List.response';
import { BankruptcyAttorneyAPI } from '../../../../app/api/bankruptcy/attorney/constants';
import { LIST } from '../constants/LIST';
import { BankruptcyAttorneyReactModel } from '../../../../TypeScript/BankruptcyAttorneyReactModel';

type Params = {
    id: string;
};
type Request = {};
export const getAttorneyList = http.get<
    Params,
    Request,
    ReactResponseListModel<BankruptcyAttorneyReactModel>
    >(`${BankruptcyAttorneyAPI.List}:id`, async ({ params }) => {
        return HttpResponse.json(LIST);
    }
);
