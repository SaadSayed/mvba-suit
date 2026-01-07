import { IWorkOrderFile } from "../../../../../../app/interfaces/IFile";
import { IFileEditFormData } from "../../Upload/interface";

export function getUpdateFormDefaults(file: IWorkOrderFile): IFileEditFormData {
    return {
        Description: file.description,
        IsPublic: file.isPublic
    }
}