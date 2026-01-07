import { Request } from '../../../TypeScript/WorkingSetsController.CreateSettingWorkingSet.request';
import { WorkingSetSavedResult } from '../../../TypeScript/WorkingSetsController.CreateSettingWorkingSet.response';
import { postAPI } from '../configuration/axiosMethodCalls';

export const createSettingWorkingSet = async (
    data: Request
): Promise<WorkingSetSavedResult> => {
    try {
        const response = await postAPI("WorkingSets/CreateSettingWorkingSet", data)
        return response.data;

    // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
