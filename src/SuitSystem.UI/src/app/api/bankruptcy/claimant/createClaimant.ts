import { ReactResponseListModel } from '../../../../TypeScript/BankruptcyClaimantsReactController.CreateMultiple.response';
import { Request } from '../../../../TypeScript/BankruptcyClaimantsReactController.CreateMultiple.request';
import { getAPI, loadPostAPICall, postAPI, putAPI } from '../../configuration/axiosMethodCalls';
import { APIToClaimant } from './transforms';
import { BankruptcyClaimantAPI } from './constants';
import { IBankruptcyClaimant } from '../../../../pages/Bankruptcy/Claimant/interfaces';
import { BankruptcyClaimantReactModel } from '../../../../TypeScript/BankruptcyClaimantReactModel';
import { AlertType } from '../../../interfaces/AlertType';
import { alertToast } from '../../configuration/alertToast';

export const createClaimant = async (
    bankruptcyCaseId: string,
    jurisdictionIds: string[]
): Promise<IBankruptcyClaimant[]> => {
    const request: Request = {
        BankruptcyCaseId: bankruptcyCaseId,
        JurisdictionKeys: jurisdictionIds
    };

    try {
        const response = await postAPI(
            BankruptcyClaimantAPI.CreateMultiple,
            request
        );

        const dataResponse: ReactResponseListModel<BankruptcyClaimantReactModel> =
            response.data;
        return dataResponse.Items.map(APIToClaimant);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
