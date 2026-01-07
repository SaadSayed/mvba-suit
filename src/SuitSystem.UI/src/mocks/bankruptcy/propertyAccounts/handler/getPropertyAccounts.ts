import { http, HttpResponse } from 'msw';
import { LIST } from '../constants/LIST';
import { BankruptcyPropertyAccountReactModel } from '../../../../TypeScript/BankruptcyPropertyAccountReactModel';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.List.response';
import { BankruptcyPropertyAccountAPI } from '../../../../app/api/bankruptcy/propertyAccounts/constants';
type Params = {
    id: string;
};
type Request = {};
export const getPropertyAccounts = http.get<
    Params,
    Request,
  ReactResponseListModel<BankruptcyPropertyAccountReactModel>
    >(`${BankruptcyPropertyAccountAPI.List}:id`, async ({ params }) => {
        return HttpResponse.json(LIST);
    }
);
