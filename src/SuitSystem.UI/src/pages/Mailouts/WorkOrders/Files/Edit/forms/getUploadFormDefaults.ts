import { IWorkOrderFile } from '../../../../../../app/interfaces/IFile';
import { IFileEditFormData, IFileUploadFormData } from '../../Upload/interface';

export function getUploadFormDefaults(): IFileUploadFormData {
    return {
        Description: '',
        IsPublic: false,
        File: []
    };
}
