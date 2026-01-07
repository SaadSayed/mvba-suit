import { Request } from '../../../TypeScript/BatchesController.SetDefaultBatch.request';
import { BatchListModel } from '../../../TypeScript/BatchesController.SetDefaultBatch.response';
import { postAPI } from '../configuration/axiosMethodCalls';

/**
 * Set the default batch for the user.
 * @param data { DefaultBatchId: string }
 */
export const setActiveBatch = async (
    data: Request
): Promise<BatchListModel> => {
    try {
        const response = await postAPI(
            'Batches/SetDefaultBatch',
            data
        );
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
