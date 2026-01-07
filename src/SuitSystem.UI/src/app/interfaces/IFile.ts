import { IListOption } from "./IListOption";

export interface IFile {
    id: string;
    name: string;
    extension: string; // SUPPORTED_FILE_TYPES
}

export interface IWorkOrderFile extends IFile {
    workOrderId: string;
    isPublic: boolean;
    description: string;
    createdBy: IListOption;
    updatedBy: IListOption;
    createDate: string;
    updateDate: string;
}
