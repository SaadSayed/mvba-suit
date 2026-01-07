import { IBankruptcyFile } from "../interfaces";
import { format } from 'date-fns';

export function getItemArr(file: IBankruptcyFile) {
    return [
        file.fileDescription,
        file.isStamped ? "Yes" : "No",
             file.fileType.label,
        file.lastUpdatedBy.label,
       format(file.lastUpdatedAt, 'MM/dd/yyyy hh:mm a')
    ];
}