import { IWorkOrderFile } from "../../../../interfaces/IFile";
import {ReactResponseModel } from "../../../../../TypeScript/WorkOrderFilesReactController.Get.response";
import { Request } from "../../../../../TypeScript/WorkOrderFilesReactController.Get.request";
import { postAPI } from "../../../configuration/axiosMethodCalls";
import debug from "debug";
import { transformGetFilesAPI } from "./transforms/transfromGetFilesAPI";
import { WorkOrderFileListItemModel } from "../../../../../TypeScript/WorkOrderFileListItemModel";
import { WorkOrderAPI } from "../constants";
const log = debug('api:mailouts:workOrders:files:getFiles');

export const getFile = async (
    workOrderId: string,
    fileId: string
): Promise<IWorkOrderFile> => {
    const request: Request = {
        FileId: fileId,
        WorkOrderNumber: workOrderId
    };

    try {
        const response = await postAPI(WorkOrderAPI.GetFile, request);
        log('response: ', response);
        const responseData: ReactResponseModel<WorkOrderFileListItemModel>= response.data;
        if (!responseData.Item) {
            throw new Error('File not found');
        }
        return transformGetFilesAPI(responseData.Item);

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};