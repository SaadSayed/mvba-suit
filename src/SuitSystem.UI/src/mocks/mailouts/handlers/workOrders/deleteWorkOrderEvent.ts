import { http, HttpResponse } from 'msw';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { Alert } from '../../../../TypeScript/WorkOrderEventsController.Delete.response';

import Debug from 'debug';
const log = Debug('mocks:mailouts:deleteWorkOrder');
type Params = {
    id: string;
};
type Request = {};

export const deleteWorkOrderEvent = http.delete<Params, Request, Alert>(
    `${WorkOrderAPI.DeleteEvent}/:id`,
    async () => {
        return HttpResponse.json({
            Text: 'Work Order Deleted',
            Type: 'Success'
        } as Alert);
    }
);
