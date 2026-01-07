import { Alert } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Delete.response';
import { Request } from '../../../../TypeScript/BankruptcyPropertyAccountsReactController.Delete.request';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { deleteAPICheck } from '../../configuration/deleteAPICheck';
import { BankruptcyPropertyAccountAPI } from './constants';

export const deleteAccount = async (data: DeleteAPI): Promise<Alert> => {
    deleteAPICheck(data);
    const request: Request = {
        Ids: data.ids,
        AdminApprovedDeleteKnowingThereAreClaims: false
    };
    try {
        const response = await postAPI(
            BankruptcyPropertyAccountAPI.Delete,
            request
        );
        const dataResponse: Alert = response.data;
        return dataResponse;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
