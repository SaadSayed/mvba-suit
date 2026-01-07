import { http, HttpResponse } from 'msw';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';
import { Request } from '../../../../TypeScript/WorkOrdersController.Create.request';
import { ReactResponseModel } from '../../../../TypeScript/WorkOrdersController.Update.response';

import Debug from 'debug';
import { Alert } from '../../../../TypeScript/Alert';
import { createRequestToResponse } from './transforms';
const log = Debug('mocks:mailouts:createWorkOrder');

type Params = {};

export const createWorkOrder = http.post<
    Params,
    Request,
    ReactResponseModel<WorkOrderModel>
>(WorkOrderAPI.Create, async ({ params, request }) => {
    const req = await request.json();
    const workOrder = createRequestToResponse(req);
    return HttpResponse.json({
        Item: workOrder,
        Alert: {
            Text: 'Work Order Created.',
            Type: 'Success'
        } as Alert,
        AsyncNotifications: []
    });
});
