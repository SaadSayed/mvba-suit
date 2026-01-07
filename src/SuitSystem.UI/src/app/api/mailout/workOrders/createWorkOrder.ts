import Debug from 'debug';

import { IWorkOrder } from '../../../../pages/Mailouts/WorkOrders/WorkOrderTemplate/interface';
import { APIToWorkOrderTemplate } from './transforms/APIToWorkOrderTemplate';
import { postAPI } from '../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from './constants';

import { ReactResponseModel } from "../../../../TypeScript/WorkOrdersController.Update.response";
import { Request } from "../../../../TypeScript/WorkOrdersController.Create.request";
import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';
import { checkResponseModel } from '../../utils';

const log = Debug('api:mailouts:createWorkOrder');

export const createWorkOrder = async (
    jurisdictionLetterDefaultId: string,
): Promise<IWorkOrder> => {
    const request: Request = {
        JurisdictionLetterDefaultId: jurisdictionLetterDefaultId
    }
    log("request", request);
    try {
        const response = await postAPI(WorkOrderAPI.Create, request);
        const dataResponse: ReactResponseModel<WorkOrderModel>  = response.data ;
        checkResponseModel(dataResponse);
        const workOrder = dataResponse.Item;
        log("Work Order Created", workOrder);
        return APIToWorkOrderTemplate(workOrder);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};