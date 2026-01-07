import { DebtorOtherBuisinessNameAPI } from '../../../../app/api/bankruptcy/debtorOtherBuisinessName/constants';
import { ReactResponseModel } from '../../../../TypeScript/BankruptcyDebtorOtherBusinessNamesReactController.Get.response';
import { http, HttpResponse } from 'msw';
import { DEBTOR } from '../constants/DEBTOR';
import { DebtorOtherBusinessNamesReactModel } from '../../../../TypeScript/DebtorOtherBusinessNamesReactModel';
type Params = { 
    id: string; 
};
type Request = {};


export const getNames = http.get<
    Params,
    Request,
    ReactResponseModel<DebtorOtherBusinessNamesReactModel>
    >(`${DebtorOtherBuisinessNameAPI.Get}:id`, async ({ params }) => {
        const { id } = params;

        return HttpResponse.json(DEBTOR);
    }
);