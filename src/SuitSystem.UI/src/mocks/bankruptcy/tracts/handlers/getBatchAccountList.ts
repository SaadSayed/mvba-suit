import { http, HttpResponse } from 'msw';
import { BATCH_ACCOUNT_LIST } from '../constants/BATCH_ACCOUNT_LIST';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyTractsReactController.GetBatchAccountsNotOnBankruptcy.response';
import { BankruptcyTractReactModel } from '../../../../TypeScript/BankruptcyTractReactModel';
import { BankruptcyTractAPI } from '../../../../app/api/bankruptcy/tract/constants';
import { KeyAndDescriptionReactModel } from '../../../../TypeScript/KeyAndDescriptionReactModel';

type Params = {
    id: string;
};
type Request = {};
export const getBatchAccountList = http.get<
    Params,
    Request,
    ReactResponseListModel<KeyAndDescriptionReactModel>
    >(`${BankruptcyTractAPI.GetBatchAccountsNotOnBankruptcy}:id`, async ({ params }) => {
        return HttpResponse.json(BATCH_ACCOUNT_LIST);
    }
);
