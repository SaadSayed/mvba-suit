import { ReactResponseListModel  } from '../../../../TypeScript/BankruptcyClaimantsReactController.GetPotentialClaimantJurisdictionsForBankruptcy.response';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyClaimantAPI } from './constants';
import { JurisdictionReactModel } from '../../../../TypeScript/JurisdictionReactModel';
import { IJurisdiction } from '../../../../pages/Jurisdiction/interfaces';
import { APIToJurisdiction } from './transforms';

export const getPotentialClaimantJurisdictions = async (
    id: string,
): Promise<IJurisdiction[]> => {
    try {
        const response = await getAPI(`${BankruptcyClaimantAPI.GetPotentialClaimantJurisdictionsForBankruptcy}${id}`);
        const dataResponse: ReactResponseListModel<JurisdictionReactModel>  =
            response.data;
        return  dataResponse.Items.map(APIToJurisdiction)
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
