import { WorkOrderFileListItemModel } from "../../../../../../TypeScript/WorkOrderFileListItemModel";
import { getFileExtensionFromString } from "../../../../../../components/Form/FileUpload/utils";
import { IWorkOrderFile } from "../../../../../interfaces/IFile";
import { APIKeyAndDescriptionToListOption } from "../../../../../utilities/listOption/APIKeyAndDescriptionToListOption";

export function transformGetFilesAPI(data: WorkOrderFileListItemModel): IWorkOrderFile {
    return {
        id: data.FileId,
        workOrderId: data.WorkOrderNumber,
        name: data.FileName,
        extension: getFileExtensionFromString(data.FileName),
        isPublic: data.IsPublic,
        description: data.FileDescription,
        createdBy: APIKeyAndDescriptionToListOption(data.CreatedBy),
        updatedBy: APIKeyAndDescriptionToListOption(data.UpdatedBy),
        createDate: data.CreateDate,
        updateDate: data.UpdateDate ?? ''
    };
}