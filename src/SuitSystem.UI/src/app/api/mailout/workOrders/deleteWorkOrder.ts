import Debug from 'debug';

import { deleteAPI } from '../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from './constants';

import { ReactResponseModel } from "../../../../TypeScript/WorkOrdersController.Update.response";
import { WorkOrderModel } from '../../../../TypeScript/WorkOrderModel';
import { checkResponseModel } from '../../utils';

const log = Debug('api:mailouts:deleteWorkOrder');

export const deleteWorkOrder = async (
    id: string,
): Promise<void> => {
    log("id: ", id);

    try {
        const response = await deleteAPI(`${WorkOrderAPI.Delete}/${id}`);
        const dataResponse: ReactResponseModel<WorkOrderModel>  = response.data 
       
        // eslint-disable-next-line
    } catch (error: any) {
        log("error: ", error);
    }
};