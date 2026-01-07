import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyClaimantsReactController.List.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { APIToClaimant } from './transforms';
import { BankruptcyClaimantAPI } from './constants';
import { IBankruptcyClaimant } from '../../../../pages/Bankruptcy/Claimant/interfaces';
import { BankruptcyClaimantReactModel } from '../../../../TypeScript/BankruptcyClaimantReactModel';

export const getClaimantList = async (
    bankruptcyId: string,
): Promise<IBankruptcyClaimant[]> => {
    try {
        const response = await getAPI(`${BankruptcyClaimantAPI.List}${bankruptcyId}`);
        const dataResponse: ReactResponseListModel<BankruptcyClaimantReactModel> =
            response.data;
        return  dataResponse.Items.map(APIToClaimant);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
