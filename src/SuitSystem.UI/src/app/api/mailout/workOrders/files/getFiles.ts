import { IWorkOrderFile } from "../../../../interfaces/IFile";
import {ReactResponseListModel } from "../../../../../TypeScript/WorkOrderFilesReactController.List.response";
import { getAPI } from "../../../configuration/axiosMethodCalls";
import debug from "debug";
import { transformGetFilesAPI } from "./transforms/transfromGetFilesAPI";
import { WorkOrderFileListItemModel } from "../../../../../TypeScript/WorkOrderFileListItemModel";
import { WorkOrderAPI } from "../constants";
const log = debug('api:mailouts:workOrders:files:getFiles');

export const getFiles = async (
    workOrderId: string
): Promise<IWorkOrderFile[]> => {
    log('workOrderId: ', workOrderId);
    const url = `${WorkOrderAPI.ListFiles}/${workOrderId}`;
    try {
        const response = await getAPI(url);
        log('response: ', response);
        const responseData: ReactResponseListModel<WorkOrderFileListItemModel>= response.data;
        return responseData.Items.map(transformGetFilesAPI);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};