import { Alert } from '../../../../TypeScript/BankruptcyAttorneysReactController.Delete.response';
import { Request } from '../../../../TypeScript/BankruptcyAttorneysReactController.Delete.request';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { deleteAPICheck } from '../../configuration/deleteAPICheck';
import { BankruptcyAttorneyAPI } from './constants';

export const deleteAttorney = async (
    data: DeleteAPI
): Promise<Alert | undefined> => {
    deleteAPICheck(data);
    const request: Request = {
        BankruptcyAttorneyIds: data.ids
    };
    try {
        const response = await postAPI(BankruptcyAttorneyAPI.Delete, request);
        const dataResponse: Alert = response.data;
        return dataResponse;

    // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
