import Debug from 'debug';
import { IWorkOrderEvent } from '../../../../pages/Mailouts/WorkOrders/RunHistory/interface';
import { WorkOrderEventPageModel } from '../../../../TypeScript/WorkOrderEventPageModel';
import { ReactResponseModel } from "../../../../TypeScript/WorkOrderEventsController.Get.response";
import { getAPI } from '../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from './constants';
import { APIToWorkOrderEvent } from './transforms/APIToWorkOrderEvent';
import { checkResponseModel } from '../../utils';

const log = Debug('api:mailouts:getWorkOrderEvent');


export const getWorkOrderEvent = async (
    workOrderEventId: string,
): Promise<IWorkOrderEvent> => {
    log("id: ", workOrderEventId);
    try {
        const response = await getAPI(`${WorkOrderAPI.GetEvent}/${workOrderEventId}`);
        const dataResponse: ReactResponseModel<WorkOrderEventPageModel>  = response.data 
        checkResponseModel(dataResponse);
        const workOrder = dataResponse.Item;

        log("workorder event: ", dataResponse);
        return APIToWorkOrderEvent(workOrder);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};