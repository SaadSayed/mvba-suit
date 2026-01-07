import Debug from 'debug';

import { postAPI, putAPI } from '../../../configuration/axiosMethodCalls';
import { Request } from "../../../../../TypeScript/WorkOrderFilesReactController.Update.request";
import { ReactResponseModel  } from "../../../../../TypeScript/WorkOrderFilesReactController.Update.response";
import { WorkOrderAPI } from '../constants';
import { WorkOrderFileListItemModel } from '../../../../../TypeScript/WorkOrderFileListItemModel';
import { checkResponseModel } from '../../../utils';
import { transformGetFilesAPI } from './transforms/transfromGetFilesAPI';
import { IWorkOrderFile } from '../../../../interfaces/IFile';
import { IFileEditFormData } from '../../../../../pages/Mailouts/WorkOrders/Files/Upload/interface';
const log = Debug('api:mailouts:workOrders:files:uploadFile');


export const updateFile = async ({
    workOrderId,
    fileId,
    data,
}: {
    fileId: string;
    workOrderId: string;
    data: IFileEditFormData
}): Promise<IWorkOrderFile | undefined> => {
    log('data: ', data);

    const request: Request = {
        FileId: fileId,
        FileDescription: data.Description,
        IsPublic: data.IsPublic,
        WorkOrderNumber: workOrderId
    };

    try {
        const response = await postAPI(
            WorkOrderAPI.UpdateFile,
            request
        );
        const responseData:  ReactResponseModel<WorkOrderFileListItemModel>   = response.data;
        checkResponseModel(responseData)

        return responseData.Item ?  transformGetFilesAPI(responseData.Item) : undefined

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};