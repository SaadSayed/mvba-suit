import { http, HttpResponse } from 'msw';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';
import { ReactResponseModel } from '../../../../TypeScript/WorkOrdersController.Get.response';
import { TEMPLATE_FORM_1 } from '../../constants/workOrders/TEMPLATE_FORM_1';

import Debug from 'debug';
import { GENERATE_RUN_TEST } from '../../constants/workOrders/GENERATE_RUN_TEST';
import { TEMPLATE_FOMR_2 } from '../../constants/workOrders/TEMPLATE_FORM_2';
import { TEMPLATE_FORM_3 } from '../../constants/workOrders/TEMPLATE_FORM_3';
import { TEMPLATE_FORM_4 } from '../../constants/workOrders/TEMPLATE_FORM_4';
import { TEMPLATE_FORM_5 } from '../../constants/workOrders/TEMPLATE_FORM_5';
const log = Debug('mocks:mailouts:getWorkOrder');

type Params = {
    id: string;
};

type Request = {};

export const getWorkOrder = http.get<
    Params,
    Request,
    ReactResponseModel<WorkOrderModel>
>(`${WorkOrderAPI.Get}/:id`, async ({ params }) => {
    log('work order id: ', params.id);

    switch (params.id) {
        case 'L001_20241001_1525':
            return HttpResponse.json(TEMPLATE_FORM_1);
        case 'L014_20241001_1501':
            return HttpResponse.json(TEMPLATE_FOMR_2); 
        case 'L014_20241001_1457':
            return HttpResponse.json(TEMPLATE_FORM_3);
        case 'L163_20240926_0846':
            return HttpResponse.json(TEMPLATE_FORM_4); 
        case 'L221AD_20240926_0847':
            return HttpResponse.json(TEMPLATE_FORM_5);
        case 'GENERATE-RUN-TEST': 
            return HttpResponse.json(GENERATE_RUN_TEST);
        default: {
            TEMPLATE_FORM_1.Item.Id = params.id;
            return HttpResponse.json(TEMPLATE_FORM_1);
        }
    }
});
