import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyClaimsReactController.GetClaims.response';
import { Request } from '../../../../TypeScript/BankruptcyClaimsReactController.GetClaims.request';
import { IBankruptcyClaim } from '../../../../pages/Bankruptcy/Claimant/interfaces';
import { BankruptcyClaimsAPI } from './constants';
import { BankruptcyClaimReactModel } from '../../../../TypeScript/BankruptcyClaimReactModel';
import { APIToClaim } from '../claimant/transforms';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';

export const getClaims = async (
    ids: string[],
): Promise<IBankruptcyClaim[]> => {
    const request: Request = {
        ClaimIds: ids,
    }
    try {
        const response = await loadPostAPICall(BankruptcyClaimsAPI.GetClaims, request );
        const dataResponse: ReactResponseListModel<BankruptcyClaimReactModel> =
            response.data;
      return dataResponse.Items.map(APIToClaim);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
