import { ReactResponseModel } from '../../../../TypeScript/BankruptcyClaimantsReactController.Update.response';
import { Request } from '../../../../TypeScript/BankruptcyClaimantsReactController.Update.request';
import { getAPI, loadPostAPICall, putAPI } from '../../configuration/axiosMethodCalls';
import { APIToClaimant } from './transforms';
import { BankruptcyClaimantAPI } from './constants';
import { IBankruptcyClaimant, IBankruptcyClaimantFormData } from '../../../../pages/Bankruptcy/Claimant/interfaces';
import { BankruptcyClaimantReactModel } from '../../../../TypeScript/BankruptcyClaimantReactModel';

export const updateClaimant = async (
    data: IBankruptcyClaimantFormData,
    id: string,
): Promise<IBankruptcyClaimant> => {

    const request: Request = {
        Id: id,
        IsFullClaimant: data.IsFullClaimant,
        ClientNoticeStatusKey: data.ClientNoticeStatus,
        Comment: data.Comment,
    };

    try {
        const response = await putAPI(BankruptcyClaimantAPI.Update, request);
        const dataResponse: ReactResponseModel<BankruptcyClaimantReactModel> =
            response.data;
        return  APIToClaimant(dataResponse.Item as BankruptcyClaimantReactModel);
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
