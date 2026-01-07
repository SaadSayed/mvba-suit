import { http, HttpResponse } from 'msw';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { Alert } from '../../../../TypeScript/WorkOrdersController.Delete.response';

import Debug from 'debug';
const log = Debug('mocks:mailouts:deleteWorkOrder');
type Params = {
    id: string;
};
type Request = {};

export const deleteWorkOrder = http.delete<Params, Request, Alert>(
    `${WorkOrderAPI.Delete}/:id`,
    async () => {
        return HttpResponse.json({
            Text: 'Work Order Updated',
            Type: 'Success'
        } as Alert);
    }
);
