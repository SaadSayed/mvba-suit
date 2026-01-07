import { http, HttpResponse } from 'msw';
import { Request } from '../../../../TypeScript/WorkOrdersController.Search.request';
import { ReactPageableResponseListModel } from '../../../../TypeScript/WorkOrdersController.Search.response';

import { PAGE_1 } from '../../constants/workOrders/PAGE_1';
import { PAGE_2 } from '../../constants/workOrders/PAGE_2';
import { PAGE_3 } from '../../constants/workOrders/PAGE_3';
import { PAGE_4 } from '../../constants/workOrders/PAGE_4';
import { PAGE_5 } from '../../constants/workOrders/PAGE_5';

import Debug from 'debug';
import { WorkOrderListItemModel } from '../../../../TypeScript/WorkOrderListItemModel';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { Alert } from '../../../../TypeScript/Alert';
import { AlertType } from '../../../../app/interfaces/AlertType';

type Params = {};

export const NOTIFICAIONT_MESSAGES = [
    'Work Order has been processed',
    'Work Order has been updated',
    'Work Order has been deleted',
    'Work Order Run failed',
    'Work Order Run completed',
    'Work Order Run started',
    'Work Order Run cancelled',
    'Report has been generated',
    'Mailout file has been generated'
];

const randomAlertType = () => {
    const types = Object.values(AlertType);
    const len = types.length;
    return types[Math.floor(Math.random() * len)];
}

const log = Debug('mocks:mailouts:workOrderSearch');
export const workOrderSearch = http.post<
    Params,
    Request,
    ReactPageableResponseListModel<WorkOrderListItemModel>
>(WorkOrderAPI.Search, async ({ request }) => {
    const req = await request.json();
    log('request', req);
    const page = req.PageNumber;
    const len = NOTIFICAIONT_MESSAGES.length;
    const msgArr = [] as Alert[];
    const numberOfMessages = Math.floor(Math.random() * 3);
    for (let i = 0; i < numberOfMessages; i++) {
        const msg = NOTIFICAIONT_MESSAGES[Math.floor(Math.random() * len)];
        const alert = randomAlertType();
        msgArr.push({
            Text: msg,
            Type: alert
        } as Alert);
    }

    PAGE_1.AsyncNotifications = msgArr;
    PAGE_2.AsyncNotifications = msgArr;
    PAGE_3.AsyncNotifications = msgArr;
    PAGE_4.AsyncNotifications = msgArr;
    PAGE_5.AsyncNotifications = msgArr;

    switch (page) {
        case 1:
            return HttpResponse.json(PAGE_1);
        case 2:
            return HttpResponse.json(PAGE_2);
        case 3:
            return HttpResponse.json(PAGE_3);
        case 4:
            return HttpResponse.json(PAGE_4);
        case 5:
            return HttpResponse.json(PAGE_5);
        default:
            return HttpResponse.json(PAGE_1);
    }
});
