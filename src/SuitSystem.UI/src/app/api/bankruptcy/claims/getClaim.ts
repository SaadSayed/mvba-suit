import { ReactResponseModel } from '../../../../TypeScript/BankruptcyClaimsReactController.Get.response';
import { IBankruptcyClaim } from '../../../../pages/Bankruptcy/Claimant/interfaces';
import { BankruptcyClaimsAPI } from './constants';
import { BankruptcyClaimReactModel } from '../../../../TypeScript/BankruptcyClaimReactModel';
import { APIToClaim } from '../claimant/transforms';
import { getAPI } from '../../configuration/axiosMethodCalls';

export const getClaim = async (id: string): Promise<IBankruptcyClaim> => {
    try {
        const responses = await getAPI(`${BankruptcyClaimsAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<BankruptcyClaimReactModel> =
            responses.data;

        return APIToClaim(dataResponse.Item as BankruptcyClaimReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
