import { IWorkOrderFile } from "../../../../app/interfaces/IFile";
import { formatDate } from "../../../../app/utilities/date/formatDate";

export function fileTableItemArr(file: IWorkOrderFile): string[]  {
    return [
        file.name,
        file.description,
        file.isPublic ? 'Yes' : 'No',
        formatDate(file.createDate),
        file.createdBy.label,
        formatDate(file.updateDate),
    ]
}