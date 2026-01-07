import { WorkOrderFileListItemModel } from '../../../../../TypeScript/WorkOrderFileListItemModel';

export interface TemporaryFileAPI {
    Id: string;
    WorkOrderId: string;
    FileName: string;
    FileType: string;
    IsPublic: boolean;
    Description: string;
    CreatedBy: string;
    UpdatedBy: string;
    CreateDate: string;
    UpdateDate: string;
    Url: string;
}

export const FILES_LIST: WorkOrderFileListItemModel[] = [

];
