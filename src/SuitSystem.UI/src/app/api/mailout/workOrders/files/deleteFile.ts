import Debug from 'debug';
import { Request } from '../../../../../TypeScript/WorkOrderFilesReactController.Delete.request'
import { Alert } from '../../../../../TypeScript/WorkOrderFilesReactController.Delete.response';
import { loadPostAPICall } from '../../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from '../constants';
const log = Debug('api:mailouts:files:deleteFile');

export const deleteFile = async ({
    ids,
    workOrderId
}: {
    ids: string[];
    workOrderId: string;
}) => {
    log('data');

    const request: Request = {
        Keys: ids,
        WorkOrderNumber: workOrderId
    };
    try {
        const response = await loadPostAPICall(
            WorkOrderAPI.DeleteFiles,
            request
        );
        const dataResponse: Alert = response.data;

        return dataResponse;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
