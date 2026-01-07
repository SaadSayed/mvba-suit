import { http, HttpResponse } from 'msw';
import { ReactResponseModel } from '../../../../TypeScript/WorkOrderFilesReactController.UploadFile.response';
import { FILES_LIST } from '../../constants/workOrders/Files/FILES_LIST';

import { Alert } from '../../../../TypeScript/Alert';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';
import { WorkOrderFileListItemModel } from '../../../../TypeScript/WorkOrderFileListItemModel';

type Params = {};
type Request = {};

export const uploadFile = http.post<
    Params,
    Request,
    ReactResponseModel<WorkOrderFileListItemModel>
>(WorkOrderAPI.UploadFile, async ({ request }) => {
    return HttpResponse.json({
        Item: {
            FileId: `test-id-${Math.random() * 1000}`,
            FileName: 'testfile.pdf',
            IsPublic: false,
            FileDescription: 'test description',
            CreatedBy: {
                Description: 'test user',
                Key: 'test-user-id'
            },
            UpdatedBy: {
                Description: 'test user',
                Key: 'test-user-id'
            },
            CreateDate: new Date().toISOString(),
            UpdateDate: new Date().toISOString(),
            WorkOrderNumber: `test-id-${Math.random() * 1000}`
        },
        Alert: {
            Type: 'success',
            Text: 'File was uploaded successfully'
        } as Alert,
        AsyncNotifications: []
    });
});
