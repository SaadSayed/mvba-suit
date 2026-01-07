import { Alert } from '../../../../TypeScript/BankruptcyClaimantsReactController.Delete.response';
import { Request } from '../../../../TypeScript/BankruptcyClaimantsReactController.Delete.request';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyClaimantAPI } from './constants';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';
import { deleteAPICheck } from '../../configuration/deleteAPICheck';

export const deleteClaimant = async (
    data: DeleteAPI,
): Promise<Alert> => {
        deleteAPICheck(data);
    const request: Request = {
        ClaimantIds: data.ids,
    };
    try {
        const response = await postAPI(BankruptcyClaimantAPI.Delete, request);
       
         const dataResponse =
             response.data as Alert;
         return dataResponse
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
