import { http, HttpResponse } from 'msw';
import {ReactResponseListModel } from "../../../../TypeScript/WorkOrderFilesReactController.List.response";
import { FILES_LIST } from '../../constants/workOrders/Files/FILES_LIST';
import { WorkOrderFileListItemModel } from '../../../../TypeScript/WorkOrderFileListItemModel';
import { Alert } from '../../../../TypeScript/Alert';
import { WorkOrderAPI } from '../../../../app/api/mailout/workOrders/constants';

type Params = {}
type Request = {}

export const getFiles = http.get<
    Params,
    Request,
    ReactResponseListModel<WorkOrderFileListItemModel> 
>(`${WorkOrderAPI.ListFiles}/:id`, () => {
    const list = FILES_LIST;
    return HttpResponse.json({
        Items: list,
        Alert: {
            Type: '',
            Text: ''
        } as Alert,
        AsyncNotifications: []
    });
});
