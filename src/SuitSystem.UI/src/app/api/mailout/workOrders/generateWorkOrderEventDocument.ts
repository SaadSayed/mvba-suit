import { downloadAPI, postAPI } from '../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from './constants';
import { Request } from '../../../../TypeScript/WorkOrderEventsController.Generate.request';
import { RouteInfo } from '../../../../TypeScript/WorkOrderEventsController.Generate.response';
import { download } from '../../configuration/download';

export const generateWorkOrderEventDocument = async (
    workOrderEventId: string
): Promise<RouteInfo> => {
    const request: Request = {
        WorkOrderEventId: workOrderEventId,
    };
    try {
        const response = await downloadAPI(
            WorkOrderAPI.GenerateWorkOrderEvent,
            request
        );
        download(response);
        return response.data;

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};
