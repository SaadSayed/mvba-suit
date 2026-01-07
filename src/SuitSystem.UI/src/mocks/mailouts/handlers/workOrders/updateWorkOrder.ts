import { http, HttpResponse } from 'msw';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';
import { Request } from '../../../../TypeScript/WorkOrdersController.Update.request';
import { ReactResponseModel } from '../../../../TypeScript/WorkOrdersController.Update.response';

import Debug from 'debug';
import { Alert } from '../../../../TypeScript/Alert';
import { updateRequestToResponse } from './transforms';
const log = Debug('mocks:mailouts:getWorkOrder');

type Params = {};

export const updateWorkOrder = http.put<
    Params,
    Request,
    ReactResponseModel<WorkOrderModel>
>(WorkOrderAPI.Update, async ({ request }) => {
    const req = await request.json();
    const workOrder = updateRequestToResponse(req, req.Id);
    return HttpResponse.json({
        Item: workOrder,
        Alert: {
            Text: 'Work Order Updated',
            Type: 'Success'
        } as Alert,
        AsyncNotifications: []
    });
});
