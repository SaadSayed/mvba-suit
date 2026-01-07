import { Request } from '../../../TypeScript/WorkingSetsController.CreateSaleWorkingSet.request';
import { WorkingSetSavedResult } from '../../../TypeScript/WorkingSetsController.CreateSaleWorkingSet.response';
import { postAPI } from '../configuration/axiosMethodCalls';

export const createSaleWorkingSet = async (
    data: Request
): Promise<WorkingSetSavedResult> => {
    try {
        const response = await postAPI("WorkingSets/CreateSaleWorkingSet", data)
        return response.data;

    // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
