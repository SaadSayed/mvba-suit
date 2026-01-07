import { Request } from '../../../TypeScript/BatchesController.Create.request';
import { BatchListModel } from '../../../TypeScript/BatchesController.Create.response';
import { postAPI } from '../configuration/axiosMethodCalls';

/**
 * Save batch for the user.
 * @param data { DefaultBatchId: string }
 */
export const createBatch = async (
    data: Request
): Promise<BatchListModel> => {
    try {
        const response = await postAPI('Batches/Create', data);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
