import { Alert } from '../../../../TypeScript/BankruptcyFilesReactController.Delete.response';
import { Request } from '../../../../TypeScript/BankruptcyFilesReactController.Delete.request';
import { loadPostAPICall } from '../../configuration/axiosMethodCalls';
import { BankruptcyFilesAPI } from './constants';
import { DeleteAPI } from '../../../stores/abstractStores/interfaces';

export const deleteFile = async ({ids, bankruptcyId}: {ids: string[], bankruptcyId: string}): Promise<Alert> => {
    const request: Request = {
        Keys: ids,
        BankruptcyCaseId: bankruptcyId,
    }

    try {
        const response = await loadPostAPICall(BankruptcyFilesAPI.Delete, request);
        const dataResponse: Alert  =
            response.data;

        return dataResponse;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
