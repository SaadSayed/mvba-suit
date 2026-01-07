import { http, HttpResponse } from 'msw';
import { LIST } from '../constants/LIST';
import { BankruptcyClaimantAPI } from '../../../../app/api/bankruptcy/claimant/constants';
import { BankruptcyClaimantReactModel } from '../../../../TypeScript/BankruptcyClaimantReactModel';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyClaimantsReactController.List.response';

type Params = {
    id: string;
};
type Request = {};

export const getClaimants = http.get<
    Params,
    Request,
   ReactResponseListModel<BankruptcyClaimantReactModel>
>(`${BankruptcyClaimantAPI.List}:id`, async ({ params }) => {
    return HttpResponse.json(LIST);
});
