import Debug from 'debug';

import { uploadAPI } from '../../../configuration/axiosMethodCalls';
import { ReactResponseModel  } from "../../../../../TypeScript/WorkOrderFilesReactController.UploadFile.response";
import { WorkOrderFileListItemModel } from '../../../../../TypeScript/WorkOrderFileListItemModel';
import { checkResponseModel } from '../../../utils';
import { transformGetFilesAPI } from './transforms/transfromGetFilesAPI';
import { IWorkOrderFile } from '../../../../interfaces/IFile';
import { WorkOrderAPI } from '../constants';
import { IFileUploadFormData } from '../../../../../pages/Mailouts/WorkOrders/Files/Upload/interface';
const log = Debug('api:mailouts:workOrders:files:uploadFile');

export const uploadFile = async (
    data: IFileUploadFormData,
    workOrderId: string,
): Promise<IWorkOrderFile | undefined> => {
    log('data: ', data);

    const formData = new FormData();
    formData.append(
        'FileDescription',
        data.Description
    );
    formData.append('WorkOrderNumber', workOrderId); 
    formData.append('IsPublic', data.IsPublic.toString());
    formData.append('Files', data.File[0]);

    log('formData, ', formData);

    try {
        const response = await uploadAPI(
            WorkOrderAPI.UploadFile,
            formData
        );
        const responseData: ReactResponseModel<WorkOrderFileListItemModel> = response.data;
        checkResponseModel(responseData);
        return responseData.Item ?  transformGetFilesAPI(responseData.Item) : undefined

        // eslint-disable-next-line
    } catch (error: any) {
        return error?.response;
    }
};