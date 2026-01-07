import { http, HttpResponse } from 'msw';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { ReactResponseModel } from '../../../../TypeScript/WorkOrderEventsController.Get.response';
import Debug from 'debug';
import { WorkOrderEventPageModel } from '../../../../TypeScript/WorkOrderEventPageModel';
import { RUN } from '../../constants/workOrders/events/RUN';
const log = Debug('mocks:mailouts:getWorkOrderEvent');

type Params = {
    workOrderEventId: string;
};

type Request = {};

export const getWorkOrderEvent = http.get<
    Params,
    Request,
    ReactResponseModel<WorkOrderEventPageModel>
>(`${WorkOrderAPI.GetEvent}/:workOrderEventId`,
     async ({ params }) => {
    log('work order event id: ', params.workOrderEventId);
    return HttpResponse.json(RUN);
});
