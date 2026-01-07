import { Request } from '../../../../TypeScript/BankruptcyTractsReactController.NormalizeDisplayOrderNumbers.request';
import { Alert } from '../../../../TypeScript/BankruptcyTractsReactController.NormalizeDisplayOrderNumbers.response';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { BankruptcyTractAPI } from './constants';

export const setSortOrder = async ({
    idList,
}: {
    idList: string[],
}): Promise<Alert> => { 

    const request: Request = {
        SortOrder: idList
    }
    try {
        const response = await postAPI(BankruptcyTractAPI.SetSortOrder, request);
        return response.data;
        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
