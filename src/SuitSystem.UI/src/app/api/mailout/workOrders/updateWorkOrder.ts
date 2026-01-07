import Debug from 'debug';

import { IWorkOrder, IWorkOrderData } from '../../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/interface';
import { APIToWorkOrderTemplate } from './transforms/APIToWorkOrderTemplate';
import { putAPI } from '../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from './constants';

import { ReactResponseModel } from "../../../../TypeScript/WorkOrdersController.Update.response";
import { Request } from "../../../../TypeScript/WorkOrdersController.Update.request";
import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';
import { formDataToAPIUpdateRequest } from './transforms/formDataToAPIRequest';
import { checkResponseModel } from '../../utils';

const log = Debug('api:mailouts:updateWorkOrder');

export const updateWorkOrder = async (
    id: string,
    data: IWorkOrderData,
): Promise<IWorkOrder> => {
    log("id: ", id);
    const request: Request = formDataToAPIUpdateRequest(id, data);
    try {
        const response = await putAPI(WorkOrderAPI.Update, request);
        const dataResponse: ReactResponseModel<WorkOrderModel>  = response.data 
        checkResponseModel(dataResponse);
        const workOrder = dataResponse.Item;
        return APIToWorkOrderTemplate(workOrder);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};