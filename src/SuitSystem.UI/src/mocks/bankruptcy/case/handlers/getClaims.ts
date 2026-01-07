import { http, HttpResponse } from 'msw';
import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyClaimsReactController.GetClaims.response';
import { Request } from '../../../../TypeScript/BankruptcyClaimsReactController.GetClaims.request';
import { CLAIMS } from '../constants/CLAIMS';
import { BankruptcyClaimsAPI } from '../../../../app/api/bankruptcy/claims/constants';
import { BankruptcyClaimReactModel } from '../../../../TypeScript/BankruptcyClaimReactModel';

type Params = {
    id: string;
};
export const getClaims = http.post<
    Params,
    Request,
    ReactResponseListModel<BankruptcyClaimReactModel>
>(BankruptcyClaimsAPI.GetClaims, async ({ params }) => {
    return HttpResponse.json(CLAIMS);
}
);
