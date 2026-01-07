import Debug from 'debug';

import { IWorkOrder } from '../../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/interface';
import { APIToWorkOrderTemplate } from './transforms/APIToWorkOrderTemplate';
import { getAPI } from '../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from './constants';
import { ReactResponseModel } from "../../../../TypeScript/WorkOrdersController.Get.response";
import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';
import { checkResponseModel } from '../../utils';

const log = Debug('api:mailouts:getWorkOrder');

export const getWorkOrder = async (
    id: string,
): Promise<IWorkOrder> => {
    log("id: ", id);
    try {
        const response = await getAPI(`${WorkOrderAPI.Get}/${id}`);
        const dataResponse: ReactResponseModel<WorkOrderModel>  = response.data 
        checkResponseModel(dataResponse);
        const workOrder = dataResponse.Item;
        return APIToWorkOrderTemplate(workOrder);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};