import { Request } from '../../../TypeScript/WorkingSetsController.SetActive.request';
import { WorkingSetListModel } from '../../../TypeScript/WorkingSetsController.SetActive.response';
import { postAPI } from '../configuration/axiosMethodCalls';

/**
 * Set the default Working Set for the user.
 * @param data { DefaultBatchId: string }
 */
export const setActiveWorkingSet = async (
    data: Request
): Promise<WorkingSetListModel> => {
    try {
        const response = await postAPI('WorkingSets/SetActive', data);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
