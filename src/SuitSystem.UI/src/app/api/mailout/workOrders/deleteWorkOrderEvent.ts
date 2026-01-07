import Debug from 'debug';
import { deleteAPI } from '../../configuration/axiosMethodCalls';
import { WorkOrderAPI } from './constants';
import { Alert } from "../../../../TypeScript/WorkOrderEventsController.Delete.response";

const log = Debug('api:mailouts:deleteWorkOrder');

export const deleteWorkOrderEvent = async (
    id: string,
): Promise<void> => {
    log("id: ", id);

    try {
        const response = await deleteAPI(`${WorkOrderAPI.DeleteEvent}/${id}`);
        const dataResponse: Alert = response.data;
        return;
       
        // eslint-disable-next-line
    } catch (error: any) {
        log("error: ", error);
    }
};