import { Request } from '../../../TypeScript/WorkingSetsController.CreateNormalWorkingSet.request';
import { WorkingSetSavedResult } from '../../../TypeScript/WorkingSetsController.CreateNormalWorkingSet.response';
import { postAPI } from '../configuration/axiosMethodCalls';

export const createNormalWorkingSet = async (
    data: Request
): Promise<WorkingSetSavedResult> => {
    try {
        const response = await postAPI("WorkingSets/CreateNormalWorkingSet", data)
        return response.data;

    // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
