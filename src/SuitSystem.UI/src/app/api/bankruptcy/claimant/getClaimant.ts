import { ReactResponseModel } from '../../../../TypeScript/BankruptcyClaimantsReactController.Get.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { APIToClaimant } from './transforms';
import { BankruptcyClaimantAPI } from './constants';
import { IBankruptcyClaimant } from '../../../../pages/Bankruptcy/Claimant/interfaces';
import { BankruptcyClaimantReactModel } from '../../../../TypeScript/BankruptcyClaimantReactModel';

export const getClaimant = async (
    id: string,
): Promise<IBankruptcyClaimant> => {
    try {
        const response = await getAPI(`${BankruptcyClaimantAPI.Get}${id}`);
        const dataResponse: ReactResponseModel<BankruptcyClaimantReactModel> =
            response.data;
        return  APIToClaimant(dataResponse.Item as BankruptcyClaimantReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
